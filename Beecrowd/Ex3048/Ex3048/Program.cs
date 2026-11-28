using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex3048
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            int marcados = 0;
            int ultimoMarcado = 0;

            for (int i = 0; i < n; i++)
            {
                int numeroAtual = int.Parse(Console.ReadLine());

                if (numeroAtual != ultimoMarcado)
                {
                    marcados++;
                    ultimoMarcado = numeroAtual;
                }
            }

            Console.WriteLine(marcados);
        }
    }
}
