using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_7_Csharp_Figury2
{
    public class Prostokat : Czworokat
    {
        public Prostokat(string color, Punkt p1, Punkt p3) : base(color, p1, new Punkt(p3.GetX(), p1.GetY()), p3, new Punkt(p1.GetX(), p3.GetY()))
        {

        }
        public override string ToString()
        {
            return $"Prostokat: {base.ToString()}";
        }
    }
}
