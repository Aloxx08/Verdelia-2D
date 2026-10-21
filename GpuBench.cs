using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Verdelia;

public static class GpuBench {
 static World Scene(int wanted){World w=new World();w.Data.Age=4;w.Data.Money=50000;w.Data.Knowledge=700;for(int i=0;i<8;i++)w.Data.Research[i]=true;for(int x=3;x<19&&w.Data.Buildings.Count<wanted;x++)for(int y=3;y<22&&w.Data.Buildings.Count<wanted;y++)if((x+y)%3!=0&&w.At(x,y)==null)w.Data.Buildings.Add(new Building((x*7+y*3)%7,x,y));w.Data.Population=Math.Min(w.Calculate().Capacity,wanted==2?8:350);return w;}
 [STAThread] public static int Main(string[] args){try {
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);string report="Rendu materiel OpenGL, 1500 x 940, GPU synchronise par glFinish (travail GPU inclus).\r\n";
  foreach(int wanted in new int[]{2,80,200})using(GameWindow game=new GameWindow(Scene(wanted),true))using(GpuSurface surface=new GpuSurface()) {
   surface.Size=new Size(1500,940);surface.Initialize(true);NativeGpu gpu=surface.Backend;if(wanted==2)report+="Pilote : "+gpu.Renderer+" ; OpenGL "+gpu.Version+" ; materiel="+gpu.Hardware+" ; CPU workers="+gpu.WorkerCount+"\r\n";
   MethodInfo advance=typeof(GameWindow).GetMethod("AdvanceAmbient",BindingFlags.NonPublic|BindingFlags.Instance);Stopwatch clock=Stopwatch.StartNew();game.RenderGpu(gpu,1500,940);gpu.Synchronize();double cold=clock.Elapsed.TotalMilliseconds;
   for(int i=0;i<5;i++){advance.Invoke(game,new object[]{.1});game.RenderGpu(gpu,1500,940);gpu.Synchronize();}
   foreach(double dt in new double[]{.1,1.0/60}) {
    double[] times=new double[60];for(int i=0;i<60;i++){advance.Invoke(game,new object[]{dt});clock.Restart();game.RenderGpu(gpu,1500,940);gpu.Synchronize();times[i]=clock.Elapsed.TotalMilliseconds;}
    double sum=0;foreach(double t in times)sum+=t;Array.Sort(times);report+=String.Format(System.Globalization.CultureInfo.InvariantCulture,"{0} batiments, pas {1:F4} s : moyenne {2:F2} ms ; mediane {3:F2} ms ; p95 {4:F2} ms ; froid {5:F2} ms ; textures {6:F1} Mio\r\n",wanted,dt,sum/60,times[30],times[56],cold,gpu.TextureBytes/1048576.0);
   }
   FieldInfo camera=typeof(GameWindow).GetField("panX",BindingFlags.NonPublic|BindingFlags.Instance);double panTotal=0;
   for(int i=0;i<60;i++){camera.SetValue(game,(float)(i*3));advance.Invoke(game,new object[]{1.0/60});clock.Restart();game.RenderGpu(gpu,1500,940);gpu.Synchronize();panTotal+=clock.Elapsed.TotalMilliseconds;}
   report+=String.Format(System.Globalization.CultureInfo.InvariantCulture,"{0} batiments, camera en mouvement : moyenne {1:F2} ms\r\n",wanted,panTotal/60);camera.SetValue(game,0f);
   if(wanted==80){game.RenderGpu(gpu,1500,940);using(Bitmap capture=gpu.Capture(1500,940))capture.Save("apercu-gpu.png");}
  }
  Console.Write(report);File.WriteAllText(args.Length>0?args[0]:"performances-gpu.txt",report);return 0;
 }catch(Exception ex){Console.WriteLine(ex);return 1;}}
}
