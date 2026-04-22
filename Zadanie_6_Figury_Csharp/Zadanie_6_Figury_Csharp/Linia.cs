using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_6_Figury_Csharp
{
    class Linia
    {
        private Punkt p1, p2;
        public Linia()
        {
            this.p1 = new Punkt();
            this.p2 = new Punkt();
        }
        public Linia(Punkt p1, Punkt p2)
        {
            this.p1 = new Punkt(p1);
            this.p2 = new Punkt(p2);
        }
        public Linia(Linia l1)
        {
            this.p1 = l1.p1;
            this.p2 = l1.p2;

        }
        public void Przesun(int dx, int dy)
        {
            p1.Przesun(dx, dy);
            p2.Przesun(dx, dy);
        }
        public override string ToString()
        {
            return p1.ToString() + " " + p2.ToString();
        }
    }
}
