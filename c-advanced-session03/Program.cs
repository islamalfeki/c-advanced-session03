using Microsoft.VisualBasic;
using System.Collections;
using System.Drawing;
using System.Reflection.Metadata;
using System.Timers;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_advanced_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager

            ////1.Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65

            //List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            ////2.Print the collection, Count, first and last grade

            ////foreach (int grade in grades)
            ////{
            ////    Console.WriteLine(grade);
            ////}

            //Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            //Console.WriteLine($"Collection Count: {grades.Count}");
            //Console.WriteLine($"First Grade: {grades[0]}");
            //Console.WriteLine($"Last Grade: {grades[grades.Count-1]}");
            ////3.Sort the grades ascending, then print

            //grades.Sort();
            //Console.WriteLine($"Sorted Grades: {string.Join(", ", grades)}");


            ////4.Get the first grade above 90

            //int firstAbove90 = grades.Find(N => N > 90);
            //Console.WriteLine($"First Grade Above 90 : {firstAbove90}");

            ////5.Get all grades below 75(failing grades)

            //List <int> failingGrades = grades.FindAll(N => N < 75);
            //Console.WriteLine($"Failing Grades: {string.Join(", ", failingGrades)}");

            ////6.Remove all failing grades(below 75)

            //grades.RemoveAll(N => N < 75);
            //Console.WriteLine($"After Removing Failing: {string.Join(", ", grades)}");

            ////7.Check if any grade equals 100

            //bool contains100 = grades.Contains(100);
            //Console.WriteLine($"Has 100 : {contains100}");

            ////8.Create a List<string> where each grade becomes "Grade: X"

            //List<string> gradeText = grades.ConvertAll(g => $"Grade: {g}");

            //foreach(var s in gradeText)
            //{
            //    Console.WriteLine(s);
            //}

            #endregion

            #region Exercise 2: Leaderboard
            //Create a leaderboard that automatically sorts players by score. 
            //1.Add: 500 = "Ahmed", 200 = "Sara", 800 = "Ali", 350 = "Mona"

            //SortedList<int, string> leaderboard = new SortedList<int, string>();
            //leaderboard.Add(500, "Ahmed");
            //leaderboard.Add(200, "Sara");
            //leaderboard.Add(800, "Ali");
            //leaderboard.Add(350, "Mona");

            ////2.Print all entries(they should be sorted by score automatically)
            //Console.WriteLine("--- Leaderboard ---");
            //foreach (var score in leaderboard)
            //{
            //    Console.WriteLine($"{score.Key} - {score.Value}");
            //}

            ////3.Access the first key and first value

            //Console.WriteLine($"First Key: {leaderboard.Keys[0]}");
            //Console.WriteLine($"First Value: {leaderboard.Values[0]}");

            ////4.Check if score 500 exists

            //Console.WriteLine($"Has 500: {leaderboard.ContainsKey(500)}");

            ////5.Safely get the player with score 999

            //if(leaderboard.TryGetValue(999 , out string? player))
            //    Console.WriteLine($"Player: {player}");
            //else
            //    Console.WriteLine("No player with score 999");

            ////6.Remove the player with score 200 and print the updated list

            //leaderboard.Remove(200);
            //Console.WriteLine("--- After removing 200 ---");
            //foreach (var score in leaderboard)
            //{
            //    Console.WriteLine($"{score.Key} - {score.Value}");
            //}

            #endregion

            #region  Exercise 3: Phone Book 
            //Build a phone book application. 
            //1.Create a Collection  with 4 contacts(name → phone number)

            //Dictionary<string, string> phoneBook = new Dictionary<string, string>()
            //{
            //    ["Ahmed"] = "0101111111",
            //    ["Sara"] = "0102222222",
            //    ["Ali"] = "0103333333",
            //    ["Mona"] = "0104444444",
            //};

            ////2.Add a new contact using [] syntax (add or update) 

            //phoneBook["Omar"] = "01055555555";
            //phoneBook["Ahmed"] = "01099999999";

            ////3.Try adding a duplicate using .Add() — catch the exception and print the error

            //try
            //{
            //    phoneBook.Add("Sara", "01000000000");
            //}catch (Exception ex)
            //{
            //    Console.WriteLine($"Error : {ex.Message}");
            //}

            ////4.Try adding a duplicate using .TryAdd() — print whether it succeeded

            //bool added = phoneBook.TryAdd("Sara", "01000000000");
            //Console.WriteLine($"Succeeded: {added}");

            ////5.Search for a contact that doesn’t exist

            //if (phoneBook.ContainsKey("Mohamed"))
            //    Console.WriteLine(phoneBook["Mohamed"]);
            //else
            //    Console.WriteLine("Mohamed not found");

            ////6.Get a contact with a fallback of "Not Found"

            //string phone = phoneBook.GetValueOrDefault("Mohamed", "Not Found");
            //Console.WriteLine($"Mohamed: {phone}");

            ////7.Print all Keys on one line, then all Values on another line

            //Console.WriteLine($"Keys: {string.Join(", " , phoneBook.Keys)}");
            //Console.WriteLine($"Values: {string.Join(", " , phoneBook.Values)}");

            #endregion

            #region Exercise 4: Unique Email Validator
            ////Use Collection to manage unique email addresses. 
            ////1.Create a HashSet<string> with a case -insensitive comparer: new
            //// HashSet<string>(StringComparer.OrdinalIgnoreCase)

            //HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            ////2.Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", 
            ////"Sara@Test.Com"

            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");

            ////3.Print Count — how many are actually stored? Explain why.

            //Console.WriteLine(emails.Count); // 2 because HashSet do not allow items duplications
            //foreach (var e in emails)
            //    Console.WriteLine(e);

            ////4.Create two sets: Set A = { 1, 2, 3, 4, 5 } and Set B = { 4,5,6,7,8}

            //HashSet<int> SetA = [1, 2, 3, 4, 5];
            //HashSet<int> SetB = [4, 5, 6, 7, 8];

            ////5.Print the result of: UnionWith, IntersectWith, ExceptWith

            //HashSet<int> union = new HashSet<int>(SetA);
            //union.UnionWith(SetB);
            //Console.WriteLine($"Union: {string.Join(", ", union)}");

            //HashSet<int> intersect = new HashSet<int>(SetA);
            //intersect.IntersectWith(SetB);
            //Console.WriteLine($"Intersect: {string.Join(", ", intersect)}");


            //HashSet<int> except = new HashSet<int>(SetA);
            //except.ExceptWith(SetB);
            //Console.WriteLine($"Except: {string.Join(", ", except)}");


            ////6.Use IsSubsetOf to check if { 1,2} is a subset of Set A

            //HashSet<int> small = new HashSet<int> { 1, 2 };
            //Console.WriteLine($"Is 1,2 subset of A? {small.IsSubsetOf(SetA)} ");
            #endregion

            #region Exercise 5: Print Queue Simulator

            //Simulate a printer queue  

            //Queue<string> printer = new Queue<string>();

            ////Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", 
            ////"Letter.docx", "Resume.pdf", "Photo.jpg"

            //printer.Enqueue("Report.pdf");
            //printer.Enqueue("Invoice.pdf");
            //printer.Enqueue("Letter.docx");
            //printer.Enqueue("Resume.pdf");
            //printer.Enqueue("Photo.jpg");

            ////1.Print the queue contents and Count

            //foreach (var item in printer)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine($"Count: {printer.Count}");

            ////2.Use Peek to see which document will print next(without removing)

            //Console.WriteLine($"Next to print: {printer.Peek()}");

            ////3.Process the queue: Dequeue each document and print "Printing: [name]"

            //while (printer.Count > 0)
            //{
            //    string doc = printer.Dequeue();
            //    Console.WriteLine($"Printing: {doc}");
            //}

            ////4.Try TryDequeue on the now-empty queue — what happens?

            //bool tryDequeue = printer.TryDequeue(out string? document);
            //Console.WriteLine($"TryDequeue Succeeded: {tryDequeue}");
            //// TryDequeue gives False Because Queue is empty

            #endregion

            #region Exercise 6: Browser History (Undo)

            //Simulate browser back/forward  
            //Create a Stack<string> for browser history
            //1.Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com",
            //"claude.ai"

            Stack<string> browserHistory = new Stack<string>();
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            //2.Use Peek to see the current page(top of stack)

            Console.WriteLine($"Current Page: {browserHistory.Peek()}");

            //3.Press "back" 3 times using Pop — print each page you leave

            for(int i = 0; i < 3 ; i++)
            {
               string popped = browserHistory.Pop();
                Console.WriteLine($"Leaving: {popped}");
            }

            //4.Print the current page after going back

            Console.WriteLine($"Current Page now: {browserHistory.Peek()}");

            //5.Try TryPop on an empty stack — what happens?
            browserHistory.Clear();


            bool tryPop = browserHistory.TryPop(out string? resut);
            Console.WriteLine($"TryPop Succeeded: {tryPop}");  // TryPop gives False because stack is empty
            #endregion
        }
    }
}
