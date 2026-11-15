
class Program
{
    static void Main(string[] args)
    {
        string[] postacie = {
            "Arthas;160;22;25",
            "Lyra;90;42;8",
            "Borin;120;28;15",
            "Kael;145;29;22",
            "Mira;95;38;9",
            "Nora;115;25;17",
            "Ragnar;170;33;27",
            "Nyx;85;45;7"
        };

        int licznikTank = 0;
        int licznikZabojca = 0;
        int licznikZrownowazony = 0;

        string maxAtkNazwa = "";
        int maxAtkWartosc = -1;

        int sumaHp = 0;

        Console.WriteLine("========== LISTA POSTACI ==========");
        for (int i = 0; i < postacie.Length; i++)
        {
            string[] daneWstepne = postacie[i].Split(';');
            Console.WriteLine($"{i + 1}. {daneWstepne[0]}");
        }
        Console.WriteLine();
        Console.WriteLine("========== ANALIZA STATYSTYK ==========");

        foreach (string wpis in postacie)
        {
            string[] elementy = wpis.Split(';');
            
            string nazwa = elementy[0];
            
            int hp = int.Parse(elementy[1]);
            int atk = int.Parse(elementy[2]);
            int def = int.Parse(elementy[3]);

            string rola = "";
            if (hp >= 140 && def >= 20)
            {
                rola = "Tank";
                licznikTank++;
            }
            else if (atk >= 35)
            {
                rola = "Zabójca";
                licznikZabojca++;
            }
            else
            {
                rola = "Zrównoważony";
                licznikZrownowazony++;
            }

            if (atk > maxAtkWartosc)
            {
                maxAtkWartosc = atk;
                maxAtkNazwa = nazwa;
            }

            sumaHp += hp;

            Console.WriteLine($"Postać: {nazwa}");
            Console.WriteLine($"HP: {hp} | ATK: {atk} | DEF: {def}");
            Console.WriteLine($"Rola: {rola}");
            Console.WriteLine();
        }

        double sredniaHp = (double)sumaHp / postacie.Length;

        Console.WriteLine("========== PODSUMOWANIE ==========");
        Console.WriteLine($"Liczba postaci: {postacie.Length}");
        Console.WriteLine();
        Console.WriteLine($"Tankowie: {licznikTank}");
        Console.WriteLine($"Zabójcy: {licznikZabojca}");
        Console.WriteLine($"Zrównoważeni: {licznikZrownowazony}");
        Console.WriteLine();
        Console.WriteLine($"Największy atak: {maxAtkNazwa} ({maxAtkWartosc} ATK)");
        Console.WriteLine();
        Console.WriteLine($"Średnia liczba HP: {sredniaHp}");
    }
}
