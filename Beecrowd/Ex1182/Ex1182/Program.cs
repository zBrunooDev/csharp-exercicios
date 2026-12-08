using System;
using System.Globalization;

namespace Ex1182
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            char o = char.Parse(Console.ReadLine());

            double[,] mat = new double[12, 12];
            double sum = 0;

            for(int i = 0;  i < mat.GetLength(0); i++)
            {
                for(int j = 0; j < mat.GetLength(1); j++)
                {
                    double value = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    if (j == n)
                    {
                        sum += value;
                    }

                }
            }

            if(o == 'M')
            {
                sum /= 12.0;
            }

            Console.WriteLine(sum.ToString("F1", CultureInfo.InvariantCulture));


        }
    }
}
