using System;
using System.IO;
using System.Xml.Serialization;
using Verdelia;

public static class ModelTests {
 static int count;
 static void Check(bool condition,string name) { count++;if(!condition)throw new Exception("ECHEC : "+name);Console.WriteLine("OK : "+name); }
 static World Funded() { World w=new World();w.Data.Money=10000000;w.Data.Knowledge=100000;return w; }
 public static int Main(string[] args) {
  try {
   World w=new World();World.Validate(w.Data);Check(w.Data.Buildings.Count==2&&w.Data.Population==8,"Depart jouable et valide");
   double money=w.Data.Money;w.Gather();Check(w.Data.Money>money,"Clic produit de l'argent");
   int n=w.Data.Buildings.Count;money=w.Data.Money;Check(w.Build(0,11,11)!=null&&w.Data.Money==money&&w.Data.Buildings.Count==n,"Placement occupe sans depense");
   Check(w.Build(0,20,10)!=null&&w.Build(0,-1,2)!=null,"Eau et limites refusees");
   Check(w.Build(6,9,9)!=null,"Batiment avance verrouille");
   double price=w.Price(0);Check(w.Build(0,10,11)==null&&Math.Abs(w.Data.Money-(money-price))<.001,"Construction debit exact");
   Check(w.Price(0)>price,"Prix progressif");
   w.Data.Money=0;Check(w.Build(1,9,9)!=null,"Construction sans fonds refusee");
   w=Funded();Check(w.Research(2)!=null,"Recherche inconnue refusee");
   Check(w.Advance()!=null,"Epoque verrouillee sans recherches");
   w.Research(0);money=w.Data.Money;Check(w.Research(0)!=null&&w.Data.Money==money,"Recherche non facturable deux fois");
   w.Research(1);Check(w.Advance()!=null,"Population requise pour avancer");
   Check(w.Build(0,10,11)==null,"Nouvel habitat");w.Data.Population=20;Check(w.Advance()==null&&w.Data.Age==1,"Passage d'epoque preserve les batiments");World.Validate(w.Data);
   World deficit=Funded();for(int i=0;i<8;i++)deficit.Build(2,5+i,8);Economy low=deficit.Calculate();deficit.Build(5,5,9);deficit.Build(5,6,9);Economy high=deficit.Calculate();Check(low.Coverage<1&&high.Coverage>low.Coverage&&high.Revenue>low.Revenue,"L'energie influence la production");
   double pollution=high.Pollution;deficit.Build(3,7,9);Check(deficit.Calculate().Pollution<pollution&&deficit.Calculate().Happiness>high.Happiness,"Nature reduit pollution et ameliore bien-etre");
   World growing=Funded();double pop=growing.Data.Population;growing.Tick(1);Check(growing.Data.Population>pop&&growing.Data.Population<=growing.Calculate().Capacity,"Croissance bornee par logement");
   for(int i=0;i<1000;i++)growing.Tick(2);Check(growing.Data.Population==growing.Calculate().Capacity,"Capacite respectee sur simulation longue");
   growing.Tick(double.NaN);World.Validate(growing.Data);Check(true,"Duree invalide ignoree");
   World campaign=Funded();for(int x=2;x<18;x++)for(int y=2;y<8;y++)campaign.Build(0,x,y);campaign.Data.Population=500;
   for(int age=0;age<7;age++){Check(campaign.Research(0)==null&&campaign.Research(1)==null&&campaign.Advance()==null,"Progression complete vers epoque "+(age+1));World.Validate(campaign.Data);}
   Check(campaign.Advance()!=null&&campaign.Data.Age==7,"Limite de progression sans depassement");
   string directory=Path.Combine(args.Length>0?args[0]:Path.GetTempPath(),"Verdelia-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);string path=Path.Combine(directory,"partie.xml");
   try {
    SaveStore.Save(campaign,path);string message;World loaded=SaveStore.Load(path,out message);Check(loaded.Data.Age==7&&loaded.Data.Buildings.Count==campaign.Data.Buildings.Count&&loaded.Data.Research[12],"Sauvegarde et rechargement de toute la progression");
    campaign.Gather();SaveStore.Save(campaign,path);File.WriteAllText(path,"invalide");loaded=SaveStore.Load(path,out message);Check(message!=null&&loaded.Data.Age==7&&File.ReadAllText(path)=="invalide"&&Directory.GetFiles(directory,"partie.xml.illisible-*").Length==1,"Restauration backup et conservation du fichier illisible");
    File.WriteAllText(path+".bak","invalide");bool failed=false;try{SaveStore.Load(path,out message);}catch(InvalidDataException){failed=true;}Check(failed&&File.ReadAllText(path)=="invalide","Deux fichiers corrompus proteges");
   } finally {foreach(string file in Directory.GetFiles(directory))File.Delete(file);Directory.Delete(directory);}
   SaveData invalid=new SaveData();invalid.Money=double.NaN;bool rejected=false;try{new World(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"Sauvegarde aux valeurs invalides rejetee");
   Console.WriteLine(count+" verifications reussies.");return 0;
  }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
 }
}
