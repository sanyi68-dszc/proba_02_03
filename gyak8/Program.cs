using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gyak8
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 0, b = 0;
            double.TryParse(Console.ReadLine(), out a);
            double.TryParse(Console.ReadLine(), out b);
            double k = Math.Round(2 * (a + b));
            double t = Math.Round(a * b);
            Console.WriteLine($"Ker: {k}");
            Console.WriteLine($"Ter: {t}");
            Console.ReadLine();
        }
    }
}
