using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;
using Verdelia;

public static class AmbientTests {
 static int count;
 static void Check(bool condition,string message){if(!condition)throw new Exception(message);count++;Console.WriteLine("OK : "+message);}
 static string State(World world){using(StringWriter writer=new StringWriter()){new XmlSerializer(typeof(SaveData)).Serialize(writer,world.Data);return writer.ToString();}}
 static void Advance(AmbientLife life,double seconds){for(int i=0;i<(int)(seconds*10);i++)life.Tick(.1);}
 static bool PositionsValid(World world,AmbientLife life){foreach(AmbientActor a in life.Actors){int x=(int)a.X,y=(int)a.Y;if(a.X<0||a.Y<0||a.X>=24||a.Y>=24||float.IsNaN(a.X)||float.IsNaN(a.Y))return false;if(a.Kind==AmbientKind.Duck){if(!World.Water(x,y))return false;}else if(!life.IsWalkable(x,y)||world.At(x,y)!=null||World.Water(x,y))return false;}return true;}
 public static int Main(){try {
  World world=new World();string before=State(world);AmbientLife life=new AmbientLife(world);
  Check(life.Actors.Count>=8,"Village peuple des le depart, avec faune");
  float[] initial=new float[life.Actors.Count];for(int i=0;i<life.Actors.Count;i++)initial[i]=life.Actors[i].X+life.Actors[i].Y*24;
  Advance(life,4);Check(life.Moment!=null&&life.Moment.Kind==0,"Premiere scene ambiante apres quelques secondes");
  bool moved=false;for(int i=0;i<life.Actors.Count;i++)if(life.Actors[i].Kind==AmbientKind.Villager&&Math.Abs(initial[i]-life.Actors[i].X-life.Actors[i].Y*24)>.01)moved=true;Check(moved,"Habitants effectivement en deplacement");
  Advance(life,16);Check(life.Moment==null,"Les petits evenements s'effacent automatiquement");
  bool valid=true;for(int i=0;i<1000;i++){life.Tick(.1);valid&=PositionsValid(world,life);}Check(valid,"Trajets terrestres et canards valides sur simulation prolongee");
  Check(before==State(world),"Animation sans mutation de l'economie ni de la sauvegarde");
  World stableWorld=new World();AmbientLife stable=new AmbientLife(stableWorld);AmbientActor walker=stable.Actors[0];float stableX=walker.X,stableY=walker.Y;stableWorld.Data.Money=10000;stableWorld.Build(0,8,8);stable.Sync();Check(Object.ReferenceEquals(stable.Actors[0],walker)&&walker.X==stableX&&walker.Y==stableY,"Une construction distante ne teleporte pas les habitants");
  List<Point> route=life.FindPath(new Point(10,12),new Point(13,12));bool adjacent=route.Count>0;Point previous=new Point(10,12);foreach(Point p in route){adjacent&=life.IsWalkable(p.X,p.Y)&&Math.Abs(p.X-previous.X)+Math.Abs(p.Y-previous.Y)==1;previous=p;}Check(adjacent&&previous==new Point(13,12),"Parcours voisins contournant les obstacles");
  Check(life.FindPath(new Point(10,12),new Point(11,11)).Count==0&&life.FindPath(new Point(10,12),new Point(20,12)).Count==0,"Aucun trajet vers un batiment ou l'eau");
  World market=new World();market.Data.Buildings.Add(new Building(1,10,11));AmbientLife festive=new AmbientLife(market);bool marketMoment=false,birds=false;for(int i=0;i<1200;i++){festive.Tick(.1);if(festive.Moment!=null){marketMoment|=festive.Moment.Title=="Le marché s'anime";birds|=festive.Moment.Kind==2;}}Check(marketMoment&&birds,"Alternance de scenes adaptees au marche et de passages d'oiseaux");
  AmbientLife split=new AmbientLife(new World()),whole=new AmbientLife(new World());for(int i=0;i<100;i++)split.Tick(.1);for(int i=0;i<10;i++)whole.Tick(1);bool same=true;for(int i=0;i<split.Actors.Count;i++)same&=Math.Abs(split.Actors[i].X-whole.Actors[i].X)<.0001&&Math.Abs(split.Actors[i].Y-whole.Actors[i].Y)<.0001;Check(same,"Animation reguliere quel que soit le decoupage du temps");
  AmbientActor resident=null;foreach(AmbientActor a in life.Actors)if(a.Kind==AmbientKind.Villager){resident=a;break;}world.Data.Money=100000;world.Build(0,(int)resident.X,(int)resident.Y);life.Tick(.1);Check(PositionsValid(world,life),"Reconstruction des parcours apres placement sur une zone animee");
  world.Data.Age=1;life.Tick(.1);bool goat=false;foreach(AmbientActor a in life.Actors)goat|=a.Kind==AmbientKind.Goat;Check(goat,"Faune adaptee au passage vers le village agricole");
  world.Data.Age=7;life.Tick(.1);bool dog=false,deer=false;foreach(AmbientActor a in life.Actors){dog|=a.Kind==AmbientKind.Dog;deer|=a.Kind==AmbientKind.Deer;}Check(dog&&!deer,"Animaux adaptes a l'epoque contemporaine");
  world.Data.Population=10000;life.Tick(.1);Check(life.Actors.Count<=38,"Nombre d'acteurs borne pour la fluidite");
  World full=new World();full.Data.Buildings.Clear();for(int x=0;x<24;x++)for(int y=0;y<24;y++)if(!World.Water(x,y))full.Data.Buildings.Add(new Building(0,x,y));AmbientLife crowded=new AmbientLife(full);Advance(crowded,5);Check(crowded.Actors.Count==0,"Carte pleine sans point d'apparition ni erreur");
  double clock=life.Time;life.Tick(double.NaN);life.Tick(-1);life.Tick(double.PositiveInfinity);Check(life.Time==clock,"Durees invalides ignorees");
  Console.WriteLine(count+" verifications d'ambiance reussies.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
