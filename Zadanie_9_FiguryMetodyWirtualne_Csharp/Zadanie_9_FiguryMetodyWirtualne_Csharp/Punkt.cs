using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_9_FiguryMetodyWirtualne_Csharp
{
    public class Punkt : Figura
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
        public int GetX()
        {
            return x;
        }
        public int GetY()
        {
            return y;
        }
    }
}
