using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    
    
        internal class Program2
        {
            static void Main(string[] args)
            {
                int[] array;
                int size;


                do
                {
                    Console.WriteLine("Please enter array size:");
                }
                while (!int.TryParse(Console.ReadLine(), out size) || size <= 0);

                array = new int[size];
               


                for (int i = 0; i < size; i++)
                {
                    do
                    {
                        Console.WriteLine($"Enter element [{i}]:");
                    }
                    while (!int.TryParse(Console.ReadLine(), out array[i]));
                }

                int sum = 0;
                int max = array[0];
                int minimum = array[0];


                for (int i = 0; i < size; i++)
                {
                    sum += array[i];

                    if (array[i] > max)
                        max = array[i];

                    if (array[i] < minimum)
                        minimum = array[i];
                }

                Console.WriteLine($"Sum is {sum}");
                Console.WriteLine($"Max is {max}");
                Console.WriteLine($"Min is {minimum}");


                Console.WriteLine("Reverse order:");
                for (int i = array.Length - 1; i >= 0; i--)
                {
                    Console.WriteLine(array[i]);
                }
            }
        }
    


}
