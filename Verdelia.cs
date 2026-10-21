using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Verdelia {
 public class Hit {
  public RectangleF Rect; public Action Action; public string Tip;
  public Hit(RectangleF rect,Action action,string tip) { Rect=rect;Action=action;Tip=tip; }
 }
 public partial class GameWindow : Form {
  const float W=1500,H=940;
  readonly Color Background=Color.FromArgb(18,22,25),Panel=Color.FromArgb(25,30,33),Line=Color.FromArgb(50,56,57),Ink=Color.FromArgb(226,228,220),Muted=Color.FromArgb(148,158,158),Accent=Color.FromArgb(191,166,121),Green=Color.FromArgb(133,169,146);
  readonly RectangleF MapRect=new RectangleF(0,128,1172,718);
  public World World; public bool Preview;
  Icon applicationIcon;
  List<Hit> hits=new List<Hit>(); Timer timer=new Timer(); ToolTip tips=new ToolTip();
  readonly System.Diagnostics.Stopwatch runtimeClock=System.Diagnostics.Stopwatch.StartNew();double previousFrameSeconds,saveTime,simulationDebt;string status="Bienvenue. Une tribu, une vallée, une histoire à écrire.";string saveStatus="Sauvegarde locale · toutes les 15 s";
  int selected=-1,tab=0,hoverX=-1,hoverY=-1; Building inspected; float zoom=1.65f,panX=0,panY=-165,scale=1;Point lastMouse;bool dragging=false;string activeTip="";
  public GameWindow(World world,bool preview) {
   World=world;Preview=preview;Text="Verdélia — À travers les âges";ClientSize=new Size(1500,940);MinimumSize=new Size(1120,740);BackColor=Background;
   using(Stream iconStream=typeof(GameWindow).Assembly.GetManifestResourceStream("Verdelia.ApplicationIcon"))if(iconStream!=null)using(Icon embedded=new Icon(iconStream,32,32)){applicationIcon=(Icon)embedded.Clone();Icon=applicationIcon;}
   Font=new Font("Segoe UI",10);DoubleBuffered=true;SetStyle(ControlStyles.ResizeRedraw,true);KeyPreview=true;StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.None;
   timer.Interval=100;timer.Tick+=delegate { UpdateRealtime();bool minimized=WindowState==FormWindowState.Minimized;timer.Interval=minimized?250:100;if(!minimized&&framePump==null)Invalidate(); };
   if(!preview)timer.Start();
   FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!Preview&&!Save()) { DialogResult result=MessageBox.Show("La sauvegarde a échoué. Quitter quand même ?\nTa progression depuis la dernière sauvegarde pourrait être perdue.","Verdélia",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);if(result!=DialogResult.Yes)e.Cancel=true; }};
   MouseDown+=OnDown;MouseMove+=OnMove;MouseUp+=delegate{dragging=false;Capture=false;};MouseWheel+=OnWheel;
   MouseLeave+=delegate{hoverX=hoverY=-1;uiPointer=new PointF(-1,-1);activeTip="";Cursor=Cursors.Default;tips.Hide(this);Invalidate();};
   KeyDown+=delegate(object sender,KeyEventArgs e) { if(e.KeyCode==Keys.Escape){selected=-1;inspected=null;Invalidate();}if(e.KeyCode==Keys.Space){World.Gather();e.SuppressKeyPress=true;Invalidate();}if(e.Control&&e.KeyCode==Keys.S){Save();e.SuppressKeyPress=true;}if(e.KeyCode==Keys.Home){panX=0;panY=-165;zoom=1.65f;Invalidate();} };
  }
  // WM_TIMER has lower priority than mouse/paint messages. Rendering must also
  // consume the same monotonic clock so dragging cannot starve the simulation.
  void UpdateRealtime() {if(!Preview)AdvanceRealtime(runtimeClock.Elapsed.TotalSeconds);}
  void AdvanceRealtime(double elapsed) {
   if(double.IsNaN(elapsed)||double.IsInfinity(elapsed)||elapsed<=previousFrameSeconds)return;
   double dt=elapsed-previousFrameSeconds;previousFrameSeconds=elapsed;
   simulationDebt=Math.Min(2,simulationDebt+dt);while(simulationDebt>=.1){World.Tick(.1);simulationDebt-=.1;}
   AdvanceAmbient(dt);saveTime+=dt;if(saveTime>=15){Save();saveTime=0;}
  }
  bool Save() { if(Preview)return true;try { SaveStore.Save(World,SaveStore.DefaultPath);saveStatus="Sauvegardé à "+DateTime.Now.ToString("HH:mm");return true; }catch(Exception ex){saveStatus="Échec de sauvegarde";status="Sauvegarde impossible : "+ex.Message;Invalidate();return false;} }
  static string N(double n) { return n.ToString(n>=10000?"N0":n==Math.Floor(n)?"0":"0.0",CultureInfo.GetCultureInfo("fr-FR")); }
  void TextAt(Graphics g,string text,float x,float y,float size,Color color,bool bold) { using(Brush b=new SolidBrush(color))g.DrawString(text,RenderFont(size,bold,false),b,x,y); }
  void TextBox(Graphics g,string text,RectangleF rect,float size,Color color,bool bold) { using(Brush b=new SolidBrush(color))using(StringFormat sf=new StringFormat()){sf.Trimming=StringTrimming.EllipsisCharacter;g.DrawString(text,RenderFont(size,bold,false),b,rect,sf);} }
  void Fill(Graphics g,Color color,RectangleF r) { using(Brush b=new SolidBrush(color))g.FillRectangle(b,r); }
  void Stroke(Graphics g,Color color,float width,float x1,float y1,float x2,float y2) { using(Pen p=new Pen(color,width))g.DrawLine(p,x1,y1,x2,y2); }
  string BuildingSummary(int i) { BuildingType t=Rules.Types[i];if(i==0||i==6)return "+"+t.Capacity+" places  ·  "+t.Demand+" énergie";if(i==3)return "−10 pollution  ·  +5 bien-être";if(i==4)return "+0,8 savoir/s  ·  3 emplois";if(i==5)return "+18 énergie de base  ·  2 emplois";return "+"+N(t.Revenue)+" pièces/s de base  ·  "+t.Jobs+" emplois"; }
  void NewGame() { if(MessageBox.Show("Commencer une nouvelle civilisation ?\nLa partie actuelle sera remplacée après sauvegarde. Une copie précédente restera dans civilisation.xml.bak.","Nouvelle partie",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;World old=World;World=new World();if(!Save()){World=old;return;}selected=-1;inspected=null;status="Un nouveau départ dans la vallée.";Invalidate(); }
  PointF Logical(Point p) { return new PointF((p.X-(ClientSize.Width-W*scale)/2)/scale,(p.Y-(ClientSize.Height-H*scale)/2)/scale); }
  void OnDown(object sender,MouseEventArgs e) {
   PointF p=Logical(e.Location);
   if(e.Button==MouseButtons.Right&&MapRect.Contains(p)){dragging=true;lastMouse=e.Location;Capture=true;return;}
   if(e.Button!=MouseButtons.Left)return;
   for(int i=hits.Count-1;i>=0;i--)if(hits[i].Rect.Contains(p)){if(hits[i].Action!=null)hits[i].Action();return;}
   if(!MapRect.Contains(p))return;int x,y;CellAt(p,out x,out y);
   if(selected>=0){string error=World.Build(selected,x,y);status=error??Rules.Names[World.Data.Age,selected]+" construit. Tu peux en placer un autre, ou appuyer sur Échap.";if(error==null)Save();}
   else {inspected=PickBuilding(p);if(inspected==null)status="Une parcelle libre : choisis une construction dans le panneau à droite.";}
   Invalidate();
  }
  void OnMove(object sender,MouseEventArgs e) {
   if(dragging){panX+=(e.X-lastMouse.X)/scale;panY+=(e.Y-lastMouse.Y)/scale;panX=Math.Max(-900,Math.Min(900,panX));panY=Math.Max(-600,Math.Min(600,panY));lastMouse=e.Location;Invalidate();return;}
   PointF p=Logical(e.Location);uiPointer=p;int oldX=hoverX,oldY=hoverY;hoverX=hoverY=-1;string tip="";bool actionable=false;
   if(MapRect.Contains(p))CellAt(p,out hoverX,out hoverY);
   for(int i=hits.Count-1;i>=0;i--)if(hits[i].Rect.Contains(p)){tip=hits[i].Tip;actionable=hits[i].Action!=null;hoverX=hoverY=-1;break;}
   if(tip!=activeTip){activeTip=tip;tips.SetToolTip(gpuSurface==null?(Control)this:gpuSurface,tip);Invalidate();}Cursor=actionable?Cursors.Hand:selected>=0&&hoverX>=0?Cursors.Cross:Cursors.Default;if(oldX!=hoverX||oldY!=hoverY)Invalidate();
  }
  void OnWheel(object sender,MouseEventArgs e) { PointF p=Logical(e.Location);if(!MapRect.Contains(p))return;zoom=Math.Max(.55f,Math.Min(3.2f,zoom+(e.Delta>0?.1f:-.1f)));Invalidate(); }
  float Unit { get { return 24*zoom; } }
  PointF Iso(float x,float y,float z) { return new PointF(MapRect.X+MapRect.Width*.5f+(x-y)*Unit+panX,MapRect.Y+75+(x+y)*Unit*.48f-z*Unit+panY); }
  void CellAt(PointF p,out int x,out int y) { float a=(p.X-(MapRect.X+MapRect.Width*.5f)-panX)/Unit,b=(p.Y-MapRect.Y-75-panY)/(Unit*.48f);x=(int)Math.Floor((a+b)/2);y=(int)Math.Floor((b-a)/2); }
  void Poly(Graphics g,Color color,params PointF[] points) { using(Brush brush=new SolidBrush(color))g.FillPolygon(brush,points); }
  Color Shade(Color c,float factor) { return Color.FromArgb(Math.Min(255,(int)(c.R*factor)),Math.Min(255,(int)(c.G*factor)),Math.Min(255,(int)(c.B*factor))); }
  Color BuildingColor(int kind) { Color[] colors={Color.FromArgb(193,161,116),Color.FromArgb(186,139,93),Color.FromArgb(136,149,145),Color.FromArgb(107,145,98),Color.FromArgb(171,150,128),Color.FromArgb(129,160,173),Color.FromArgb(194,177,144)};return colors[kind]; }
  void Tile(Graphics g,int x,int y,Color color) { Poly(g,color,Iso(x,y,0),Iso(x+1,y,0),Iso(x+1,y+1,0),Iso(x,y+1,0)); }
  void Box(Graphics g,float x,float y,float w,float d,float height,Color c) {
   Poly(g,Shade(c,.64f),Iso(x,y+d,0),Iso(x+w,y+d,0),Iso(x+w,y+d,height),Iso(x,y+d,height));
   Poly(g,Shade(c,.8f),Iso(x+w,y,0),Iso(x+w,y+d,0),Iso(x+w,y+d,height),Iso(x+w,y,height));
   Poly(g,Shade(c,1.12f),Iso(x,y,height),Iso(x+w,y,height),Iso(x+w,y+d,height),Iso(x,y+d,height));
  }
  void Roof(Graphics g,float x,float y,float w,float d,float h,float rise,Color c) {
   Poly(g,Shade(c,.7f),Iso(x-.05f,y-.05f,h),Iso(x+w+.05f,y-.05f,h),Iso(x+w+.05f,y+d/2,h+rise),Iso(x-.05f,y+d/2,h+rise));
   Poly(g,c,Iso(x-.05f,y+d/2,h+rise),Iso(x+w+.05f,y+d/2,h+rise),Iso(x+w+.05f,y+d+.05f,h),Iso(x-.05f,y+d+.05f,h));
   Poly(g,Shade(c,.82f),Iso(x+w+.05f,y-.05f,h),Iso(x+w+.05f,y+d/2,h+rise),Iso(x+w+.05f,y+d+.05f,h));
  }
  void TreeGeometry(Graphics g,float x,float y,float height,int seed) {
   PointF root=Iso(x,y,0);using(Brush b=new SolidBrush(Color.FromArgb(35,26,45,37)))g.FillEllipse(b,root.X-Unit*.2f,root.Y-Unit*.1f,Unit*.85f,Unit*.3f);
   PointF top=Iso(x,y,height*.7f);Stroke(g,Color.FromArgb(93,84,61),Math.Max(1,Unit*.08f),root.X,root.Y,top.X,top.Y);
   Stroke(g,Color.FromArgb(167,143,100),Math.Max(.7f,Unit*.025f),root.X+Unit*.025f,root.Y,top.X+Unit*.025f,top.Y);
   Color leaf=seed%2==0?Color.FromArgb(69,102,78):Color.FromArgb(84,113,79);
   for(int i=0;i<8;i++){float z=height*(.28f+i*.085f),rad=Unit*(.35f-i*.034f);PointF p=Iso(x,y,z),peak=Iso(x,y,z+height*.26f);float left=p.X-rad,right=p.X+rad;
    PointF[] crown={peak,new PointF(p.X+rad*.58f,p.Y-rad*.2f),new PointF(right,p.Y+rad*.2f),new PointF(p.X+rad*.68f,p.Y+rad*.12f),new PointF(p.X+rad*.53f,p.Y+rad*.32f),new PointF(p.X+rad*.16f,p.Y+rad*.22f),new PointF(p.X-rad*.12f,p.Y+rad*.36f),new PointF(p.X-rad*.46f,p.Y+rad*.21f),new PointF(p.X-rad*.8f,p.Y+rad*.27f),new PointF(left,p.Y+rad*.12f),new PointF(p.X-rad*.6f,p.Y-rad*.15f)};
    Poly(g,Shade(leaf,.82f+i*.025f),crown);Poly(g,Shade(leaf,1.04f+i*.018f),peak,new PointF(p.X+rad*.58f,p.Y-rad*.2f),new PointF(right,p.Y+rad*.2f),new PointF(p.X+rad*.16f,p.Y+rad*.22f),new PointF(p.X-rad*.12f,p.Y+rad*.36f));
    for(int branch=0;branch<4;branch++){float bx=p.X+rad*(.15f+branch*.17f),by=p.Y+rad*(.07f+(branch%2)*.09f);Stroke(g,Color.FromArgb(64,176,186,126),Math.Max(.45f,Unit*.01f),bx-rad*.1f,by-rad*.12f,bx,by);}
   }
  }
  void DrawMap(Graphics g) {
   if(gpuHudPass)return;
   EnsureAmbient();PrepareMapState();GraphicsState clip=g.Save();g.SetClip(MapRect);DrawGroundCached(g);DrawSceneShadows(g);
   if(hoverX>=0&&hoverX<24&&hoverY>=0&&hoverY<24){bool valid=selected<0||World.CanBuild(selected,hoverX,hoverY)==null;Tile(g,hoverX,hoverY,Color.FromArgb(180,valid?215:201,valid?205:109,valid?145:95));}
   for(int sum=0;sum<47;sum++)for(int x=0;x<24;x++){int y=sum-x;if(y<0||y>=24)continue;
    if(!World.Water(x,y)){Building house=mapBuildings[x,y];
     if(house!=null)DrawBuilding(g,house);
     else if(!mapPaths[x,y]&&!(x==hoverX&&y==hoverY)&&((x*37+y*19)%13==0||x<3&&y%3==0))Tree(g,x+.5f,y+.5f,1.2f+(x+y)%3*.2f,x+y);
    }
    DrawVillageActors(g,x,y);
   }
   DrawVillageSky(g);
   if(selected>=0&&hoverX>=0&&hoverX<24&&hoverY>=0&&hoverY<24&&World.CanBuild(selected,hoverX,hoverY)==null) {
    DrawBuilding(g,new Building(selected,hoverX,hoverY));PointF p=Iso(hoverX+.5f,hoverY+.5f,1.8f);
    Fill(g,Background,new RectangleF(p.X-48,p.Y-20,96,22));TextAt(g,"PLACER · "+N(World.Price(selected)),p.X-43,p.Y-17,10,Accent,true);
   }
   g.Restore(clip);
  }
  protected override void Dispose(bool disposing) { if(disposing){timer.Dispose();tips.Dispose();DisposeGpuResources();DisposeRenderResources();DisposeBuildingArt();if(applicationIcon!=null)applicationIcon.Dispose();}base.Dispose(disposing); }
 }
 public static class Program {
  [STAThread] public static void Main(string[] args) {
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   if(args.Length==2&&args[0]=="--render-life") {GameWindow.RenderLifePreview(Path.GetFullPath(args[1]));return;}
   if(args.Length==2&&args[0]=="--build-icon") {string directory=Path.GetFullPath(args[1]);Directory.CreateDirectory(directory);using(GameWindow window=new GameWindow(new World(),true))using(Bitmap icon=window.CreateApplicationIcon()){icon.Save(Path.Combine(directory,"icone-verdelia.png"),System.Drawing.Imaging.ImageFormat.Png);ApplicationIconFile.Write(icon,Path.Combine(directory,"Verdelia.ico"));}return;}
   if(args.Length==2&&(args[0]=="--render-architecture"||args[0]=="--render-catalogue")) {bool all=args[0]=="--render-catalogue";using(GameWindow window=new GameWindow(new World(),true))using(Bitmap bitmap=new Bitmap(1540,all?2360:690))using(Graphics g=Graphics.FromImage(bitmap)){window.RenderArchitecture(g,all);bitmap.Save(args[1],System.Drawing.Imaging.ImageFormat.Png);}return;}
   if(args.Length==2&&args[0]=="--render-preview") { World demo=new World();demo.Data.Money=860;demo.Data.Knowledge=46;demo.Data.Population=22;demo.Data.Buildings.Add(new Building(0,10,11));demo.Data.Buildings.Add(new Building(1,11,13));demo.Data.Buildings.Add(new Building(2,13,12));demo.Data.Buildings.Add(new Building(3,10,13));demo.Data.Buildings.Add(new Building(4,12,13));using(GameWindow window=new GameWindow(demo,true))using(Bitmap bitmap=new Bitmap(1500,940))using(Graphics g=Graphics.FromImage(bitmap)){window.Render(g,1500,940);bitmap.Save(args[1],System.Drawing.Imaging.ImageFormat.Png);}return; }
   bool created;using(System.Threading.Mutex mutex=new System.Threading.Mutex(true,"VerdeliaCivilisationDesktopV1",out created)) {
    if(!created){MessageBox.Show("Verdélia est déjà ouvert.","Verdélia");return;}
    string message;World world;
    try{world=SaveStore.Load(SaveStore.DefaultPath,out message);}catch(Exception ex){MessageBox.Show(ex.Message+"\nLe jeu n'a pas écrasé les fichiers existants.","Chargement impossible",MessageBoxButtons.OK,MessageBoxIcon.Error);return;}
    if(message!=null)MessageBox.Show(message,"Verdélia",MessageBoxButtons.OK,MessageBoxIcon.Information);
    using(GameWindow window=new GameWindow(world,false)){window.SoftwareOnly=args.Length==1&&args[0]=="--software";Application.Run(window);}
   }
  }
 }
}
