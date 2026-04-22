using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_7_Csharp_Figury2
{
    public class Kwadrat : Prostokat
    {
       public Kwadrat(string color, Punkt p1, int bok) : base(color, p1, new Punkt(p1.GetX()+bok, p1.GetY()-bok))
       {

       }
       public override string ToString()
       {
           return $"Kwadrat:{base.ToString()}";
       }
    }
}
