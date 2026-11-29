using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1172
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] X = new int[10];

            for (int i = 0; i < 10; i++)
            {
                X[i] = int.Parse(Console.ReadLine());

                if (X[i] <= 0)
                {
                    X[i] = 1;
                }
            }

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"X[{i}] = {X[i]}");
            }
        }
    }
}
