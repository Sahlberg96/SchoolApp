using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolApp
{
    internal class StudentManager
    {
        public static void ShowStudents(SchoolDBContext context)
        {
            var students = context.Students.Include(s => s.CourseRegistrations).ThenInclude(c => c.Course).Include(s => s.CourseRegistrations).ThenInclude(c => c.Status).ToList();

            Console.WriteLine("Student Menu");
            Console.WriteLine("1. Sort by first name");
            Console.WriteLine("2. Sort by last name");


            var sortInput = Console.ReadLine();

            if (sortInput != "1" && sortInput != "2")
            {
                Console.WriteLine("Invalid choice! Choose between 1 and 2.");
                return;
            }

            Console.WriteLine("Do you want to sort from A to Z or Z to A?");
            Console.Write("Enter A or Z: ");
            var input = Console.ReadLine().ToUpper();

            switch (sortInput)
            {

                case "1":

                    switch (input)
                    {
                        case "A":
                            students = students.OrderBy(s => s.FirstName).ToList();
                            break;
                        case "Z":
                            students = students.OrderByDescending(s => s.FirstName).ToList();
                            break;
                        default:
                            Console.WriteLine("Error: that option does not exist");
                            return;
                    }
                    break;
                case "2":

                    switch (input)
                    {
                        case "A":
                            students = students.OrderBy(s => s.LastName).ToList();
                            break;
                        case "Z":
                            students = students.OrderByDescending(s => s.LastName).ToList();
                            break;
                        default:
                            Console.WriteLine("Error: that option does not exist");
                            return;

                    }
                    break;
                default:
                    Console.WriteLine("Error: that option does not exist");
                    Console.WriteLine("Press Enter to continue");
                    Console.ReadLine();
                    return;
            }

            foreach (var student in students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");

                if (!student.CourseRegistrations.Any())
                {
                    Console.WriteLine("No registered courses.");
                    continue;
                }

                foreach (var course in student.CourseRegistrations)
                {
                    if (course.Course == null || course.Status == null)
                    {
                        Console.WriteLine("Course or status is missing!");
                        continue;
                    }

                    Console.WriteLine($"Course: {course.Course.CourseName}");
                    Console.WriteLine($"Status: {course.Status.StatusName}");
                }

               
            }
            Console.WriteLine();
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }

        public static void AddStudents(SchoolDBContext context)
        {
            var studentsToAdd = context.Students.ToList();
            var newStudent = new Student();
            Console.WriteLine("We need some information about the student");

            Console.Write("First name: ");
            newStudent.FirstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newStudent.FirstName) || !newStudent.FirstName.All(char.IsLetter))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.Write("Last name: ");
            newStudent.LastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStudent.LastName) || !newStudent.LastName.All(char.IsLetter))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.Write("Personal number (YYYYMMDDXXXX): ");
            newStudent.PersonalNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStudent.PersonalNumber) ||
                newStudent.PersonalNumber.Length != 12 ||
                !newStudent.PersonalNumber.All(char.IsDigit))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.Write("Class: ");
            if (int.TryParse(Console.ReadLine(), out int classId))
            {
                if (context.Classes.Any(c => c.Id == classId))
                {
                    newStudent.ClassId = classId;
                }
                else
                {
                    Console.WriteLine("Sorry, that class does not exist");
                    return;
                }
            }
            else
            {
                Console.WriteLine("That is not a valid class ID number");
            }


            context.Add(newStudent);
            context.SaveChanges();

            Console.WriteLine("The student has been added");
        }
    }
}   
