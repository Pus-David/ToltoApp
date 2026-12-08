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


Console.WriteLine("3. Aggregációs statisztikák:");

int osszesToltes = toltok.Sum(t => t.NapiToltesDb);
double atlagAr = toltok.Average(t => t.ArFtKWh);
int maxTeljesitmeny = toltok.Max(t => t.TeljesitmenyKW);
int minTeljesitmeny = toltok.Min(t => t.TeljesitmenyKW);

Console.WriteLine($"Összes napi töltés a hálózatban: {osszesToltes} db");
Console.WriteLine($"Átlagos töltési ár: {atlagAr.ToString("F1", CultureInfo.GetCultureInfo("hu-HU"))} Ft/kWh");
Console.WriteLine($"Legnagyobb teljesítmény: {maxTeljesitmeny} kW");
Console.WriteLine($"Legkisebb teljesítmény: {minTeljesitmeny} kW");
Console.WriteLine();


Console.WriteLine("4. Elemkeresés és szélsőértékek:");

var legdragabb = toltok.OrderByDescending(t => t.ArFtKWh).First();

Console.WriteLine($"Legdrágább töltő: {legdragabb.Azonosito} - {legdragabb.Varos} ({legdragabb.ArFtKWh} Ft/kWh)");

var legkevesebb = toltok.OrderBy(t => t.NapiToltesDb).First();

Console.WriteLine($"Legkevesebb napi töltés: {legkevesebb.Azonosito} - {legkevesebb.Varos} ({legkevesebb.NapiToltesDb} db)");

var keresett = toltok.FirstOrDefault(t => t.Azonosito == "CH-107");

if (keresett != null)
{
    Console.WriteLine($"CH-107 azonosítójú töltő: {keresett.Varos} ({keresett.Tipus}, {keresett.TeljesitmenyKW} kW)");
}

var nemUzemeloHPC = toltok.FirstOrDefault(t => t.Tipus == "HPC" && !t.Uzemel);

if (nemUzemeloHPC != null)
{
    Console.WriteLine($"Első nem üzemelő HPC töltő: {nemUzemeloHPC.Azonosito} ({nemUzemeloHPC.Varos})");
}

Console.WriteLine();


Console.WriteLine("5. Logikai vizsgálatok:");

bool van350 = toltok.Any(t => t.TeljesitmenyKW >= 350);
bool mindenAr150 = toltok.All(t => t.ArFtKWh > 150);

List<string> varosok = toltok.Select(t => t.Varos).Distinct().ToList();

bool vanSzolnok = varosok.Contains("Szolnok");

Console.WriteLine($"Van 350 kW-os töltőállomás: {(van350 ? "Igen" : "Nem")}");
Console.WriteLine($"Minden töltő ára 150 Ft/kWh feletti: {(mindenAr150 ? "Igen" : "Nem")}");
Console.WriteLine($"Szerepel Szolnok a városok között: {(vanSzolnok ? "Szerepel" : "Nem szerepel")}");

Console.WriteLine();


Console.WriteLine("6. Városonkénti összesítés:");

var csoportok = toltok.GroupBy(t => t.Varos);

foreach (var csoport in csoportok)
{
    int darab = csoport.Count();
    int napiOsszes = csoport.Sum(t => t.NapiToltesDb);

    Console.WriteLine($"- {csoport.Key}: {darab} db állomás | Összes napi töltés: {napiOsszes} db");
}

Console.WriteLine();


var uzemeloToltok = toltok
    .Where(t => t.Uzemel)
    .OrderBy(t => t.Azonosito)
    .Select(t => $"{t.Azonosito};{t.Varos};{t.Tipus};{t.TeljesitmenyKW};{t.ArFtKWh}")
    .ToList();

uzemeloToltok.Insert(0, "Azonosito;Varos;Tipus;TeljesitmenyKW;ArFtKWh");

File.WriteAllLines("uzemelo_toltok.txt", uzemeloToltok);

Console.WriteLine("Az uzemelo_toltok.txt fájl sikeresen elkészült.");