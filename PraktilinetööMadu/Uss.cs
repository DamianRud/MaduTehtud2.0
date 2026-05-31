using System.Collections.Generic;
using System.Linq;

namespace PraktilinetööMadu
{
    public class Uss
    {
        private List<Punkt> keha = new List<Punkt>();
        public Suund PraeguneSuund { get; set; }

        public Uss(int algX, int algY, int pikkus)
        {
            PraeguneSuund = Suund.Paremale;

            for (int i = 0; i < pikkus; i++)
            {
                ConsoleColor värv = (i == 0) ? ConsoleColor.Green : ConsoleColor.DarkGreen;
                Punkt p = new Punkt(algX - i, algY, '*', värv);
                keha.Add(p);
                p.Joonista();
            }
        }

        public void Liigu()
        {
            Punkt pea = keha.First();
            Punkt uusPea = new Punkt(pea.X, pea.Y, '*', ConsoleColor.Green);

            switch (PraeguneSuund)
            {
                case Suund.Paremale: uusPea.X++; break;
                case Suund.Vasakule: uusPea.X--; break;
                case Suund.Alla: uusPea.Y++; break;
                case Suund.Üles: uusPea.Y--; break;
            }

            keha[0] = new Punkt(pea.X, pea.Y, '*', ConsoleColor.DarkGreen);
            keha[0].Joonista();

            keha.Insert(0, uusPea);
            uusPea.Joonista();

            Punkt saba = keha.Last();
            saba.Kustuta();
            keha.Remove(saba);
        }

        public Punkt HangiPea()
        {
            return keha.First();
        }

        public void Kasva()
        {
            keha.Add(new Punkt(keha.Last().X, keha.Last().Y, '*', ConsoleColor.DarkGreen));
        }
    }
}