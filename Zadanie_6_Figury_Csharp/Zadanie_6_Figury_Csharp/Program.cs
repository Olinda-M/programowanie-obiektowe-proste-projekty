using System;
using System.Security.Cryptography.X509Certificates;
using Zadanie_6_Figury_Csharp;

namespace ConsoleApp1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Obraz o = new Obraz();
            Linia l1 = new Linia(new Punkt(0, 0), new Punkt(3, 8));
            Linia l2 = new Linia(new Punkt(0, 0), new Punkt(5, 7));
            Linia l3 = new Linia(new Punkt(5, 7), new Punkt(4, 2));
            Linia l4 = new Linia(new Punkt(5, 7), new Punkt(3, 8));

            Trojkat t = new Trojkat(l1, l2, l3);
            o.dodajTrojkat(t);
            o.dodajCzworokat(new Czworokat(l1, l2, l3, l4));
            Console.WriteLine(o);
            l1.Przesun(1, 1);
            Console.WriteLine(o);
        }
    }
}