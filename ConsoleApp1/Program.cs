using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
             * DSA Activity 3.2 - [Pacia, Chad Edrei]
             */

            string[] students = { "Student A", "Student B", "Student C", "Student D" };
            int[,] scores = new int[4, 3];

            Console.WriteLine("  Enter Exam Scores for Student  ");

            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine("Enter Scores for " + students[i] + ":");
                Console.Write("Exam 1: ");
                scores[i, 0] = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Scores for " + students[i] + ":");
                Console.Write("Exam 2: ");
                scores[i, 1] = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Scores for " + students[i] + ":");
                Console.Write("Exam 3: ");
                scores[i, 2] = Convert.ToInt32(Console.ReadLine());
            }
            Console.Clear();
            Console.WriteLine("Student \t\tExam 1\tExam 2\tExam 3\tTotal");
            Console.WriteLine("\n");
            for (int i = 0; i < 4; i++)
            {
                int total = scores[i, 0] + scores[i, 1] + scores[i, 2];

                Console.WriteLine(students[i] + "\t\t" + scores[i, 0] + "\t" + scores[i, 1] + "\t" + scores[i, 2] + "\t" + total);
            }
            Console.ReadKey();

        }
        
    }
}


