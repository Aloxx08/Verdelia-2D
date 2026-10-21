using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Verdelia {
 public partial class GameWindow {
  readonly Building[,] mapBuildings=new Building[24,24];
  readonly bool[,] mapPaths=new bool[24,24];World indexedWorld;int mapSignature;
  Bitmap groundCache;int groundSignature,groundRevision;float groundZoom=-1,groundX,groundY,groundScale;bool groundGrid;
  readonly Dictionary<int,Bitmap> treeImages=new Dictionary<int,Bitmap>();float treeZoom=-1,treeScale;
  readonly List<AmbientActor>[] actorCells=new List<AmbientActor>[576];readonly List<int> activeActorCells=new List<int>();
  void PrepareMapState() {
   int hash=World.Data.Age;unchecked{foreach(Building b in World.Data.Buildings)hash=hash*31+b.Kind*600+b.X*24+b.Y;}
   if(indexedWorld!=World||hash!=mapSignature) {
    indexedWorld=World;mapSignature=hash;Array.Clear(mapBuildings,0,mapBuildings.Length);Array.Clear(mapPaths,0,mapPaths.Length);
    foreach(Building b in World.Data.Buildings)mapBuildings[b.X,b.Y]=b;
    foreach(Building b in World.Data.Buildings)for(int d=-1;d<=1;d++){int x=b.X+d,y=b.Y+1;if(x>=0&&x<24&&y<24&&!World.Water(x,y)&&mapBuildings[x,y]==null)mapPaths[x,y]=true;}
    groundZoom=-1;
   }
   foreach(int index in activeActorCells)actorCells[index].Clear();activeActorCells.Clear();
   foreach(AmbientActor actor in ambient.Actors){int index=(int)actor.X*24+(int)actor.Y;if(index<0||index>=576)continue;if(actorCells[index]==null)actorCells[index]=new List<AmbientActor>();if(actorCells[index].Count==0)activeActorCells.Add(index);actorCells[index].Add(actor);}
  }
  void DrawGroundCached(Graphics g) {
   PrepareGroundCache();DrawDeviceImage(g,groundCache,MapRect.X,MapRect.Y);
  }
  void PrepareGroundCache() {
   int width=Math.Max(1,(int)Math.Ceiling(MapRect.Width*scale)),height=Math.Max(1,(int)Math.Ceiling(MapRect.Height*scale));
   if(groundCache==null||groundCache.Width!=width||groundCache.Height!=height){if(groundCache!=null){ForgetGpuBitmap(groundCache);groundCache.Dispose();}groundCache=new Bitmap(width,height,PixelFormat.Format32bppPArgb);groundZoom=-1;}
   if(groundZoom!=zoom||groundX!=panX||groundY!=panY||groundScale!=scale||groundSignature!=mapSignature||groundGrid!=(selected>=0)) {
    using(Graphics prepare=Graphics.FromImage(groundCache)) {
     prepare.ScaleTransform(scale,scale);prepare.TranslateTransform(-MapRect.X,-MapRect.Y);prepare.SmoothingMode=SmoothingMode.AntiAlias;DrawGroundGeometry(prepare);
    }
    groundZoom=zoom;groundX=panX;groundY=panY;groundScale=scale;groundSignature=mapSignature;groundGrid=selected>=0;groundRevision++;
   }
  }
  void DrawGroundGeometry(Graphics g) {
   using(LinearGradientBrush bg=new LinearGradientBrush(MapRect,Color.FromArgb(108,139,127),Color.FromArgb(192,196,157),90))g.FillRectangle(bg,MapRect);
   Poly(g,Color.FromArgb(117,145,128),new PointF(MapRect.Left,370),new PointF(130,240),new PointF(290,330),new PointF(455,223),new PointF(640,345),new PointF(815,245),new PointF(MapRect.Right,353),new PointF(MapRect.Right,MapRect.Bottom),new PointF(MapRect.Left,MapRect.Bottom));
   PointF a=Iso(0,24,0),b=Iso(24,24,0),c=Iso(24,0,0);
   Poly(g,Color.FromArgb(103,111,77),a,b,new PointF(b.X,b.Y+20*zoom),new PointF(a.X,a.Y+20*zoom));
   Poly(g,Color.FromArgb(83,100,77),b,c,new PointF(c.X,c.Y+20*zoom),new PointF(b.X,b.Y+20*zoom));
   g.SmoothingMode=SmoothingMode.None;
   for(int sum=0;sum<47;sum++)for(int x=0;x<24;x++){int y=sum-x;if(y<0||y>=24)continue;bool water=World.Water(x,y);int noise=(x*29+y*17)%5;
    Tile(g,x,y,water?Color.FromArgb(88+noise,137+noise,145+noise):Color.FromArgb(147+noise,160+noise,122+noise));
    if(water&&(x*3+y)%4==0){PointF p=Iso(x+.25f,y+.35f,0);Stroke(g,Color.FromArgb(75,189,208,202),1,p.X-Unit*.2f,p.Y,p.X+Unit*.2f,p.Y);}
   }
   g.SmoothingMode=SmoothingMode.AntiAlias;
   if(selected>=0)using(Pen grid=new Pen(Color.FromArgb(33,37,52,37),.7f))for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(!World.Water(x,y))g.DrawPolygon(grid,new PointF[]{Iso(x,y,0),Iso(x+1,y,0),Iso(x+1,y+1,0),Iso(x,y+1,0)});
   for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(mapPaths[x,y])Tile(g,x,y,Color.FromArgb(188,177,137));
  }
  void Tree(Graphics g,float x,float y,float height,int seed) {
   RectangleF rect;Bitmap image=PrepareTree(x,y,height,seed,out rect);if(image!=null)DrawDeviceImage(g,image,rect.X,rect.Y);
  }
  Bitmap PrepareTree(float x,float y,float height,int seed,out RectangleF rect) {
   PointF p=Iso(x,y,0);rect=new RectangleF(p.X-Unit*.6f,p.Y-(height+.35f)*Unit,Unit*1.4f,(height+.65f)*Unit);if(!MapRect.IntersectsWith(rect))return null;
   if(treeZoom!=zoom||treeScale!=scale){foreach(Bitmap old in treeImages.Values){ForgetGpuBitmap(old);old.Dispose();}treeImages.Clear();treeZoom=zoom;treeScale=scale;}
   int key=(int)Math.Round(height*100)*2+seed%2;Bitmap image;
   if(!treeImages.TryGetValue(key,out image)) {
    image=new Bitmap(Math.Max(1,(int)Math.Ceiling(rect.Width*scale)),Math.Max(1,(int)Math.Ceiling(rect.Height*scale)),PixelFormat.Format32bppPArgb);
    using(Graphics prepare=Graphics.FromImage(image)){prepare.SmoothingMode=SmoothingMode.AntiAlias;prepare.ScaleTransform(scale,scale);prepare.TranslateTransform(-rect.X,-rect.Y);TreeGeometry(prepare,x,y,height,seed);}
    treeImages.Add(key,image);
   }
   return image;
  }
  void DisposeMapCache(){if(groundCache!=null){groundCache.Dispose();groundCache=null;}foreach(Bitmap tree in treeImages.Values)tree.Dispose();treeImages.Clear();}
 }
}
