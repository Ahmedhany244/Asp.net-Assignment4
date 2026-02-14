using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp4
{
    internal class Program
    {
        
        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the radius of the circle:");
            bool isNumber = double.TryParse(Console.ReadLine(), out double radius);

            if (!isNumber || radius < 0)
            {
                Console.WriteLine("Invalid radius!");
                return;
            }

           
            double area, circumference;

            
            CalculateCircle(radius, out area, out circumference);

            
            Console.WriteLine($"For a circle with radius {radius}:");
            Console.WriteLine($"Area = {area:F2}");
            Console.WriteLine($"Circumference = {circumference:F2}");
        }
    }
}

