using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_7_Csharp_Figury2
{
    public class Czworokat : Figura
    {
        protected Linia l1, l2, l3, l4;
        public Czworokat(string color, Punkt p1, Punkt p2, Punkt p3, Punkt p4) : base(color)
        {
            l1 = new Linia(p1, p2);
            l2 = new Linia(p2, p3);
            l3 = new Linia(p3, p4);
            l4 = new Linia(p4, p1);
        }
        override public string ToString()
        {
            return $"Czworokat: {l1}, {l2}, {l3}, {l4}";
        }
    }
}
