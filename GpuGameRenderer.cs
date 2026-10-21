using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Verdelia {
 public partial class GameWindow {
  GpuSurface gpuSurface;NativeGpu activeGpu;bool gpuHudPass;
  Bitmap gpuHud,gpuPlacementLabel;string gpuHudKey,gpuHudStaticKey,gpuPlacementKey;int gpuHudRevision,gpuHudFullRebuilds,gpuHudCounterUpdates;
  readonly Dictionary<int,Bitmap> actorImages=new Dictionary<int,Bitmap>();readonly Queue<int> actorImageOrder=new Queue<int>();
  public bool SoftwareOnly;
  FramePump framePump;double nextPerformanceLog=5;
  protected override void OnShown(EventArgs e){base.OnShown(e);if(Preview)return;if(!SoftwareOnly)EnableHardwareRenderer();framePump=new FramePump(this,delegate{UpdateRealtime();if(gpuSurface!=null)gpuSurface.Refresh();else Refresh();WritePerformanceLog();},delegate{return gpuSurface==null?30:60;});UpdateFramePump();}
  protected override void OnResize(EventArgs e){base.OnResize(e);UpdateFramePump();}
  protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);UpdateFramePump();}
  void UpdateFramePump(){if(framePump!=null)framePump.SetActive(Visible&&WindowState!=FormWindowState.Minimized);}
  void WritePerformanceLog(){if(Preview||runtimeClock.Elapsed.TotalSeconds<nextPerformanceLog)return;nextPerformanceLog=runtimeClock.Elapsed.TotalSeconds+5;try{NativeGpu gpu=gpuSurface==null?null:gpuSurface.Backend;using(System.Diagnostics.Process process=System.Diagnostics.Process.GetCurrentProcess())File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"performance.log"),DateTime.Now.ToString("s")+"\nCadence "+(gpu==null?"boucle logiciel":"appels de presentation GPU")+" : "+(gpuSurface==null?framePump.Fps:gpuSurface.PresentedFps).ToString("F1")+" /s\nMode : "+(gpu==null?"GDI+":gpu.Renderer)+"\nRAM du processus : "+(process.WorkingSet64/1048576)+" Mio\nTextures GPU : "+(gpu==null?0:gpu.TextureBytes/1048576)+" Mio\nTransfert natif BGRA : "+(gpu!=null&&gpu.DirectBgra));}catch{}}
  void EnableHardwareRenderer() {
   GpuSurface candidate=new GpuSurface();candidate.Size=ClientSize;
   try {
    Controls.Add(candidate);candidate.Initialize(false);candidate.Dock=DockStyle.Fill;
    candidate.DrawFrame=RenderGpu;candidate.Failed=delegate(Exception ex){if(!IsDisposed&&!Disposing)BeginInvoke((Action)delegate{if(!IsDisposed)FallbackGraphics(ex);});};
    candidate.MouseDown+=OnDown;candidate.MouseMove+=OnMove;candidate.MouseWheel+=OnWheel;
    candidate.MouseUp+=delegate{dragging=false;Capture=false;};candidate.MouseLeave+=delegate{hoverX=hoverY=-1;uiPointer=new PointF(-1,-1);activeTip="";tips.Hide(this);Invalidate();};
    gpuSurface=candidate;candidate.BringToFront();timer.Interval=100;
    WriteGraphicsLog("GPU actif : "+candidate.Backend.Renderer+"\nOpenGL : "+candidate.Backend.Version+"\nTransfert natif BGRA : "+candidate.Backend.DirectBgra+"\nConversion CPU de secours : jusqu'à "+candidate.Backend.WorkerCount+" tâches\nCache RAM images : 4 Gio maximum, à la demande.\nCache textures : 256 Mio maximum, à la demande.\nCadence : ordonnanceur 60 Hz ; performance.log pour les mesures en jeu.");
   }catch(Exception ex){candidate.Dispose();WriteGraphicsLog("Rendu GDI+ conservé. "+ex.Message);}
  }
  void WriteGraphicsLog(string message){if(Preview)return;try{File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"graphics.log"),DateTime.Now.ToString("s")+"\n"+message);}catch{}}
  void FallbackGraphics(Exception error){if(gpuSurface!=null){gpuSurface.Dispose();gpuSurface=null;}gpuHudKey=null;WriteGraphicsLog("Retour automatique GDI+ : "+error.Message);timer.Interval=33;Invalidate();}
  void ForgetGpuBitmap(Bitmap bitmap){if(bitmap==null)return;NativeGpu gpu=activeGpu??(gpuSurface==null?null:gpuSurface.Backend);if(gpu!=null)gpu.Forget(bitmap);}
  protected override void OnInvalidated(InvalidateEventArgs e){base.OnInvalidated(e);if(gpuSurface!=null&&!gpuSurface.IsDisposed)gpuSurface.Invalidate();}
  public void RenderGpu(NativeGpu gpu,int width,int height) {
   UpdateRealtime();
   activeGpu=gpu;
   try {
    scale=Math.Min(width/W,height/H);float dx=(width-W*scale)/2,dy=(height-H*scale)/2;EnsureAmbient();PrepareMapState();
    gpu.Begin(width,height,scale,dx,dy);gpu.Clip(MapRect);
    GpuGround(gpu);
    foreach(Building b in World.Data.Buildings){RectangleF rect=BuildingShadowRect(b);if(MapRect.IntersectsWith(rect))gpu.Image(GetBuildingShadow(World.Data.Age,b.Kind,(b.X*7+b.Y*11)%3),rect,0);}
    for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(NaturalTreeVisible(x,y)){RectangleF rect=PineShadowRect(x+.5f,y+.5f);if(MapRect.IntersectsWith(rect))gpu.Image(GetPineShadow(1.2f+(x+y)%3*.2f),rect,0);}
    if(hoverX>=0&&hoverX<24&&hoverY>=0&&hoverY<24){bool valid=selected<0||World.CanBuild(selected,hoverX,hoverY)==null;gpu.Polygon(Color.FromArgb(180,valid?215:201,valid?205:109,valid?145:95),Iso(hoverX,hoverY,0),Iso(hoverX+1,hoverY,0),Iso(hoverX+1,hoverY+1,0),Iso(hoverX,hoverY+1,0));}
    for(int sum=0;sum<47;sum++)for(int x=0;x<24;x++){int y=sum-x;if(y<0||y>=24)continue;
     if(!World.Water(x,y)){Building building=mapBuildings[x,y];if(building!=null)GpuBuilding(gpu,building);else if(!mapPaths[x,y]&&!(x==hoverX&&y==hoverY)&&((x*37+y*19)%13==0||x<3&&y%3==0)){RectangleF rect;Bitmap tree=PrepareTree(x+.5f,y+.5f,1.2f+(x+y)%3*.2f,x+y,out rect);if(tree!=null)gpu.Image(tree,rect,0);}}
     GpuActors(gpu,x,y);
    }
    GpuBirds(gpu);
    if(selected>=0&&hoverX>=0&&hoverX<24&&hoverY>=0&&hoverY<24&&World.CanBuild(selected,hoverX,hoverY)==null)GpuBuilding(gpu,new Building(selected,hoverX,hoverY));
    gpu.Unclip();DrawGpuHud(gpu,width,height);
   }finally{activeGpu=null;}
  }
  void GpuGround(NativeGpu gpu) {
   gpu.Gradient(MapRect,Color.FromArgb(108,139,127),Color.FromArgb(192,196,157));
   gpu.Polygon(Color.FromArgb(117,145,128),new PointF(MapRect.Left,370),new PointF(130,240),new PointF(290,330),new PointF(455,223),new PointF(640,345),new PointF(815,245),new PointF(MapRect.Right,353),new PointF(MapRect.Right,MapRect.Bottom),new PointF(MapRect.Left,MapRect.Bottom));
   gpu.Terrain(mapSignature+"/"+zoom+"/"+(selected>=0)+"/"+scale,panX,panY,delegate {
    Func<float,float,PointF> point=delegate(float x,float y){PointF p=Iso(x,y,0);return new PointF(p.X-panX,p.Y-panY);};
    Action<int,int,Color> tile=delegate(int x,int y,Color color){gpu.Polygon(color,point(x,y),point(x+1,y),point(x+1,y+1),point(x,y+1));};
    PointF a=point(0,24),b=point(24,24),c=point(24,0);
    gpu.Polygon(Color.FromArgb(103,111,77),a,b,new PointF(b.X,b.Y+20*zoom),new PointF(a.X,a.Y+20*zoom));
    gpu.Polygon(Color.FromArgb(83,100,77),b,c,new PointF(c.X,c.Y+20*zoom),new PointF(b.X,b.Y+20*zoom));
    for(int sum=0;sum<47;sum++)for(int x=0;x<24;x++){int y=sum-x;if(y<0||y>=24)continue;bool water=World.Water(x,y);int noise=(x*29+y*17)%5;tile(x,y,water?Color.FromArgb(88+noise,137+noise,145+noise):Color.FromArgb(147+noise,160+noise,122+noise));
     if(water&&(x*3+y)%4==0){PointF p=point(x+.25f,y+.35f);gpu.Line(Color.FromArgb(75,189,208,202),1,new PointF(p.X-Unit*.2f,p.Y),new PointF(p.X+Unit*.2f,p.Y));}}
    if(selected>=0)for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(!World.Water(x,y)){PointF[] corners={point(x,y),point(x+1,y),point(x+1,y+1),point(x,y+1)};for(int i=0;i<4;i++)gpu.Line(Color.FromArgb(33,37,52,37),.7f,corners[i],corners[(i+1)%4]);}
    for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(mapPaths[x,y])tile(x,y,Color.FromArgb(188,177,137));
   });
  }
  void GpuBuilding(NativeGpu gpu,Building building) {
   int age=World.Data.Age,kind=building.Kind;float ratio=Unit/ArtUnit;PointF p=Iso(building.X,building.Y,0);RectangleF rect=new RectangleF(p.X-ArtOx*ratio,p.Y-ArtOy*ratio,256*ratio,352*ratio);RectangleF extent=rect;extent.Inflate(Unit*.9f,Unit*.6f);if(!MapRect.IntersectsWith(extent))return;
   if(inspected==building)gpu.Polygon(Color.FromArgb(200,199,169,103),Iso(building.X,building.Y,0),Iso(building.X+1,building.Y,0),Iso(building.X+1,building.Y+1,0),Iso(building.X,building.Y+1,0));
   gpu.Image(GetBuildingSprite(age,kind,(building.X*7+building.Y*11)%3),rect,0);
   if(kind==5&&age==4){PointF hub=Iso(building.X+.47f,building.Y+.72f,1.19f);float r=Unit*.81f;for(int i=0;i<4;i++){double angle=World.Data.Seconds*.45+i*Math.PI/2;PointF end=new PointF(hub.X+(float)Math.Cos(angle)*r,hub.Y+(float)Math.Sin(angle)*r),inner=new PointF(hub.X+(float)Math.Cos(angle)*r*.36f,hub.Y+(float)Math.Sin(angle)*r*.36f);gpu.Line(Wood,Math.Max(1,Unit*.045f),hub,end);float nx=-(float)Math.Sin(angle)*Unit*.13f,ny=(float)Math.Cos(angle)*Unit*.13f;gpu.Polygon(Color.FromArgb(209,191,143),inner,new PointF(inner.X+nx,inner.Y+ny),new PointF(end.X+nx,end.Y+ny),end);}}
   if(kind==5&&age==0||kind==2&&age>=2&&age<=6||kind==5&&age==6){float z=age==0?.9f:age==6?2.1f:1.7f;for(int i=0;i<3;i++){float drift=(float)((World.Data.Seconds*.18+i*.23)%1);PointF smoke=Iso(building.X+.56f+drift*.2f,building.Y+.4f,z+drift*.6f);gpu.Ellipse(Color.FromArgb((int)(35*(1-drift)),210,209,188),new RectangleF(smoke.X-Unit*.1f,smoke.Y-Unit*.15f,Unit*(.22f+drift*.22f),Unit*(.18f+drift*.17f)));}}
  }
  Bitmap ActorImage(AmbientActor actor,bool moving) {
   int pose=moving?(int)(actor.Phase/(Math.PI*2)*12)%12:0;
   bool talking=!moving&&ambient.Moment!=null&&ambient.Moment.Kind<2&&actor.Id%3==0&&Math.Sin(ambient.Time*1.5+actor.Id)>.15;
   bool grazing=!moving&&Math.Sin(actor.Phase*.22)>.2;
   int key=((((World.Data.Age*6+(int)actor.Kind)*60+actor.Id%60)*13+pose)*16)+(moving?1:0)+(talking?2:0)+(grazing?4:0)+(actor.Kind==AmbientKind.Villager&&actor.DirectionX+actor.DirectionY<-.05f?8:0);Bitmap image;
   if(actorImages.TryGetValue(key,out image))return image;
   image=new Bitmap(64,64,PixelFormat.Format32bppPArgb);using(Graphics g=Graphics.FromImage(image)){g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform(32,46);using(Brush shadow=new SolidBrush(Color.FromArgb(62,39,48,31)))g.FillEllipse(shadow,-5,-1,10,3);float gait=moving?(float)Math.Sin(pose*Math.PI*2/12):0;if(actor.Kind==AmbientKind.Villager)DrawResident(g,actor,gait,moving);else DrawAnimal(g,actor,gait,moving);}
   actorImages.Add(key,image);actorImageOrder.Enqueue(key);if(actorImageOrder.Count>2048){int oldest=actorImageOrder.Dequeue();ForgetGpuBitmap(actorImages[oldest]);actorImages[oldest].Dispose();actorImages.Remove(oldest);}return image;
  }
  void GpuActors(NativeGpu gpu,int x,int y) {
   List<AmbientActor> cell=actorCells[x*24+y];if(cell==null)return;
   foreach(AmbientActor actor in cell){PointF p=Iso(actor.X,actor.Y,0);float ratio=Unit/40;RectangleF rect=new RectangleF(p.X-32*ratio,p.Y-46*ratio,64*ratio,64*ratio);if(!MapRect.IntersectsWith(rect))continue;bool moving=actor.Kind==AmbientKind.Duck||actor.Pause<=0&&actor.RouteIndex<actor.Route.Count;gpu.Image(ActorImage(actor,moving),rect,0,actor.DirectionX-actor.DirectionY<0);}
  }
  void GpuBirds(NativeGpu gpu){bool special=ambient.Moment!=null&&ambient.Moment.Kind==2;double elapsed=special?ambient.Time-ambient.Moment.Started:ambient.Time%29;if(!special&&elapsed>7)return;float progress=(float)(elapsed/(special?13:7));for(int i=0;i<(special?6:3);i++){float x=MapRect.Left-70+progress*(MapRect.Width+70)-i*24,y=MapRect.Top+119+(float)Math.Sin(progress*4)*23+i%3*13,wing=2.8f+(float)Math.Sin(ambient.Time*9+i)*2.2f;gpu.Line(Color.FromArgb(84,92,78),1.2f,new PointF(x-5,y-wing),new PointF(x,y));gpu.Line(Color.FromArgb(84,92,78),1.2f,new PointF(x,y),new PointF(x+5,y-wing));}}
  void DrawGpuHud(NativeGpu gpu,int width,int height) {
   if(gpuHud==null||gpuHud.Width!=width||gpuHud.Height!=height){if(gpuHud!=null){ForgetGpuBitmap(gpuHud);gpuHud.Dispose();}gpuHud=new Bitmap(width,height,PixelFormat.Format32bppPArgb);gpuHudKey=gpuHudStaticKey=null;}
   int uiHover=-1;for(int i=hits.Count-1;i>=0;i--)if(hits[i].Rect.Contains(uiPointer)){uiHover=i;break;}
   int affordable=0;for(int i=0;i<7;i++)if(World.Data.Money>=World.Price(i))affordable|=1<<i;for(int i=0;i<2;i++){if(World.Data.Research[World.Data.Age*2+i])affordable|=1<<(i+7);if(World.CanResearch(i)==null)affordable|=1<<(i+9);}if(World.CanAdvance()==null)affordable|=1<<11;
   string staticKey=World.Data.Age+"/"+World.Data.Buildings.Count+"/"+Math.Floor(World.Data.Population)+"/"+(int)(World.Data.Seconds/120)+"/"+selected+"/"+tab+"/"+(inspected==null?"":inspected.X+","+inspected.Y)+"/"+activeTip+"/"+status+"/"+saveStatus+"/"+uiHover+"/"+affordable+"/"+(ambient.Moment==null?"":ambient.Moment.Started.ToString());
   string key=World.Data.Money+"/"+World.Data.Knowledge+"/"+World.Data.Population+"/"+World.Data.Seconds+"/"+(ambient.Moment==null?0:(int)(ambient.Time*10));
   if(staticKey!=gpuHudStaticKey||key!=gpuHudKey){bool full=staticKey!=gpuHudStaticKey;using(Graphics g=Graphics.FromImage(gpuHud)){gpuHudPass=true;try{if(full){Render(g,width,height);gpuHudFullRebuilds++;}else{UpdateHudCounters(g,width,height);gpuHudCounterUpdates++;}}finally{gpuHudPass=false;}}gpuHudStaticKey=staticKey;gpuHudKey=key;gpuHudRevision++;
    if(!full){List<Rectangle> regions=new List<Rectangle>();regions.Add(HudPixels(new RectangleF(0,55,W,73),width,height));if(tab==1)regions.Add(HudPixels(new RectangleF(1188,237,306,563),width,height));if(ambient.Moment!=null)regions.Add(HudPixels(new RectangleF(764,145,326,87),width,height));gpu.UpdateRegions(gpuHud,gpuHudRevision,regions.ToArray());}
   }
   gpu.Image(gpuHud,new RectangleF((width-W*scale)/(-2*scale),(height-H*scale)/(-2*scale),width/scale,height/scale),gpuHudRevision);
   if(selected>=0&&hoverX>=0&&hoverX<24&&hoverY>=0&&hoverY<24&&World.CanBuild(selected,hoverX,hoverY)==null){string label="PLACER · "+N(World.Price(selected));if(gpuPlacementLabel==null){gpuPlacementLabel=new Bitmap(192,44,PixelFormat.Format32bppPArgb);}if(gpuPlacementKey!=label){using(Graphics g=Graphics.FromImage(gpuPlacementLabel)){g.Clear(Background);g.ScaleTransform(2,2);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;TextAt(g,label,5,3,10,Accent,true);}gpuPlacementKey=label;}PointF p=Iso(hoverX+.5f,hoverY+.5f,1.8f);gpu.Clip(MapRect);gpu.Image(gpuPlacementLabel,new RectangleF(p.X-48,p.Y-40,96,22),label.GetHashCode());gpu.Unclip();}
  }
  Rectangle HudPixels(RectangleF rect,int width,int height){float x=(width-W*scale)/2,y=(height-H*scale)/2;return Rectangle.FromLTRB((int)Math.Floor(x+rect.Left*scale)-2,(int)Math.Floor(y+rect.Top*scale)-2,(int)Math.Ceiling(x+rect.Right*scale)+2,(int)Math.Ceiling(y+rect.Bottom*scale)+2);}
  void DisposeGpuResources(){if(framePump!=null){framePump.Dispose();framePump=null;}if(gpuSurface!=null){gpuSurface.Dispose();gpuSurface=null;}if(gpuHud!=null){gpuHud.Dispose();gpuHud=null;}if(gpuPlacementLabel!=null){gpuPlacementLabel.Dispose();gpuPlacementLabel=null;}foreach(Bitmap image in actorImages.Values)image.Dispose();actorImages.Clear();actorImageOrder.Clear();}
 }
}
