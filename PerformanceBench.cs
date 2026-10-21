using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Verdelia;

public static class PerformanceBench {
 static World Scene(int wanted) {
  World world=new World();world.Data.Age=4;world.Data.Money=50000;world.Data.Knowledge=700;
  for(int i=0;i<8;i++)world.Data.Research[i]=true;
  for(int x=3;x<19&&world.Data.Buildings.Count<wanted;x++)for(int y=3;y<22&&world.Data.Buildings.Count<wanted;y++)if((x+y)%3!=0&&world.At(x,y)==null)world.Data.Buildings.Add(new Building((x*7+y*3)%7,x,y));
  world.Data.Population=Math.Min(world.Calculate().Capacity,wanted==2?8:350);return world;
 }
 [STAThread] public static int Main(string[] args) {
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  string report="Mesures de rendu hors ecran, 1500 x 940, memes scenes et 60 images.\r\n";
  foreach(int wanted in new int[]{2,80,200}) {
   World world=Scene(wanted);using(GameWindow window=new GameWindow(world,true))using(Bitmap bitmap=new Bitmap(1500,940))using(Graphics graphics=Graphics.FromImage(bitmap)) {
    MethodInfo advance=typeof(GameWindow).GetMethod("AdvanceAmbient",BindingFlags.NonPublic|BindingFlags.Instance);
    Stopwatch clock=Stopwatch.StartNew();window.Render(graphics,1500,940);clock.Stop();double cold=clock.Elapsed.TotalMilliseconds;
    for(int i=0;i<5;i++){advance.Invoke(window,new object[]{.1});window.Render(graphics,1500,940);}
    double[] samples=new double[60];double simulation=0;int collections=GC.CollectionCount(0);
    for(int i=0;i<samples.Length;i++){clock.Restart();advance.Invoke(window,new object[]{.1});simulation+=clock.Elapsed.TotalMilliseconds;clock.Restart();window.Render(graphics,1500,940);samples[i]=clock.Elapsed.TotalMilliseconds;}
    Array.Sort(samples);double total=0;foreach(double value in samples)total+=value;
    report+=String.Format(System.Globalization.CultureInfo.InvariantCulture,"{0} batiments : rendu moyen {1:F2} ms ; mediane {2:F2} ms ; p95 {3:F2} ms ; premier rendu {4:F2} ms ; animation {5:F3} ms/tick ; GC0 {6}\r\n",world.Data.Buildings.Count,total/60,samples[30],samples[56],cold,simulation/60,GC.CollectionCount(0)-collections);
   }
  }
  Console.Write(report);if(args.Length>0)File.WriteAllText(args[0],report);return 0;
 }
}
