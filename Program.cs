using KonferenciaBerles;
List<Teremberles> Adatok=new List<Teremberles>();
foreach(string sor in File.ReadAllLines("berlesek.txt").Skip(1))
{
    Adatok.Add(new Teremberles(sor));
}

