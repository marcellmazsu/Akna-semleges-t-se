using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("AKNA SEMLEGESÍTÉS");

        int oszlopok = SzamotBeker("Adja meg az oszlopok számát (5-70): ", 5, 70);
        int sorok = SzamotBeker("Adja meg a sorok számát (5-20): ", 5, 20);

        int maxAkna = (sorok * oszlopok) / 10;
        if (maxAkna < 1) maxAkna = 1;

        int megmaradtAknak = SzamotBeker($"Adja meg az aknák számát (1-{maxAkna}): ", 1, maxAkna);
        int osszesAkna = megmaradtAknak;

        // 0 = üres, 1 = aktív akna, 2 = semlegesített akna, 3 = mellélövés
        int[,] terkep = new int[sorok, oszlopok];
        Random veletlen = new Random();

        int elhelyezett = 0;
        while (elhelyezett < osszesAkna)
        {
            int r = veletlen.Next(sorok);
            int c = veletlen.Next(oszlopok);
            if (terkep[r, c] == 0)
            {
                terkep[r, c] = 1;
                elhelyezett++;
            }
        }

        int lovesekSzama = 0;
        int semlegesitettAknak = 0;
        string utolsoUzenet = "";

        while (true)
        {
            Console.Clear();
            AllapotKiir(lovesekSzama, megmaradtAknak, semlegesitettAknak);

            if (utolsoUzenet.Length > 0)
            {
                Console.WriteLine(utolsoUzenet);
            }

            if (megmaradtAknak == 0)
            {
                Console.WriteLine("Gratulálok! Minden aknát semlegesített, győzött!");
                break;
            }

            if (!KoordinatatBeker($"Lövés oszlopa (1-{oszlopok}): ", 1, oszlopok, terkep, lovesekSzama, megmaradtAknak, semlegesitettAknak, out int lovesX))
            {
                Console.WriteLine("Kilépett a játékból.");
                break;
            }

            if (!KoordinatatBeker($"Lövés sora (1-{sorok}): ", 1, sorok, terkep, lovesekSzama, megmaradtAknak, semlegesitettAknak, out int lovesY))
            {
                Console.WriteLine("Kilépett a játékból.");
                break;
            }

            int x = lovesX - 1;
            int y = lovesY - 1;
            lovesekSzama++;

            if (terkep[y, x] == 1)
            {
                terkep[y, x] = 2;
                megmaradtAknak--;
                semlegesitettAknak++;
                utolsoUzenet = "Találat! Az akna semlegesítve.";
            }
            else if (terkep[y, x] == 2)
            {
                utolsoUzenet = "Ezt az aknát már eltalálta!";
            }
            else
            {
                if (terkep[y, x] == 0)
                {
                    terkep[y, x] = 3;
                }
                string szomszedJelzes = KeresomuszerSzomszedok(terkep, y, x);
                utolsoUzenet = $"Üres mező.\n{szomszedJelzes}";
            }
        }
    }

    static int SzamotBeker(string uzenet, int min, int max)
    {
        while (true)
        {
            Console.Write(uzenet);
            int szam = int.Parse(Console.ReadLine()!.Trim());
            if (szam >= min && szam <= max)
            {
                return szam;
            }
            Console.WriteLine($"Érvénytelen érték! A megengedett tartomány: {min}-{max}.");
        }
    }

    static bool KoordinatatBeker(string uzenet, int min, int max, int[,] terkep, int lovesek, int megmaradt, int semlegesitett, out int ertek)
    {
        while (true)
        {
            Console.Write(uzenet);
            string bemenet = Console.ReadLine()!.Trim().ToLower();

            if (bemenet == "exit")
            {
                ertek = 0;
                return false;
            }

            if (bemenet == "map")
            {
                Console.Clear();
                AllapotKiir(lovesek, megmaradt, semlegesitett);
                TerkepKiir(terkep);
                continue;
            }

            int szam = int.Parse(bemenet);
            if (szam >= min && szam <= max)
            {
                ertek = szam;
                return true;
            }

            Console.WriteLine($"Érvénytelen koordináta! Adjon meg egy {min} és {max} közötti számot.");
        }
    }

    static void AllapotKiir(int lovesek, int megmaradtAknak, int semlegesitett)
    {
        double hatekonysag = lovesek == 0 ? 0.0 : 100.0 * semlegesitett / lovesek;
        Console.WriteLine("AKNA SEMLEGESÍTÉS");
        Console.WriteLine($"Lövések: {lovesek} | Megmaradt aknák: {megmaradtAknak} | Hatékonyság: {hatekonysag:0.##}%");
    }

    static void TerkepKiir(int[,] terkep)
    {
        int sorok = terkep.GetLength(0);
        int oszlopok = terkep.GetLength(1);

        Console.Write("  ");
        for (int c = 1; c <= oszlopok; c++)
        {
            Console.Write($"{c} ");
        }
        Console.WriteLine();

        for (int r = 0; r < sorok; r++)
        {
            Console.Write($"{r + 1} ");
            for (int c = 0; c < oszlopok; c++)
            {
                char jel = '.';
                if (terkep[r, c] == 2)
                {
                    jel = 'X';
                }
                else if (terkep[r, c] == 3)
                {
                    jel = 'o';
                }
                Console.Write($"{jel} ");
            }
            Console.WriteLine();
        }

        Console.WriteLine(". érintetlen   o mellélövés   X találat");
    }
    static string KeresomuszerSzomszedok(int[,] terkep, int y, int x)
    {
        int sorok = terkep.GetLength(0);
        int oszlopok = terkep.GetLength(1);

        (int dy, int dx, string irany)[] iranyok =
        {
            (-1,  0, "északra"),
            (-1,  1, "északkeletre"),
            ( 0,  1, "keletre"),
            ( 1,  1, "délkeletre"),
            ( 1,  0, "délre"),
            ( 1, -1, "délnyugatra"),
            ( 0, -1, "nyugatra"),
            (-1, -1, "északnyugatra")
        };

        string eredmeny = "";

        foreach (var (dy, dx, irany) in iranyok)
        {
            int celY = y + dy;
            int celX = x + dx;

            if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
            {
                if (terkep[celY, celX] == 1)
                {
                    if (eredmeny.Length > 0) eredmeny += "\n";
                    eredmeny += $"Akna {irany}.";
                }
            }
        }

        return eredmeny.Length == 0 ? "A vizsgált mezőkön nincs akna." : eredmeny;
    }
}
