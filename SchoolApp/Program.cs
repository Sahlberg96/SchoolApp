using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the School!");
            Console.WriteLine("Choose one of the options from the list");
            bool isRunning = true;
            while (isRunning)
            {
                using SchoolDBContext context = new SchoolDBContext();

                Console.WriteLine("1. Student Menu");
                Console.WriteLine("2. Staff and Info Menu");
                Console.WriteLine("3. Exit");
                Console.WriteLine();
                Console.Write("Enter a number and press Enter: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        StudentManager.StudentMenu(context);
                        break;
                    case "2":
                       SchoolManager.StaffAndInfoMenu(context);
                        break;
                    case "3":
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