using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5_Kartoteka_Csharp.kartoteka.mockup
{
    internal class Kartoteka : IKartoteka
    {
        public bool czyZawiera(Osoba O)
        {
            return true;
        }

        public void dodaj(Osoba O)
        {
        }

        public Osoba pobierz(int index)
        {
            return new Osoba("Gall", "Anonim");
        }

        public int rozmiar()
        {
            throw new NotImplementedException();
        }

        public void usun(Osoba O)
        {
        }
        //public override bool Equals(Object obj)
        //{
        //    if (!(obj is Osoba))
        //        return false;
        //    else
        //        return true;

        //}
    }
}
