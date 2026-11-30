using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1176
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ulong[] fib = new ulong[61];

            fib[0] = 0;
            fib[1] = 1;

            for (int i = 2; i <= 60; i++)
            {
                fib[i] = fib[i - 1] + fib[i - 2];
            }

            int T = int.Parse(Console.ReadLine());

            for (int i = 0; i < T; i++)
            {
                int N = int.Parse(Console.ReadLine());
                Console.WriteLine($"Fib({N}) = {fib[N]}");
            }
        }
    }
}
