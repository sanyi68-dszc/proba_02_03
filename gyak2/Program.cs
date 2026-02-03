using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gyak2
{
    class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            Console.Write("A=");
            int.TryParse(Console.ReadLine(), out a);
            Console.Write("B=");
            int.TryParse(Console.ReadLine(), out b);
            double c = a / b;
            Console.WriteLine($"Szorzatuk: {a * b}");
            Console.WriteLine($"Hányadosuk: {Math.Round(c,2)}");
            Console.ReadKey();
        }
    }
}
