using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Verdelia;

public static class UITests {
 static int count;
 static void Check(bool condition,string name) { if(!condition)throw new Exception(name);Console.WriteLine("OK : "+name);count++; }
 static void Click(GameWindow w,int x,int y) {float scale=Math.Min(w.ClientSize.Width/1500f,w.ClientSize.Height/940f);int px=(int)Math.Round(x*scale+(w.ClientSize.Width-1500*scale)/2),py=(int)Math.Round(y*scale+(w.ClientSize.Height-940*scale)/2);typeof(GameWindow).GetMethod("OnDown",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(w,new object[]{w,new MouseEventArgs(MouseButtons.Left,1,px,py,0)}); }
 static void ClickCell(GameWindow w,int x,int y) {PointF p=(PointF)typeof(GameWindow).GetMethod("Iso",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(w,new object[]{x+.5f,y+.5f,0f});Click(w,(int)Math.Round(p.X),(int)Math.Round(p.Y));}
 static void Paint(GameWindow w,string path) { using(Bitmap image=new Bitmap(w.ClientSize.Width,w.ClientSize.Height))using(Graphics g=Graphics.FromImage(image)){w.Render(g,image.Width,image.Height);if(path!=null)image.Save(path,System.Drawing.Imaging.ImageFormat.Png);} }
 [STAThread] public static int Main() {
  try {
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   World world=new World();world.Data.Money=10000;world.Data.Knowledge=1000;
   using(GameWindow w=new GameWindow(world,true)) {
    Paint(w,null);double money=world.Data.Money;Click(w,1250,844);Check(world.Data.Money>money,"Bouton mobiliser fonctionne");
    Click(w,1200,310);Paint(w,null);money=world.Data.Money;ClickCell(w,10,11);Check(world.At(10,11)!=null&&world.Data.Money<money,"Selection et placement par clic sur carte");
    int buildings=world.Data.Buildings.Count;money=world.Data.Money;ClickCell(w,10,11);Check(world.Data.Buildings.Count==buildings&&world.Data.Money==money,"Double placement ne facture pas");
    Click(w,1360,223);Paint(w,null);Click(w,1200,394);Check(world.Data.Research[0],"Recherche depuis le panneau");
    Paint(w,null);Click(w,1200,535);Check(world.Data.Research[1],"Deuxieme recherche depuis le panneau");
    world.Data.Population=20;Paint(w,null);Click(w,1200,775);Check(world.Data.Age==1,"Bouton passage d'epoque");
    Paint(w,"apercu-recherche.png");w.ClientSize=new Size(1120,740);Paint(w,"apercu-petite-fenetre.png");Check(true,"Rendu petite fenetre et recherche");
    Click(w,1220,215);Paint(w,null);Click(w,1200,280);Paint(w,"apercu-placement.png");Check((int)typeof(GameWindow).GetField("selected",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(w)==0,"Selection construction en petite fenetre");
    buildings=world.Data.Buildings.Count;money=world.Data.Money;Click(w,100,90);Check(world.Data.Buildings.Count==buildings&&world.Data.Money==money,"Barre de ressources ne place pas de batiment");
    Paint(w,null);Click(w,1110,878);Check((int)typeof(GameWindow).GetField("selected",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(w)==-1,"Fermeture du mode placement depuis le bandeau contextuel");
    Paint(w,null);FieldInfo ground=typeof(GameWindow).GetField("groundCache",BindingFlags.NonPublic|BindingFlags.Instance);object cached=ground.GetValue(w);Paint(w,null);Check(Object.ReferenceEquals(cached,ground.GetValue(w)),"Terrain reutilise entre deux images sans changement");
    world.Data.Money=10000;world.Build(0,8,8);Paint(w,null);Building[,] index=(Building[,])typeof(GameWindow).GetField("mapBuildings",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(w);Check(index[8,8]==world.At(8,8),"Index et chemins actualises apres construction");
    FieldInfo zoom=typeof(GameWindow).GetField("zoom",BindingFlags.NonPublic|BindingFlags.Instance);for(int i=0;i<24;i++){zoom.SetValue(w,.6f+i*.1f);Paint(w,null);}long bytes=(long)typeof(GameWindow).GetField("rasterBytes",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(w);long budget=(long)typeof(GameWindow).GetField("CpuRasterBudget",BindingFlags.NonPublic|BindingFlags.Static).GetRawConstantValue();Check(budget==4L*1024*1024*1024&&bytes<=budget,"Cache RAM configure a 4 Gio et respecte apres changements de zoom");
   }
   World demo=new World();demo.Data.Money=12500;demo.Data.Knowledge=850;
   for(int k=0;k<7;k++)for(int i=0;i<(k==0?5:2);i++)demo.Data.Buildings.Add(new Building(k,7+k,9+i));demo.Data.Population=75;
   using(GameWindow w=new GameWindow(demo,true)){for(int age=0;age<8;age++){demo.Data.Age=age;Paint(w,age==7?"apercu-contemporain.png":age==4?"apercu-medieval.png":age==0?"apercu.png":null);}Check(true,"Rendu des huit epoques et sept familles");}
   World isolated=new World();isolated.Data.Age=4;isolated.Data.Buildings.Clear();Building house=new Building(0,4,4);isolated.Data.Buildings.Add(house);
   using(GameWindow w=new GameWindow(isolated,true)) {
    Paint(w,null);MethodInfo iso=typeof(GameWindow).GetMethod("Iso",BindingFlags.Instance|BindingFlags.NonPublic),pick=typeof(GameWindow).GetMethod("PickBuilding",BindingFlags.Instance|BindingFlags.NonPublic);
    PointF roof=(PointF)iso.Invoke(w,new object[]{4.5f,4.5f,.9f});Check(pick.Invoke(w,new object[]{roof})==house,"Selection sur la toiture visible du batiment");
    Check(pick.Invoke(w,new object[]{new PointF(25,800)})==null,"Pixels transparents non selectionnables");
    typeof(GameWindow).GetField("zoom",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(w,3.2f);Paint(w,null);PointF floor=(PointF)iso.Invoke(w,new object[]{4.5f,4.5f,0f});object[] position={floor,0,0};typeof(GameWindow).GetMethod("CellAt",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(w,position);Check((int)position[1]==4&&(int)position[2]==4,"Placement coherent au zoom maximal");
   }
   Console.WriteLine(count+" verifications UI reussies (rendu hors ecran, sans sauvegarde utilisateur).");return 0;
  }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
 }
}
