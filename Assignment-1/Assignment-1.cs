
ASSIGNMENT - Student Grade Calculator
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningConsole
{
    internal class Assignment_1
    {
        static double CalculateAverage(int[] marks)
        {
            int sum = 0;

            for (int i = 0; i < marks.Length; i++)
            {
                sum = sum + marks[i];
            }

            double avg = sum / marks.Length;
            return avg;

            //Console.WriteLine($"Average Score: {avg:0.00}");

        }
        static String DetermineGrade(double avg)
        {

            if (avg >= 90 && avg <= 100)
            {
                return "A";
            }
            else if (avg >= 80 && avg <= 89)
            {
                return "B";
            }
            else if (avg >= 70 && avg <= 79)
            {
                return "C";
            }
            else if (avg >= 60 && avg <= 69)
            {
                return "D";
            }
            else
            {
                return "F";
            }

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of subjects");
            int n = int.Parse(Console.ReadLine());

            int[] a = new int[n];
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("Enter score for subject " + i);
                a[i - 1] = int.Parse(Console.ReadLine());
            }

            double avg = CalculateAverage(a);

            Console.WriteLine($"Average Score: {avg:0.00}");
            Console.WriteLine("Grade: " + DetermineGrade(avg));

        }
    }
}