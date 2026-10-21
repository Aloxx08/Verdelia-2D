using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Verdelia {
 // Original architecture drawn in isometric space, supersampled and cached.
 // No game assets or remote files are needed. One tile remains one building.
 public partial class GameWindow {
  const float ArtUnit=84,ArtOx=128,ArtOy=230;
  readonly Dictionary<int,Bitmap> buildingSprites=new Dictionary<int,Bitmap>();
  readonly Dictionary<int,Bitmap> buildingShadows=new Dictionary<int,Bitmap>();
  readonly Dictionary<int,Bitmap> pineShadows=new Dictionary<int,Bitmap>();
  readonly Dictionary<PointF,PointF> shadowVertices=new Dictionary<PointF,PointF>();Graphics shadowRecorder;float shadowTallest;
  const int ShadowWidth=640,ShadowHeight=320,ShadowOx=384,ShadowOy=96;
  const float SunCastX=-.55f,SunCastY=.9f;
  static readonly Color Wood=Color.FromArgb(91,65,43),Timber=Color.FromArgb(131,97,58),Stone=Color.FromArgb(153,151,131),Cream=Color.FromArgb(214,198,159),TileRed=Color.FromArgb(160,79,52),Straw=Color.FromArgb(183,153,87),Slate=Color.FromArgb(76,94,106);
  PointF A(float x,float y,float z) {PointF p=new PointF(ArtOx+(x-y)*ArtUnit,ArtOy+(x+y)*ArtUnit*.48f-z*ArtUnit);if(shadowRecorder!=null){shadowTallest=Math.Max(shadowTallest,z);shadowVertices[p]=new PointF(ArtOx+(x-y+(SunCastX-SunCastY)*z)*ArtUnit,ArtOy+(x+y+(SunCastX+SunCastY)*z)*ArtUnit*.48f);}return p;}
  void CastFace(PointF[] points) {if(shadowRecorder==null)return;PointF[] projected=new PointF[points.Length];for(int i=0;i<points.Length;i++)if(!shadowVertices.TryGetValue(points[i],out projected[i]))return;using(Brush ink=new SolidBrush(Color.White))shadowRecorder.FillPolygon(ink,projected);}
  void AL(Graphics g,Color color,float width,float x,float y,float z,float xx,float yy,float zz) {
   PointF p=A(x,y,z),q=A(xx,yy,zz);using(Pen pen=new Pen(color,width)){pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,p,q);}if(shadowRecorder!=null&&width>=2){using(Pen pen=new Pen(Color.White,width)){pen.StartCap=pen.EndCap=LineCap.Round;shadowRecorder.DrawLine(pen,shadowVertices[p],shadowVertices[q]);}}
  }
  void AP(Graphics g,Color color,params PointF[] points) {CastFace(points);using(Brush b=new SolidBrush(color))g.FillPolygon(b,points);}
  void AO(Graphics g,Color color,float width,params PointF[] points) { using(Pen p=new Pen(color,width)){p.LineJoin=LineJoin.Round;g.DrawPolygon(p,points);} }
  void MaterialFace(Graphics g,Color color,int seed,params PointF[] points) {
   CastFace(points);
   float left=points[0].X,top=points[0].Y,right=left,bottom=top;
   foreach(PointF point in points){left=Math.Min(left,point.X);right=Math.Max(right,point.X);top=Math.Min(top,point.Y);bottom=Math.Max(bottom,point.Y);}
   RectangleF bounds=new RectangleF(left,top,Math.Max(1,right-left),Math.Max(1,bottom-top));
   using(LinearGradientBrush light=new LinearGradientBrush(bounds,Shade(color,1.08f),Shade(color,.87f),90))g.FillPolygon(light,points);
   GraphicsState state=g.Save();using(GraphicsPath path=new GraphicsPath()){path.AddPolygon(points);g.SetClip(path,CombineMode.Intersect);}
   // Fixed grain is rasterised once per sprite, never regenerated during animation.
   Random rng=new Random(seed);for(int i=0;i<180;i++){float x=left+(float)rng.NextDouble()*bounds.Width,y=top+(float)rng.NextDouble()*bounds.Height;using(Brush brush=new SolidBrush(i%3==0?Color.FromArgb(24,44,38,25):Color.FromArgb(19,247,230,211)))g.FillEllipse(brush,x,y,.6f+(float)rng.NextDouble()*2,.4f+(float)rng.NextDouble());}
   g.Restore(state);
  }
  // Raised prism; unlike the terrain Box helper, it has a genuine base height.
  void Prism(Graphics g,float x,float y,float w,float d,float z,float h,Color c) {
   MaterialFace(g,Shade(c,.70f),17,A(x,y+d,z),A(x+w,y+d,z),A(x+w,y+d,z+h),A(x,y+d,z+h));
   MaterialFace(g,Shade(c,.96f),31,A(x+w,y,z),A(x+w,y+d,z),A(x+w,y+d,z+h),A(x+w,y,z+h));
   MaterialFace(g,Shade(c,1.12f),7,A(x,y,z+h),A(x+w,y,z+h),A(x+w,y+d,z+h),A(x,y+d,z+h));
   AL(g,Shade(c,.58f),.9f,x,y+d,z,x+w,y+d,z);AL(g,Shade(c,.66f),.8f,x+w,y+d,z,x+w,y,z);
   AL(g,Shade(c,1.2f),.8f,x,y+d,z+h,x+w,y+d,z+h);
   // Tight contact at the foot and a cool seam between the two wall planes.
   AL(g,Color.FromArgb(67,29,36,41),2.2f,x,y+d,z+.012f,x+w,y+d,z+.012f);
   AL(g,Color.FromArgb(52,29,36,41),1.5f,x+w,y+d,z,x+w,y+d,z+h);
  }
  void Disk(Graphics g,float cx,float cy,float radius,float z,Color color) { PointF[] pts=new PointF[24];for(int i=0;i<pts.Length;i++){double a=i*Math.PI*2/pts.Length;pts[i]=A(cx+(float)Math.Cos(a)*radius,cy+(float)Math.Sin(a)*radius,z);}AP(g,color,pts); }
  void Cylinder(Graphics g,float cx,float cy,float radius,float z,float h,Color color) {
   for(int i=0;i<24;i++){double aa=i*Math.PI*2/24,bb=(i+1)*Math.PI*2/24;float x=cx+(float)Math.Cos(aa)*radius,y=cy+(float)Math.Sin(aa)*radius,xx=cx+(float)Math.Cos(bb)*radius,yy=cy+(float)Math.Sin(bb)*radius;
    if(Math.Sin((aa+bb)/2)+Math.Cos((aa+bb)/2)>0)AP(g,Shade(color,.65f+.25f*(float)((Math.Cos(aa)+1)/2)),A(x,y,z),A(xx,yy,z),A(xx,yy,z+h),A(x,y,z+h));
   }Disk(g,cx,cy,radius,z+h,Shade(color,1.1f));
  }
  void Stonework(Graphics g,float x,float y,float w,float d,float z,float h,Color color,bool brick) {
   float row=brick?.095f:.16f,block=brick?.14f:.24f;
   Random masonry=new Random((int)(x*619+y*379+h*997));
   for(int r=0;r*row<h;r++)for(float p=-(r%2)*block*.5f;p<Math.Max(w,d);p+=block){float start=Math.Max(0,p+.008f),end=p+block-.008f,zz=z+r*row+.008f,hh=Math.Min(row-.014f,z+h-zz);if(hh<=0)continue;float variation=.94f+(float)masonry.NextDouble()*.12f;if(start<w&&end>start)FrontPanel(g,x+start,y+d+.003f,zz,Math.Min(w,end)-start,hh,Shade(color,.70f*variation));if(start<d&&end>start)SidePanelArt(g,x+w+.003f,y+start,zz,Math.Min(d,end)-start,hh,Shade(color,.96f*variation));}
   for(int r=1;r*row<h;r++) {
    float zz=z+r*row;AL(g,Shade(color,.54f),.65f,x,y+d+.004f,zz,x+w,y+d+.004f,zz);AL(g,Shade(color,.70f),.65f,x+w+.004f,y,zz,x+w+.004f,y+d,zz);
    AL(g,Color.FromArgb(65,239,224,195),.55f,x,y+d+.005f,zz-.01f,x+w,y+d+.005f,zz-.01f);
    for(float p=(r%2)*block*.5f+.035f;p<w;p+=block)AL(g,Shade(color,.61f),.7f,x+p,y+d+.003f,zz-row,x+p,y+d+.003f,zz);
    for(float p=(r%2)*block*.5f+.035f;p<d;p+=block)AL(g,Shade(color,.72f),.7f,x+w+.003f,y+p,zz-row,x+w+.003f,y+p,zz);
   }
  }
  void PitchedRoof(Graphics g,float x,float y,float w,float d,float z,float rise,Color color,bool thatch) {
   float x0=x-.055f,x1=x+w+.055f,y0=y-.07f,y1=y+d+.07f,mid=y+d*.5f;
   float shadeDepth=Math.Min(.12f,.045f+rise*.14f);
   AP(g,Color.FromArgb(102,25,32,42),A(x,y+d+.008f,z),A(x+w,y+d+.008f,z),A(x+w,y+d+.008f,z-shadeDepth),A(x,y+d+.008f,z-shadeDepth));
   AP(g,Color.FromArgb(58,25,32,42),A(x+w+.008f,y,z),A(x+w+.008f,y+d,z),A(x+w+.008f,y+d,z-shadeDepth*.65f),A(x+w+.008f,y,z-shadeDepth*.65f));
   AP(g,Shade(color,.74f),A(x0,y0,z),A(x1,y0,z),A(x1,mid,z+rise),A(x0,mid,z+rise));
   AP(g,Shade(color,.87f),A(x1,y0,z),A(x1,mid,z+rise),A(x1,y1,z));
   MaterialFace(g,color,43,A(x0,mid,z+rise),A(x1,mid,z+rise),A(x1,y1,z),A(x0,y1,z));
   AP(g,Shade(color,.53f),A(x0,y1,z),A(x1,y1,z),A(x1,y1,z-.035f),A(x0,y1,z-.035f));
   for(int row=1;row<=6;row++) {
    float f=row/6f,yy=mid+(y1-mid)*f,zz=z+rise*(1-f);AL(g,Shade(color,.77f),thatch?1.4f:1.1f,x0,yy,zz,x1,yy,zz);
    if(!thatch)for(int c=0;c<7;c++){float xx=x0+(x1-x0)*(c+(row%2)*.5f)/7;AL(g,Shade(color,.8f),.8f,xx,yy,zz,xx,yy-(y1-mid)/6,zz+rise/6);}
   }
   if(thatch)for(int i=0;i<38;i++){float xx=x0+(x1-x0)*i/37;float variation=(i*17%7)*.007f;AL(g,Shade(color,i%3==0?1.2f:.88f),.9f,xx,y1-.02f,z+.025f,xx,mid+.015f,z+rise-variation);}
   AL(g,Shade(color,1.2f),2.6f,x0,mid,z+rise,x1,mid,z+rise);
   if(!thatch)for(int i=0;i<9;i++){float xx=x0+(x1-x0)*i/9;AL(g,Shade(color,1.12f),.65f,xx,mid+.035f,z+rise-.02f,xx+(x1-x0)*.08f,mid+.035f,z+rise-.02f);}
   AL(g,Shade(color,.55f),1.8f,x0,y1,z,x1,y1,z);AL(g,Shade(color,.7f),1.3f,x1,y1,z,x1,mid,z+rise);
  }
  void FrontPanel(Graphics g,float x,float y,float z,float w,float h,Color color) { AP(g,color,A(x,y,z),A(x+w,y,z),A(x+w,y,z+h),A(x,y,z+h)); }
  void SidePanelArt(Graphics g,float x,float y,float z,float w,float h,Color color) { AP(g,color,A(x,y,z),A(x,y+w,z),A(x,y+w,z+h),A(x,y,z+h)); }
  void Door(Graphics g,float x,float y,float z,float w,float h,bool arch) {
   PointF[] pts;
   if(arch){List<PointF> p=new List<PointF>();p.Add(A(x,y,z));p.Add(A(x+w,y,z));for(int i=0;i<=10;i++){double t=i*Math.PI/10;p.Add(A(x+w/2+(float)Math.Cos(t)*w/2,y,z+h-w*.35f+(float)Math.Sin(t)*w*.35f));}pts=p.ToArray();}
   else pts=new PointF[]{A(x,y,z),A(x+w,y,z),A(x+w,y,z+h),A(x,y,z+h)};
   AP(g,Color.FromArgb(57,47,35),pts);AO(g,Color.FromArgb(162,142,105),2,pts);
   for(int i=1;i<4;i++)AL(g,Wood,.75f,x+w*i/4,y+.003f,z+.02f,x+w*i/4,y+.003f,z+h*.72f);
   AL(g,Timber,1,x+.02f,y+.004f,z+h*.24f,x+w-.02f,y+.004f,z+h*.24f);
   PointF knob=A(x+w*.78f,y+.006f,z+h*.42f);using(Brush b=new SolidBrush(Color.FromArgb(194,158,84)))g.FillEllipse(b,knob.X-1,knob.Y-1,2,2);
  }
  void WindowArt(Graphics g,float x,float y,float z,float w,float h,bool side,bool glass) {
   Color recess=glass?Color.FromArgb(50,89,109):Color.FromArgb(48,55,52),frame=glass?Color.FromArgb(181,195,192):Color.FromArgb(180,156,110);
   if(side){SidePanelArt(g,x+.004f,y,z,w,h,recess);AL(g,frame,1.5f,x+.008f,y,z,x+.008f,y+w,z);AL(g,frame,1.2f,x+.008f,y+w*.5f,z,x+.008f,y+w*.5f,z+h);AL(g,frame,1.2f,x+.008f,y,z+h*.5f,x+.008f,y+w,z+h*.5f);}
   else {FrontPanel(g,x,y+.005f,z,w,h,recess);FrontPanel(g,x+.02f,y+.007f,z+h*.58f,w*.38f,h*.35f,glass?Color.FromArgb(137,179,184):Color.FromArgb(183,159,102));AL(g,frame,1.7f,x-.02f,y+.012f,z,x+w+.02f,y+.012f,z);AL(g,frame,1.1f,x+w/2,y+.012f,z,x+w/2,y+.012f,z+h);AL(g,frame,1.1f,x,y+.012f,z+h*.5f,x+w,y+.012f,z+h*.5f);}
   if(side){AL(g,Color.FromArgb(113,20,31,40),2,x+.012f,y,z+h,x+.012f,y+w,z+h);AL(g,Color.FromArgb(84,20,31,40),1.5f,x+.012f,y,z,x+.012f,y,z+h);AL(g,Color.FromArgb(205,208,198),1,x+.015f,y,z-.018f,x+.015f,y+w,z-.018f);}
   else {AL(g,Color.FromArgb(142,20,29,37),2,x,y+.018f,z+h,x+w,y+.018f,z+h);AL(g,Color.FromArgb(95,20,29,37),1.6f,x,y+.018f,z,x,y+.018f,z+h);AL(g,Color.FromArgb(227,214,182),1.1f,x-.015f,y+.025f,z-.02f,x+w+.015f,y+.025f,z-.02f);if(glass)AP(g,Color.FromArgb(65,218,237,234),A(x+w*.12f,y+.021f,z+h*.1f),A(x+w*.3f,y+.021f,z+h*.1f),A(x+w*.8f,y+.021f,z+h*.9f),A(x+w*.62f,y+.021f,z+h*.9f));}
  }
  void Crate(Graphics g,float x,float y,float size) { Prism(g,x,y,size,size,.03f,size,Timber);AL(g,Wood,1.4f,x,y+size,.03f,x+size,y+size,size+.03f);AL(g,Wood,1.2f,x,y+size,size+.03f,x+size,y+size,.03f); }
  void Barrel(Graphics g,float x,float y,float radius) {Cylinder(g,x,y,radius,.02f,radius*2.3f,Timber);for(int i=0;i<2;i++){float z=.065f+i*radius*1.25f;Disk(g,x,y,radius*1.01f,z,Color.FromArgb(85,84,71));Cylinder(g,x,y,radius*.99f,z+.015f,radius*.48f,Timber);}}
  void Pot(Graphics g,float x,float y,float radius) {Cylinder(g,x,y,radius,0,radius*1.35f,Color.FromArgb(163,104,64));Cylinder(g,x,y,radius*.65f,radius*1.35f,radius*.45f,Color.FromArgb(183,125,78));Disk(g,x,y,radius*.45f,radius*1.81f,Wood);}
  void Chimney(Graphics g,float x,float y,float z,float h,bool brick) { Color c=brick?Color.FromArgb(141,91,66):Stone;Prism(g,x,y,.15f,.17f,z,h,c);Stonework(g,x,y,.15f,.17f,z,h,c,brick);Prism(g,x-.025f,y-.025f,.2f,.22f,z+h,.055f,Shade(c,.85f));AP(g,Color.FromArgb(42,45,39),A(x+.025f,y+.025f,z+h+.057f),A(x+.125f,y+.025f,z+h+.057f),A(x+.125f,y+.145f,z+h+.057f),A(x+.025f,y+.145f,z+h+.057f)); }
  void Fence(Graphics g,float x,float y,float length,bool side) {for(int i=0;i<=5;i++){float v=length*i/5;AL(g,Timber,2.6f,side?x:x+v,side?y+v:y,.04f,side?x:x+v,side?y+v:y,.24f);}for(int r=0;r<2;r++)AL(g,Wood,1.7f,x,y,.1f+r*.09f,side?x:x+length,side?y+length:y,.1f+r*.09f);}
  void Canopy(Graphics g,float x,float y,float w,float d,float h,Color fabric) {
   for(int i=0;i<7;i++){float xx=x+w*i/7;AP(g,i%2==0?fabric:Color.FromArgb(219,200,151),A(xx,y,h),A(xx+w/7,y,h),A(xx+w/7,y+d,h-.16f),A(xx,y+d,h-.16f));FrontPanel(g,xx,y+d,h-.23f,w/7,.07f,i%2==0?Shade(fabric,.7f):Cream);}
   AL(g,Wood,2.3f,x,y+d,0,x,y+d,h-.14f);AL(g,Wood,2.3f,x+w,y+d,0,x+w,y+d,h-.14f);
  }
  void DomeHut(Graphics g,float x,float y,float radius,float height,int variant) {
   float cx=x+radius,cy=y+radius;Color hide=variant%2==0?Color.FromArgb(188,151,100):Color.FromArgb(164,129,87);
   // Segmented rounded skin: curved dome, stitched hide panels, weighted stone skirt.
   for(int i=12;i<36;i++){double aa=i*Math.PI*2/24,bb=(i+1)*Math.PI*2/24;float light=.66f+.26f*(float)((Math.Cos(aa)+1)*.5);
    for(int ring=0;ring<5;ring++){float f=ring/5f,ff=(ring+1)/5f,rr=radius*(float)Math.Cos(f*Math.PI/2),rr2=radius*(float)Math.Cos(ff*Math.PI/2),z=height*(float)Math.Sin(f*Math.PI/2),zz=height*(float)Math.Sin(ff*Math.PI/2);
     PointF[] p={A(cx+(float)Math.Cos(aa)*rr,cy+(float)Math.Sin(aa)*rr,z),A(cx+(float)Math.Cos(bb)*rr,cy+(float)Math.Sin(bb)*rr,z),A(cx+(float)Math.Cos(bb)*rr2,cy+(float)Math.Sin(bb)*rr2,zz),A(cx+(float)Math.Cos(aa)*rr2,cy+(float)Math.Sin(aa)*rr2,zz)};
     AP(g,Shade(hide,light+(ring%2)*.025f),p);if(i%3==0||ring==2)AO(g,Shade(hide,.72f),.7f,p);
    }
   }
   for(int i=0;i<10;i++){double a=i*Math.PI/10;Cylinder(g,cx+(float)Math.Cos(a)*radius,cy+(float)Math.Sin(a)*radius,.04f,0,.06f,Stone);}
   Door(g,cx-.13f,cy+radius*.94f,.015f,.26f,height*.54f,true);
   AL(g,Timber,2,x+.04f,cy+radius,.04f,cx,cy,height+.09f);AL(g,Timber,2,cx+radius-.04f,cy+radius,.04f,cx,cy,height+.09f);
   Pot(g,x+.06f,cy+radius+.08f,.07f);
  }
  void RoundHouse(Graphics g,int variant) {
   Cylinder(g,.44f,.45f,.31f,.03f,.47f,Color.FromArgb(185,160,116));
   for(int i=0;i<24;i++){double a=i*Math.PI*2/24,b=(i+1)*Math.PI*2/24;Color straw=Shade(Straw,.72f+.28f*(float)((Math.Cos(a)+1)*.5));AP(g,straw,A(.44f+(float)Math.Cos(a)*.39f,.45f+(float)Math.Sin(a)*.39f,.45f),A(.44f+(float)Math.Cos(b)*.39f,.45f+(float)Math.Sin(b)*.39f,.45f),A(.43f,.44f,1.03f));AL(g,Shade(straw,.75f),1,A(.44f+(float)Math.Cos(a)*.39f,.45f+(float)Math.Sin(a)*.39f,.45f),A(.43f,.44f,1.03f));}
   Door(g,.31f,.762f,.04f,.23f,.34f,true);Pot(g,.78f,.71f,.07f);Fence(g,.1f,.92f,.62f,false);
  }
  void AL(Graphics g,Color c,float width,PointF p,PointF q) { using(Pen pen=new Pen(c,width))g.DrawLine(pen,p,q); }
  void Hearth(Graphics g,int age) {
   Disk(g,.5f,.5f,.4f,.01f,Color.FromArgb(119,109,82));
   for(int i=0;i<12;i++){double a=i*Math.PI*2/12;Cylinder(g,.5f+(float)Math.Cos(a)*.31f,.5f+(float)Math.Sin(a)*.31f,.064f,.01f,.085f,Shade(Stone,i%2==0?1.05f:.83f));}
   AL(g,Wood,7,.32f,.37f,.05f,.67f,.62f,.07f);AL(g,Timber,6,.3f,.64f,.07f,.65f,.38f,.09f);
   for(int i=0;i<3;i++){float x=.38f+i*.095f;AP(g,Color.FromArgb(218,97+i*24,34),A(x,.53f,.08f),A(x+.15f,.54f,.08f),A(x+.085f,.5f,.53f+(i%2)*.16f),A(x+.04f,.53f,.31f));}
   AP(g,Color.FromArgb(250,210,98),A(.46f,.56f,.1f),A(.58f,.56f,.1f),A(.52f,.53f,.4f));
   AL(g,Timber,2.7f,.16f,.35f,0,.5f,.5f,.93f);AL(g,Timber,2.7f,.84f,.35f,0,.5f,.5f,.93f);AL(g,Timber,2.7f,.5f,.86f,0,.5f,.5f,.93f);
   AL(g,Wood,1.3f,.5f,.5f,.93f,.5f,.5f,.53f);Cylinder(g,.5f,.5f,.13f,.38f,.16f,Color.FromArgb(64,66,58));
  }
  void EarlyBuilding(Graphics g,int kind,int age,int variant) {
   if(kind==5&&age==0){Hearth(g,age);return;}
   if(kind==4&&age==0){
    Disk(g,.5f,.5f,.43f,.01f,Color.FromArgb(149,136,103));
    for(int i=0;i<8;i++){double a=i*Math.PI*2/8;Cylinder(g,.5f+(float)Math.Cos(a)*.35f,.5f+(float)Math.Sin(a)*.35f,.07f,.02f,.14f,Stone);}
    Prism(g,.36f,.35f,.25f,.24f,.01f,.2f,Stone);AL(g,Timber,3,.1f,.2f,0,.1f,.2f,.95f);AL(g,Timber,2,.03f,.2f,.8f,.19f,.2f,.8f);return;
   }
   if(kind==0||kind==6){if(age==0)DomeHut(g,.09f,.09f,.37f,.83f,variant);else if(age==1)RoundHouse(g,variant);else Cottage(g,kind,age,variant);return;}
   if(kind==5&&age==1){
    Fence(g,.07f,.08f,.79f,false);Fence(g,.07f,.08f,.79f,true);Cylinder(g,.5f,.5f,.23f,.04f,.18f,Stone);
    AL(g,Wood,3,.5f,.5f,.24f,.91f,.5f,.24f);AL(g,Timber,2.5f,.5f,.5f,0,.5f,.5f,.54f);Crate(g,.15f,.7f,.14f);Barrel(g,.82f,.73f,.085f);return;
   }
   if(kind==5){Cottage(g,2,2,variant);Chimney(g,.6f,.13f,.35f,.78f,false);return;}
   if(age==0){
    AL(g,Wood,3,.13f,.16f,0,.13f,.16f,.72f);AL(g,Wood,3,.84f,.16f,0,.84f,.16f,.72f);
    MaterialFace(g,Color.FromArgb(167,134,86),71,A(.07f,.13f,.83f),A(.91f,.13f,.83f),A(.91f,.75f,.64f),A(.07f,.75f,.64f));
    AL(g,Wood,3,.1f,.75f,0,.1f,.75f,.66f);AL(g,Wood,3,.88f,.75f,0,.88f,.75f,.66f);
    for(int p=0;p<4;p++)AL(g,Color.FromArgb(119,89,56),1,.12f+p*.23f,.13f,.832f,.12f+p*.23f,.75f,.642f);
    if(kind==1){Prism(g,.22f,.58f,.51f,.19f,.02f,.23f,Timber);Pot(g,.32f,.62f,.07f);Pot(g,.58f,.63f,.06f);Barrel(g,.86f,.78f,.07f);}
    else{Cylinder(g,.53f,.6f,.16f,0,.19f,Stone);AL(g,Stone,5,.35f,.61f,.25f,.59f,.6f,.29f);Crate(g,.85f,.6f,.13f);}
    return;
   }
   if(kind==1&&age>=2){MarketHall(g,age,variant);return;}
   if(kind==2&&age>=2){Smithy(g,age);return;}
   Cottage(g,kind,age,variant);
   if(kind==1){Canopy(g,.14f,.66f,.58f,.26f,.5f,Color.FromArgb(154,98,62));Crate(g,.8f,.74f,.13f);}
   if(kind==2){Pot(g,.82f,.83f,.085f);Pot(g,.68f,.89f,.065f);}
  }
  void MarketHall(Graphics g,int age,int variant) {
   Color plaster=age==4?Cream:Color.FromArgb(200,179,134),roof=age==2?Straw:age==3?TileRed:Slate;
   Prism(g,.06f,.06f,.86f,.87f,.01f,.1f,Stone);
   Prism(g,.15f,.12f,.67f,.41f,.11f,.64f,plaster);
   for(int i=0;i<4;i++){float x=.12f+i*.235f;Prism(g,x,.76f,.045f,.045f,.11f,.63f,Timber);}
   PitchedRoof(g,.1f,.09f,.78f,.73f,.75f,.47f,roof,age==2);
   for(int i=0;i<3;i++){
    float x=.15f+i*.23f;Prism(g,x,.7f,.19f,.16f,.11f,.22f,Timber);
    for(int j=0;j<3;j++){Color produce=i==0?Color.FromArgb(155,77,45):i==1?Color.FromArgb(164,157,70):Color.FromArgb(196,162,97);Cylinder(g,x+.035f+j*.055f,.79f,.028f,.33f,.04f,produce);}
   }
   Canopy(g,.12f,.59f,.76f,.31f,.67f,age==3?Color.FromArgb(146,69,58):Color.FromArgb(100,126,115));
   Barrel(g,.9f,.67f,.065f);Crate(g,.07f,.86f,.105f);
  }
  void Smithy(Graphics g,int age) {
   Color masonry=age<=3?Color.FromArgb(165,151,120):Color.FromArgb(151,140,118);
   Prism(g,.07f,.07f,.84f,.84f,.01f,.11f,Stone);
   Prism(g,.11f,.11f,.66f,.49f,.12f,.5f,masonry);Stonework(g,.11f,.11f,.66f,.49f,.12f,.5f,masonry,false);
   PitchedRoof(g,.09f,.08f,.7f,.55f,.64f,.34f,age==2?Straw:TileRed,age==2);
   Chimney(g,.55f,.18f,.21f,1.1f,age>=4);
   Door(g,.21f,.605f,.12f,.24f,.38f,true);
   // Open working yard, glowing furnace and a recognisable anvil silhouette.
   Prism(g,.54f,.64f,.23f,.2f,.12f,.22f,Stone);FrontPanel(g,.59f,.845f,.16f,.13f,.12f,Color.FromArgb(103,45,24));
   FrontPanel(g,.62f,.849f,.18f,.055f,.07f,Color.FromArgb(244,147,47));
   Cylinder(g,.26f,.79f,.11f,.11f,.17f,Timber);Prism(g,.17f,.74f,.2f,.12f,.28f,.065f,Color.FromArgb(76,82,78));
   AP(g,Color.FromArgb(107,114,105),A(.15f,.74f,.345f),A(.4f,.74f,.345f),A(.47f,.8f,.345f),A(.4f,.86f,.345f),A(.15f,.86f,.345f));
   for(int i=0;i<4;i++)AL(g,Timber,4,.85f,.23f+i*.085f,.12f,.85f,.23f+i*.085f,.45f);Barrel(g,.86f,.8f,.06f);
  }
  void Cottage(Graphics g,int kind,int age,int variant) {
   float x=.13f,y=.13f,w=.68f,d=.62f,h=kind==6?1.18f:kind==4?.88f:.66f;Color wall=age<=2?Color.FromArgb(192,165,120):age==4?Cream:Color.FromArgb(198,178,142);
   Color roof=age<=2?Straw:age==4?(variant%2==0?TileRed:Slate):Slate;
   Prism(g,x-.025f,y-.025f,w+.05f,d+.05f,.015f,.12f,Stone);Stonework(g,x-.025f,y-.025f,w+.05f,d+.05f,.015f,.12f,Stone,false);
   Prism(g,x,y,w,d,.12f,h,wall);float top=h+.12f;
   if(age==4){
    for(int face=0;face<2;face++)for(int p=0;p<4;p++){float f=p/3f;AL(g,Wood,3,face==0?x+w*f:x+w,face==0?y+d:y+d*f,.12f,face==0?x+w*f:x+w,face==0?y+d:y+d*f,top);}
    for(int floor=0;floor<=(kind==6?2:1);floor++){float zz=.15f+floor*(h-.06f)/(kind==6?2:1);AL(g,Wood,3,x,y+d,zz,x+w,y+d,zz);AL(g,Wood,3,x+w,y,zz,x+w,y+d,zz);}
    AL(g,Wood,2.2f,x+.02f,y+d,.18f,x+w*.47f,y+d,top-.03f);AL(g,Wood,2.2f,x+w*.53f,y+d,top-.03f,x+w-.02f,y+d,.18f);
   }else if(age>=5)Stonework(g,x,y,w,d,.12f,h,wall,false);
   PitchedRoof(g,x,y,w,d,top,age<=2?.48f:.52f,roof,age<=2);
   Door(g,x+.27f,y+d+.015f,.12f,.17f,.37f,age>=3);
   WindowArt(g,x+.06f,y+d,.43f,.14f,.17f,false,false);WindowArt(g,x+w,y+.17f,.4f,.17f,.19f,true,false);
   if(kind==6)for(int i=0;i<3;i++)WindowArt(g,x+.055f+i*.22f,y+d,.88f,.13f,.2f,false,false);
   if(age>=4)Chimney(g,x+.4f,y+.12f,top+.1f,.52f,true);
   if(kind==2){Chimney(g,.57f,.17f,top,.62f,age>=4);Prism(g,.77f,.49f,.16f,.2f,.02f,.17f,Stone);Crate(g,.77f,.77f,.14f);}
   if(kind==4){Prism(g,.43f,.25f,.18f,.2f,top,.65f,wall);PitchedRoof(g,.43f,.25f,.18f,.2f,top+.65f,.21f,roof,false);WindowArt(g,.47f,.45f,top+.31f,.08f,.18f,false,false);}
   if(kind==1)Canopy(g,.16f,.65f,.55f,.28f,.54f,Color.FromArgb(126,60,53));
   if(kind==0){Barrel(g,.88f,.67f,.066f);Fence(g,.07f,.92f,.3f,false);}
  }
  void ClassicalBuilding(Graphics g,int kind) {
   Color plaster=Color.FromArgb(222,207,171);float h=kind==6?1.38f:kind==4?.95f:.66f;
   Prism(g,.08f,.08f,.82f,.78f,.01f,.12f,Stone);Stonework(g,.08f,.08f,.82f,.78f,.01f,.12f,Stone,false);
   Prism(g,.16f,.12f,.64f,.58f,.13f,h,plaster);Stonework(g,.16f,.12f,.64f,.58f,.13f,.2f,plaster,false);
   PitchedRoof(g,.14f,.1f,.68f,.62f,.13f+h,.29f,TileRed,false);
   if(kind==4){
    Prism(g,.07f,.69f,.84f,.23f,.12f,.07f,plaster);
    for(int i=0;i<5;i++){float x=.13f+i*.16f;Cylinder(g,x,.8f,.035f,.19f,.69f,plaster);Prism(g,x-.045f,.75f,.09f,.1f,.84f,.065f,plaster);}
    Prism(g,.07f,.7f,.84f,.22f,.9f,.1f,plaster);AP(g,plaster,A(.04f,.94f,1),A(.94f,.94f,1),A(.49f,.94f,1.4f));
    AP(g,Shade(plaster,.8f),A(.17f,.945f,1.05f),A(.81f,.945f,1.05f),A(.49f,.945f,1.32f));AL(g,TileRed,3,.04f,.94f,1,.49f,.94f,1.4f);AL(g,TileRed,3,.49f,.94f,1.4f,.94f,.94f,1);return;
   }
   Door(g,.4f,.705f,.13f,.18f,.43f,true);
   for(int i=0;i<2;i++){WindowArt(g,.21f+i*.4f,.7f,.49f,.1f,.15f,false,false);WindowArt(g,.8f,.22f+i*.24f,.43f,.12f,.18f,true,false);}
   if(kind==6)for(int row=0;row<2;row++)for(int i=0;i<3;i++)WindowArt(g,.2f+i*.2f,.7f,.78f+row*.31f,.11f,.19f,false,false);
   else if(kind==1){Canopy(g,.16f,.67f,.59f,.25f,.55f,Color.FromArgb(133,61,54));Pot(g,.83f,.77f,.07f);}
   else if(kind==2){Chimney(g,.6f,.18f,h+.14f,.48f,false);Crate(g,.79f,.78f,.13f);}
   else {for(int i=0;i<3;i++){Cylinder(g,.18f+i*.21f,.83f,.025f,.13f,.42f,plaster);}Prism(g,.13f,.76f,.55f,.15f,.55f,.07f,plaster);}
  }
  void Mill(Graphics g,int age) {
   Color masonry=Color.FromArgb(193,179,145);
   if(age==4){
    Cylinder(g,.47f,.43f,.26f,.04f,1.28f,masonry);
    for(int row=0;row<7;row++)Disk(g,.47f,.43f,.265f,.12f+row*.17f,Shade(masonry,.82f));
    Cylinder(g,.47f,.43f,.245f,.14f,1.08f,masonry);
    for(int i=0;i<12;i++){double a=i*Math.PI*2/12,b=(i+1)*Math.PI*2/12;AP(g,Shade(Slate,.75f+i%3*.1f),A(.47f+(float)Math.Cos(a)*.34f,.43f+(float)Math.Sin(a)*.34f,1.3f),A(.47f+(float)Math.Cos(b)*.34f,.43f+(float)Math.Sin(b)*.34f,1.3f),A(.47f,.43f,1.86f));}
    Door(g,.36f,.69f,.06f,.19f,.35f,true);WindowArt(g,.35f,.69f,.75f,.12f,.19f,false,false);Barrel(g,.82f,.72f,.08f);return;
   }
   Cottage(g,0,age==3?3:5,0);
   // Vertical waterwheel, face visible on the sunlit side of the mill.
   PointF center=A(.88f,.5f,.43f);using(Pen p=new Pen(Wood,5))g.DrawEllipse(p,center.X-22,center.Y-33,44,66);
   for(int i=0;i<12;i++){double a=i*Math.PI*2/12;PointF end=new PointF(center.X+(float)Math.Cos(a)*22,center.Y+(float)Math.Sin(a)*33);AL(g,Timber,2,center,end);using(Brush b=new SolidBrush(Shade(Timber,1.15f)))g.FillRectangle(b,end.X-3,end.Y-3,6,6);}
   Prism(g,.82f,.12f,.13f,.78f,.01f,.04f,Color.FromArgb(90,135,142));
  }
  void IndustrialBuilding(Graphics g,int kind,int age,int variant) {
   bool glass=age==7;Color wall=glass?Color.FromArgb(193,203,197):Color.FromArgb(171,112,78);float x=.11f,y=.12f,w=.76f,d=.66f;
   float h=kind==6?2.04f:kind==4?1.25f:kind==2?.9f:kind==1?1.05f:.77f;
   Prism(g,.07f,.08f,.84f,.77f,.015f,.13f,Stone);Prism(g,x,y,w,d,.14f,h,wall);
   if(!glass)Stonework(g,x,y,w,d,.14f,h,wall,true);
   int floors=kind==6?5:kind==4?3:kind==1?2:2;
   for(int floor=0;floor<floors;floor++){float z=.23f+floor*(h-.15f)/floors;for(int col=0;col<3;col++){WindowArt(g,x+.055f+col*.24f,y+d,z,.13f,Math.Min(.22f,h/floors*.6f),false,glass);WindowArt(g,x+w,y+.055f+col*.2f,z,.12f,Math.Min(.22f,h/floors*.6f),true,glass);}if(glass)Prism(g,x-.015f,y-.015f,w+.03f,d+.03f,z+.27f,.045f,Color.FromArgb(150,164,158));}
   Door(g,x+.29f,y+d+.01f,.14f,.18f,.33f,!glass);
   if(glass){
    Prism(g,x-.035f,y-.035f,w+.07f,d+.07f,h+.14f,.07f,Color.FromArgb(213,216,199));Prism(g,x+.14f,y+.1f,.31f,.25f,h+.21f,.16f,Color.FromArgb(126,144,145));
    for(int i=0;i<4;i++)AL(g,Color.FromArgb(82,103,105),1,x+.17f,y+.12f+i*.045f,h+.38f,x+.4f,y+.12f+i*.045f,h+.38f);
    if(kind==6){for(int f=0;f<4;f++){float z=.45f+f*.39f;Prism(g,x+.05f,y+d,.38f,.1f,z,.04f,wall);FrontPanel(g,x+.05f,y+d+.1f,z+.04f,.38f,.1f,Color.FromArgb(113,164,177));}}
   } else if(kind==2||kind==5){
    for(int i=0;i<3;i++)PitchedRoof(g,x,y+i*d/3,w,d/3,h+.14f,.22f,Slate,false);
    Chimney(g,x+.5f,y+.07f,.3f,1.64f,true);Chimney(g,x+.65f,y+.28f,.3f,1.34f,true);Crate(g,.11f,.91f,.14f);Barrel(g,.84f,.87f,.07f);
   }else {PitchedRoof(g,x,y,w,d,h+.14f,.32f,Slate,false);Chimney(g,x+.47f,y+.14f,h+.28f,.34f,true);}
   if(kind==1)Canopy(g,.14f,.76f,.65f,.17f,.62f,glass?Color.FromArgb(73,114,120):Color.FromArgb(112,61,52));
   if(kind==4){Prism(g,.35f,.33f,.23f,.24f,h+.17f,.43f,wall);PitchedRoof(g,.35f,.33f,.23f,.24f,h+.6f,.27f,Slate,false);}
  }
  void Garden(Graphics g,int age) {
   AP(g,Color.FromArgb(98,127,73),A(.04f,.04f,.02f),A(.96f,.04f,.02f),A(.96f,.96f,.02f),A(.04f,.96f,.02f));
   AP(g,Color.FromArgb(187,170,127),A(.39f,.05f,.025f),A(.59f,.05f,.025f),A(.59f,.96f,.025f),A(.39f,.96f,.025f));
   if(age>=3){Cylinder(g,.5f,.5f,.19f,.03f,.1f,Stone);Disk(g,.5f,.5f,.145f,.135f,Color.FromArgb(102,151,151));Cylinder(g,.5f,.5f,.035f,.14f,.25f,Stone);Disk(g,.5f,.5f,.095f,.39f,Stone);}
   // Broadleaf trees with distinct clumps, instead of a repeated triangle icon.
   ArtTree(g,.2f,.24f,.87f);ArtTree(g,.78f,.37f,1.05f);
   if(age>=3){Prism(g,.08f,.78f,.25f,.1f,.12f,.05f,Timber);AL(g,Wood,2,.1f,.79f,.02f,.1f,.79f,.18f);AL(g,Wood,2,.3f,.79f,.02f,.3f,.79f,.18f);}
   else Fence(g,.07f,.95f,.8f,false);
  }
  void ArtTree(Graphics g,float x,float y,float h) {
   AL(g,Wood,4,x,y,0,x,y,h*.73f);AL(g,Wood,2,x,y,h*.45f,x+.15f,y,h*.75f);
   PointF p=A(x,y,h*.85f);Color[] foliage={Color.FromArgb(66,96,56),Color.FromArgb(91,121,66),Color.FromArgb(116,139,76)};
   for(int i=0;i<9;i++){float xx=p.X+(float)Math.Cos(i*2.4)*15,yy=p.Y+(float)Math.Sin(i*2.4)*11-i*.5f;using(Brush b=new SolidBrush(foliage[i%3]))g.FillEllipse(b,xx-12,yy-10,25,23);}
   if(shadowRecorder!=null){PointF center=A(x+SunCastX*h*.8f,y+SunCastY*h*.8f,0);using(Brush ink=new SolidBrush(Color.White))shadowRecorder.FillEllipse(ink,center.X-27,center.Y-14,54,28);}
  }
  void Solar(Graphics g) {Prism(g,.06f,.07f,.88f,.83f,0,.055f,Stone);for(int row=0;row<2;row++)for(int col=0;col<2;col++){float x=.12f+col*.4f,y=.12f+row*.39f;AL(g,Stone,2,x+.1f,y+.1f,.02f,x+.1f,y+.1f,.42f);PointF[] p={A(x,y,.44f),A(x+.34f,y,.44f),A(x+.34f,y+.3f,.2f),A(x,y+.3f,.2f)};AP(g,Color.FromArgb(39,71,95),p);AO(g,Color.FromArgb(180,192,188),1.4f,p);for(int i=1;i<4;i++)AL(g,Color.FromArgb(100,139,157),.7f,x+i*.085f,y,.44f,x+i*.085f,y+.3f,.2f);for(int i=1;i<4;i++)AL(g,Color.FromArgb(100,139,157),.7f,x,y+i*.075f,.44f-i*.06f,x+.34f,y+i*.075f,.44f-i*.06f);}}
  Bitmap GetBuildingSprite(int age,int kind,int variant) {
   int key=age*100+kind*10+variant;Bitmap bitmap;if(buildingSprites.TryGetValue(key,out bitmap))return bitmap;
   bitmap=new Bitmap(256,352,PixelFormat.Format32bppPArgb);
   Bitmap shadow=new Bitmap(ShadowWidth,ShadowHeight,PixelFormat.Format32bppPArgb);
   try {using(Graphics mask=Graphics.FromImage(shadow))using(Graphics g=Graphics.FromImage(bitmap)){
    g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Color.Transparent);
    // Packed-earth base, foundation stones and contact shadow tie the building to its plot.
    Disk(g,.5f,.5f,.53f,.005f,Color.FromArgb(84,129,112,76));
    mask.CompositingMode=CompositingMode.SourceCopy;mask.TranslateTransform(ShadowOx-ArtOx,ShadowOy-ArtOy);shadowRecorder=mask;shadowVertices.Clear();shadowTallest=0;
    if(kind==3)Garden(g,age);
    else if(kind==5&&age==7)Solar(g);
    else if(kind==5&&age>=3&&age<=5)Mill(g,age);
    else if(age<=2)EarlyBuilding(g,kind,age,variant);
    else if(age==3&&kind==1)MarketHall(g,age,variant);
    else if(age==3&&kind==2)Smithy(g,age);
    else if(age==3)ClassicalBuilding(g,kind);
    else if(age<=5&&kind==1)MarketHall(g,age,variant);
    else if(age<=5&&kind==2)Smithy(g,age);
    else if(age<=5)Cottage(g,kind,age,variant);
    else IndustrialBuilding(g,kind,age,variant);
   }}catch{shadow.Dispose();bitmap.Dispose();throw;}finally{shadowRecorder=null;shadowVertices.Clear();}
   SoftenShadow(shadow,Math.Min(8,2+(int)(shadowTallest*2)));buildingShadows.Add(key,shadow);
   buildingSprites.Add(key,bitmap);return bitmap;
  }
  // Project the actual model's faces onto z=0 along one shared sunlight vector.
  // Union first, then soften once: adjacent faces must not darken each other.
  static void SoftenShadow(Bitmap image,int radius) {
   BitmapData data=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
   try {int w=image.Width,h=image.Height,stride=data.Stride;byte[] pixels=new byte[stride*h];Marshal.Copy(data.Scan0,pixels,0,pixels.Length);int[] horizontal=new int[w*h];int size=radius*2+1;
    for(int y=0;y<h;y++){int sum=0;for(int x=0;x<radius;x++)sum+=pixels[y*stride+x*4+3];for(int x=0;x<w;x++){if(x+radius<w)sum+=pixels[y*stride+(x+radius)*4+3];if(x-radius-1>=0)sum-=pixels[y*stride+(x-radius-1)*4+3];horizontal[y*w+x]=sum/size;}}
    for(int x=0;x<w;x++){int sum=0;for(int y=0;y<radius;y++)sum+=horizontal[y*w+x];for(int y=0;y<h;y++){if(y+radius<h)sum+=horizontal[(y+radius)*w+x];if(y-radius-1>=0)sum-=horizontal[(y-radius-1)*w+x];int a=sum*80/(size*255),index=y*stride+x*4;pixels[index]=(byte)(62*a/255);pixels[index+1]=(byte)(45*a/255);pixels[index+2]=(byte)(33*a/255);pixels[index+3]=(byte)a;}}
    Marshal.Copy(pixels,0,data.Scan0,pixels.Length);
   }finally{image.UnlockBits(data);}
  }
  Bitmap GetBuildingShadow(int age,int kind,int variant){GetBuildingSprite(age,kind,variant);return buildingShadows[age*100+kind*10+variant];}
  RectangleF BuildingShadowRect(Building b){PointF p=Iso(b.X,b.Y,0);float r=Unit/ArtUnit;return new RectangleF(p.X-ShadowOx*r,p.Y-ShadowOy*r,ShadowWidth*r,ShadowHeight*r);}
  RectangleF PineShadowRect(float x,float y){PointF p=Iso(x,y,0);float r=Unit/ArtUnit;return new RectangleF(p.X-ShadowOx*r,p.Y-ShadowOy*r,ShadowWidth*r,ShadowHeight*r);}
  Bitmap GetPineShadow(float h){int key=(int)Math.Round(h*100);Bitmap image;if(pineShadows.TryGetValue(key,out image))return image;image=new Bitmap(ShadowWidth,ShadowHeight,PixelFormat.Format32bppPArgb);
   using(Graphics mask=Graphics.FromImage(image))using(Brush ink=new SolidBrush(Color.White)){
    Func<float,float,float,PointF> project=delegate(float x,float y,float z){return new PointF(ShadowOx+(x-y+(SunCastX-SunCastY)*z)*ArtUnit,ShadowOy+(x+y+(SunCastX+SunCastY)*z)*ArtUnit*.48f);};
    using(Pen trunk=new Pen(Color.White,3))mask.DrawLine(trunk,project(0,0,0),project(0,0,h));
    for(int tier=0;tier<8;tier++){float z=h*(.28f+tier*.085f),radius=.35f-tier*.034f;PointF tip=project(0,0,z+h*.26f);for(int i=0;i<12;i++){double a=i*Math.PI/6,b=(i+1)*Math.PI/6;mask.FillPolygon(ink,new PointF[]{project((float)Math.Cos(a)*radius,(float)Math.Sin(a)*radius,z),project((float)Math.Cos(b)*radius,(float)Math.Sin(b)*radius,z),tip});}}
   }SoftenShadow(image,4);pineShadows.Add(key,image);return image;
  }
  void DrawSceneShadows(Graphics g) {
   foreach(Building b in World.Data.Buildings){RectangleF rect=BuildingShadowRect(b);if(!MapRect.IntersectsWith(rect))continue;Bitmap shadow=GetBuildingShadow(World.Data.Age,b.Kind,(b.X*7+b.Y*11)%3);DrawRaster(g,shadow,rect,new Rectangle(0,0,shadow.Width,shadow.Height));}
   for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(NaturalTreeVisible(x,y)){RectangleF rect=PineShadowRect(x+.5f,y+.5f);if(!MapRect.IntersectsWith(rect))continue;Bitmap shade=GetPineShadow(1.2f+(x+y)%3*.2f);DrawRaster(g,shade,rect,new Rectangle(0,0,shade.Width,shade.Height));}
  }
  bool NaturalTreeVisible(int x,int y){return !World.Water(x,y)&&mapBuildings[x,y]==null&&!mapPaths[x,y]&&!(x==hoverX&&y==hoverY)&&((x*37+y*19)%13==0||x<3&&y%3==0);}
  void DrawBuilding(Graphics g,Building building) {
   int age=World.Data.Age,kind=building.Kind,variant=(building.X*7+building.Y*11)%3;float ratio=Unit/ArtUnit;PointF p=Iso(building.X,building.Y,0);
   RectangleF destination=new RectangleF(p.X-ArtOx*ratio,p.Y-ArtOy*ratio,256*ratio,352*ratio);RectangleF extent=destination;extent.Inflate(Unit*.9f,Unit*.6f);if(!MapRect.IntersectsWith(extent))return;
   if(inspected==building)Tile(g,building.X,building.Y,Color.FromArgb(200,199,169,103));
   Bitmap sprite=GetBuildingSprite(age,kind,variant);DrawRaster(g,sprite,destination,new Rectangle(0,0,sprite.Width,sprite.Height));
   // Only moving parts are redrawn each frame; the detailed masonry is cached.
   if(kind==5&&age==4){PointF hub=Iso(building.X+.47f,building.Y+.72f,1.19f);float r=Unit*.81f;for(int i=0;i<4;i++){double a=World.Data.Seconds*.45+i*Math.PI/2;PointF end=new PointF(hub.X+(float)Math.Cos(a)*r,hub.Y+(float)Math.Sin(a)*r);Stroke(g,Wood,Math.Max(1,Unit*.045f),hub.X,hub.Y,end.X,end.Y);PointF inner=new PointF(hub.X+(float)Math.Cos(a)*r*.36f,hub.Y+(float)Math.Sin(a)*r*.36f);float nx=-(float)Math.Sin(a)*Unit*.13f,ny=(float)Math.Cos(a)*Unit*.13f;Poly(g,Color.FromArgb(209,191,143),inner,new PointF(inner.X+nx,inner.Y+ny),new PointF(end.X+nx,end.Y+ny),end);}}
   if(kind==5&&age==0||kind==2&&age>=2&&age<=6||kind==5&&age==6){float z=age==0?.9f:age==6?2.1f:1.7f;for(int i=0;i<3;i++){float drift=(float)((World.Data.Seconds*.18+i*.23)%1);PointF s=Iso(building.X+.56f+drift*.2f,building.Y+.4f,z+drift*.6f);using(Brush b=new SolidBrush(Color.FromArgb((int)(35*(1-drift)),210,209,188)))g.FillEllipse(b,s.X-Unit*.1f,s.Y-Unit*.15f,Unit*(.22f+drift*.22f),Unit*(.18f+drift*.17f));}}
  }
  void DisposeBuildingArt() {foreach(Bitmap b in buildingSprites.Values)b.Dispose();buildingSprites.Clear();foreach(Bitmap b in buildingShadows.Values)b.Dispose();buildingShadows.Clear();foreach(Bitmap b in pineShadows.Values)b.Dispose();pineShadows.Clear();thumbnailBounds.Clear();}
  Building PickBuilding(PointF point) {
   List<Building> order=new List<Building>(World.Data.Buildings);order.Sort(delegate(Building a,Building b){int depth=(b.X+b.Y).CompareTo(a.X+a.Y);return depth==0?b.X.CompareTo(a.X):depth;});
   foreach(Building building in order){PointF p=Iso(building.X,building.Y,0);float ratio=Unit/ArtUnit;int x=(int)Math.Floor((point.X-p.X)/ratio+ArtOx),y=(int)Math.Floor((point.Y-p.Y)/ratio+ArtOy);
    if(x<0||x>=256||y<0||y>=352)continue;Bitmap sprite=GetBuildingSprite(World.Data.Age,building.Kind,(building.X*7+building.Y*11)%3);if(sprite.GetPixel(x,y).A>100)return building;
   }return null;
  }
  public void RenderArchitecture(Graphics g,bool allAges) {
   g.Clear(Color.FromArgb(24,34,36));g.SmoothingMode=SmoothingMode.AntiAlias;
   TextAt(g,"VERDÉLIA  /  ARCHITECTURE",30,22,27,Ink,true);TextAt(g,"Volumes, matières et silhouettes · rendu original du jeu",32,62,14,Muted,false);
   int[] ages=allAges?new int[]{0,1,2,3,4,5,6,7}:new int[]{0,4};
   for(int row=0;row<ages.Length;row++){int age=ages[row];float y=105+row*280;TextAt(g,Rules.Ages[age].Name.ToUpperInvariant(),30,y,15,Accent,true);
    for(int kind=0;kind<7;kind++){float x=30+kind*214;Fill(g,Color.FromArgb(34,47,47),new RectangleF(x,y+31,204,235));Bitmap sprite=GetBuildingSprite(age,kind,0);float ratio=.77f;g.DrawImage(sprite,new RectangleF(x+102-ArtOx*ratio,y+194-ArtOy*ratio,256*ratio,352*ratio));TextBox(g,Rules.Names[age,kind],new RectangleF(x+10,y+244,185,25),12,Ink,true);
     if(age==4&&kind==5){PointF hub=new PointF(x+102+(.47f-.72f)*ArtUnit*ratio,y+194+(.47f+.72f)*ArtUnit*.48f*ratio-1.19f*ArtUnit*ratio);for(int i=0;i<4;i++){double a=.4+i*Math.PI/2;float r=ArtUnit*.81f*ratio,nx=-(float)Math.Sin(a)*ArtUnit*.13f*ratio,ny=(float)Math.Cos(a)*ArtUnit*.13f*ratio;PointF p=new PointF(hub.X+(float)Math.Cos(a)*r,hub.Y+(float)Math.Sin(a)*r),q=new PointF(hub.X+(float)Math.Cos(a)*r*.36f,hub.Y+(float)Math.Sin(a)*r*.36f);Stroke(g,Wood,2,hub.X,hub.Y,p.X,p.Y);Poly(g,Cream,q,new PointF(q.X+nx,q.Y+ny),new PointF(p.X+nx,p.Y+ny),p);}}
    }
   }
  }
 }
}
