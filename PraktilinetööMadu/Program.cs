using System;
using System.Threading;

namespace PraktilinetööMadu
{
    class Program
    {
        // Kuvab algusekraani enne mängu algust
        static void NäitaAlgusekraan()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("  ██████╗ ███╗   ██╗ █████╗ ██╗  ██╗███████╗");
            Console.WriteLine("  ██╔════╝████╗  ██║██╔══██╗██║ ██╔╝██╔════╝");
            Console.WriteLine("  ███████╗██╔██╗ ██║███████║█████╔╝ █████╗  ");
            Console.WriteLine("  ╚════██║██║╚██╗██║██╔══██║██╔═██╗ ██╔══╝  ");
            Console.WriteLine("  ███████║██║ ╚████║██║  ██║██║  ██╗███████╗");
            Console.WriteLine("  ╚══════╝╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("            ~ Ussimäng / Snake ~");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("  Vajuta Enter, et alustada...");
            Console.ResetColor();
            Console.ReadLine();
            Console.Clear();
        }

        static void Main()
        {
            // Näitame algusekraani
            NäitaAlgusekraan();

            // Küsime raskusastet
            Console.WriteLine("Vali raskus (1-3): ");
            int tase = int.Parse(Console.ReadLine());
            MänguSeaded seaded = new MänguSeaded(tase);

            // Seadistame konsooli akna suuruse
            Console.SetWindowSize(seaded.Laius + 2, seaded.Kõrgus + 2);
            Console.CursorVisible = false;

            // Loome mängu objektid
            Kaart kaart = new Kaart(seaded.Laius, seaded.Kõrgus);
            Uss uss = new Uss(seaded.Laius / 2, seaded.Kõrgus / 2, 3); // Keskelt algus
            Toit toit = new Toit(seaded.Laius, seaded.Kõrgus);
            int Punktid = 0;

            // Joonistame seinte kaardi
            kaart.Joonista();

            // MÄNGU PEATSÜKKEL
            while (true)
            {
                // Loeme klahvivajutust
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo klahv = Console.ReadKey(true);

                    // Muudame suunda – tagurpidi liikumine on keelatud
                    if (klahv.Key == ConsoleKey.UpArrow && uss.PraeguneSuund != Suund.Alla)
                        uss.PraeguneSuund = Suund.Üles;
                    else if (klahv.Key == ConsoleKey.DownArrow && uss.PraeguneSuund != Suund.Üles)
                        uss.PraeguneSuund = Suund.Alla;
                    else if (klahv.Key == ConsoleKey.LeftArrow && uss.PraeguneSuund != Suund.Paremale)
                        uss.PraeguneSuund = Suund.Vasakule;
                    else if (klahv.Key == ConsoleKey.RightArrow && uss.PraeguneSuund != Suund.Vasakule)
                        uss.PraeguneSuund = Suund.Paremale;
                }

                // Liigutame ussi
                uss.Liigu();
                Punkt pea = uss.HangiPea();

                // Kontrollime kokkupõrget seinaga
                if (kaart.Takistused.Exists(t => t.X == pea.X && t.Y == pea.Y))
                {
                    Heliefektid.MängiKaotust();
                    Console.SetCursorPosition(seaded.Laius / 2 - 5, seaded.Kõrgus / 2);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("MÄNG LÄBI! Punktid: " + Punktid);
                    Console.ResetColor();
                    break;
                }

                // Kontrollime kas uss sõi toidu
                if (pea.X == toit.Asukoht.X && pea.Y == toit.Asukoht.Y)
                {
                    Punktid += 10; // Lisame 10 punkti
                    uss.Kasva();
                    toit.LooUusToit();
                    Heliefektid.MängiSöömist();

                    // Kuvame skoori ekraani ülanurgas
                    Console.SetCursorPosition(2, 0);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Punktid: " + Punktid);
                    Console.ResetColor();
                }

                // Mängu kiirus
                Thread.Sleep(seaded.KiirusMS);
            }

            // Pärast mängu lõppu küsime nime ja salvestame tulemuse
            Console.WriteLine();
            Console.Write("Sisesta oma nimi: ");
            string nimi = Console.ReadLine();
            Edetabel.Salvesta(nimi, Punktid);
            Edetabel.KuvaEdetabel();
            Console.ReadLine();
        }
    }
}