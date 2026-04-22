using System;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using Zadanie_3_Stos_Csharp;

namespace ConsoleApp1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //Stos stos = new Stos();
            //stos.Init(4);
            //stos.Push(3);
            //stos.Push(4);
            //stos.Push(5);
            //stos.Push(2);
            //Console.WriteLine(stos.Top());
            //while (!stos.Empty())
            //{
            //    Console.WriteLine(stos.Pop());
            //}
            Stos s1 = new Stos();
            s1.Init(10);
            Stos s2 = new Stos();
            s2.Init(10);


            for (int i = 0; i < 10; i++)
            {
                int user = Convert.ToInt32(Console.ReadLine());
                s1.Push(user);
            }
            Console.WriteLine();
            for (int i = 0; i < 10; i++)
            {
                s2.Push(s1.Pop());
                //Console.WriteLine(s2.Pop());
            }
            for (int i = 0; i < 10; i++)
            {
                int write = s2.Pop();
                Console.WriteLine(write);
                s1.Push(write);

            }
        }
    }
}