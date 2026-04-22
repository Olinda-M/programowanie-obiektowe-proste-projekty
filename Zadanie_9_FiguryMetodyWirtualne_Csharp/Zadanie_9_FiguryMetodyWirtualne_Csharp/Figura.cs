using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_9_FiguryMetodyWirtualne_Csharp
{
    public class Figura
    {
        public Figura()
        {

        }
        public virtual void Przesun(int dx, int dy) { }
        public virtual void Skaluj(int x) { }
        public virtual double Pole() { return 0; }
        public virtual double Obwod() { return 0; }
    }
}
