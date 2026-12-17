namespace CalculateAndPrintStudentGrades2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Student sophia = new Student();
            sophia.StudentName = "Sophia";
            sophia.StudentAssignments = [93, 87, 98, 95, 100];

            Student nicolas = new Student();
            nicolas.StudentName = "Nicolas";
            nicolas.StudentAssignments = [80, 83, 82, 88, 85];

            Student zahirah = new Student();
            zahirah.StudentName = "Zahirah";
            zahirah.StudentAssignments = [84, 96, 73, 85, 79];

            Student jeong = new Student();
            jeong.StudentName = "Jeong";
            jeong.StudentAssignments = [90, 92, 98, 100, 97];

            List <Student> students = new List<Student>();

            students.Add(sophia);
            students.Add(nicolas);
            students.Add(zahirah);
            students.Add(jeong);

            // Interpoloinnilla voi määrittää sarakkeiden leveyden.
            // esim. -12 varaa tulostukselle vähintään 12 merkin levyisen tilan.
            // Miinusmerkki tarkoittaa, että teksti tasataan vasemmalle.
            // Jos käytetään positiivista lukua, teksti tasataan oikealle.
            Console.WriteLine($"{"Student",-12}" + $"{"Assignments", -25}" + $"{"Total", -10}" + $"{"Average", -12}" + $"{"Grade", -5}");

            // Mitä foreach tekee?
            // Ensimmäisellä kierroksella student viittaa Sophiaan, toisella kierroksella Nicolasiin jne...
            // Jokaisella kierroksella laskenta suoritetaan senhetkiselle opiskelijalle.
            foreach (Student student in students)  
            { 
                int total = CalculateTotal(student);
                decimal average = CalculateAverage(total, student);
                string grade = GetGrade(average);

                PrintStudent(student, total, average, grade);
            }
        }

        static int CalculateTotal(Student student) 
        {
            int total = 0;
        
            foreach (int assignment in student.StudentAssignments)
            {
                total = total + assignment;
            }

            return total;
        }

        static decimal CalculateAverage(int total, Student student) 
        {
            

            return (decimal)total / student.StudentAssignments.Length;
        }

        static string GetGrade(decimal average) 
        {
            if (average > 100)
            {
                return "Assignment points can not be greater than 100";
            }
            else if (average >= 97)
            {
                return "A+";
            }
            else if (average >= 93)
            {
                return "A";
            }
            else if (average >= 90)
            {
                return "A-";
            }
            else if (average >= 87) 
            {
                return "B+";
            }
            else if (average >= 83)
            {
                return "B";
            }
                return "Grade not determined"; 
        }

        static void PrintStudent(Student student, int total, decimal average, string grade) 
        {
            string assignments = string.Join(", ", student.StudentAssignments);

            Console.WriteLine($"{student.StudentName, -12}" + $"{assignments, -25}" + $"{total, -10}" + $"{average, -12}" + $"{grade, -5}");
        }
    }
}
            

            
            
            
            
            
            
            
            

        







