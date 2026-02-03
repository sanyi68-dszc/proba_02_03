using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gyak7
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            int.TryParse(Console.ReadLine(), out a);
            int ker = 4 * a;
            double ter = Math.Pow(a, 2);
            Console.WriteLine($"Kerület {ker}");
            Console.WriteLine($"Terület {ter}");
            Console.ReadKey();
        }
    }
}
