using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_9_FiguryMetodyWirtualne_Csharp
{
    public class Kolo : Figura
    {
        private double r;
        private Punkt srodek;

        public Kolo(Punkt srodek, double r)
        {
            this.srodek = srodek;
            this.r = r;
        }
        public override double Pole()
        {
            return Convert.ToDouble(3.14*r*r);
        }
        public override double Obwod()
        {
            return Convert.ToDouble(2*3.14*r);
        }
        public override void Przesun(int dx, int dy)
        {
            srodek.Przesun(dx, dy);
        }
        public override void Skaluj(int skala)
        {
            srodek.Skaluj(skala);

        }
        public Kolo()
        {

        }
    }
}
