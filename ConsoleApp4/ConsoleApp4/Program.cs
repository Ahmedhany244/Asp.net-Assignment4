using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static double multiply(double x, double y)
        {
            double result = x * y;
            return result;

        }
        static double divide(double x, double y)
        {
            double result;
            if (y != 0)
            {
                result = x / y;
            }
            else
            {
                throw new DivideByZeroException("Cannot divide by zero");
            }
            return result;

        }
        static double add(double x, double y)
        {
            double result = x + y;
            return result;

        }
        static double subtract(double x, double y)
        {
            double result = x - y;
            return result;

        }
        static void Main(string[] args)
        {
            bool isnumber1;
            bool isnumber2;
            int x;
            int y;
            do
            {
                Console.WriteLine("plz enter number 1");
                isnumber1 = int.TryParse(Console.ReadLine(), out x);
                Console.WriteLine("plz enter number 2");
                isnumber2 = int.TryParse(Console.ReadLine(), out y);

            } while (!isnumber1 || !isnumber2);

            double result;
            Console.WriteLine("plz enter opperation");
            string opp = Console.ReadLine();
            try {
                if (opp == "-")
                {
                    result = subtract(x, y);
                }
                else if (opp == "+")
                {
                    result = add(x, y);
                }
                else if (opp == "/")
                {


                    result = divide(x, y);


             
        }
            else
            {
                result = multiply(x, y);
    }
    Console.WriteLine(result);
        }
            catch (DivideByZeroException e)
            {
                Console.WriteLine(e.Message);

            }


        }
    }
}
