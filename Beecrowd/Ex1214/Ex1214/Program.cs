using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1214
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int c = int.Parse(Console.ReadLine());

            for (int i = 0; i < c; i++)
            {
                string[] entrada = Console.ReadLine().Split(' ');
                int n = int.Parse(entrada[0]);

                double[] notas = new double[n];
                double soma = 0;

                for (int j = 0; j < n; j++)
                {
                    notas[j] = double.Parse(entrada[j + 1], CultureInfo.InvariantCulture);
                    soma += notas[j];
                }

                double media = soma / n;
                int acimaDaMedia = 0;

                for (int j = 0; j < n; j++)
                {
                    if (notas[j] > media)
                    {
                        acimaDaMedia++;
                    }
                }

                double percentual = (acimaDaMedia * 100.0) / n;
                Console.WriteLine(percentual.ToString("F3", CultureInfo.InvariantCulture) + "%");
            }
        }
    }
}
