namespace CalculateAndPrintStudentGrades2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student sophia = new Student();
            sophia.studentName = "Sophia";
            sophia.studentAssignments = [93, 87, 98, 95, 100];

            Console.WriteLine(sophia.studentName);
            PrintAssignments(sophia);
            int total = CalculateTotal(sophia);
            decimal average = CalculateAverage(sophia);
            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Average: {average}");
        }
            
        static void PrintAssignments(Student student) 
        {
            Console.WriteLine("Assignment points:");

            foreach( int assignment in student.studentAssignments) 
            { 
                Console.WriteLine(assignment);
            }
        }

        static int CalculateTotal(Student student) 
        {
            int total = 0;

            foreach (int assignment in student.studentAssignments)
            {
                total = total + assignment;
            }

            return total;
        }

        static decimal CalculateAverage(Student student) 
        {
            int total = CalculateTotal(student);

            return (decimal)total / student.studentAssignments.Length;
        }
        
    }
}







