using System.Diagnostics.CodeAnalysis;


namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            day result;
            bool isenum;
            do
            {
                Console.WriteLine("Enter a day number (1-7):");
   
                isenum = Enum.TryParse<day>(Console.ReadLine(), out result);
            } while (!isenum  || !Enum.IsDefined(typeof(day),result));
            Console.WriteLine($"day : {result}");
            if (result == day.Saturday || result == day.Friday)
            {
                Console.WriteLine("It's a weekend");
            }
            else
            {
                Console.WriteLine("It's a workday");




            }
        }
    }
}
