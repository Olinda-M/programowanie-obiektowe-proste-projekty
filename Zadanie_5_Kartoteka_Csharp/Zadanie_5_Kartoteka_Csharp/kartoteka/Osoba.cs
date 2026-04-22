using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5_Kartoteka_Csharp.kartoteka
{
    internal class Osoba
    {
        public string imie { get; set; }
        public string nazwisko { get; set; }
        public Osoba(string Imie, string Nazwisko)
        {
            imie = Imie;
            nazwisko = Nazwisko;
        }
    }
}
