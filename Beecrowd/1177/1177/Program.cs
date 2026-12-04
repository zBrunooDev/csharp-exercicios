using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1177
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            int[] numbs = new int[1000];
            int x = 0;

            for (int i = 0; i < numbs.Length; i++)
            {

                numbs[i] = x;
                if (x < n)
                {
                    Console.WriteLine($"N[{i}] = {x}");
                    x++;
                    if (x == n)
                    {
                        x = 0;
                    }
                }
                
            }

        }
    }
}
