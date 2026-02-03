using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gyak4
{
    class Program
    {
        static void Main(string[] args)
        {
            int be;
            double m;
            double dm;
            double cm;
            double mm;
            Console.Write("Mennyiség (mm): ");
            int.TryParse(Console.ReadLine(), out be);
            m = Math.Floor((double)be / 1000);
            dm = Math.Floor((be - (m * 1000)) / 100);
            cm = Math.Floor((be - (m * 1000) - (dm * 100)) / 10);
            mm = be - (m * 1000) - (dm * 100) - (cm * 10);
            Console.WriteLine($"Méter: {m}");
            Console.WriteLine($"Deciméter: {dm}");
            Console.WriteLine($"Centiméter: {cm}");
            Console.WriteLine($"Miliméter: {mm}");
            Console.ReadKey();
        }
    }
}
