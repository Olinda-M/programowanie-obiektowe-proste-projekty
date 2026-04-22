using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_8_Bank_Csharp
{
    class Bank
    {
        private List<Klient> klient = new List<Klient>();

        public void DodajKlienta(Klient k)
        {
            klient.Add(k);
        }
        public List<Klient> GetKlient()
        {
            return klient;
        }

    }
}
