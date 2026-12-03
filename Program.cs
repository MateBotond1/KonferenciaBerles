using KonferenciaBerles;
List<Teremberles> Adatok=new List<Teremberles>();
Console.WriteLine("Rögzített terembérlések:");
foreach(string sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    Adatok.Add(new Teremberles(sor));
}
foreach(Teremberles aktualis in Adatok)
{
    Console.WriteLine(aktualis);
}
Teremberles legjobb = Adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Konferenciaközpont teljes bevétele: {Adatok.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb bérlés: {Adatok.Min(x=>x.BereltOrak)} óra, leghosszabb bérlés: {Adatok.Max(x=>x.BereltOrak)} óra");
Console.WriteLine($"Átlagos résztvevői létszám: {Adatok.Average(x=>x.ResztvevokSzama):F1} fő");
Console.WriteLine($"Legtöbbet fizető cég: {legjobb.CegNev} ({legjobb.FizetendoOsszeg()} Ft)");
int kaveszunetes = Adatok.Count(x => x.KaveSzunet == true);
Console.WriteLine($"Kávészünetes bérlések száma: {kaveszunetes} db");
Console.WriteLine("\nNAGYTEREM bérlések:");
List<Teremberles> nagyterem = Adatok.Where(x => x.TeremTipus == "NAGYTEREM").ToList();
foreach (var sor in nagyterem)
{
    Console.WriteLine($"{sor.CegNev} ({sor.ResztvevokSzama} fő)");
}
Console.WriteLine("\nEldöntés:");
bool eldontes = Adatok.Any(x => x.FizetendoOsszeg() >= 300000);
if (eldontes == true)
{
    Console.WriteLine("Volt 300 000 Ft feletti bérlés: Igen");
}
else
{
    Console.WriteLine("Volt 300 000 Ft feletti bérlés: Nem");
}
Console.WriteLine("\nTop 3 legnagyobb létszámú rendezvény:");
List<Teremberles> top3=Adatok.OrderByDescending(x=> x.ResztvevokSzama).Take(3).ToList();
for (int i = 0; i < top3.Count; i++)
{
    Console.WriteLine($"{i+1}. {top3[i].CegNev} - {top3[i].ResztvevokSzama} fő");
}