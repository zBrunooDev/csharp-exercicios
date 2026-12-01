using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex2060
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int n = int.Parse(Console.ReadLine());
            string[] numbs = Console.ReadLine().Split(' ');

            int mult2 = 0, mult3 = 0, mult4 = 0, mult5 = 0;


            for (int i = 0; i < numbs.Length; i++)
            {
                int numb = int.Parse(numbs[i]);

                if (numb % 2 == 0) mult2++;
                if (numb % 3 == 0) mult3++;
                if (numb % 4 == 0) mult4++;
                if (numb % 5 == 0) mult5++;
            }

            Console.WriteLine($"{mult2} Multiplo(s) de 2");
            Console.WriteLine($"{mult3} Multiplo(s) de 3");
            Console.WriteLine($"{mult4} Multiplo(s) de 4");
            Console.WriteLine($"{mult5} Multiplo(s) de 5");
        }
    }
}
