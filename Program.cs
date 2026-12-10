
using RepterApp;

List<Jarat> jaratok = new List<Jarat>();
int ezerfelett = 0;

foreach (var sor in File.ReadAllLines("jaratok.txt").Skip(1))
{
    var adatok = sor.Split('|');
    Jarat jaratAdatok = new Jarat(

        adatok[0],
        adatok[1],
        adatok[2],
        int.Parse(adatok[3]),
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
        );
    jaratok.Add(jaratAdatok);
}

Console.WriteLine($"Beolvasott járatok száma: {jaratok.Count} db");
Console.WriteLine();

Console.WriteLine("1. Szűrés és egyedi értékek:");

ezerfelett = jaratok.Count(j => j.Pontos == true && j.TavolsagKm >= 1000);
Console.WriteLine($"Pontos, legalább 1000 km-es járatok: {ezerfelett} db" );

var tarsasagok = jaratok.Select(j => j.Legitarsasag).Distinct();
Console.WriteLine($"Előforduló légitársaságok: {string.Join(", ",tarsasagok)}");
Console.WriteLine();


Console.WriteLine("2. Top 3 legtöbb utast szállító járat:");
var top3 = jaratok.OrderByDescending(j => j.UtasokSzama ).Take(3);
foreach(var jarat in top3)
{
    Console.WriteLine(jarat);
}
Console.WriteLine();


Console.WriteLine("3. Aggregációs statisztikák:");
int osszUtas = jaratok.Sum(j => j.UtasokSzama);
double atlagjegyAr = Math.Round(jaratok.Average(j => j.JegyArEur), 1);
int leghosszabbJarat = jaratok.Max(j => j.TavolsagKm);
int legrovidebbJarat = jaratok.Min(j => j.TavolsagKm);
Console.WriteLine($"Összes utas: {osszUtas}");
Console.WriteLine($"Átlagos jegyár: {atlagjegyAr} EUR");
Console.WriteLine($"Leghosszabb távolság: {leghosszabbJarat} km");
Console.WriteLine($"Legrovidebb távolság: {legrovidebbJarat} km");
Console.WriteLine();


Console.WriteLine("4. Elemkeresés és szélsőértékek:");
int legdragabbJaratAr = jaratok.Max(j => j.JegyArEur);
var legdragabbJarat = jaratok.First(j => j.JegyArEur == legdragabbJaratAr);
Console.WriteLine($"Legdragabb járat: {legdragabbJarat.JaratSzam} - {legdragabbJarat.Celallomas} {legdragabbJaratAr} EUR");
int legkevesebbutas = jaratok.Min(j => j.UtasokSzama);
var legkevesebbutasJarat = jaratok.First(j => j.UtasokSzama == legkevesebbutas);
Console.WriteLine($"Legkevesebb utas: {legkevesebbutasJarat.JaratSzam} - {legkevesebbutasJarat.Legitarsasag} {legkevesebbutas} utas");

var keresett = jaratok.FirstOrDefault(j => j.JaratSzam == "AF-807");
if (keresett != null)
{
    Console.WriteLine($"Keresett járat: {keresett}");
}
else
{
    Console.WriteLine("Nincs ilyen járat.");
}