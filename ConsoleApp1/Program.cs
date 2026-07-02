using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] variables1 = Console.ReadLine().Split(' ');
            long x1 = long.Parse(variables1[0]);
            long Y1 = long.Parse(variables1[1]);
            long R1 = long.Parse(variables1[2]);
            string[] variables2 = Console.ReadLine().Split(' ');
            long x2 = long.Parse(variables2[0]);
            long Y2 = long.Parse(variables2[1]);
            long R2 = long.Parse(variables2[2]);
            long z = 0;
            z = (x1 - x2) * (x1 - x2) + (Y1 - Y2) * (Y1 - Y2);
            long f = (R1 + R2) * (R1 + R2);
            if (z <= f)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }
        }
    }
}

