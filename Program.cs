using RepterApp;

List<Jarat> jaratok = new List<Jarat>();

foreach (var sor in File.ReadAllLines("jaratok.csv"))
{
    var adatok = sor.Split(';');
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

Console.WriteLine($"Beolvasott járatok száma: {jaratok.Count}");