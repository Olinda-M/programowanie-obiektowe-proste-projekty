using System;
using Zadanie_5_Kartoteka_Csharp.kartoteka;
using Zadanie_5_Kartoteka_Csharp.kartoteka.impl;

namespace Zadanie_5_Kartoteka_Csharp
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Osoba o = new Osoba("Gal", "anana");
            Kartoteka k = new Kartoteka();
            k.dodaj(o);
            k.dodaj(new Osoba("Imie", "Nazwisko"));
            k.wypisz();
            k.rozmiar();         
            //k.usun(o);
            Console.WriteLine(o.GetHashCode());
            Console.WriteLine(k.pobierz(0).GetHashCode());
            Console.WriteLine(k.czyZawiera(o));
        }
    }
}
