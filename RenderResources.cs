using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Verdelia {
 public partial class GameWindow {
  struct RasterKey : IEquatable<RasterKey> {
   public Bitmap Source;public Rectangle Crop;public int Width,Height;
   public bool Equals(RasterKey other){return ReferenceEquals(Source,other.Source)&&Crop==other.Crop&&Width==other.Width&&Height==other.Height;}
   public override bool Equals(object other){return other is RasterKey&&Equals((RasterKey)other);}
   public override int GetHashCode(){unchecked{return Source.GetHashCode()*397^Crop.GetHashCode()^Width*17^Height;}}
  }
  readonly Dictionary<RasterKey,Bitmap> rasterCache=new Dictionary<RasterKey,Bitmap>();
  readonly Queue<RasterKey> rasterOrder=new Queue<RasterKey>();
  long rasterBytes;
  const long CpuRasterBudget=4L*1024*1024*1024;
  readonly Dictionary<string,Font> renderFonts=new Dictionary<string,Font>();
  readonly Dictionary<Bitmap,Rectangle> spriteBounds=new Dictionary<Bitmap,Rectangle>();
  Rectangle SpriteBounds(Bitmap sprite) {
   Rectangle result;if(spriteBounds.TryGetValue(sprite,out result))return result;
   BitmapData data=sprite.LockBits(new Rectangle(0,0,sprite.Width,sprite.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
   int left=sprite.Width,top=sprite.Height,right=-1,bottom=-1;
   try {
    byte[] pixels=new byte[Math.Abs(data.Stride)*data.Height];
    if(data.Stride>0)Marshal.Copy(data.Scan0,pixels,0,pixels.Length);
    else for(int y=0;y<data.Height;y++)Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),pixels,y*Math.Abs(data.Stride),Math.Abs(data.Stride));
    for(int y=0;y<sprite.Height;y++)for(int x=0;x<sprite.Width;x++)if(pixels[y*Math.Abs(data.Stride)+x*4+3]>8){left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Min(top,y);bottom=Math.Max(bottom,y);}
   }finally{sprite.UnlockBits(data);}
   result=right<0?new Rectangle(0,0,1,1):Rectangle.FromLTRB(left,top,right+1,bottom+1);spriteBounds.Add(sprite,result);return result;
  }
  Font RenderFont(float size,bool bold,bool serif) {
   string key=size.ToString(System.Globalization.CultureInfo.InvariantCulture)+(bold?"b":"r")+(serif?"g":"s");Font font;
   if(!renderFonts.TryGetValue(key,out font)){font=new Font(serif?"Georgia":"Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);renderFonts.Add(key,font);}return font;
  }
  // Convert once to the exact device size, then alpha-blit without GDI+ resampling.
  // Device coordinates preserve the same result at reduced window sizes and DPI.
  void DrawRaster(Graphics g,Bitmap source,RectangleF destination,Rectangle crop) {
   using(Matrix transform=g.Transform) {
    PointF[] points={new PointF(destination.Left,destination.Top),new PointF(destination.Right,destination.Bottom)};transform.TransformPoints(points);
    int width=Math.Max(1,(int)Math.Round(points[1].X-points[0].X)),height=Math.Max(1,(int)Math.Round(points[1].Y-points[0].Y));
    RasterKey key=new RasterKey{Source=source,Crop=crop,Width=width,Height=height};Bitmap raster;
    if(!rasterCache.TryGetValue(key,out raster)) {
     raster=new Bitmap(width,height,PixelFormat.Format32bppPArgb);
     using(Graphics prepare=Graphics.FromImage(raster)){prepare.CompositingMode=CompositingMode.SourceCopy;prepare.InterpolationMode=InterpolationMode.HighQualityBicubic;prepare.PixelOffsetMode=PixelOffsetMode.HighQuality;prepare.DrawImage(source,new Rectangle(0,0,width,height),crop,GraphicsUnit.Pixel);}
     rasterCache.Add(key,raster);rasterOrder.Enqueue(key);
     rasterBytes+=(long)width*height*4;
     while(rasterOrder.Count>1&&(rasterOrder.Count>16384||rasterBytes>CpuRasterBudget)){RasterKey oldest=rasterOrder.Dequeue();Bitmap old=rasterCache[oldest];rasterBytes-=(long)old.Width*old.Height*4;old.Dispose();rasterCache.Remove(oldest);}
    }
    GraphicsState state=g.Save();g.ResetTransform();g.DrawImageUnscaled(raster,(int)Math.Round(points[0].X),(int)Math.Round(points[0].Y));g.Restore(state);
   }
  }
  void DrawDeviceImage(Graphics g,Bitmap image,float x,float y) {using(Matrix transform=g.Transform){PointF[] point={new PointF(x,y)};transform.TransformPoints(point);GraphicsState state=g.Save();g.ResetTransform();g.DrawImageUnscaled(image,(int)Math.Round(point[0].X),(int)Math.Round(point[0].Y));g.Restore(state);}}
  void DisposeRenderResources(){foreach(Bitmap image in rasterCache.Values)image.Dispose();rasterCache.Clear();rasterOrder.Clear();rasterBytes=0;spriteBounds.Clear();foreach(Font font in renderFonts.Values)font.Dispose();renderFonts.Clear();DisposeMapCache();}
 }
}
