using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1178
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal n = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            decimal[] vet = new decimal[100];

            vet[0] = n;
            Console.WriteLine($"N[0] = {vet[0].ToString("F4", CultureInfo.InvariantCulture)}");

            for (int i = 1; i < vet.Length; i++)
            {
                vet[i] = vet[i - 1] / 2m;
                Console.WriteLine($"N[{i}] = {vet[i].ToString("F4", CultureInfo.InvariantCulture)}");
            }
        }
    }
}
