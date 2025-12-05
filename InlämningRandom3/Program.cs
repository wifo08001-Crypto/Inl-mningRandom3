using System;
using System.ComponentModel.Design;
namespace InlämningRandom3
{
    class Program
    {
        static void Main(string[] args)
        {
            int blå = 1;
            int brun = 2;
            int grön = 3;
            int gul = 4;
            int lila = 5;
            int orange = 6;
            int rosa = 7;
            int röd = 8;
            int svart = 9;
            int vit = 10;

            Random slump = new Random();

            Console.WriteLine("Hur många färger vill du generera?");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                int färg = slump.Next(11);
                if (färg == blå)
                {
                    Console.WriteLine("Röd");
                }
                else if (färg == brun)
                {
                    Console.WriteLine("Brun");
                }
                else if (färg == grön)
                {
                    Console.WriteLine("Grön");
                }
                else if (färg == gul)
                {
                    Console.WriteLine("Gul");
                }
                else if (färg == lila)
                {
                    Console.WriteLine("Lila");
                }
                else if (färg == orange)
                {
                    Console.WriteLine("Orange");
                }
                else if (färg == rosa)
                {
                    Console.WriteLine("Rosa");
                }
                else if (färg == svart)
                {
                    Console.WriteLine("Rosa");
                }
                else if (färg == röd)
                {
                    Console.WriteLine("Röd");
                }
                else if (färg == svart)
                {
                    Console.WriteLine("Svart");
                }
                else if (färg == vit)
                {
                    Console.WriteLine("Vit");
                }
            }



        }
    }
}