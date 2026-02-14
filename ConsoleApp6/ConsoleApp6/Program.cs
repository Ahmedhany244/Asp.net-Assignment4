using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace StudentGradeManager
{
    
    enum Grade
    {
        A,
        B,
        C,
        D,
        F
    }

    internal class Program
    {
        static Grade GetGrade(int score)
        {
            if (score >= 90)
                return Grade.A;
            else if (score >= 80)
                return Grade.B;
            else if (score >= 70)
                return Grade.C;
            else if (score >= 60)
                return Grade.D;
            else
                return Grade.F;
        }

        
        static double CalculateAverage(int[] scores)
        {
            int sum = 0;
            foreach (int s in scores)
            {
                sum += s;
            }
            return (double)sum / scores.Length;
        }

        
        static void GetMinMax(int[] scores, out int min, out int max)
        {
            min = scores[0];
            max = scores[0];
            foreach (int s in scores)
            {
                if (s < min)
                    min = s;
                if (s > max)
                    max = s;
            }
        }

        static void Main(string[] args)
        {
            const int numberOfStudents = 5;
            int[] scores = new int[numberOfStudents];

            for (int i = 0; i < numberOfStudents; i++)
            {
                bool validInput;
                do
                {
                    Console.Write($"Enter score for student {i + 1}: ");
                    validInput = int.TryParse(Console.ReadLine(), out scores[i]) && scores[i] >= 0 && scores[i] <= 100;
                    if (!validInput)
                        Console.WriteLine("Invalid input! Enter a number between 0 and 100.");
                } while (!validInput);
            }

            Console.WriteLine("\nStudent Scores and Grades:");
            for (int i = 0; i < numberOfStudents; i++)
            {
                Grade grade = GetGrade(scores[i]);
                Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {grade}");
            }

            
            double average = CalculateAverage(scores);

          
            GetMinMax(scores, out int minScore, out int maxScore);

            Console.WriteLine($"\nClass Average: {average:F2}");
            Console.WriteLine($"Minimum Score: {minScore}");
            Console.WriteLine($"Maximum Score: {maxScore}");
        }
    }
}

