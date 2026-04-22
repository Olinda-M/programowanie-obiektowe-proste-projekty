using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5_Kartoteka_Csharp.kartoteka.impl
{
    internal class Kartoteka : IKartoteka
    {
        private List<Osoba> ListaOsob = new List<Osoba>();

        public bool czyZawiera(Osoba O)
        {
            return ListaOsob.Contains(O);
        }

        public void dodaj(Osoba O)
        {
            ListaOsob.Add(O);
        }

        public Osoba pobierz(int index)
        {
            return ListaOsob.ElementAt(index);
        }

        public int rozmiar()
        {
            return ListaOsob.Count;
        }

        public void usun(Osoba O)
        {
            ListaOsob.Remove(O);
        }
        public void wypisz() 
        { 
            //for (int i = 0; i < ListaOsob.Count; i++)
            //{
            //    Osoba konkretnaOsoba = ListaOsob.ElementAt(i);
            //    Console.WriteLine(konkretnaOsoba.getImie()+ " "+ konkretnaOsoba.getNazwisko());
            //}
            foreach (Osoba osoba in ListaOsob)
            {
                Console.WriteLine(osoba.imie + " " + osoba.nazwisko);
            }
        }
    }
}
