using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathBODMAS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1 = 15;
            int n2 = 4;

            int sum = n1 + n2;
            int sub = n1 - n2;
            int mul = n1 * n2;
            double div = (double)n1 / n2;
            int rem = n1 % n2;

            Console.WriteLine(sum);
            Console.WriteLine(sub);
            Console.WriteLine(mul);
            Console.WriteLine(div);
            Console.WriteLine(rem);

            Console.ReadKey();
        }
    }
}
