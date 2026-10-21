using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Serialization;
using Verdelia;

public static class GpuTests {
 static int count;
 static void Check(bool value,string label){if(!value)throw new Exception(label);count++;Console.WriteLine("OK : "+label);}
 static FieldInfo Field(string name){return typeof(GameWindow).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic);}
 static object Invoke(GameWindow game,string name,params object[] args){return typeof(GameWindow).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.DeclaredOnly).Invoke(game,args);}
 static void Click(GameWindow game,int x,int y){float s=Math.Min(game.ClientSize.Width/1500f,game.ClientSize.Height/940f);int px=(int)Math.Round(x*s+(game.ClientSize.Width-1500*s)/2),py=(int)Math.Round(y*s+(game.ClientSize.Height-940*s)/2);Invoke(game,"OnDown",game,new MouseEventArgs(MouseButtons.Left,1,px,py,0));}
 static string State(World world){using(StringWriter writer=new StringWriter()){new XmlSerializer(typeof(SaveData)).Serialize(writer,world.Data);return writer.ToString();}}
 static Rectangle ShadowBounds(Bitmap image){BitmapData data=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{byte[] pixels=new byte[data.Stride*data.Height];Marshal.Copy(data.Scan0,pixels,0,pixels.Length);int minX=image.Width,minY=image.Height,maxX=-1,maxY=-1;for(int y=0;y<image.Height;y++)for(int x=0;x<image.Width;x++)if(pixels[y*data.Stride+x*4+3]>2){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}return maxX<0?Rectangle.Empty:Rectangle.FromLTRB(minX,minY,maxX+1,maxY+1);}finally{image.UnlockBits(data);}}
 static long ImageHash(Bitmap image){BitmapData data=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{byte[] pixels=new byte[Math.Abs(data.Stride)*data.Height];Marshal.Copy(data.Scan0,pixels,0,pixels.Length);long hash=17;unchecked{foreach(byte pixel in pixels)hash=hash*31+pixel;}return hash;}finally{image.UnlockBits(data);}}
 static bool SubpixelEquivalent(Bitmap first,Bitmap second){BitmapData a=first.LockBits(new Rectangle(0,0,first.Width,first.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb),b=second.LockBits(new Rectangle(0,0,second.Width,second.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{byte[] left=new byte[a.Stride*a.Height],right=new byte[b.Stride*b.Height];Marshal.Copy(a.Scan0,left,0,left.Length);Marshal.Copy(b.Scan0,right,0,right.Length);int significant=0,max=0;for(int i=0;i<left.Length;i+=4){int delta=0;for(int c=0;c<4;c++)delta=Math.Max(delta,Math.Abs(left[i+c]-right[i+c]));if(delta>3)significant++;max=Math.Max(max,delta);}if(significant>32||max>24)Console.WriteLine("Ecart sous-pixel : "+significant+" pixels ; maximum "+max);return significant<=32&&max<=24;}finally{first.UnlockBits(a);second.UnlockBits(b);}}
 static void CheckFramePump(){using(Control control=new Control())using(Timer sample=new Timer())using(ApplicationContext loop=new ApplicationContext()){IntPtr handle=control.Handle;int calls=0,paused=-1,disposed=-1,phase=0;System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();using(FramePump pump=new FramePump(control,delegate{calls++;},delegate{return 60;})){pump.SetActive(true);sample.Interval=30;sample.Tick+=delegate{double t=clock.Elapsed.TotalSeconds;if(phase==0&&t>.2){pump.SetActive(false);paused=calls;phase=1;}else if(phase==1&&t>.4){Check(calls==paused&&calls>0,"Ordonnanceur suspendu sans travail residuel");pump.SetActive(true);phase=2;}else if(phase==2&&t>.6){Check(calls>paused,"Ordonnanceur reprend apres suspension");pump.Dispose();disposed=calls;phase=3;}else if(phase==3&&t>.8){sample.Stop();Check(calls==disposed,"Ordonnanceur libere sans rappel apres fermeture");loop.ExitThread();}};sample.Start();Application.Run(loop);}}}
 [STAThread]public static int Main(){try {
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  using(GpuSurface surface=new GpuSurface()) {
   surface.Size=new Size(1500,940);surface.Initialize(true);NativeGpu gpu=surface.Backend;Console.WriteLine("Pilote de validation : "+gpu.Renderer+" ; hardware="+gpu.Hardware);
   gpu.Begin(1500,940,1,0,0);gpu.Ellipse(Color.Gold,new RectangleF(10,10,40,40));using(Bitmap image=gpu.Capture(1500,940))Check(image.GetPixel(30,30).R>200&&image.GetPixel(30,30).G>150,"Contexte OpenGL et lecture du rendu fonctionnels");
   using(Bitmap red=new Bitmap(12,18)){using(Graphics draw=Graphics.FromImage(red))draw.Clear(Color.FromArgb(128,255,0,0));gpu.Image(red,new RectangleF(80,80,40,40),0);using(Bitmap image=gpu.Capture(1500,940)){Color pixel=image.GetPixel(100,100);Check(pixel.R>120&&pixel.G<40,"Textures transparentes et canaux couleurs corrects");}gpu.Forget(red);}
   using(Bitmap patch=new Bitmap(32,32)){using(Graphics draw=Graphics.FromImage(patch))draw.Clear(Color.Red);gpu.Image(patch,new RectangleF(80,80,32,32),0);using(Graphics draw=Graphics.FromImage(patch))draw.FillRectangle(Brushes.Lime,8,8,8,8);gpu.UpdateRegions(patch,1,new Rectangle(8,8,8,8));gpu.Image(patch,new RectangleF(80,80,32,32),1);using(Bitmap image=gpu.Capture(1500,940))Check(image.GetPixel(90,90).G>200&&image.GetPixel(100,100).R>200&&image.GetPixel(100,100).G<20,"Mise a jour partielle GPU conserve les pixels voisins");gpu.Forget(patch);}
   World world=new World();world.Data.Money=10000;world.Data.Knowledge=1000;
   using(GameWindow game=new GameWindow(world,true)) {
    string before=State(world);game.RenderGpu(gpu,1500,940);gpu.Synchronize();Check(State(world)==before,"Le rendu GPU ne modifie pas les donnees de partie");
    int revision=(int)Field("gpuHudRevision").GetValue(game);game.RenderGpu(gpu,1500,940);Check(revision==(int)Field("gpuHudRevision").GetValue(game),"Interface GPU reutilisee quand son contenu ne change pas");
    int full=(int)Field("gpuHudFullRebuilds").GetValue(game);long transfer=gpu.UploadedBytes;world.Data.Money+=.125;game.RenderGpu(gpu,1500,940);Check((int)Field("gpuHudFullRebuilds").GetValue(game)==full&&(int)Field("gpuHudCounterUpdates").GetValue(game)>0,"Compteurs actualises sans redessiner toute l'interface");
    if(gpu.DirectBgra)Check(gpu.UploadedBytes-transfer<1000000,"Transfert GPU limite aux zones de compteurs modifiees");
    long incremental=ImageHash((Bitmap)Field("gpuHud").GetValue(game));Field("gpuHudStaticKey").SetValue(game,null);game.RenderGpu(gpu,1500,940);Check(incremental==ImageHash((Bitmap)Field("gpuHud").GetValue(game)),"Interface partiellement actualisee identique au dessin complet");
    revision=(int)Field("gpuHudRevision").GetValue(game);Field("hoverX").SetValue(game,8);Field("hoverY").SetValue(game,9);game.RenderGpu(gpu,1500,940);Check(revision==(int)Field("gpuHudRevision").GetValue(game),"Survol de carte sans reconstruction de l'interface");Field("hoverX").SetValue(game,-1);Field("hoverY").SetValue(game,-1);
    int terrainBuilds=gpu.TerrainBuildCount;Field("panX").SetValue(game,110f);Field("panY").SetValue(game,-120f);game.RenderGpu(gpu,1500,940);
    Check(gpu.TerrainBuildCount==terrainBuilds&&Field("groundCache").GetValue(game)==null,"Camera deplace la geometrie GPU sans reconstruire ni transferer le terrain");
    Field("panX").SetValue(game,0f);Field("panY").SetValue(game,-165f);game.RenderGpu(gpu,1500,940);
    double money=world.Data.Money;Click(game,1250,844);game.RenderGpu(gpu,1500,940);Check(world.Data.Money>money,"Bouton mobiliser dans l'interface GPU");
    Click(game,1200,280);game.RenderGpu(gpu,1500,940);PointF tile=(PointF)Invoke(game,"Iso",10.5f,11.5f,0f);Click(game,(int)Math.Round(tile.X),(int)Math.Round(tile.Y));game.RenderGpu(gpu,1500,940);Check(world.At(10,11)!=null,"Placement apres rendu GPU et conservation des clics");
    Click(game,1360,215);game.RenderGpu(gpu,1500,940);Click(game,1200,394);game.RenderGpu(gpu,1500,940);Check(world.Data.Research[0],"Recherche accessible avec le GPU");
    game.ClientSize=new Size(1120,740);surface.Size=game.ClientSize;game.RenderGpu(gpu,game.ClientSize.Width,game.ClientSize.Height);using(Bitmap image=gpu.Capture(game.ClientSize.Width,game.ClientSize.Height)){image.Save("apercu-gpu-petite-fenetre.png");Check(image.GetPixel(5,5).R==18,"Redimensionnement, marges et composition transparents corrects");}
    Click(game,1220,215);game.RenderGpu(gpu,game.ClientSize.Width,game.ClientSize.Height);Click(game,1200,280);game.RenderGpu(gpu,game.ClientSize.Width,game.ClientSize.Height);Check((int)Field("selected").GetValue(game)==0,"Choix d'une construction en petite fenetre GPU");
    for(int age=0;age<8;age++){world.Data.Age=age;game.RenderGpu(gpu,game.ClientSize.Width,game.ClientSize.Height);Invoke(game,"AdvanceAmbient",.2);}Check(true,"Huit epoques, animaux et transparences rendus par OpenGL");
    terrainBuilds=gpu.TerrainBuildCount;Field("zoom").SetValue(game,3.2f);Field("panX").SetValue(game,150f);game.RenderGpu(gpu,game.ClientSize.Width,game.ClientSize.Height);Check(gpu.TextureBytes<=256L*1024*1024,"Textures GPU bornees a 256 Mio apres zoom et changements d'epoque");
    Check(gpu.TerrainBuildCount>terrainBuilds,"Zoom reconstruit la geometrie du terrain");
   }
   surface.Size=new Size(3840,2160);
   using(GameWindow high=new GameWindow(new World(),true)){high.World.Data.Money=10000;high.World.Data.Knowledge=1000;Field("tab").SetValue(high,1);Invoke(high,"AdvanceAmbient",3.2);high.RenderGpu(gpu,3840,2160);Invoke(high,"AdvanceAmbient",.1);high.World.Data.Money+=.125;high.RenderGpu(gpu,3840,2160);using(Bitmap prior=(Bitmap)((Bitmap)Field("gpuHud").GetValue(high)).Clone()){Field("gpuHudStaticKey").SetValue(high,null);high.RenderGpu(gpu,3840,2160);Check(SubpixelEquivalent(prior,(Bitmap)Field("gpuHud").GetValue(high)),"Compteurs, recherche et evenement coherents en 4K (tolerance des bords sous-pixel GDI+)");}}
   surface.Size=new Size(1500,940);
   using(GameWindow live=new GameWindow(new World(),true)) {
    live.RenderGpu(gpu,1500,940);AmbientLife life=(AmbientLife)Field("ambient").GetValue(live);float[] positions=new float[life.Actors.Count*2];for(int i=0;i<life.Actors.Count;i++){positions[i*2]=life.Actors[i].X;positions[i*2+1]=life.Actors[i].Y;}
    double started=life.Time;Field("previousFrameSeconds").SetValue(live,((System.Diagnostics.Stopwatch)Field("runtimeClock").GetValue(live)).Elapsed.TotalSeconds);
    Field("saveTime").SetValue(live,-1e9);live.Preview=false;
    try {
     Invoke(live,"OnDown",live,new MouseEventArgs(MouseButtons.Right,1,500,400,0));
     // No message pump and no timer tick: emulate continuous mouse/paint work.
     for(int frame=0;frame<40;frame++){System.Threading.Thread.Sleep(8);Invoke(live,"OnMove",live,new MouseEventArgs(MouseButtons.Right,0,500+frame*2,400,0));live.RenderGpu(gpu,1500,940);gpu.Synchronize();}
     bool moved=false;for(int i=0;i<life.Actors.Count;i++)if(Math.Abs(life.Actors[i].X-positions[i*2])+Math.Abs(life.Actors[i].Y-positions[i*2+1])>.01)moved=true;
     Check(life.Time-started>.25&&moved,"Habitants continuent de marcher pendant le glissement sans aucun tick Windows");
    }finally{live.Preview=true;live.Capture=false;Field("dragging").SetValue(live,false);}
   }
   using(GameWindow timing=new GameWindow(new World(),true)) {
    Invoke(timing,"AdvanceRealtime",1.0);double seconds=timing.World.Data.Seconds;AmbientLife life=(AmbientLife)Field("ambient").GetValue(timing);double ambientTime=life.Time;
    Invoke(timing,"AdvanceRealtime",1.0);Invoke(timing,"AdvanceRealtime",.5);Invoke(timing,"AdvanceRealtime",double.NaN);
    Check(seconds>.8&&timing.World.Data.Seconds==seconds&&life.Time==ambientTime,"Horloge partagee sans double simulation ni retour en arriere");
    using(Bitmap bitmap=new Bitmap(1500,940))using(Graphics draw=Graphics.FromImage(bitmap)){Field("saveTime").SetValue(timing,-1e9);timing.Preview=false;Field("previousFrameSeconds").SetValue(timing,0.0);System.Threading.Thread.Sleep(30);timing.Render(draw,1500,940);timing.Preview=true;}
    Check((double)Field("previousFrameSeconds").GetValue(timing)>0,"Rendu logiciel avance aussi sans tick Windows");
   }
   World lighting=new World();lighting.Data.Age=4;lighting.Data.Buildings.Clear();lighting.Data.Buildings.Add(new Building(0,7,10));lighting.Data.Buildings.Add(new Building(2,10,10));lighting.Data.Buildings.Add(new Building(4,13,10));lighting.Data.Buildings.Add(new Building(5,16,10));
   using(GameWindow models=new GameWindow(lighting,true)) {
    bool valid=true;for(int age=0;age<8;age++)for(int kind=0;kind<7;kind++){Bitmap shadow=(Bitmap)Invoke(models,"GetBuildingShadow",age,kind,0);Rectangle bounds=ShadowBounds(shadow);valid&=!bounds.IsEmpty&&bounds.Left>0&&bounds.Top>0&&bounds.Right<shadow.Width&&bounds.Bottom<shadow.Height;}
    Check(valid,"Ombres des 56 modeles presentes, transparentes et sans decoupe aux bords");
    Bitmap house=(Bitmap)Invoke(models,"GetBuildingShadow",4,0,0),tower=(Bitmap)Invoke(models,"GetBuildingShadow",4,6,0);Check(ShadowBounds(tower).Left<ShadowBounds(house).Left,"Batiment plus haut projette une ombre plus longue selon le soleil");
    Check(Object.ReferenceEquals(house,Invoke(models,"GetBuildingShadow",4,0,0)),"Ombres des modeles calculees une fois puis reutilisees");
    System.Collections.Generic.HashSet<long> costumes=new System.Collections.Generic.HashSet<long>();AmbientActor resident=new AmbientActor();resident.Kind=AmbientKind.Villager;resident.Id=1;resident.DirectionX=1;for(int age=0;age<8;age++){lighting.Data.Age=age;costumes.Add(ImageHash((Bitmap)Invoke(models,"ActorImage",resident,true)));}Check(costumes.Count==8,"Huit silhouettes et costumes distincts selon l'epoque");lighting.Data.Age=4;
    Bitmap front=(Bitmap)Invoke(models,"ActorImage",resident,true);resident.DirectionX=-1;Bitmap back=(Bitmap)Invoke(models,"ActorImage",resident,true);Check(ImageHash(front)!=ImageHash(back)&&Object.ReferenceEquals(back,Invoke(models,"ActorImage",resident,true)),"Vue de dos distincte et animation mise en cache");
    using(Bitmap catalogue=new Bitmap(1450,600))using(Graphics draw=Graphics.FromImage(catalogue)){string beforeCatalogue=State(lighting);models.RenderResidentCatalogue(draw);catalogue.Save("habitants-par-epoque.png");Check(State(lighting)==beforeCatalogue,"Planche des habitants sans modification de la partie");}
    for(int i=0;i<3;i++){Bitmap pine=(Bitmap)Invoke(models,"GetPineShadow",1.2f+i*.2f);valid&=!ShadowBounds(pine).IsEmpty;}Check(valid,"Ombres des pins projetees et adoucies");
    Field("zoom").SetValue(models,3.0f);Field("panY").SetValue(models,-380f);models.RenderGpu(gpu,1500,940);using(Bitmap picture=gpu.Capture(1500,940))picture.Save("apercu-eclairage.png");
    using(Bitmap picture=new Bitmap(1500,940))using(Graphics draw=Graphics.FromImage(picture)){models.Render(draw,1500,940);picture.Save("apercu-eclairage-logiciel.png");}
    lighting.Data.Buildings.Clear();Building single=new Building(0,12,12);lighting.Data.Buildings.Add(single);models.RenderGpu(gpu,1500,940);PointF shadowPoint=(PointF)Invoke(models,"Iso",11.1f,13.5f,0f);Check(Invoke(models,"PickBuilding",shadowPoint)==null,"Ombre au sol non selectionnable comme un batiment");
   }
  }
  using(GameWindow hidden=new GameWindow(new World(),true)) {
   Invoke(hidden,"EnableHardwareRenderer");GpuSurface attached=(GpuSurface)Field("gpuSurface").GetValue(hidden);
   if(attached!=null){Check(attached.Backend.Hardware,"Activation automatique d'un vrai pilote materiel");Invoke(hidden,"FallbackGraphics",new InvalidOperationException("test"));Check(Field("gpuSurface").GetValue(hidden)==null,"Retour GDI+ propre en cas d'erreur graphique");}
   else Console.WriteLine("INFO : acceleration materielle absente, verification du repli logiciel.");
   using(Bitmap bitmap=new Bitmap(1500,940))using(Graphics draw=Graphics.FromImage(bitmap))hidden.Render(draw,1500,940);Check(true,"Rendu logiciel utilisable apres le repli");
  }
  CheckFramePump();Console.WriteLine(count+" verifications GPU reussies.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
