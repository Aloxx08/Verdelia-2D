using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Verdelia {
 public partial class GameWindow {
  void IconBuilding(Graphics g,int age,int kind,RectangleF destination) {
   Bitmap sprite=GetBuildingSprite(age,kind,0);int left=sprite.Width,top=sprite.Height,right=0,bottom=0;
   for(int y=0;y<sprite.Height;y++)for(int x=0;x<sprite.Width;x++)if(sprite.GetPixel(x,y).A>8){left=Math.Min(left,x);top=Math.Min(top,y);right=Math.Max(right,x);bottom=Math.Max(bottom,y);}
   Rectangle source=Rectangle.FromLTRB(left,top,right+1,bottom+1);float ratio=Math.Min(destination.Width/source.Width,destination.Height/source.Height);
   RectangleF target=new RectangleF(destination.X+(destination.Width-source.Width*ratio)/2,destination.Bottom-source.Height*ratio,source.Width*ratio,source.Height*ratio);
   g.DrawImage(sprite,target,source,GraphicsUnit.Pixel);
  }
  // Reuses the game's architecture so that its Windows identity matches the game.
  public Bitmap CreateApplicationIcon() {
   Bitmap icon=new Bitmap(256,256,PixelFormat.Format32bppArgb);
   using(Graphics g=Graphics.FromImage(icon)) {
    g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.Clear(Color.Transparent);
    using(GraphicsPath badge=new GraphicsPath()) {
     const int r=42;badge.AddArc(5,5,r,r,180,90);badge.AddArc(209,5,r,r,270,90);badge.AddArc(209,209,r,r,0,90);badge.AddArc(5,209,r,r,90,90);badge.CloseFigure();
     using(LinearGradientBrush fill=new LinearGradientBrush(new Rectangle(5,5,246,246),Color.FromArgb(62,94,78),Color.FromArgb(19,38,36),65))g.FillPath(fill,badge);
     using(Pen outline=new Pen(Color.FromArgb(189,161,96),4))g.DrawPath(outline,badge);
    }
    using(Brush shadow=new SolidBrush(Color.FromArgb(100,8,19,19)))g.FillEllipse(shadow,21,205,219,28);
    IconBuilding(g,7,6,new RectangleF(153,56,82,169));
    IconBuilding(g,0,0,new RectangleF(16,129,86,101));
    IconBuilding(g,4,0,new RectangleF(69,93,119,144));
    // One strong upward sweep remains legible at taskbar sizes.
    using(GraphicsPath evolution=new GraphicsPath()) {
     evolution.AddBezier(35,104,68,48,116,34,185,40);
     using(Pen dark=new Pen(Color.FromArgb(36,48,37),14)){dark.StartCap=dark.EndCap=LineCap.Round;g.DrawPath(dark,evolution);}
     using(Pen gold=new Pen(Color.FromArgb(242,203,113),9)){gold.StartCap=LineCap.Round;g.DrawPath(gold,evolution);}
    }
    Poly(g,Color.FromArgb(242,203,113),new PointF(176,23),new PointF(201,43),new PointF(172,54));
   }
   return icon;
  }
 }
 public static class ApplicationIconFile {
  // Standard Windows ICO with 32-bit DIB frames and transparency masks, including 256px.
  // No external converter and no native icon handles are required.
  public static void Write(Bitmap source,string path) {
   int[] sizes={16,24,32,48,64,128,256};byte[][] frames=new byte[sizes.Length][];
   for(int i=0;i<sizes.Length;i++) {
    int size=sizes[i];using(Bitmap frame=new Bitmap(size,size,PixelFormat.Format32bppArgb)) {
     using(Graphics g=Graphics.FromImage(frame)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.DrawImage(source,new Rectangle(0,0,size,size));}
     using(MemoryStream buffer=new MemoryStream())using(BinaryWriter writer=new BinaryWriter(buffer)) {
      int maskStride=((size+31)/32)*4;writer.Write(40);writer.Write(size);writer.Write(size*2);writer.Write((ushort)1);writer.Write((ushort)32);writer.Write(0);writer.Write(size*size*4+maskStride*size);writer.Write(0);writer.Write(0);writer.Write(0);writer.Write(0);
      for(int y=size-1;y>=0;y--)for(int x=0;x<size;x++){Color c=frame.GetPixel(x,y);writer.Write(c.B);writer.Write(c.G);writer.Write(c.R);writer.Write(c.A);}
      for(int y=size-1;y>=0;y--){byte[] mask=new byte[maskStride];for(int x=0;x<size;x++)if(frame.GetPixel(x,y).A==0)mask[x/8]|=(byte)(128>>(x%8));writer.Write(mask);}
      frames[i]=buffer.ToArray();
     }
    }
   }
   using(BinaryWriter writer=new BinaryWriter(File.Create(path))) {
    writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)sizes.Length);int offset=6+16*sizes.Length;
    for(int i=0;i<sizes.Length;i++){writer.Write((byte)(sizes[i]==256?0:sizes[i]));writer.Write((byte)(sizes[i]==256?0:sizes[i]));writer.Write((byte)0);writer.Write((byte)0);writer.Write((ushort)1);writer.Write((ushort)32);writer.Write(frames[i].Length);writer.Write(offset);offset+=frames[i].Length;}
    foreach(byte[] frame in frames)writer.Write(frame);
   }
  }
 }
}
