using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Verdelia {
 public partial class GameWindow {
  AmbientLife ambient;World ambientWorld;
  AmbientLife EnsureAmbient() {if(ambient==null||ambientWorld!=World){ambientWorld=World;ambient=new AmbientLife(World);}else ambient.Sync();return ambient;}
  void AdvanceAmbient(double dt) {EnsureAmbient().Tick(dt);}
  void DrawVillageActors(Graphics g,int x,int y) {
   if(ambient==null)return;
   System.Collections.Generic.List<AmbientActor> cell=actorCells[x*24+y];if(cell==null)return;
   foreach(AmbientActor actor in cell) {
    PointF ground=Iso(actor.X,actor.Y,0);float ratio=Unit/40f;
    GraphicsState state=g.Save();g.TranslateTransform(ground.X,ground.Y);g.ScaleTransform(ratio,ratio);
    bool moving=actor.Kind==AmbientKind.Duck||actor.Pause<=0&&actor.RouteIndex<actor.Route.Count;
    float facing=actor.DirectionX-actor.DirectionY;if(facing<0)g.ScaleTransform(-1,1);
    g.DrawImage(ActorImage(actor,moving),new RectangleF(-32,-46,64,64));
    g.Restore(state);
   }
  }
  public void RenderResidentCatalogue(Graphics g){int originalAge=World.Data.Age;EnsureAmbient();try{g.Clear(Background);g.SmoothingMode=SmoothingMode.AntiAlias;TextAt(g,"VERDÉLIA / HABITANTS À TRAVERS LES ÂGES",28,20,24,Ink,true);TextAt(g,"Silhouettes, tenues et accessoires originaux · trois variantes par époque",30,56,14,Muted,false);
   for(int age=0;age<8;age++){World.Data.Age=age;float x=24+(age%4)*354,y=94+(age/4)*238;Fill(g,Panel,new RectangleF(x,y,338,220));TextAt(g,Rules.Ages[age].Name,x+15,y+14,16,Accent,true);for(int v=0;v<3;v++){AmbientActor actor=new AmbientActor();actor.Kind=AmbientKind.Villager;actor.Id=v;actor.DirectionX=1;actor.Phase=v*.7;GraphicsState state=g.Save();g.TranslateTransform(x+65+v*100,y+190);g.ScaleTransform(4.3f,4.3f);DrawResident(g,actor,(float)Math.Sin(actor.Phase),true);g.Restore(state);}}
  }finally{World.Data.Age=originalAge;}}
  static readonly Color[] ResidentSkins={Color.FromArgb(204,157,114),Color.FromArgb(157,109,77),Color.FromArgb(224,185,140),Color.FromArgb(117,83,63)};
  static readonly Color[,] ResidentClothes={
   {Color.FromArgb(158,119,77),Color.FromArgb(122,88,58),Color.FromArgb(181,149,107),Color.FromArgb(142,117,85),Color.FromArgb(104,87,68)},
   {Color.FromArgb(189,172,126),Color.FromArgb(154,138,95),Color.FromArgb(173,149,105),Color.FromArgb(128,139,103),Color.FromArgb(197,182,143)},
   {Color.FromArgb(126,73,55),Color.FromArgb(91,111,100),Color.FromArgb(164,135,88),Color.FromArgb(111,93,117),Color.FromArgb(180,159,119)},
   {Color.FromArgb(220,207,171),Color.FromArgb(187,180,151),Color.FromArgb(205,192,153),Color.FromArgb(173,169,144),Color.FromArgb(224,214,185)},
   {Color.FromArgb(129,67,51),Color.FromArgb(68,100,115),Color.FromArgb(143,128,77),Color.FromArgb(88,112,82),Color.FromArgb(123,92,111)},
   {Color.FromArgb(83,107,126),Color.FromArgb(128,67,60),Color.FromArgb(104,115,96),Color.FromArgb(146,124,84),Color.FromArgb(101,88,117)},
   {Color.FromArgb(86,95,100),Color.FromArgb(112,88,69),Color.FromArgb(75,98,113),Color.FromArgb(120,116,95),Color.FromArgb(102,91,86)},
   {Color.FromArgb(177,91,66),Color.FromArgb(71,116,149),Color.FromArgb(147,164,139),Color.FromArgb(204,191,152),Color.FromArgb(129,111,155)}
  };
  void DrawResident(Graphics g,AmbientActor actor,float gait,bool moving) {
   int age=World.Data.Age,variant=actor.Id%3;bool back=actor.DirectionX+actor.DirectionY<-.05f;
   Color cloth=ResidentClothes[age,actor.Id%5],skin=ResidentSkins[actor.Id%4],hair=actor.Id%3==0?Color.FromArgb(108,78,47):Color.FromArgb(57,48,40),leather=Color.FromArgb(77,58,42);
   Color trousers=age==7?Color.FromArgb(55,76,97):age>=5?Color.FromArgb(66,66,62):Shade(cloth,.70f),footwear=age<=3?Shade(skin,.75f):leather;
   float bob=moving?Math.Abs(gait)*.55f:0,swing=moving?gait:0;
   for(int leg=0;leg<2;leg++){float side=leg==0?-1:1,hip=side*1.65f,knee=hip+side*swing*.8f,foot=hip+side*swing*2.3f;
    Stroke(g,Shade(trousers,leg==0?.72f:1),2.2f,hip,-8-bob,knee,-4-bob*.35f);Stroke(g,trousers,1.9f,knee,-4-bob*.35f,foot,-.7f);Stroke(g,footwear,1.7f,foot-.4f,-.5f,foot+1.3f,-.5f);
    if(age==5)Stroke(g,Color.FromArgb(202,193,165),1.5f,knee,-3.8f,foot,-1.2f);if(age==7)Stroke(g,Color.FromArgb(216,215,201),.7f,foot-.5f,.1f,foot+1.4f,.1f);
   }
   if(age<=4&&actor.Id%2==0)Poly(g,Shade(cloth,.83f),new PointF(-3,-11-bob),new PointF(3,-11-bob),new PointF(4.4f,-3.4f),new PointF(-4.5f,-3.4f));
   Poly(g,Shade(cloth,.78f),new PointF(-3.5f,-17-bob),new PointF(2.9f,-17-bob),new PointF(3.7f,-7.4f-bob),new PointF(-3.5f,-7.4f-bob));
   Poly(g,cloth,new PointF(-.6f,-16.8f-bob),new PointF(2.9f,-17-bob),new PointF(3.7f,-7.4f-bob),new PointF(.5f,-7.4f-bob));
   if(age==0){Poly(g,Color.FromArgb(177,147,104),new PointF(-4,-17-bob),new PointF(-.7f,-18-bob),new PointF(3.1f,-13-bob),new PointF(-2.6f,-9-bob));for(int i=0;i<4;i++)Stroke(g,Shade(leather,1.4f),.7f,-3.2f+i*1.6f,-9-bob,-3.6f+i*1.6f,-7.9f-bob);}
   if(age==2||age==3){Color sash=age==3?Color.FromArgb(144,69,59):Color.FromArgb(102,119,103);Poly(g,sash,new PointF(-3.8f,-17-bob),new PointF(-1.2f,-17-bob),new PointF(3.7f,-8-bob),new PointF(1.1f,-8-bob));Stroke(g,Shade(sash,1.4f),.7f,-3.3f,-16.5f-bob,1.8f,-8.4f-bob);}
   if(age==4&&variant==1)Fill(g,Color.FromArgb(192,180,143),new RectangleF(-1.8f,-13-bob,4.2f,8));
   if(age>=5&&age<=6){Poly(g,Shade(cloth,.64f),new PointF(-3.4f,-17-bob),new PointF(-.4f,-15-bob),new PointF(-.3f,-6-bob),new PointF(-4,-7-bob));Poly(g,Shade(cloth,1.17f),new PointF(.5f,-15-bob),new PointF(2.9f,-17-bob),new PointF(3.7f,-6-bob),new PointF(.3f,-7-bob));for(int i=0;i<3;i++)Fill(g,Color.FromArgb(174,157,113),new RectangleF(.1f,-13-bob+i*2,.6f,.6f));}
   Stroke(g,age==7?Shade(cloth,.7f):leather,1.1f,-3.4f,-8.3f-bob,3.4f,-8.3f-bob);
   for(int arm=0;arm<2;arm++){float side=arm==0?-1:1,hand=side*(4.2f+swing*1.2f),elbow=side*(4.3f-swing*.35f);Color sleeve=age==0?skin:Shade(cloth,arm==0?.73f:1.1f);Stroke(g,sleeve,2.25f,side*3,-15.5f-bob,elbow,-11.2f-bob);Stroke(g,sleeve,1.9f,elbow,-11.2f-bob,hand,-7.6f-bob);Stroke(g,skin,1.6f,hand,-7.5f-bob,hand+.2f,-6.3f-bob);}
   Stroke(g,skin,2.4f,0,-17-bob,0,-19.2f-bob);
   using(Brush b=new SolidBrush(hair))g.FillEllipse(b,-3.2f,-25-bob,6.2f,7.1f);
   if(!back){using(Brush b=new SolidBrush(skin))g.FillEllipse(b,-2.2f,-23.4f-bob,5,5.8f);using(Brush b=new SolidBrush(Shade(skin,.75f)))g.FillEllipse(b,-2.4f,-21-bob,1.5f,2.5f);Fill(g,Color.FromArgb(57,49,43),new RectangleF(1.2f,-21.5f-bob,.75f,.75f));Stroke(g,hair,1.3f,-2.6f,-23.6f-bob,1.6f,-24-bob);}
   if(age==0&&variant==0)Stroke(g,leather,1,-3,-22.9f-bob,2.5f,-23-bob);
   if(age==1&&variant==1){using(Brush b=new SolidBrush(Color.FromArgb(170,147,96)))g.FillEllipse(b,-4.5f,-24.2f-bob,10,2.3f);Fill(g,Color.FromArgb(187,165,112),new RectangleF(-2.4f,-26.4f-bob,5.5f,3));}
   if(age==2){Stroke(g,Color.FromArgb(177,136,67),1,-3,-23.7f-bob,2.7f,-23.7f-bob);Fill(g,Color.FromArgb(194,156,80),new RectangleF(-2.5f,-15.8f-bob,1.5f,1.5f));}
   if(age==3&&variant==0){Stroke(g,Color.FromArgb(95,119,68),1.1f,-3,-23.6f-bob,2.7f,-23.6f-bob);}
   if(age==4){Color hood=Shade(cloth,.66f);using(Pen p=new Pen(hood,2.1f))g.DrawArc(p,-4,-26-bob,8.5f,10,165,230);Poly(g,hood,new PointF(-4.5f,-17-bob),new PointF(0,-19-bob),new PointF(4.2f,-17-bob),new PointF(2,-14.7f-bob),new PointF(-2,-15.2f-bob));}
   if(age==5){Fill(g,Color.FromArgb(221,210,178),new RectangleF(-1.4f,-17.7f-bob,2.9f,2));if(variant!=1)Poly(g,Color.FromArgb(60,62,60),new PointF(-5,-24-bob),new PointF(-2.8f,-28-bob),new PointF(.2f,-26-bob),new PointF(3.2f,-28-bob),new PointF(5,-24-bob));else{using(Brush b=new SolidBrush(Color.FromArgb(203,194,169)))g.FillEllipse(b,-4,-26-bob,8,5);}}
   if(age==6){using(Brush b=new SolidBrush(Shade(cloth,.64f)))g.FillEllipse(b,-3.8f,-26-bob,8,4);Stroke(g,leather,1.3f,-2.8f,-23.6f-bob,4.3f,-23.7f-bob);if(variant==1)Fill(g,Color.FromArgb(146,124,93),new RectangleF(-2,-12.3f-bob,4.3f,6));}
   if(age==7){if(variant==0){Poly(g,Shade(cloth,.66f),new PointF(-3,-17-bob),new PointF(0,-19.3f-bob),new PointF(3,-17-bob),new PointF(1,-15.2f-bob));}if(back){Fill(g,Color.FromArgb(71,76,77),new RectangleF(-2.6f,-16-bob,5.5f,7));Stroke(g,Color.FromArgb(160,168,155),.8f,-1.6f,-15.5f-bob,-1.6f,-10-bob);}}
   if(actor.Id%4==1){if(age<=4){Fill(g,Color.FromArgb(170,133,78),new RectangleF(3,-8-bob,5,4.8f));for(int i=0;i<3;i++)Stroke(g,Color.FromArgb(103,84,55),.5f,3.5f+i*1.4f,-7.8f-bob,3.5f+i*1.4f,-3.5f-bob);}else{Stroke(g,leather,1,-2,-16-bob,4.6f,-7.5f-bob);Fill(g,age==7?Color.FromArgb(72,80,89):Color.FromArgb(112,83,56),new RectangleF(3.3f,-8-bob,4.8f,5));}}
   if(!moving&&ambient.Moment!=null&&ambient.Moment.Kind<2&&actor.Id%3==0&&Math.Sin(ambient.Time*1.5+actor.Id)>.15){Stroke(g,skin,1.4f,3,-12,5,-16);using(Brush bubble=new SolidBrush(Color.FromArgb(225,228,221,195)))g.FillEllipse(bubble,2,-33,9,5);Fill(g,Muted,new RectangleF(4,-31,1,1));Fill(g,Muted,new RectangleF(7,-31,1,1));}
  }
  void DrawAnimal(Graphics g,AmbientActor actor,float gait,bool moving) {
   bool deer=actor.Kind==AmbientKind.Deer,goat=actor.Kind==AmbientKind.Goat,dog=actor.Kind==AmbientKind.Dog,rabbit=actor.Kind==AmbientKind.Rabbit;
   if(actor.Kind==AmbientKind.Duck) {
    using(Pen wake=new Pen(Color.FromArgb(92,192,216,203),.8f)){g.DrawArc(wake,-9,-2,15,5,15,150);g.DrawArc(wake,-11,-2.5f,19,7,15,150);}
    using(Brush feathers=new SolidBrush(Color.FromArgb(174,156,118)))g.FillEllipse(feathers,-5,-4,9,5);
    Stroke(g,Color.FromArgb(73,105,81),2.5f,3,-3,4,-7);using(Brush head=new SolidBrush(Color.FromArgb(66,99,74)))g.FillEllipse(head,2.5f,-8.2f,4,4);
    Stroke(g,Color.FromArgb(207,165,68),1.4f,6,-6,8,-5.8f);return;
   }
   if(rabbit) {
    float hop=moving?Math.Max(0,gait)*2.5f:0;Color coat=actor.Id%2==0?Color.FromArgb(165,154,124):Color.FromArgb(135,131,113);
    using(Brush body=new SolidBrush(coat)){g.FillEllipse(body,-5,-7-hop,8,6);g.FillEllipse(body,1,-9-hop,4.5f,4.5f);}
    Stroke(g,coat,1.6f,2,-8-hop,1.3f,-13-hop);Stroke(g,coat,1.5f,4,-8-hop,4.8f,-12.5f-hop);
    using(Brush tail=new SolidBrush(Color.FromArgb(218,210,180)))g.FillEllipse(tail,-6.5f,-5-hop,3,3);
    Stroke(g,Shade(coat,.7f),1.3f,-3,-2-hop,-4-gait,-.5f);Stroke(g,Shade(coat,.7f),1.2f,2,-2-hop,3+gait,-.5f);return;
   }
   Color fur=deer?Color.FromArgb(160,119,76):goat?Color.FromArgb(209,202,169):Color.FromArgb(139,105,70);
   float length=deer?17:goat?14:12,leg=deer?7:goat?6:4,bodyY=-leg-6;
   for(int i=0;i<4;i++){float x=-length*.35f+i*length*.23f,swing=(i%2==0?gait:-gait)*1.5f;Stroke(g,Shade(fur,i%2==0?.67f:.85f),deer?1.3f:1.4f,x,-leg,x+swing,0);}
   using(Brush coat=new SolidBrush(fur))g.FillEllipse(coat,-length/2,bodyY,length,7);
   Stroke(g,Shade(fur,1.12f),deer?3.5f:3,length*.33f,bodyY+3,length*.44f,bodyY-(deer?5:1));
   bool grazing=!moving&&Math.Sin(actor.Phase*.22)>.2;float headY=grazing?-leg+1:bodyY-(deer?7:2);
   Stroke(g,fur,3.3f,length*.44f,bodyY-1,length*.5f,headY+2);
   using(Brush head=new SolidBrush(fur))g.FillEllipse(head,length*.36f,headY,6,4);
   Stroke(g,Shade(fur,.7f),1.4f,-length*.45f,bodyY+2,-length*.65f,bodyY+(dog?-2:1));
   if(deer||goat) {
    float hx=length*.46f;Stroke(g,Shade(fur,.6f),1,hx,headY,hx-1.5f,headY-4);Stroke(g,Shade(fur,.6f),1,hx+2,headY,hx+3,headY-3.5f);
    if(deer){Stroke(g,Wood,.8f,hx-1,headY-2.5f,hx-3,headY-3.8f);Stroke(g,Wood,.8f,hx+2.5f,headY-2,hx+4,headY-3);}
   }else {Poly(g,Shade(fur,.62f),new PointF(length*.38f,headY),new PointF(length*.48f,headY-3),new PointF(length*.59f,headY+1));}
  }
  void DrawVillageSky(Graphics g) {
   if(ambient==null)return;bool special=ambient.Moment!=null&&ambient.Moment.Kind==2;double elapsed=special?ambient.Time-ambient.Moment.Started:ambient.Time%29;
   if(!special&&elapsed>7)return;float progress=(float)(elapsed/(special?13:7));
   for(int i=0;i<(special?6:3);i++){float x=MapRect.Left-70+progress*(MapRect.Width+70)-i*24,y=MapRect.Top+119+(float)Math.Sin(progress*4)*23+i%3*13;float wing=2.8f+(float)Math.Sin(ambient.Time*9+i)*2.2f;
    Stroke(g,Color.FromArgb(84,92,78),1.2f,x-5,y-wing,x,y);Stroke(g,Color.FromArgb(84,92,78),1.2f,x,y,x+5,y-wing);
   }
  }
  void DrawVillageMoment(Graphics g) {
   if(ambient==null||ambient.Moment==null)return;VillageMoment moment=ambient.Moment;
   RectangleF box=new RectangleF(766,147,322,83);Fill(g,Color.FromArgb(233,24,32,32),box);Stroke(g,Accent,2,766,147,766,230);
   hits.Add(new Hit(box,null,"Scène de vie ambiante · aucun effet sur les ressources"));
   TextAt(g,"INSTANT DU VILLAGE",782,158,10,Accent,true);Serif(g,moment.Title,781,177,18,Ink);
   TextBox(g,moment.Description,new RectangleF(783,203,292,25),11,Muted,false);
   float remaining=(float)Math.Max(0,1-(ambient.Time-moment.Started)/moment.Duration);Stroke(g,Color.FromArgb(94,109,91),1,782,225,782+290*remaining,225);
  }
 }
}
