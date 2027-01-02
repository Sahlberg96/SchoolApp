using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.WriteLine("Welcome to the school!");
            Console.WriteLine("Choose one of the options from the list");
            bool isRunning = true;
            while (isRunning)
            {
                using SchoolDBContext context = new SchoolDBContext();

                Console.WriteLine("1. Student Menu");
                Console.WriteLine("2. Add new students");
                Console.WriteLine("3. View classes");
                Console.WriteLine("4. View courses");
                Console.WriteLine("5. View all staff");
                Console.WriteLine("6. Add new staff");
                Console.WriteLine("7. Show department info");
                Console.WriteLine("8. Exit");
                Console.WriteLine();
                Console.Write("Enter a number and press Enter: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        StudentManager.StudentMenu(context);
                        break;
                    case "2":
                       StudentManager.AddStudents(context);
                        break;
                    case "3":
                        SchoolManager.ShowClasses(context);
                        break;
                    case "4":
                        SchoolManager.ShowCourses(context);
                        break;
                    case "5":
                       SchoolManager.ShowStaff(context);
                        break;
                    case "6":
                       SchoolManager.AddStaff(context);
                        break;
                    case "7":
                        SchoolManager.DepartmentInfo(context);
                        break;
                    case "8":
                        Console.WriteLine("Goodbye, thank you for your time!");
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Error: that option does not exist");
                        break;
                }
            }
        }

    }
}

//Data Source=DANNESDATOR;Database = SchoolDB; Integrated Security=True;Encrypt=True;Trust Server Certificate=True;