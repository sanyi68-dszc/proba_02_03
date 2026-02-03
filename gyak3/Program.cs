using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gyak3
{
    class Program
    {
        static void Main(string[] args)
        {
            int be;
            double hl;
            double l;
            double dl;
            Console.Write("Mennyiség (dl): ");
            int.TryParse(Console.ReadLine(), out be);
            hl = Math.Floor((double)be / 1000);
            l = Math.Floor((be - (hl * 1000))/10);
            dl = be - (hl * 1000) - (l*10);
            Console.WriteLine($"Hektoliter: {hl}");
            Console.WriteLine($"Liter: {l}");
            Console.WriteLine($"Deciliter: {dl}");
            Console.ReadKey();
        }
    }
}
