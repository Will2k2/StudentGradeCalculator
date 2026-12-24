using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeCalculator
{
    public class Student
    {
        
        //Properties:Controlled access to data
        public string StudentName { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public int MathematicsMark { get; set; }
        public int EnglishMark { get; set; }
        public int ScienceMark { get; set; }
        public int TotalMark {get; private set; }
        public double AverageMark { get; private set; }
        public char Grade { get; private set; }

        //Methods:Calculations and grade determination and display information
        public int CalculateTotal()
        {
            TotalMark = MathematicsMark + EnglishMark + ScienceMark;        
            return TotalMark;
        }
        public double CalculateAverage()
        {
            AverageMark = TotalMark / 3.0;
            return AverageMark;
        }
        public char DetermineGrade()
        {
            if (AverageMark >= 90)
            {
                Grade = 'A';
            }
            else if (AverageMark >= 80)
            {
                Grade = 'B';
            }
            else if (AverageMark >= 70)
            {
                Grade = 'C';
            }
            else if (AverageMark >= 60)
            {
                Grade = 'D';
            }
            else
            {
                Grade = 'F';
            }

            return Grade;
        }
        public  void DisplayReport()
        {
            CalculateTotal();
            CalculateAverage();
            DetermineGrade();
            Console.WriteLine("=======================");
            Console.WriteLine("Student Grade Result");
            Console.WriteLine("=======================");
            Console.WriteLine($"Id:{StudentId}");
            Console.WriteLine($"Name:{StudentName}");
            Console.WriteLine($"Mathematics Mark:{MathematicsMark}");
            Console.WriteLine($"English Mark:{EnglishMark}");
            Console.WriteLine($"Science Mark:{ScienceMark}");
            Console.WriteLine($"Total Marks:{TotalMark}");
            Console.WriteLine($"Average Marks:{AverageMark:F2}");
            Console.WriteLine($"Grade:{Grade}");
        }

    }
}
