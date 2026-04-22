using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_7_Csharp_Figury2
{
    public class Trojkat : Figura
    {
        protected Linia l1, l2, l3;
        public Trojkat(string color, Punkt p1, Punkt p2, Punkt p3) : base(color)
        {
            l1 = new Linia(p1, p2);
            l2 = new Linia(p2, p3);
            l3 = new Linia(p3, p1);
        }
        override public string ToString()
        {
            return $"Trojkat: {l1}, {l2}, {l3}";
        }
    } 
}
