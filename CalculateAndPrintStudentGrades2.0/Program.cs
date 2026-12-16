
namespace CalculateAndPrintStudentGrades2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student sophia = new Student();
            sophia.studentName = "Sophia";
            sophia.studentAssignments = [93, 87, 98, 95, 100];

            PrintStudents(sophia);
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

        static string GetGrade(Student student) 
        {
            /*grading scale that the teacher uses to assign letter grades:
            97 - 100    A +
            93 - 96     A
            90 - 92     A -
            87 - 89     B +
            83 - 86     B*/

            // Sophia average = 94,6

            decimal average = CalculateAverage(student);

            if (average >= 97 && average <= 100)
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

        static void PrintStudents(Student student) 
        {
            /*
                 * string.Join() yhdistää taulukon tai muun kokoelman alkiot
                 * yhdeksi merkkijonoksi (string).
                 *
                 * Metodi on hyödyllinen esimerkiksi silloin, kun haluamme
                 * tulostaa taulukon sisältämät arvot yhdellä Console.WriteLine()
                 * -kutsulla ilman foreach-silmukkaa.
                 *
                 * SYNTAX:
                 * string.Join(separator, values);
                 *
                 * PARAMETRIT:
                 *
                 * 1. separator
                 *    Määrittää merkkijonon, joka lisätään alkioiden väliin.
                 *
                 *    Esimerkiksi:
                 *    ", "  = pilkku ja välilyönti
                 *    " "   = välilyönti
                 *    " | " = pystyviiva välilyönteineen
                 *
                 * 2. values
                 *    Taulukko tai kokoelma, jonka alkiot yhdistetään.
                 *    Tässä tapauksessa student.studentAssignments sisältää
                 *    opiskelijan tehtäväpisteet int[]-taulukossa.
                 *
                 * TOIMINTA:
                 *
                 * Jos taulukko sisältää arvot:
                 * [93, 87, 98, 95, 100]
                 *
                 * Kutsu:
                 * string.Join(", ", student.studentAssignments)
                 *
                 * Palauttaa merkkijonon:
                 * "93, 87, 98, 95, 100"
                 *
                 * HUOMIOITAVAA:
                 *
                 * - Metodin palautustyyppi on string.
                 * - Kokonaisluvut muunnetaan merkkijonoesityksiksi.
                 * - Erotin lisätään vain alkioiden väliin.
                 * - Alkuperäistä taulukkoa ei muuteta.
                 * - Metodi ei itsessään tulosta mitään konsoliin.
                 * - Tulostaminen tapahtuu erikseen Console.WriteLine()-metodilla.
                 *
                 * Ilman string.Join()-metodia Console.WriteLine() ei tulosta
                 * int[]-taulukon sisältöä suoraan, vaan taulukon tyyppiä
                 * kuvaavan merkkijonoesityksen, esimerkiksi System.Int32[].
            */

            int total = CalculateTotal(student);
            decimal average = CalculateAverage(student);
            string assignments = string.Join(", ", student.studentAssignments);
            string grade = GetGrade(student);
            
            Console.WriteLine("Student\t\tAssignments\t\tTotal\t\tAverage\t\tGrade\n");
            Console.WriteLine(student.studentName + ":\t\t" + assignments + "\t" + total + "\t\t" + average + "\t\t" + grade);
            
        }
    }
}
            

        







