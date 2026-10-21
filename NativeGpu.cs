using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Verdelia {
 // Windows OpenGL compatibility context: real texture composition, not a CPU-frame upload.
 // https://learn.microsoft.com/windows/win32/opengl/rendering-contexts
 public sealed class NativeGpu : IDisposable {
  [StructLayout(LayoutKind.Sequential)] struct PixelDescriptor {
   public ushort Size,Version;public uint Flags;public byte Type,ColorBits,RedBits,RedShift,GreenBits,GreenShift,BlueBits,BlueShift,AlphaBits,AlphaShift,AccumBits,AccumRed,AccumGreen,AccumBlue,AccumAlpha,DepthBits,StencilBits,AuxBuffers,LayerType,Reserved;public uint LayerMask,VisibleMask,DamageMask;
  }
  [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr window);
  [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr window,IntPtr dc);
  [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr dc,ref PixelDescriptor descriptor);
  [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr dc,int format,ref PixelDescriptor descriptor);
  [DllImport("gdi32.dll")] static extern int DescribePixelFormat(IntPtr dc,int format,uint size,ref PixelDescriptor descriptor);
  [DllImport("gdi32.dll")] static extern bool SwapBuffers(IntPtr dc);
  [DllImport("opengl32.dll")] static extern IntPtr wglCreateContext(IntPtr dc);
  [DllImport("opengl32.dll")] static extern bool wglMakeCurrent(IntPtr dc,IntPtr context);
  [DllImport("opengl32.dll")] static extern bool wglDeleteContext(IntPtr context);
  [DllImport("opengl32.dll")] static extern IntPtr glGetString(uint name);
  [DllImport("opengl32.dll")] static extern void glGetIntegerv(uint name,out int value);
  [DllImport("opengl32.dll")] static extern void glViewport(int x,int y,int width,int height);
  [DllImport("opengl32.dll")] static extern void glMatrixMode(uint mode);
  [DllImport("opengl32.dll")] static extern void glLoadIdentity();
  [DllImport("opengl32.dll")] static extern void glOrtho(double left,double right,double bottom,double top,double near,double far);
  [DllImport("opengl32.dll")] static extern void glTranslatef(float x,float y,float z);
  [DllImport("opengl32.dll")] static extern void glScalef(float x,float y,float z);
  [DllImport("opengl32.dll")] static extern void glClearColor(float r,float g,float b,float a);
  [DllImport("opengl32.dll")] static extern void glClear(uint mask);
  [DllImport("opengl32.dll")] static extern void glEnable(uint mode);
  [DllImport("opengl32.dll")] static extern void glDisable(uint mode);
  [DllImport("opengl32.dll")] static extern void glBlendFunc(uint source,uint destination);
  [DllImport("opengl32.dll")] static extern void glScissor(int x,int y,int width,int height);
  [DllImport("opengl32.dll")] static extern void glColor4f(float r,float g,float b,float a);
  [DllImport("opengl32.dll")] static extern void glBegin(uint mode);
  [DllImport("opengl32.dll")] static extern void glEnd();
  [DllImport("opengl32.dll")] static extern void glVertex2f(float x,float y);
  [DllImport("opengl32.dll")] static extern void glTexCoord2f(float x,float y);
  [DllImport("opengl32.dll")] static extern void glLineWidth(float width);
  [DllImport("opengl32.dll")] static extern void glGenTextures(int count,out uint texture);
  [DllImport("opengl32.dll")] static extern void glDeleteTextures(int count,ref uint texture);
  [DllImport("opengl32.dll")] static extern void glBindTexture(uint target,uint texture);
  [DllImport("opengl32.dll")] static extern void glTexParameteri(uint target,uint name,int value);
  [DllImport("opengl32.dll")] static extern void glTexImage2D(uint target,int level,int internalFormat,int width,int height,int border,uint format,uint type,IntPtr pixels);
  [DllImport("opengl32.dll")] static extern void glTexSubImage2D(uint target,int level,int x,int y,int width,int height,uint format,uint type,IntPtr pixels);
  [DllImport("opengl32.dll")] static extern void glPixelStorei(uint name,int value);
  [DllImport("opengl32.dll")] static extern IntPtr wglGetProcAddress(string name);
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SwapInterval(int interval);
  [DllImport("opengl32.dll")] static extern void glReadPixels(int x,int y,int width,int height,uint format,uint type,IntPtr pixels);
  [DllImport("opengl32.dll")] static extern void glFinish();
  [DllImport("opengl32.dll")] static extern uint glGenLists(int count);
  [DllImport("opengl32.dll")] static extern void glNewList(uint list,uint mode);
  [DllImport("opengl32.dll")] static extern void glEndList();
  [DllImport("opengl32.dll")] static extern void glCallList(uint list);
  [DllImport("opengl32.dll")] static extern void glDeleteLists(uint list,int count);
  [DllImport("opengl32.dll")] static extern void glPushMatrix();
  [DllImport("opengl32.dll")] static extern void glPopMatrix();
  [DllImport("opengl32.dll")] static extern uint glGetError();
  sealed class Texture {public uint Id;public int Revision=int.MinValue,Width,Height;public long Bytes,Last;}
  readonly IntPtr window;IntPtr dc,context;readonly Dictionary<Bitmap,Texture> textures=new Dictionary<Bitmap,Texture>();
  byte[] sourcePixels=new byte[0],uploadPixels=new byte[0];long textureBytes,frame;int frameHeight;float logicalScale,offsetX,offsetY;uint terrainList;string terrainKey;
  public int TerrainBuildCount {get;private set;}
  public bool DirectBgra {get;private set;}public bool ExactTextures {get;private set;}public long UploadedBytes {get;private set;}
  public string Renderer {get;private set;}public string Version {get;private set;}public bool Hardware {get;private set;}public int MaxTextureSize {get;private set;}
  public int WorkerCount {get;private set;}public long TextureBytes {get{return textureBytes;}}
  public NativeGpu(IntPtr handle,bool allowSoftware) {
   window=handle;WorkerCount=Math.Max(1,Math.Min(8,Environment.ProcessorCount-1));
   try {
    dc=GetDC(window);if(dc==IntPtr.Zero)throw new InvalidOperationException("Contexte de fenêtre indisponible.");
    PixelDescriptor p=new PixelDescriptor();p.Size=(ushort)Marshal.SizeOf(typeof(PixelDescriptor));p.Version=1;p.Flags=0x4|0x20|0x1;p.ColorBits=32;p.AlphaBits=8;
    int format=ChoosePixelFormat(dc,ref p);if(format==0||!SetPixelFormat(dc,format,ref p))throw new InvalidOperationException("Format OpenGL indisponible.");
    DescribePixelFormat(dc,format,p.Size,ref p);context=wglCreateContext(dc);if(context==IntPtr.Zero||!wglMakeCurrent(dc,context))throw new InvalidOperationException("Création du contexte OpenGL impossible.");
    Renderer=Marshal.PtrToStringAnsi(glGetString(0x1F01))??"inconnu";Version=Marshal.PtrToStringAnsi(glGetString(0x1F02))??"inconnue";string lower=Renderer.ToLowerInvariant();Hardware=(p.Flags&0x40)==0&&!lower.Contains("gdi generic")&&!lower.Contains("llvmpipe")&&!lower.Contains("software");
    int limit;glGetIntegerv(0x0D33,out limit);MaxTextureSize=limit;if(!Hardware&&!allowSoftware)throw new InvalidOperationException("Pilote OpenGL logiciel : "+Renderer);
    string extensions=Marshal.PtrToStringAnsi(glGetString(0x1F03))??"";int major=0;int.TryParse(Version.Split('.')[0],out major);DirectBgra=major>=2||extensions.Contains("GL_EXT_bgra");ExactTextures=major>=2||extensions.Contains("GL_ARB_texture_non_power_of_two");
    IntPtr swap=wglGetProcAddress("wglSwapIntervalEXT");if(swap!=IntPtr.Zero&&swap.ToInt64()>3&&swap.ToInt64()!=-1)((SwapInterval)Marshal.GetDelegateForFunctionPointer(swap,typeof(SwapInterval)))(0);
    glEnable(0x0BE2);glBlendFunc(1,0x0303);glDisable(0x0B71);
   }catch{Dispose();throw;}
  }
  public void Begin(int width,int height,float scale,float x,float y) {
   if(!wglMakeCurrent(dc,context))throw new InvalidOperationException("Contexte graphique perdu.");frame++;frameHeight=height;logicalScale=scale;offsetX=x;offsetY=y;
   glViewport(0,0,width,height);glMatrixMode(0x1701);glLoadIdentity();glOrtho(0,width,height,0,-1,1);glMatrixMode(0x1700);glLoadIdentity();glTranslatef(x,y,0);glScalef(scale,scale,1);
   glDisable(0x0C11);glClearColor(18/255f,22/255f,25/255f,1);glClear(0x4000);
  }
  public void Clip(RectangleF rect){glEnable(0x0C11);int left=(int)Math.Floor(offsetX+rect.Left*logicalScale),top=(int)Math.Floor(offsetY+rect.Top*logicalScale);glScissor(left,frameHeight-(int)Math.Ceiling(offsetY+rect.Bottom*logicalScale),Math.Max(1,(int)Math.Ceiling(rect.Width*logicalScale)),Math.Max(1,(int)Math.Ceiling(rect.Height*logicalScale)));}
  public void Unclip(){glDisable(0x0C11);}
  static int PowerOfTwo(int value){int size=1;while(size<value)size*=2;return size;}
  Texture Upload(Bitmap bitmap,int revision) {
   Texture texture;if(!textures.TryGetValue(bitmap,out texture)){texture=new Texture();glGenTextures(1,out texture.Id);textures.Add(bitmap,texture);}texture.Last=frame;
   if(texture.Revision==revision)return texture;
   int width=ExactTextures?bitmap.Width:PowerOfTwo(bitmap.Width),height=ExactTextures?bitmap.Height:PowerOfTwo(bitmap.Height);if(width>MaxTextureSize||height>MaxTextureSize)throw new InvalidOperationException("Résolution supérieure à la limite de textures du pilote.");
   BitmapData data=bitmap.LockBits(new Rectangle(0,0,bitmap.Width,bitmap.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
   try {
    if(DirectBgra&&data.Stride>0){
     glBindTexture(0x0DE1,texture.Id);
     if(texture.Width!=width||texture.Height!=height){glTexParameteri(0x0DE1,0x2801,0x2601);glTexParameteri(0x0DE1,0x2800,0x2601);glTexParameteri(0x0DE1,0x2802,0x812F);glTexParameteri(0x0DE1,0x2803,0x812F);glTexImage2D(0x0DE1,0,0x8058,width,height,0,0x80E1,0x1401,IntPtr.Zero);}
     glPixelStorei(0x0CF2,data.Stride/4);try{glTexSubImage2D(0x0DE1,0,0,0,bitmap.Width,bitmap.Height,0x80E1,0x1401,data.Scan0);}finally{glPixelStorei(0x0CF2,0);}
     uint uploadError=glGetError();if(uploadError!=0)throw new InvalidOperationException("Erreur de texture OpenGL : "+uploadError);
     UploadedBytes+=(long)bitmap.Width*bitmap.Height*4;
    }else {
    int inputSize=Math.Abs(data.Stride)*data.Height,outputSize=checked(width*height*4);if(sourcePixels.Length<inputSize)sourcePixels=new byte[inputSize];if(uploadPixels.Length<outputSize)uploadPixels=new byte[outputSize];Array.Clear(uploadPixels,0,outputSize);
    if(data.Stride>0)Marshal.Copy(data.Scan0,sourcePixels,0,inputSize);else for(int row=0;row<data.Height;row++)Marshal.Copy(IntPtr.Add(data.Scan0,row*data.Stride),sourcePixels,row*Math.Abs(data.Stride),Math.Abs(data.Stride));
    int sourceWidth=bitmap.Width,sourceHeight=bitmap.Height,stride=Math.Abs(data.Stride);Action<int> convert=delegate(int row){int from=row*stride,to=row*width*4;for(int col=0;col<sourceWidth;col++){int a=from+col*4,b=to+col*4;uploadPixels[b]=sourcePixels[a+2];uploadPixels[b+1]=sourcePixels[a+1];uploadPixels[b+2]=sourcePixels[a];uploadPixels[b+3]=sourcePixels[a+3];}};
    if(sourceWidth*sourceHeight>=65536&&WorkerCount>1)Parallel.For(0,sourceHeight,new ParallelOptions{MaxDegreeOfParallelism=WorkerCount},convert);else for(int row=0;row<sourceHeight;row++)convert(row);
    GCHandle pin=GCHandle.Alloc(uploadPixels,GCHandleType.Pinned);try{glBindTexture(0x0DE1,texture.Id);glTexParameteri(0x0DE1,0x2801,0x2601);glTexParameteri(0x0DE1,0x2800,0x2601);glTexParameteri(0x0DE1,0x2802,0x2900);glTexParameteri(0x0DE1,0x2803,0x2900);glTexImage2D(0x0DE1,0,4,width,height,0,0x1908,0x1401,pin.AddrOfPinnedObject());uint error=glGetError();if(error!=0)throw new InvalidOperationException("Erreur de texture OpenGL : "+error);}finally{pin.Free();}
    UploadedBytes+=(long)bitmap.Width*bitmap.Height*4;
    }
    textureBytes-=texture.Bytes;texture.Width=width;texture.Height=height;texture.Bytes=(long)width*height*4;textureBytes+=texture.Bytes;texture.Revision=revision;
   }finally{bitmap.UnlockBits(data);}
   while(textureBytes>256*1024*1024&&textures.Count>1){Bitmap oldest=null;long last=long.MaxValue;foreach(KeyValuePair<Bitmap,Texture> item in textures)if(item.Key!=bitmap&&item.Value.Last<last){last=item.Value.Last;oldest=item.Key;}if(oldest==null)break;RemoveTexture(oldest);}
   return texture;
  }
  public void Image(Bitmap bitmap,RectangleF destination,int revision,bool flip=false) {
   Texture texture=Upload(bitmap,revision);float u=(float)bitmap.Width/texture.Width,v=(float)bitmap.Height/texture.Height;glEnable(0x0DE1);glBindTexture(0x0DE1,texture.Id);glColor4f(1,1,1,1);glBegin(7);
   glTexCoord2f(flip?u:0,0);glVertex2f(destination.Left,destination.Top);glTexCoord2f(flip?0:u,0);glVertex2f(destination.Right,destination.Top);glTexCoord2f(flip?0:u,v);glVertex2f(destination.Right,destination.Bottom);glTexCoord2f(flip?u:0,v);glVertex2f(destination.Left,destination.Bottom);glEnd();
  }
  public void UpdateRegions(Bitmap bitmap,int revision,params Rectangle[] regions) {
   Texture texture;if(!DirectBgra||!textures.TryGetValue(bitmap,out texture))return;
   glBindTexture(0x0DE1,texture.Id);
   foreach(Rectangle requested in regions){Rectangle rect=Rectangle.Intersect(requested,new Rectangle(0,0,bitmap.Width,bitmap.Height));if(rect.IsEmpty)continue;BitmapData data=bitmap.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{if(data.Stride<=0)return;glPixelStorei(0x0CF2,data.Stride/4);try{glTexSubImage2D(0x0DE1,0,rect.X,rect.Y,rect.Width,rect.Height,0x80E1,0x1401,data.Scan0);}finally{glPixelStorei(0x0CF2,0);}UploadedBytes+=(long)rect.Width*rect.Height*4;}finally{bitmap.UnlockBits(data);}}
   uint error=glGetError();if(error!=0)throw new InvalidOperationException("Erreur de mise a jour OpenGL : "+error);texture.Revision=revision;texture.Last=frame;
  }
  static void Colorize(Color color){float a=color.A/255f;glDisable(0x0DE1);glColor4f(color.R/255f*a,color.G/255f*a,color.B/255f*a,a);}
  public void Gradient(RectangleF rect,Color top,Color bottom){glDisable(0x0DE1);glBegin(7);float a=top.A/255f;glColor4f(top.R/255f*a,top.G/255f*a,top.B/255f*a,a);glVertex2f(rect.Left,rect.Top);glVertex2f(rect.Right,rect.Top);a=bottom.A/255f;glColor4f(bottom.R/255f*a,bottom.G/255f*a,bottom.B/255f*a,a);glVertex2f(rect.Right,rect.Bottom);glVertex2f(rect.Left,rect.Bottom);glEnd();}
  public void Terrain(string key,float x,float y,Action geometry) {
   if(terrainList==0){terrainList=glGenLists(1);if(terrainList==0)throw new InvalidOperationException("Cache de geometrie OpenGL indisponible.");}
   if(terrainKey!=key){glNewList(terrainList,0x1300);try{geometry();}finally{glEndList();}terrainKey=key;TerrainBuildCount++;}
   glPushMatrix();try{glTranslatef(x,y,0);glCallList(terrainList);}finally{glPopMatrix();}
  }
  public void Polygon(Color color,params PointF[] points){Colorize(color);glBegin(0x0006);foreach(PointF point in points)glVertex2f(point.X,point.Y);glEnd();}
  public void Line(Color color,float width,PointF a,PointF b){Colorize(color);glLineWidth(Math.Max(1,width*logicalScale));glBegin(1);glVertex2f(a.X,a.Y);glVertex2f(b.X,b.Y);glEnd();}
  public void Ellipse(Color color,RectangleF rect){Colorize(color);glBegin(0x0006);glVertex2f(rect.X+rect.Width/2,rect.Y+rect.Height/2);for(int i=0;i<=24;i++){double a=i*Math.PI*2/24;glVertex2f(rect.X+rect.Width*(.5f+.5f*(float)Math.Cos(a)),rect.Y+rect.Height*(.5f+.5f*(float)Math.Sin(a)));}glEnd();}
  void RemoveTexture(Bitmap bitmap){Texture texture;if(textures.TryGetValue(bitmap,out texture)){glDeleteTextures(1,ref texture.Id);textureBytes-=texture.Bytes;textures.Remove(bitmap);}}
  public void Forget(Bitmap bitmap){if(context!=IntPtr.Zero){wglMakeCurrent(dc,context);RemoveTexture(bitmap);}}
  public void Present(bool wait){if(wait)glFinish();if(!SwapBuffers(dc))throw new InvalidOperationException("Présentation OpenGL impossible.");}
  public void Synchronize(){glFinish();}
  public Bitmap Capture(int width,int height) {
   glFinish();byte[] pixels=new byte[width*height*4];GCHandle pin=GCHandle.Alloc(pixels,GCHandleType.Pinned);try{glReadPixels(0,0,width,height,0x1908,0x1401,pin.AddrOfPinnedObject());}finally{pin.Free();}
   Bitmap result=new Bitmap(width,height,PixelFormat.Format32bppPArgb);BitmapData data=result.LockBits(new Rectangle(0,0,width,height),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
   try{byte[] row=new byte[width*4];for(int y=0;y<height;y++){int from=(height-y-1)*width*4;for(int x=0;x<width;x++){row[x*4]=pixels[from+x*4+2];row[x*4+1]=pixels[from+x*4+1];row[x*4+2]=pixels[from+x*4];row[x*4+3]=pixels[from+x*4+3];}Marshal.Copy(row,0,IntPtr.Add(data.Scan0,y*data.Stride),row.Length);}}finally{result.UnlockBits(data);}return result;
  }
  public void Dispose(){if(context!=IntPtr.Zero){wglMakeCurrent(dc,context);if(terrainList!=0){glDeleteLists(terrainList,1);terrainList=0;}foreach(Texture t in textures.Values){uint id=t.Id;glDeleteTextures(1,ref id);}textures.Clear();wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(context);context=IntPtr.Zero;}if(dc!=IntPtr.Zero){ReleaseDC(window,dc);dc=IntPtr.Zero;}sourcePixels=uploadPixels=new byte[0];}
 }
}
