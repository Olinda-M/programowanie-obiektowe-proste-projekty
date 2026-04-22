using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_6_Figury_Csharp
{
    internal class Trojkat
    {
        private Linia l1, l2, l3;
        public Trojkat()
        {
            this.l1 = new Linia();
            this.l2 = new Linia();
            this.l3 = new Linia();
        }
        public Trojkat(Linia l1, Linia l2, Linia l3)
        {
            this.l1 = new Linia(l1);
            this.l2 = new Linia(l2);
            this.l3 = new Linia(l3);
        }
        public Trojkat(Trojkat t)
        {
            l1 = t.l1;
            l2 = t.l2;
            l3 = t.l3;
 
        }
        public void Przesun(int dx, int dy)
        {
            l1.Przesun(dx, dy);
            l2.Przesun(dx, dy);
            l3.Przesun(dx, dy);
        }
        public override string ToString()
        {
            return l1 + " " + l2 + " " + l3;
        }
    }
}
