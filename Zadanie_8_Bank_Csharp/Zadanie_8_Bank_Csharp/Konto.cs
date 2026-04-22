using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_8_Bank_Csharp
{
    class Konto
    {
        private string nr;
        private double saldo;
        public Konto(string nr, double saldo)
        {
            this.nr = nr;
            this.saldo = saldo;
        }
        public string GetNr()
        {
            return nr;
        }
        public double GetSaldo()
        {
            return saldo;
        }
        public void Wplac(double kwota)
        {
            saldo = saldo + kwota;
        }
        public void Wyplac(double kwota)
        {
            saldo = saldo - kwota;
        }
    }
}
