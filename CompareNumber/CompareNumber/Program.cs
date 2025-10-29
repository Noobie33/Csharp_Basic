using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompareNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine( "Enter First Number");
            string sn1 = Console.ReadLine();

            int n1 = int.Parse(sn1);

            Console.WriteLine( "Enter Second Number");
            string sn2 = Console.ReadLine();

            int n2 = int.Parse(sn2);

            Console.WriteLine( "Two Numbers: ");
            Console.WriteLine(((float)n1).GetType().ToString()+ " 1. " + n1 );
            Console.WriteLine( n2.GetType().ToString() + " 2. " + n2 );

            Console.WriteLine( "sum: "+ (n1+n2));

            if (n1!=n2)
            {
                Console.WriteLine(n1 + " != " + n2);

            }
            if (n1<n2)
            {
                Console.WriteLine(n1 + " < " + n2);
            }

            if (n1 <= n2)
            {
                Console.WriteLine(n1 + " <= " + n2);
            }
            
          
        }
    }
}
