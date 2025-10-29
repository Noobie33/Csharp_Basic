using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int a = -5 + 8 * 6;
            int b = (55 + 9) % 9;
            double c = 20 + -3 * 5 / 8.0;
            double d = 5 + 15 / 3 * 2 - 8 % 3;

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("c = " + c);
            Console.WriteLine("d = " + d);

            Console.ReadKey();
        }
    }
}
