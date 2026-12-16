    class Program
    {
        static void Main(string[] args)
        {
            string[,] mapa = new string[3, 3]
            {
                { "P", ".", "." },
                { ".", "X", "." },
                { ".", ".", "X" }
            };

            Console.WriteLine("=== MAPA GRY ===");
            for (int wiersz = 0; wiersz < mapa.GetLength(0); wiersz++)
            {
                for (int kolumna = 0; kolumna < mapa.GetLength(1); kolumna++)
                {
                    Console.Write(mapa[wiersz, kolumna]);
                    if (kolumna < mapa.GetLength(1) - 1)
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            List<string> druzyna = new List<string>();
            druzyna.Add("Wojownik");
            druzyna.Add("Mag");
            druzyna.Add("Lucznik");

            Console.WriteLine("=== DRUZYNA ===");
            foreach (string bohater in druzyna)
            {
                Console.WriteLine(bohater);
            }

            Console.WriteLine();

            string nowaPostac = "Paladyn";
            druzyna.Add(nowaPostac);
            Console.WriteLine($"Dodano: {nowaPostac}");

            string usuwanaPostac = "Mag";
            druzyna.Remove(usuwanaPostac);
            Console.WriteLine($"Usunieto: {usuwanaPostac}");

            Console.WriteLine();
            Console.WriteLine("Aktualna druzyna:");
            foreach (string bohater in druzyna)
            {
                Console.WriteLine(bohater);
            }

            Console.WriteLine();
            Console.WriteLine($"Liczba postaci: {druzyna.Count}");
            Console.WriteLine();

            Dictionary<string, int> poziomyBohaterow = new Dictionary<string, int>
            {
                { "Wojownik", 5 },
                { "Lucznik", 3 },
                { "Paladyn", 1 }
            };

            poziomyBohaterow["Wojownik"] += 1;

            Console.WriteLine("=== POZIOMY POSTACI ===");
            foreach (KeyValuePair<string, int> wpis in poziomyBohaterow)
            {
                Console.WriteLine($"{wpis.Key}: poziom {wpis.Value}");
            }

            Console.WriteLine();

            string szukanaPostac = "Mag";
            bool czyIstnieje = poziomyBohaterow.ContainsKey(szukanaPostac);
            string odpowiedz = czyIstnieje ? "Tak" : "Nie";
            Console.WriteLine($"Czy {szukanaPostac} istnieje w slowniku? {odpowiedz}");
        }
    }