using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_6_Figury_Csharp
{
    class Punkt
    {
        private int x, y;
        public Punkt()
        {
        }
        public Punkt(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public Punkt(Punkt p)
        {
            this.x = p.x;
            this.y = p.y;
        }
        public void Przesun(int dx, int dy)
        {
            x = x + dx;
            y = y + dy;
        }
        public override string ToString()
        {
            return $"punkt({x},{y})";
        }
    }
}
