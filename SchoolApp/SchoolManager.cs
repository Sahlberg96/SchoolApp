using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolApp
{
    internal class SchoolManager
    {
        public static void StaffAndInfoMenu(SchoolDBContext context)
        {
            Console.WriteLine("1. View Classes");
            Console.WriteLine("2. View Courses");
            Console.WriteLine("3. View all Staff");
            Console.WriteLine("4. Add new Staff");
            Console.WriteLine("5. Department info");

            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    ShowClasses(context);
                    break;
                case "2":
                    ShowCourses(context);
                    break;
                case "3":
                    ShowStaff(context);
                    break;
                case "4":
                    AddStaff(context);
                    break;
                case "5":
                    DepartmentInfo(context);
                    break;
                default:
                    Console.WriteLine("Error: that option does not exist");
                    return;
            }
        }

        public static void ShowClasses(SchoolDBContext context)
        {
            Console.WriteLine("Class Menu");
            Console.WriteLine("1. View students in class NET26");
            Console.WriteLine("2. View students in class NET25");
            Console.WriteLine("3. Search manually");
            

            var studentClasses = context.Students.Include(s => s.Class).ToList();
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    studentClasses = studentClasses.Where(c => c.Class.ClassName == "NET26").ToList();
                    break;
                case "2":
                    studentClasses = studentClasses.Where(c => c.Class.ClassName == "NET25").ToList();
                    break;
                case "3":
                    var showClass = Console.ReadLine();
                    if (studentClasses.Any(c => c.Class.ClassName == showClass))
                    {
                        studentClasses = studentClasses.Where(c => c.Class.ClassName == showClass).ToList();

                    }
                    else
                    {
                        Console.WriteLine("The class does not exist");
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Error: that option does not exist");
                    Console.WriteLine("Press Enter to continue");
                    Console.ReadLine();
                    return;
            }

            foreach (var student in studentClasses)
            {

                Console.WriteLine($"{student.FirstName} {student.LastName} {student.Class.ClassName}");
            }
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }

        public static void ShowStaff(SchoolDBContext context)
        {
            var staffList = context.Staff.Include(s => s.Position).ToList();
            Console.WriteLine("Staff Menu");
            Console.WriteLine("1. View all staff");
            Console.WriteLine("2. View all teachers");
            Console.WriteLine("3. View all administrators");
            Console.WriteLine("4. Our principal");


            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    break;
                case "2":
                    staffList = staffList.Where(p => p.PositionId == 1).ToList();
                    break;
                case "3":
                    staffList = staffList.Where(p => p.PositionId == 3).ToList();
                    break;
                case "4":
                    staffList = staffList.Where(p => p.PositionId == 2).ToList();
                    break;
                default:
                    Console.WriteLine("Error: that option does not exist");
                    Console.WriteLine("Press Enter to continue");
                    Console.ReadLine();
                    return;
            }
            foreach (var staff in staffList)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName} {staff.Position.PositionName}");
            }
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }

        public static void AddStaff(SchoolDBContext context)
        {
            var staffToAdd = context.Staff.ToList();
            var newStaff = new Staff();
            Console.WriteLine("We need some information about the new employee");

            Console.Write("First name: ");
            newStaff.FirstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newStaff.FirstName) || !newStaff.FirstName.All(char.IsLetter))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.Write("Last name: ");
            newStaff.LastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStaff.LastName) || !newStaff.LastName.All(char.IsLetter))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.Write("Position: ");
            if (int.TryParse(Console.ReadLine(), out int positionId))
            {
                if (context.Positions.Any(p => p.Id == positionId))
                {
                    newStaff.PositionId = positionId;
                }
                else
                {
                    Console.WriteLine("Sorry, that position does not exist");
                    return;
                }
            }
            else
            {
                Console.WriteLine("That is not a valid position ID number");
            }

            context.Add(newStaff);
            context.SaveChanges();

            Console.WriteLine("The staff member has been added");

        }

        public static void DepartmentInfo(SchoolDBContext context)
        {
            var departments = context.Departments.Include(s => s.Staff).ToList();

            foreach (var department in departments)
            {
                Console.WriteLine($"Department: {department.DepartmentName} Number of Employed : {department.Staff.Count}");
            }
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }

        internal static void ShowCourses(SchoolDBContext context)
        {
            var courses = context.Courses.ToList();

            Console.WriteLine("Courses Menu");
            Console.WriteLine("1. Show all courses");
            Console.WriteLine("2. Show all active courses");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    break;
                case "2":
                    courses = courses.Where(c => c.IsActive).ToList();
                    break;
                default:
                    Console.WriteLine("Error: that option does not exist");
                    break;

            }

            foreach (var course in courses)
            {
                Console.WriteLine($"Course: {course.CourseName}");
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }
    }
}
