using System;
using System.Drawing;
using System.IO;

namespace Verdelia {
 public partial class GameWindow {
  public static void RenderLifePreview(string directory) {
   Directory.CreateDirectory(directory);World demo=new World();demo.Data.Age=1;demo.Data.Research[0]=demo.Data.Research[1]=true;demo.Data.Money=2860;demo.Data.Knowledge=125;demo.Data.Population=48;
   int[,] houses={{9,9},{9,11},{11,9},{13,9},{13,11},{9,13}};for(int i=0;i<houses.GetLength(0);i++)demo.Data.Buildings.Add(new Building(0,houses[i,0],houses[i,1]));
   demo.Data.Buildings.Add(new Building(1,11,13));demo.Data.Buildings.Add(new Building(2,13,13));demo.Data.Buildings.Add(new Building(3,11,15));demo.Data.Buildings.Add(new Building(4,9,15));demo.Data.Buildings.Add(new Building(5,13,15));
   using(GameWindow window=new GameWindow(demo,true)) {
    window.zoom=2.1f;window.panY=-235;for(int i=0;i<20;i++)window.AdvanceAmbient(.1);
    for(int frame=0;frame<40;frame++) {
     window.AdvanceAmbient(.25);using(Bitmap bitmap=new Bitmap(1500,940))using(Graphics g=Graphics.FromImage(bitmap)){window.Render(g,1500,940);bitmap.Save(Path.Combine(directory,"vie-"+frame.ToString("D3")+".png"),System.Drawing.Imaging.ImageFormat.Png);if(frame==15)bitmap.Save(Path.Combine(directory,"apercu-village-vivant.png"),System.Drawing.Imaging.ImageFormat.Png);}
    }
   }
  }
 }
}
