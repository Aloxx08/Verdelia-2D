using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Verdelia {
 public partial class GameWindow {
  PointF uiPointer=new PointF(-1,-1);
  readonly Dictionary<int,Rectangle> thumbnailBounds=new Dictionary<int,Rectangle>();
  void Serif(Graphics g,string text,float x,float y,float size,Color color) {
   using(Brush brush=new SolidBrush(color))g.DrawString(text,RenderFont(size,false,true),brush,x,y);
  }
  void Card(Graphics g,RectangleF rect,Color color) {Fill(g,color,rect);Stroke(g,Line,1,rect.Left,rect.Bottom,rect.Right,rect.Bottom);}
  void Button(Graphics g,string label,RectangleF rect,Action action,bool primary,bool enabled,string tip) {
   bool hover=rect.Contains(uiPointer)&&enabled;Color fill=enabled?(primary?Color.FromArgb(51,48,40):Color.FromArgb(31,36,39)):Color.FromArgb(27,31,34);
   Fill(g,hover?Shade(fill,1.25f):fill,rect);
   using(Pen pen=new Pen(enabled?(primary?Color.FromArgb(126,111,83):Color.FromArgb(66,73,75)):Color.FromArgb(43,48,50),1))g.DrawRectangle(pen,rect.X+.5f,rect.Y+.5f,rect.Width-1,rect.Height-1);
   using(Brush brush=new SolidBrush(enabled?(primary?Accent:Ink):Muted))using(StringFormat sf=new StringFormat()){sf.Alignment=StringAlignment.Center;sf.LineAlignment=StringAlignment.Center;g.DrawString(label,RenderFont(13,false,false),brush,rect,sf);}
   hits.Add(new Hit(rect,enabled?action:null,tip));
  }
  void UiGlyph(Graphics g,int kind,float x,float y,float size,Color color) {
   GraphicsState state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size/24,size/24);
   using(Pen p=new Pen(color,1.5f)) {
    p.LineJoin=LineJoin.Round;p.StartCap=p.EndCap=LineCap.Round;
    if(kind==0){g.DrawEllipse(p,3,3,18,18);g.DrawArc(p,7,6,9,12,95,170);g.DrawLine(p,12,6,12,18);}
    if(kind==1){g.DrawEllipse(p,8,3,8,8);g.DrawArc(p,4,12,16,15,185,170);g.DrawArc(p,17,5,5,5,260,185);g.DrawArc(p,17,12,7,10,270,90);}
    if(kind==2){g.DrawPolygon(p,new PointF[]{new PointF(3,4),new PointF(10,5),new PointF(12,7),new PointF(14,5),new PointF(21,4),new PointF(21,19),new PointF(14,19),new PointF(12,21),new PointF(10,19),new PointF(3,19)});g.DrawLine(p,12,7,12,20);}
    if(kind==3)g.DrawPolygon(p,new PointF[]{new PointF(14,2),new PointF(5,13),new PointF(11,13),new PointF(9,22),new PointF(20,10),new PointF(13,10)});
    if(kind==4){g.DrawBezier(p,4,20,6,4,16,4,21,3);g.DrawBezier(p,21,3,22,18,13,22,5,18);g.DrawLine(p,3,22,16,10);}
    if(kind==5){g.DrawEllipse(p,3,3,18,18);g.DrawArc(p,7,9,10,8,5,170);g.DrawEllipse(p,7,8,1,1);g.DrawEllipse(p,16,8,1,1);}
   }g.Restore(state);
  }
  void Resource(Graphics g,int kind,float x,string title,string value,string detail,Color color,string tip) {
   if(kind>0)Stroke(g,Line,1,x,72,x,111);
   UiGlyph(g,kind,x+19,79,22,color);TextAt(g,title,x+51,63,10,Muted,true);
   TextBox(g,value,new RectangleF(x+49,78,188,26),21,color,false);TextBox(g,detail,new RectangleF(x+51,106,184,18),11,Muted,false);
   hits.Add(new Hit(new RectangleF(x,55,250,73),null,tip));
  }
  protected override void OnPaint(System.Windows.Forms.PaintEventArgs e) {base.OnPaint(e);if(gpuSurface==null)Render(e.Graphics,ClientSize.Width,ClientSize.Height);}
  public void Render(Graphics g,int width,int height) {
   if(!gpuHudPass)UpdateRealtime();
   g.Clear(gpuHudPass?Color.Transparent:Background);scale=Math.Min(width/W,height/H);float dx=(width-W*scale)/2,dy=(height-H*scale)/2;
   GraphicsState state=g.Save();g.TranslateTransform(dx,dy);g.ScaleTransform(scale,scale);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=gpuHudPass?TextRenderingHint.AntiAliasGridFit:TextRenderingHint.ClearTypeGridFit;hits.Clear();
   Economy economy=World.Calculate();AgeInfo age=Rules.Ages[World.Data.Age];
   DrawMap(g);MapOverlays(g,age);
   Fill(g,Background,new RectangleF(0,0,W,55));Stroke(g,Line,1,0,54,W,54);
   if(applicationIcon!=null)g.DrawIcon(applicationIcon,new Rectangle(19,12,30,30));
   TextAt(g,"V E R D É L I A",60,18,17,Ink,false);Stroke(g,Line,1,220,15,220,40);
   Serif(g,age.Name,239,11,20,Ink);TextAt(g,age.Society+"  ·  "+age.Dates,240,35,10,Muted,false);
   for(int i=0;i<8;i++) {
    float x=578+i*26;using(Brush brush=new SolidBrush(i<=World.Data.Age?Accent:Color.FromArgb(63,70,72)))g.FillEllipse(brush,x,25,5,5);
    if(i<7)Stroke(g,i<World.Data.Age?Color.FromArgb(110,100,80):Color.FromArgb(47,54,57),1,x+9,27.5f,x+22,27.5f);
    hits.Add(new Hit(new RectangleF(x-6,17,20,21),null,Rules.Ages[i].Name+" · "+Rules.Ages[i].Dates));
   }
   TextAt(g,"JOUR "+(1+(int)(World.Data.Seconds/120)),822,23,11,Muted,true);
   Button(g,"Sauvegarder",new RectangleF(1210,12,125,31),delegate{Save();},false,true,"Ctrl + S · Enregistrer sur cet ordinateur");
   Button(g,"Nouvelle partie",new RectangleF(1347,12,133,31),NewGame,false,true,"Remplacer la civilisation actuelle (confirmation demandée)");
   DrawResourceBar(g,economy);
   SidePanel(g,economy);ContextBar(g);
   Fill(g,Color.FromArgb(16,20,22),new RectangleF(0,914,W,26));Stroke(g,Line,1,0,914,W,914);
   using(Brush dot=new SolidBrush(saveStatus.StartsWith("Échec")?Color.Salmon:Green))g.FillEllipse(dot,20,924,4,4);
   TextAt(g,saveStatus,32,919,11,Muted,false);TextAt(g,"Molette : zoom     Clic droit : déplacer     Échap : explorer",807,919,11,Muted,false);
   g.Restore(state);
  }
  void DrawResourceBar(Graphics g,Economy economy) {
   SmoothingMode smoothing=g.SmoothingMode;g.SmoothingMode=SmoothingMode.None;Fill(g,Panel,new RectangleF(0,55,W,73));Stroke(g,Line,1,0,127,W,127);g.SmoothingMode=smoothing;
   Resource(g,0,0,"TRÉSOR",N(World.Data.Money),(economy.Net>=0?"+":"")+N(economy.Net)+" pièces / s",Accent,"Revenus : "+N(economy.Revenue)+" / s\nEntretien : "+N(economy.Upkeep)+" / s\nSolde net : "+N(economy.Net)+" / s");
   Resource(g,1,250,"POPULATION",N(Math.Floor(World.Data.Population))+" / "+economy.Capacity,"+"+N(economy.Growth*60)+" habitants / min",Ink,"Population / capacité de logement\nEmplois : "+economy.Jobs+"\nEmplois pourvus : "+N(economy.Employment*100)+" %");
   Resource(g,2,500,"SAVOIR",N(World.Data.Knowledge),"+"+N(economy.Science)+" points / s",Color.FromArgb(153,181,197),"Les points de savoir financent les découvertes. Les lieux de savoir emploient des habitants pour en produire davantage.");
   Resource(g,3,750,"ÉNERGIE",N(economy.Power)+" / "+economy.PowerDemand,N(economy.Coverage*100)+" % des besoins couverts",economy.Coverage<1?Color.FromArgb(213,142,114):Green,"Production / besoin\nUne couverture insuffisante réduit les revenus, le savoir et la croissance.");
   Resource(g,4,1000,"POLLUTION",N(economy.Pollution),economy.Pollution<20?"Environnement préservé":"Les jardins réduisent l'impact",economy.Pollution>40?Color.FromArgb(213,142,114):Green,"La pollution réduit le bien-être. Les constructions de nature compensent les activités polluantes.");
   Resource(g,5,1250,"BIEN-ÊTRE",N(economy.Happiness)+" %",N(economy.Employment*100)+" % des emplois pourvus",economy.Happiness<40?Color.FromArgb(213,142,114):Green,"Le bien-être influence les revenus et l'arrivée de nouveaux habitants.");
  }
  void UpdateHudCounters(Graphics g,int width,int height) {
   GraphicsState state=g.Save();g.TranslateTransform((width-W*scale)/2,(height-H*scale)/2);g.ScaleTransform(scale,scale);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
   List<Hit> previousHits=hits;hits=new List<Hit>();try{DrawResourceBar(g,World.Calculate());if(tab==1){Fill(g,Panel,new RectangleF(1188,237,306,563));ResearchPanel(g);}foreach(Hit updated in hits)for(int i=0;i<previousHits.Count;i++)if(previousHits[i].Rect==updated.Rect){previousHits[i]=updated;break;}}finally{hits=previousHits;}
   if(ambient.Moment!=null){RectangleF area=new RectangleF(764,145,326,87);g.CompositingMode=CompositingMode.SourceCopy;g.SmoothingMode=SmoothingMode.None;using(LinearGradientBrush shade=new LinearGradientBrush(new RectangleF(0,128,1172,110),Color.FromArgb(76,21,33,29),Color.Transparent,90))g.FillRectangle(shade,area);g.SmoothingMode=SmoothingMode.AntiAlias;g.CompositingMode=CompositingMode.SourceOver;int count=hits.Count;DrawVillageMoment(g);if(hits.Count>count)hits.RemoveRange(count,hits.Count-count);}
   g.Restore(state);
  }
  void MapOverlays(Graphics g,AgeInfo age) {
   Color dark=Color.FromArgb(33,48,42);
   using(LinearGradientBrush shade=new LinearGradientBrush(new RectangleF(0,128,1172,110),Color.FromArgb(76,21,33,29),Color.Transparent,90))g.FillRectangle(shade,0,128,1172,110);
   TextAt(g,age.Society.ToUpperInvariant(),28,151,10,dark,true);Serif(g,"Verdélia",26,170,33,Color.FromArgb(30,47,39));
   TextAt(g,World.Data.Buildings.Count+" constructions  ·  "+N(Math.Floor(World.Data.Population))+" habitants",29,214,12,dark,false);
   // A compact compass and camera tools live in the viewport rather than a dashboard card.
   TextAt(g,"N",1113,153,11,dark,true);Stroke(g,dark,1,1119,173,1119,194);Stroke(g,dark,1,1112,184,1126,184);
   Poly(g,dark,new PointF(1119,172),new PointF(1116,181),new PointF(1122,181));
   Button(g,"−",new RectangleF(1028,797,35,31),delegate{zoom=Math.Max(.55f,zoom-.15f);Invalidate();},false,true,"Dézoomer");
   Button(g,"+",new RectangleF(1066,797,35,31),delegate{zoom=Math.Min(3.2f,zoom+.15f);Invalidate();},false,true,"Zoomer");
   Button(g,"Centrer",new RectangleF(1104,797,56,31),delegate{panX=0;panY=-165;zoom=1.65f;Invalidate();},false,true,"Touche Début · Recentrer la cité");
   if(selected>=0) {
    Fill(g,Color.FromArgb(237,23,29,31),new RectangleF(22,788,710,42));UiGlyph(g,0,36,799,19,Accent);
    TextAt(g,"PLACEMENT",67,796,10,Accent,true);TextAt(g,"Clique une parcelle libre.  Échap pour annuler.",164,801,13,Ink,false);
   }
   DrawVillageMoment(g);
  }
  void Thumbnail(Graphics g,int age,int kind,RectangleF destination) {
   Bitmap sprite=GetBuildingSprite(age,kind,0);int key=age*10+kind;Rectangle source;
   if(!thumbnailBounds.TryGetValue(key,out source)) {
    source=SpriteBounds(sprite);thumbnailBounds.Add(key,source);
   }
   float ratio=Math.Min(destination.Width/source.Width,destination.Height/source.Height);
   RectangleF target=new RectangleF(destination.X+(destination.Width-source.Width*ratio)/2,destination.Y+(destination.Height-source.Height*ratio)/2,source.Width*ratio,source.Height*ratio);
   DrawRaster(g,sprite,target,source);
  }
  void SideTab(Graphics g,string label,int value,RectangleF rect) {
   if(rect.Contains(uiPointer))Fill(g,Color.FromArgb(33,39,41),rect);
   TextAt(g,label,rect.X+15,rect.Y+9,14,tab==value?Ink:Muted,tab==value);
   if(tab==value)Stroke(g,Accent,2,rect.Left+15,rect.Bottom,rect.Right-15,rect.Bottom);
   hits.Add(new Hit(rect,delegate{tab=value;if(value==1)selected=-1;Invalidate();},value==0?"Choisir une construction puis sa parcelle":"Technologies et changement d'époque"));
  }
  void SidePanel(Graphics g,Economy economy) {
   const float x=1172;Fill(g,Panel,new RectangleF(x,128,328,786));Stroke(g,Color.FromArgb(66,71,69),1,x,128,x,914);
   Serif(g,"Aménagement",1195,148,24,Ink);TextAt(g,"DÉVELOPPER LA CITÉ",1197,179,10,Muted,true);
   SideTab(g,"Construction",0,new RectangleF(1184,198,151,33));SideTab(g,"Recherche",1,new RectangleF(1335,198,151,33));
   Stroke(g,Line,1,1188,232,1484,232);
   if(tab==0) {
    for(int i=0;i<Rules.Types.Length;i++) {
     int kind=i;float y=246+i*73;RectangleF row=new RectangleF(1186,y,298,68);bool unlocked=World.Data.Age>=Rules.Types[i].Unlock,affordable=World.Data.Money>=World.Price(i),chosen=selected==i;
     if(chosen||row.Contains(uiPointer))Fill(g,chosen?Color.FromArgb(42,44,39):Color.FromArgb(32,38,40),row);
     if(chosen)Stroke(g,Accent,2,row.Left,y+7,row.Left,y+60);
     Thumbnail(g,World.Data.Age,i,new RectangleF(1193,y+5,46,54));
     TextBox(g,Rules.Names[World.Data.Age,i],new RectangleF(1250,y+8,156,23),13,unlocked?Ink:Muted,true);
     TextBox(g,N(World.Price(i)),new RectangleF(1412,y+8,69,23),13,unlocked&&affordable?Accent:Muted,false);
     TextBox(g,unlocked?BuildingSummary(i):"Débloqué aux âges des métaux",new RectangleF(1250,y+32,228,30),11,Muted,false);
     Stroke(g,Color.FromArgb(38,45,47),1,1250,y+68,1480,y+68);
     hits.Add(new Hit(row,unlocked?(Action)delegate{selected=kind;inspected=null;status="Choisis une parcelle libre pour : "+Rules.Names[World.Data.Age,kind]+".";Invalidate();}:null,Rules.Types[i].Description+"\nPossédés : "+World.Count(i)+"\nCoût : "+N(World.Price(i))+" pièces, débité au placement."));
    }
    TextBox(g,"Les revenus dépendent des travailleurs, de l'énergie et du bien-être.",new RectangleF(1197,775,282,36),12,Muted,false);
   } else ResearchPanel(g);
   Stroke(g,Line,1,1194,813,1482,813);
   Button(g,"Mobiliser  +"+N(World.ClickValue)+" pièces",new RectangleF(1195,828,286,42),delegate{World.Gather();Invalidate();},true,true,"Espace · Financer les premières constructions");
   TextAt(g,"ESPACE",1200,885,10,Accent,true);TextAt(g,"Un coup de main à la communauté",1254,883,11,Muted,false);
  }
  void ResearchPanel(Graphics g) {
   AgeInfo age=Rules.Ages[World.Data.Age];
   for(int slot=0;slot<2;slot++) {
    int s=slot;float y=246+slot*164;bool done=World.Data.Research[World.Data.Age*2+slot];
    using(Pen p=new Pen(done?Green:Line,1))g.DrawEllipse(p,1197,y+9,22,22);
    TextAt(g,done?"✓":(slot+1).ToString(),1203,y+12,11,done?Green:Accent,false);
    TextBox(g,slot==0?age.Discovery:age.Engineering,new RectangleF(1229,y+7,251,43),18,Ink,false);
    TextAt(g,slot==0?"Production +8 %":"Énergie +12 %",1229,y+51,13,Green,false);TextAt(g,"Bonus permanent",1229,y+73,11,Muted,false);
    UiGlyph(g,0,1229,y+96,14,Accent);TextAt(g,N(World.ResearchMoney(slot)),1248,y+94,12,Accent,false);
    UiGlyph(g,2,1343,y+96,14,Muted);TextAt(g,N(World.ResearchScience(slot))+" savoir",1363,y+94,12,Muted,false);
    Button(g,done?"Technologie acquise":"Développer la technologie",new RectangleF(1197,y+118,284,36),delegate{string error=World.Research(s);status=error??"Une découverte transforme ta civilisation.";Save();Invalidate();},!done,World.CanResearch(slot)==null,done?"Bonus appliqué dans toutes les époques":World.CanResearch(slot)??"Acquérir la découverte");
   }
   Stroke(g,Line,1,1197,585,1481,585);TextAt(g,"PROCHAINE ÉPOQUE",1198,599,10,Accent,true);
   if(World.Data.Age<7){
    Serif(g,Rules.Ages[World.Data.Age+1].Name,1196,620,23,Ink);
    Requirement(g,1198,660,"Deux technologies découvertes",World.Data.Research[World.Data.Age*2]&&World.Data.Research[World.Data.Age*2+1]);
    Requirement(g,1198,689,N(Math.Floor(World.Data.Population))+" / "+age.Population+" habitants",World.Data.Population>=age.Population);
    Requirement(g,1198,718,N(World.Data.Money)+" / "+N(age.Money)+" pièces",World.Data.Money>=age.Money);
   }else TextBox(g,"Toutes les époques sont ouvertes. Développe une métropole prospère et équilibrée.",new RectangleF(1197,628,284,99),18,Ink,false);
   Button(g,World.Data.Age==7?"Époque contemporaine atteinte":"Passer à l'époque suivante",new RectangleF(1197,755,284,42),delegate{string error=World.Advance();status=error??"Bienvenue : "+Rules.Ages[World.Data.Age].Name+". L'architecture de la ville évolue.";Save();Invalidate();},true,World.CanAdvance()==null,World.CanAdvance()??"L'argent est dépensé. Les habitants, bâtiments et découvertes sont conservés.");
  }
  void Requirement(Graphics g,float x,float y,string label,bool done){TextAt(g,done?"✓":"○",x,y,14,done?Green:Muted,false);TextAt(g,label,x+24,y+1,13,done?Ink:Muted,false);}
  void ContextBar(Graphics g) {
   Fill(g,Color.FromArgb(22,27,30),new RectangleF(0,846,1172,68));Stroke(g,Line,1,0,846,1172,846);
   if(selected>=0||inspected!=null) {
    int kind=selected>=0?selected:inspected.Kind;Thumbnail(g,World.Data.Age,kind,new RectangleF(20,851,52,55));
    TextAt(g,selected>=0?"CONSTRUCTION":"BÂTIMENT SÉLECTIONNÉ",90,856,10,Accent,true);TextAt(g,Rules.Names[World.Data.Age,kind],89,875,18,Ink,false);
    TextBox(g,selected>=0?"Clique pour placer · "+N(World.Price(kind))+" pièces\nÉchap pour revenir à l'exploration":Rules.Types[kind].Description,new RectangleF(362,861,679,40),13,Muted,false);
    Button(g,"Fermer",new RectangleF(1075,862,78,32),delegate{selected=-1;inspected=null;Invalidate();},false,true,"Échap · Revenir à l'exploration");
   } else {
    TextAt(g,"VIE DE LA CITÉ",24,858,10,Accent,true);TextBox(g,status,new RectangleF(24,878,1100,27),13,Ink,false);
   }
  }
 }
}
