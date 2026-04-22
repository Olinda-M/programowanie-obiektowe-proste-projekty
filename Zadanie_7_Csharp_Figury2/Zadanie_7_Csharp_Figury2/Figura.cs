using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_7_Csharp_Figury2
{
    public class Figura
    {
        protected string Color;
        public Figura(string color)
        {
            this.Color = color;
        }
        public string GetColor()
        {
            return Color;
        }
        public void SetColor(string color)
        {
            this.Color = color;
        }
    }
}
