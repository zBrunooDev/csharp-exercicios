using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1435
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder();
            string line;

            while ((line = Console.ReadLine()) != null)
            {
                int n = int.Parse(line);
                if (n == 0) break;

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        int distTop = i;
                        int distLeft = j;
                        int distDow = n - 1 - i;
                        int distRight = n - 1 - j;

                        int valor = Math.Min(Math.Min(distTop, distDow), Math.Min(distLeft, distRight)) + 1;

                        if (j == 0)
                            sb.Append(valor.ToString().PadLeft(3));
                        else
                            sb.Append(" " + valor.ToString().PadLeft(3));
                    }
                    sb.AppendLine();
                }
                sb.AppendLine();
            }

            Console.Write(sb.ToString());
        }


    }
    
}
