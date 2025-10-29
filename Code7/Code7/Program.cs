using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaRectangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double width = 5.6;
            double height = 8.5;

            double area = width * height;
            double perimeter = 2 * (width + height);

            Console.WriteLine("Area is  " +width+ " * "+ height+" = " + area.ToString("0.00"));
            Console.WriteLine("Perimeter is 2 * (" +width+" + " + height +") = "+ perimeter.ToString("0.00"));
        }
    }
}
