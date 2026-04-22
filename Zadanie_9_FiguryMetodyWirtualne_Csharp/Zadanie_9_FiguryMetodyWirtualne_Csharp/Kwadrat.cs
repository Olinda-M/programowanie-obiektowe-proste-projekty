using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_9_FiguryMetodyWirtualne_Csharp
{
    public class Kwadrat : Figura
    {
        Punkt p1, p2, p3, p4;
        private double bok;

        Kwadrat(double bok)
        {
            this.bok = bok; 
        }
        public override double Pole()
        {
            return Convert.ToDouble(bok * bok);
        }
        public override double Obwod()
        {
            return Convert.ToDouble(4 * bok);
        }
        public override void Przesun(int dx, int dy)
        {
            p1.Przesun(dx, dy);
            p2.Przesun(dx, dy);
            p3.Przesun(dx, dy);
            p4.Przesun(dx, dy);
        }
        public override void Skaluj(int skala)
        {
            bok = bok * skala;
            p1.Skaluj(skala);
            p2.Skaluj(skala);
            p3.Skaluj(skala);
            p4.Skaluj(skala);
        }
        public Kwadrat()
        {

        }
        public Kwadrat(Punkt p1, int bok)
        {
            this.p1 = p1;
            p2 = new Punkt(p1.GetX(), p1.GetY() - bok);
            p3 = new Punkt(p1.GetX() + bok, p1.GetY());
            p4 = new Punkt(p1.GetX() + bok, p1.GetY() - bok);
            this.bok = bok;
        }
    }
}
