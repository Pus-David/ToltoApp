using ToltoApp;

List<Toltoallomas> toltok = new List<Toltoallomas>();
int hibasSorokSzama = 0;
int szazotvenfelett = 0;

foreach (var sor in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] adatok = sor.Split("|");

    if (adatok[4] <= 150)
    {
        szazotvenfelett++;
    }
}

Console.WriteLine($"Beolvasott töltőállomások száma: {adatok.Length} db");