using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumBetween0n1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                
                Console.Write("Enter first number: ");
                double n1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter second number: ");
                double n2 = Convert.ToDouble(Console.ReadLine());

                bool result = (n1 > 0 && n1 < 1) && (n2 > 0 && n2 < 1);

                Console.WriteLine("Both numbers are strictly between 0 and 1: " + result);

            Console.ReadKey();

        }             
    }
}

