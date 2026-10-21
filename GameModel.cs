using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Verdelia {
 public class Building {
  public int Kind, X, Y;
  public Building() { }
  public Building(int kind, int x, int y) { Kind=kind; X=x; Y=y; }
 }
 public class SaveData {
  public int Version=1, Age=0;
  public double Money=160, Knowledge=0, Population=8, Seconds=0;
  public bool[] Research=new bool[16];
  public List<Building> Buildings=new List<Building>();
 }
 public class BuildingType {
  public string Name, Description; public int Price, Capacity, Jobs, Power, Demand, Pollution, Comfort, Unlock;
  public double Revenue, Science;
  public BuildingType(string name,string description,int price,int capacity,int jobs,double revenue,double science,int power,int demand,int pollution,int comfort,int unlock) {
   Name=name;Description=description;Price=price;Capacity=capacity;Jobs=jobs;Revenue=revenue;Science=science;Power=power;Demand=demand;Pollution=pollution;Comfort=comfort;Unlock=unlock;
  }
 }
 public class AgeInfo {
  public string Name, Dates, Society, Discovery, Engineering; public int Population, Money, Science;
  public AgeInfo(string name,string dates,string society,string discovery,string engineering,int pop,int money,int science) { Name=name;Dates=dates;Society=society;Discovery=discovery;Engineering=engineering;Population=pop;Money=money;Science=science; }
 }
 // Valeurs d'equilibrage du prototype : toutes les regles numeriques sont reunies ici.
 // Reperes historiques indicatifs : les dates se recouvrent selon les regions.
 public static class Rules {
  public const int MapSize=24;
  public static readonly AgeInfo[] Ages={
   new AgeInfo("Paléolithique","Avant 10 000 av. J.-C.","Tribu","Outils taillés","Maîtrise du feu",20,260,18),
   new AgeInfo("Néolithique","Vers 10 000–3 300 av. J.-C.","Village","Agriculture","Roue et traction",40,900,65),
   new AgeInfo("Âges des métaux","Vers 3 300–50 av. J.-C.","Bourg","Métallurgie","Forge et alliages",75,2400,150),
   new AgeInfo("Antiquité","Vers 3 300 av. J.-C.–476", "Cité","Écriture et échanges","Hydraulique",120,5800,330),
   new AgeInfo("Moyen Âge","476–vers 1500","Ville","Corporations","Moulins et engrenages",180,13000,650),
   new AgeInfo("Époque moderne","Vers 1500–1800","Ville marchande","Méthode scientifique","Mécanisation",260,26000,1100),
   new AgeInfo("Ère industrielle","Vers 1800–1950","Métropole","Production en série","Électrification",380,52000,1900),
   new AgeInfo("Époque contemporaine","Depuis le milieu du XXe siècle","Métropole durable","Informatique","Transition énergétique",0,0,0)
  };
  public static readonly BuildingType[] Types={
   new BuildingType("Habitat","Accueille 12 habitants. Une population satisfaite s'installe progressivement.",55,12,0,0,0,0,1,1,0,0),
   new BuildingType("Commerce","Emploie 4 habitants et produit des revenus automatiques.",85,0,4,3.2,0,0,2,2,2,0),
   new BuildingType("Atelier","Emploie 8 habitants. Rentable, mais consomme et pollue davantage.",150,0,8,8,0,0,4,9,-2,0),
   new BuildingType("Nature","Réduit la pollution et améliore le bien-être de la communauté.",65,0,0,0,0,0,0,-10,5,0),
   new BuildingType("Savoir","Emploie 3 habitants pour accélérer les découvertes.",140,0,3,0,0.8,0,2,0,2,0),
   new BuildingType("Énergie","Fournit la puissance nécessaire aux habitats et aux activités.",95,0,2,0,0,18,0,4,0,0),
   new BuildingType("Quartier dense","Accueille 36 habitants dans un habitat plus compact.",350,36,0,0,0,0,4,4,-1,2)
  };
  public static readonly string[,] Names={
   {"Abri de peaux","Lieu de troc","Atelier de silex","Bosquet préservé","Cercle des anciens","Foyer collectif","Campement"},
   {"Maison de terre","Marché du village","Atelier de poterie","Verger","Maison des savoirs","Traction animale","Hameau"},
   {"Maison de torchis","Comptoir","Forge de bronze","Bois sacré","École des artisans","Foyer de forge","Enclos habité"},
   {"Domus","Marché couvert","Atelier d'artisan","Jardin public","Bibliothèque","Roue hydraulique","Insula"},
   {"Chaumière","Halle marchande","Forge","Jardin du cloître","Scriptorium","Moulin à vent","Maison à colombages"},
   {"Maison de ville","Maison de commerce","Manufacture","Jardin botanique","Académie","Moulin hydraulique","Immeuble marchand"},
   {"Maison ouvrière","Grand magasin","Usine","Parc urbain","Université","Centrale thermique","Immeuble de briques"},
   {"Maison contemporaine","Pôle commercial","Atelier technologique","Parc paysager","Centre de recherche","Parc solaire","Résidence"}
  };
 }
 public class Economy {
  public int Capacity, Jobs, PowerDemand, Buildings; public double Power, Coverage, Employment, Happiness, Pollution, Revenue, Upkeep, Net, Science, Growth;
 }
 public class World {
  public SaveData Data;
  public World() { Data=new SaveData();Data.Buildings.Add(new Building(0,11,11));Data.Buildings.Add(new Building(5,12,11)); }
  public World(SaveData data) { Validate(data); Data=data; }
  public static void Validate(SaveData d) {
   if(d==null||d.Version!=1||d.Age<0||d.Age>=Rules.Ages.Length||!Finite(d.Money)||d.Money<0||!Finite(d.Knowledge)||d.Knowledge<0||!Finite(d.Population)||d.Population<0||!Finite(d.Seconds)||d.Seconds<0||d.Research==null||d.Research.Length!=16||d.Buildings==null||d.Buildings.Count>576)throw new InvalidDataException("Sauvegarde invalide.");
   HashSet<int> cells=new HashSet<int>();int capacity=0;
   foreach(Building b in d.Buildings) { if(b==null||b.Kind<0||b.Kind>=Rules.Types.Length||b.X<0||b.X>=Rules.MapSize||b.Y<0||b.Y>=Rules.MapSize||Water(b.X,b.Y)||!cells.Add(b.X*Rules.MapSize+b.Y)||Rules.Types[b.Kind].Unlock>d.Age)throw new InvalidDataException("Construction invalide."); capacity+=Rules.Types[b.Kind].Capacity; }
   if(d.Population>capacity)throw new InvalidDataException("Population invalide.");
   for(int i=0;i<16;i++)if(d.Research[i]&&i/2>d.Age)throw new InvalidDataException("Recherche invalide.");
   for(int a=0;a<d.Age;a++)if(!d.Research[a*2]||!d.Research[a*2+1])throw new InvalidDataException("Progression invalide.");
  }
  static bool Finite(double n) { return !double.IsNaN(n)&&!double.IsInfinity(n); }
  public static bool Water(int x,int y) { return x>=19+(y<7?1:0)&&x<=21+(y<7?1:0); }
  public Building At(int x,int y) { foreach(Building building in Data.Buildings)if(building.X==x&&building.Y==y)return building;return null; }
  public int Count(int kind) { int count=0;foreach(Building building in Data.Buildings)if(building.Kind==kind)count++;return count; }
  public double Price(int kind) { return Math.Ceiling(Rules.Types[kind].Price*Math.Pow(1.14,Count(kind))*(1+Data.Age*.3)); }
  public string CanBuild(int kind,int x,int y) {
   if(kind<0||kind>=Rules.Types.Length)return "Construction inconnue.";
   if(Rules.Types[kind].Unlock>Data.Age)return "Disponible aux âges des métaux.";
   if(x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)return "Choisis une parcelle sur la carte.";
   if(Water(x,y))return "Cette parcelle est dans la rivière.";
   if(At(x,y)!=null)return "Cette parcelle est déjà occupée.";
   if(Data.Money<Price(kind))return "Il manque de l'argent pour cette construction.";
   return null;
  }
  public string Build(int kind,int x,int y) { string error=CanBuild(kind,x,y); if(error!=null)return error;Data.Money-=Price(kind);Data.Buildings.Add(new Building(kind,x,y));return null; }
  public Economy Calculate() {
   Economy e=new Economy(); double income=0,science=0,pollution=0,comfort=0;int productionResearch=0,energyResearch=0;
   for(int i=0;i<16;i++)if(Data.Research[i]){if(i%2==0)productionResearch++;else energyResearch++;}
   foreach(Building b in Data.Buildings) { BuildingType t=Rules.Types[b.Kind];e.Capacity+=t.Capacity;e.Jobs+=t.Jobs;e.Power+=t.Power;e.PowerDemand+=t.Demand;income+=t.Revenue;science+=t.Science;pollution+=t.Pollution;comfort+=t.Comfort; }
   e.Buildings=Data.Buildings.Count;
   // L'energie reste disponible meme en sous-emploi pour eviter un blocage circulaire.
   e.Power*=1+Data.Age*.2+energyResearch*.12;
   e.Coverage=e.PowerDemand==0?1:Math.Min(1,e.Power/e.PowerDemand);
   e.Employment=e.Jobs==0?1:Math.Min(1,Data.Population*.65/e.Jobs);
   double pollutionFactor=Data.Age<3?.35:Data.Age<6?.65:Data.Age==6?1:.45;
   e.Pollution=Math.Max(0,pollution*pollutionFactor);
   e.Happiness=Math.Max(10,Math.Min(100,72+comfort-e.Pollution*.65-(1-e.Coverage)*35));
   double multiplier=(1+Data.Age*.45)*(1+productionResearch*.08);
   e.Revenue=income*e.Employment*(.25+.75*e.Coverage)*(.5+e.Happiness/100)*multiplier;
   e.Upkeep=(e.Buildings-2)*.07*(1+Data.Age*.15); e.Upkeep=Math.Max(0,e.Upkeep);e.Net=e.Revenue-e.Upkeep;
   e.Science=(.06+Data.Population*.003+science*e.Employment)*(.3+.7*e.Coverage)*(1+Data.Age*.15);
   e.Growth=Data.Population<e.Capacity&&e.Happiness>35?(.09+e.Capacity*.001)*e.Happiness/100*e.Coverage:0;
   return e;
  }
  public void Tick(double dt) { if(!Finite(dt)||dt<=0)return;dt=Math.Min(dt,2);Economy e=Calculate();Data.Money=Math.Max(0,Data.Money+e.Net*dt);Data.Knowledge+=e.Science*dt;Data.Population=Math.Min(e.Capacity,Data.Population+e.Growth*dt);Data.Seconds+=dt; }
  public double ClickValue { get { return (3+Math.Floor(Data.Population/25))*(1+Data.Age*.65); } }
  public void Gather() { Data.Money+=ClickValue; }
  public double ResearchScience(int slot) { return Rules.Ages[Data.Age].Science*(slot==0?.65:.85)+5; }
  public double ResearchMoney(int slot) { return Math.Ceiling(Rules.Ages[Data.Age].Money*(slot==0?.25:.35)+60); }
  public string CanResearch(int slot) {
   if(slot<0||slot>1)return "Recherche inconnue.";
   if(Data.Research[Data.Age*2+slot])return "Cette technologie est déjà acquise.";
   if(Data.Knowledge<ResearchScience(slot)||Data.Money<ResearchMoney(slot))return "Il manque de l'argent ou des points de savoir.";
   return null;
  }
  public string Research(int slot) { string error=CanResearch(slot);if(error!=null)return error;Data.Knowledge-=ResearchScience(slot);Data.Money-=ResearchMoney(slot);Data.Research[Data.Age*2+slot]=true;return null; }
  public string CanAdvance() {
   if(Data.Age==Rules.Ages.Length-1)return "Dernière époque atteinte. Continue à développer ta métropole.";
   AgeInfo a=Rules.Ages[Data.Age];
   if(!Data.Research[Data.Age*2]||!Data.Research[Data.Age*2+1])return "Découvre les deux technologies de cette époque.";
   if(Data.Population<a.Population)return "La population doit atteindre "+a.Population+" habitants.";
   if(Data.Money<a.Money)return "Il manque de l'argent pour changer d'époque.";
   return null;
  }
  public string Advance() { string error=CanAdvance();if(error!=null)return error;Data.Money-=Rules.Ages[Data.Age].Money;Data.Age++;return null; }
 }
 public static class SaveStore {
  public static string DefaultPath { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Verdelia","civilisation.xml"); } }
  public static void Save(World world,string path) {
   World.Validate(world.Data);Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));string temp=path+".tmp";
   using(FileStream stream=File.Create(temp))new XmlSerializer(typeof(SaveData)).Serialize(stream,world.Data);
   if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);
  }
  public static World Load(string path,out string message) {
   message=null;if(!File.Exists(path))return new World();
   try { return Read(path); } catch(Exception ex) {
    try { World backup=Read(path+".bak");File.Copy(path,path+".illisible-"+DateTime.UtcNow.Ticks,false);message="Sauvegarde précédente restaurée. Une copie du fichier illisible est conservée.";return backup; }
    catch(Exception) { throw new InvalidDataException("Les sauvegardes sont illisibles. Elles ont été conservées dans "+Path.GetDirectoryName(path)+".",ex); }
   }
  }
  static World Read(string path) { using(FileStream stream=File.OpenRead(path))return new World((SaveData)new XmlSerializer(typeof(SaveData)).Deserialize(stream)); }
 }
}
