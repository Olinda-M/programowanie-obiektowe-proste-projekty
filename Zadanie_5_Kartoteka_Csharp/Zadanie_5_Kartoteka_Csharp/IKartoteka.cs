using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zadanie_5_Kartoteka_Csharp.kartoteka;

namespace Zadanie_5_Kartoteka_Csharp
{
    internal interface IKartoteka
    {
        public void dodaj(Osoba O);
        public void usun(Osoba O);
        public int rozmiar();
        public bool czyZawiera(Osoba O);
        public Osoba pobierz(int index);
    }

}
