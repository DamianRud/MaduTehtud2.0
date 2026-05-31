using System;
using System.Collections.Generic;
using System.Text;

namespace PraktilinetööMadu
{
    public class Toit

    {
        private Random rnd = new Random();
        private int ekraaniLaius;
        private int ekraaniKõrgus;
        public Punkt Asukoht { get; private set; }

        // Nimekiri erksatest toiduvärvidest
        private ConsoleColor[] värvid = {
        ConsoleColor.Red,
        ConsoleColor.Magenta,
        ConsoleColor.Yellow,
        ConsoleColor.Cyan,
        ConsoleColor.White
    };

        public Toit(int laius, int kõrgus)
        {
            ekraaniLaius = laius;
            ekraaniKõrgus = kõrgus;
            LooUusToit();
        }

        public void LooUusToit()
        {
            int x = rnd.Next(2, ekraaniLaius - 2);
            int y = rnd.Next(2, ekraaniKõrgus - 2);
            ConsoleColor juhuslikVärv = värvid[rnd.Next(värvid.Length)]; // juhuslik värv
            Asukoht = new Punkt(x, y, '@', juhuslikVärv);
            Asukoht.Joonista();
        }
    }
}