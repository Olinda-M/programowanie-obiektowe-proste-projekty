using System;

namespace Zadanie_7_Csharp_Figury2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kwadrat k = new Kwadrat("bialy", new Punkt(4, 5), 6);
            Console.WriteLine(k);
        }
    }
}
