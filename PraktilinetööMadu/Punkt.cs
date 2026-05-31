using System;
using System.Collections.Generic;
using System.Text;

namespace PraktilinetööMadu
{
    public enum Suund
    {
        Üles, Alla, Vasakule, Paremale
    }

    public class Punkt
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char Sümbol { get; set; }
        public ConsoleColor Värv { get; set; }

        public Punkt(int x, int y, char sümbol, ConsoleColor värv = ConsoleColor.White)
        {
            X = x;
            Y = y;
            Sümbol = sümbol;
            Värv = värv;
        }

        public void Joonista()
        {
            Console.ForegroundColor = Värv;
            Console.SetCursorPosition(X, Y);
            Console.Write(Sümbol);
            Console.ResetColor();
        }

        public void Kustuta()
        {
            Console.SetCursorPosition(X, Y);
            Console.Write(' ');
        }
    }
}

