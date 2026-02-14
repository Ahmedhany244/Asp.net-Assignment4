using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] array = new int[3, 4];
            
            for (int i=0; i < array.GetLength(0); i++)
            {
              
                for (int j=0; j < array.GetLength(1); j++)
                {  
                    Console.WriteLine($"enter user {i} grades");
                    array[i,j] =int.Parse(Console.ReadLine());
                    
                     

                }

            }
            int sumtotal = 0;
            int count = 0;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                int sum = 0;
                for (int j = 0; j < array.GetLength(1); j++)
                {
                   
                    sum += array[i, j];
                    sumtotal += array[i, j];
                    count += 1;



                }
                Console.WriteLine($"average of student {i} is {(float)sum / array.GetLength(1)} ");

            }
            Console.WriteLine($"the average of the class is {(float)sumtotal / count}");

        }
    }
}
