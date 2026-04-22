using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_7_Csharp_Figury2
{
    public class Linia
    {
        private Punkt p1, p2;
        public Linia(Punkt p1, Punkt p2)
        {
            this.p1 = p1;
            this.p2 = p2;
        }
        public override string ToString()
        {
            return $"Linia: {p1}, {p2}";
        }
    }
}
