using System;
using System.Text;


namespace Ex1534
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string line;

            while ((line = Console.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                int n = int.Parse(line.Trim());
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (i + j == n - 1)
                        {
                            sb.Append('2');
                        }
                        else if (i == j)
                        {
                            sb.Append('1');
                        }
                        else
                        {
                            sb.Append('3');
                        }
                    }
                    sb.AppendLine();
                }

                Console.Write(sb.ToString());
            }
        }
    }
}
