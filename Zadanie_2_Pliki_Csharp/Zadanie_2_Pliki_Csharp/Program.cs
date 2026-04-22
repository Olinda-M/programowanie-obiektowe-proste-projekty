using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Zadanie_2_Pliki_Csharp
{
    internal class Program
    {
        static string anonymization(string text)
        {
            StringBuilder newText = new StringBuilder(text);
            for (int i = 0; i < text.Length; i++)
            {
                if (i > 0 && i < text.Length - 3)
                {
                    newText[i] = '*';

                }
            }
            return newText.ToString();
        }

        static void Main(string[] args)
        {
            Console.Write("Podaj nazwe pliku: ");
            string file_name = Console.ReadLine();
            StreamReader sr = new StreamReader(file_name);
            string line;
            double max_productivity = -1;
            while ((line = sr.ReadLine()) != null)
            {
                string[] tab = line.Split(' ');
                double productivity = Convert.ToDouble(tab[3]);
                if (productivity > max_productivity)
                {
                    max_productivity = productivity;
                }
            }
            sr = new StreamReader(file_name);
            StreamWriter sw = new StreamWriter(file_name.Replace(".txt", ".max.txt"));

            while ((line = sr.ReadLine()) != null)
            {
                Console.WriteLine(line);
                string []tab= line.Split(' ');

                string firstname = tab[0];
                string lastname = tab[1];
                if (firstname.Length > 3 && lastname.EndsWith("ski") && Convert.ToDouble(tab[3])==max_productivity)
                {
                    string formattedLine = $"{anonymization(firstname)} {anonymization(lastname)} {tab[2]} {tab[3]}";
                    sw.WriteLine(formattedLine);
                }
            }
            sw.Dispose();
            sr.Dispose();
        }
    }
}
