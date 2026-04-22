using System;

namespace Zadanie_9_FiguryMetodyWirtualne_Csharp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Figura[] figury = new Figura[6];
            Random rnd = new Random();
            for (int i = 0; i < figury.Length; i++)
            {
               if (rnd.Next(2) == 0)
                {
                    figury[i] = new Kolo(new Punkt(1,2), 5);
                }
               else
                {
                    figury[i] = new Kwadrat(new Punkt(1, 2), 5);
                }
            }
            foreach (Figura fig in figury)
            {
                Console.WriteLine(fig.GetType());
                Console.WriteLine(fig.Pole());
                
            }
        }
    }
}
