using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_advanced_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager

            //1.Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65

            List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //2.Print the collection, Count, first and last grade

            //foreach (int grade in grades)
            //{
            //    Console.WriteLine(grade);
            //}

            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Collection Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades[0]}");
            Console.WriteLine($"Last Grade: {grades[grades.Count-1]}");
            //3.Sort the grades ascending, then print

            grades.Sort();
            Console.WriteLine($"Sorted Grades: {string.Join(", ", grades)}");
            

            //4.Get the first grade above 90

            int firstAbove90 = grades.Find(N => N > 90);
            Console.WriteLine($"First Grade Above 90 : {firstAbove90}");

            //5.Get all grades below 75(failing grades)

            List <int> failingGrades = grades.FindAll(N => N < 75);
            Console.WriteLine($"Failing Grades: {string.Join(", ", failingGrades)}");

            //6.Remove all failing grades(below 75)

            grades.RemoveAll(N => N < 75);
            Console.WriteLine($"After Removing Failing: {string.Join(", ", grades)}");

            //7.Check if any grade equals 100

            bool contains100 = grades.Contains(100);
            Console.WriteLine($"Has 100 : {contains100}");

            //8.Create a List<string> where each grade becomes "Grade: X"

            List<string> gradeText = grades.ConvertAll(g => $"Grade: {g}");

            foreach(var s in gradeText)
            {
                Console.WriteLine(s);
            }

            #endregion
        }
    }
}
