using System.Globalization;
using ToltoApp;

List<Toltoallomas> toltok = new List<Toltoallomas>();

int hibasSorokSzama = 0;
int szazotvenfelett = 0;

// Beolvasás
foreach (var sor in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] adatok = sor.Split('|');

    Toltoallomas tolto = new Toltoallomas(
        adatok[0],
        adatok[1],
        adatok[2],
        int.Parse(adatok[3]),
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );

    toltok.Add(tolto);
}

Console.WriteLine($"Beolvasott töltőállomások száma: {toltok.Count} db");
Console.WriteLine();


Console.WriteLine("1. Szűrés és egyedi értékek:");

szazotvenfelett = toltok.Count(t => t.Uzemel && t.TeljesitmenyKW >= 150);

Console.WriteLine($"Üzemelő, legalább 150 kW-os töltők: {szazotvenfelett} db");

var tipusok = toltok.Select(t => t.Tipus).Distinct();

Console.WriteLine($"Előforduló töltőtípusok: {string.Join(", ", tipusok)}");
Console.WriteLine();


Console.WriteLine("2. Top 3 legtöbbet használt töltőállomás:");

var top3 = toltok
    .OrderByDescending(t => t.NapiToltesDb)
    .Take(3);

foreach (var tolto in top3)
{
    Console.WriteLine(tolto);
}

Console.WriteLine();

