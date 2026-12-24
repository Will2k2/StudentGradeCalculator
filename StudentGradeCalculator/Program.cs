using System;
namespace StudentGradeCalculator
{
    public class Program
    {
        static void Main()
        {
            Student stu1 = new ();
            Student stu2 = new ();

            Console.WriteLine("=======================");
            Console.WriteLine("Student Grade Calculator");
            Console.WriteLine("=======================");

            stu1.StudentId = ReadStudentId("Student 1");
            stu1.StudentName = ReadStudentName("Student 1");
            stu1.MathematicsMark=ReadMark("Mathematics");
            stu1.EnglishMark = ReadMark("English");
            stu1.ScienceMark = ReadMark("Science");

            stu2.StudentId = ReadStudentId("Student 2");
            stu2.StudentName = ReadStudentName("Student 2");
            stu2.MathematicsMark = ReadMark("Mathematics");
            stu2.EnglishMark = ReadMark("English");
            stu2.ScienceMark = ReadMark("Science");

            stu1.DisplayReport();
            stu2.DisplayReport();
        }
        public static int ReadMark(string subjectName)
        {

            while (true)
            {
                Console.Write($"Enter {subjectName} Mark:");

                if(int.TryParse(Console.ReadLine(), out int mark) && mark>=0 && mark <= 100)
                {
                    return mark;
                }

                Console.WriteLine("Invalid Input!Enter a mark between 0 and 100.");
            }
        }
        public static int ReadStudentId(string studentId)
        {
            while (true)
            {
                Console.Write($"Enter {studentId} Id:");

                if (int.TryParse(Console.ReadLine(),out int id) && id>0)
                {
                    return id;
                }
                Console.WriteLine("Invalid Input!Student ID must be a positive number.");
            }

        }
        public static string ReadStudentName(string studentName)
        {
            
            while(true)
            {
                Console.Write($"Enter {studentName} Name: ");
                string? name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Enter Your NAME!");
                }
                else
                {
                    return name;
                }
            }
        }

    }
}
