using System;
using System.Globalization;

namespace Ex1160
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int t = int.Parse(Console.ReadLine());

            for (int i = 0; i < t; i++)
            {
                int y = 0;

                string[] values = Console.ReadLine().Split(' ');

                int pa = int.Parse(values[0]);
                int pb = int.Parse(values[1]);
                double g1 = double.Parse(values[2], CultureInfo.InvariantCulture);
                double g2 = double.Parse(values[3], CultureInfo.InvariantCulture);

                while (pa <= pb && y < 100)
                {
                    pa = (int)(pa * (1 + g1 / 100));
                    pb = (int)(pb * (1 + g2 / 100));

                    y++;
                }

                if (pa <= pb)
                {
                    Console.WriteLine("Mais de 1 seculo.");
                }
                else
                {
                    Console.WriteLine($"{y} anos.");
                }

            }
        }
    }
}
