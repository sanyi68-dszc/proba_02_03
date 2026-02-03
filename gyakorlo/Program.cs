using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gyakorlo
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
            Console.WriteLine($"Összegük: {a+b}");
            Console.WriteLine($"Különbségük: {a-b}");
            Console.ReadKey();
        }
    }
}
