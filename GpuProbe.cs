using System;
using System.Drawing;
using System.Windows.Forms;
using Verdelia;

public static class GpuProbe {
 [STAThread]public static int Main(){try{using(Control surface=new Control()){surface.Size=new Size(800,500);using(NativeGpu gpu=new NativeGpu(surface.Handle,true)){Console.WriteLine("Renderer : "+gpu.Renderer+"\nOpenGL : "+gpu.Version+"\nHardware : "+gpu.Hardware+"\nTexture maximum : "+gpu.MaxTextureSize+"\nCPU workers : "+gpu.WorkerCount);gpu.Begin(800,500,1,0,0);gpu.Ellipse(Color.Gold,new RectangleF(100,100,200,200));using(Bitmap image=gpu.Capture(800,500))image.Save("sonde-gpu.png");}}return 0;}catch(Exception ex){Console.WriteLine(ex);return 1;}}
}
