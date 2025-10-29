using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathExpressionOutput
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 25.5 * 3.5 - 3.5;
            double b = 40.5 - 4.5;

            double div = (double)a / (double)b;

            Console.WriteLine(div);
                
        }
    }
}
