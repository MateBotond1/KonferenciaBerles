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

