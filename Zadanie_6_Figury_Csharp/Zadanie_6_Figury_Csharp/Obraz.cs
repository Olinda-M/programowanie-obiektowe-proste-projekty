using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Zadanie_6_Figury_Csharp
{
    internal class Obraz
    {
        private List<Czworokat> czworokaty;
        private List<Trojkat> trojkaty;
        public Obraz()
        {
            czworokaty = new List<Czworokat>();
            trojkaty = new List<Trojkat>();

        }
        public void dodajTrojkat(Trojkat t)
        {
            trojkaty.Add(t);
        }
        public void dodajCzworokat(Czworokat c)
        {
            czworokaty.Add(c);
        }
        public void Przesun(int dx, int dy)
        {
            foreach (Trojkat t in trojkaty)
            {
                t.Przesun(dx, dy);
            }
            foreach (Czworokat c in czworokaty)
            {
                c.Przesun(dx, dy);
            }

        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Trojkaty: ");
            foreach (Trojkat t in trojkaty)
            {
                sb.AppendLine(t.ToString());
            }
            sb.AppendLine("Czworokaty: ");
            foreach (Czworokat c in czworokaty)
            {
                sb.AppendLine(c.ToString());
            }
            return sb.ToString();
        }
    }
}
