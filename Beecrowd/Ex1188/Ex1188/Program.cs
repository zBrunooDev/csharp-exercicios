using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1188
{
    internal class Program
    {
        static void Main(string[] args)
        {

            char operacao = char.Parse(Console.ReadLine());
            double[,] matriz = new double[12, 12];
            double soma = 0.0;
            int contador = 0;

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    matriz[i, j] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    // Verifica si la posición pertenece al área inferior
                    if (i > 6 && j > 11 - i && j < i)
                    {
                        soma += matriz[i, j];
                        contador++;
                    }
                }
            }

            if (operacao == 'M')
            {
                soma /= contador;
            }

            Console.WriteLine(soma.ToString("F1", CultureInfo.InvariantCulture));
        }
    }
}
