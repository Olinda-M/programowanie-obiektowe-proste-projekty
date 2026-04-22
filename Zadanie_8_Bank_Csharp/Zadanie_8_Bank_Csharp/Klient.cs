using System.Collections.Generic;

namespace Zadanie_8_Bank_Csharp
{
    class Klient
    {
        private List<Konto> konto = new List<Konto>();

        public void DodajKonto(Konto k)
        {
            konto.Add(k);
        }
        public List<Konto> GetKonta()
        {
            return konto;
        }
    }
}
