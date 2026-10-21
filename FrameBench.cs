using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Verdelia;

public static class FrameBench {
 [STAThread]public static int Main(string[] args){try{Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  World world=new World();world.Data.Age=4;for(int x=3;x<19&&world.Data.Buildings.Count<200;x++)for(int y=3;y<22&&world.Data.Buildings.Count<200;y++)if(!World.Water(x,y)&&world.At(x,y)==null)world.Data.Buildings.Add(new Building((x+y)%7,x,y));world.Data.Population=Math.Min(350,world.Calculate().Capacity);
  bool normal=args.Length>2&&args[2]=="normal",big=args.Length>3&&args[3]=="4k";int width=big?3840:1500,height=big?2160:940;
  using(GameWindow game=new GameWindow(world,true))using(GpuSurface surface=new GpuSurface())using(Timer timer=new Timer())using(ApplicationContext loop=new ApplicationContext()){
   surface.Size=new Size(width,height);surface.Initialize(false);NativeGpu gpu=surface.Backend;MethodInfo advance=typeof(GameWindow).GetMethod("AdvanceAmbient",BindingFlags.NonPublic|BindingFlags.Instance);FieldInfo camera=typeof(GameWindow).GetField("panX",BindingFlags.NonPublic|BindingFlags.Instance);
   game.RenderGpu(gpu,width,height);gpu.Present(true);Stopwatch watch=Stopwatch.StartNew();double previous=0,total=0,max=0,debt=0;int frames=0;
   Action frame=delegate{double now=watch.Elapsed.TotalSeconds,dt=now-previous;previous=now;advance.Invoke(game,new object[]{dt});if(normal){debt+=dt;while(debt>=.1){world.Tick(.1);debt-=.1;}}else world.Tick(dt);camera.SetValue(game,(float)(Math.Sin(now)*90));Stopwatch draw=Stopwatch.StartNew();game.RenderGpu(gpu,width,height);gpu.Present(false);double ms=draw.Elapsed.TotalMilliseconds;total+=ms;max=Math.Max(max,ms);frames++;if(now>=4){timer.Stop();loop.ExitThread();}};
   bool legacy=args.Length>1&&args[1]=="legacy";using(FramePump pump=new FramePump(surface,frame,delegate{return 60;})){
    timer.Interval=16;timer.Tick+=delegate{frame();};if(legacy)timer.Start();else pump.SetActive(true);Application.Run(loop);
   }string report=String.Format(System.Globalization.CultureInfo.InvariantCulture,"Boucle Windows, surface masquee, 200 batiments, {7}x{8}, rendu + SwapBuffers inclus, interface {9}.\r\nOrdonnanceur : {6}\r\nGPU : {0}\r\nImages : {1} ; duree : {2:F2} s ; cadence : {3:F1} images/s ; rendu/presentation moyen : {4:F2} ms ; maximum : {5:F2} ms\r\n",gpu.Renderer,frames,watch.Elapsed.TotalSeconds,frames/watch.Elapsed.TotalSeconds,total/frames,max,legacy?"ancien WM_TIMER 16 ms":"FramePump 60 Hz",width,height,normal?"cadence normale":"modifiee a chaque image");Console.Write(report);File.WriteAllText(args.Length>0?args[0]:"cadence-mesuree.txt",report);
  }return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
