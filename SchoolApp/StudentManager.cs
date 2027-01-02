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
        
        public static void StudentMenu(SchoolDBContext context)
        {
            Console.WriteLine("Student Menu");
            Console.WriteLine("1. View all students");
            Console.WriteLine("2. Add new students");
            Console.WriteLine("3. Add grade to a student");

            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    ShowStudents(context);
                    break;
                case "2":
                    AddStudents(context);
                    break;
                case "3":
                    AddGrade(context);
                    break;
                default:
                    Console.WriteLine("Error: that option does not exist");
                    return;
            }
        }
        public static void ShowStudents(SchoolDBContext context)
        {
            var students = context.Students.Include(s => s.Class)
                .Include(s => s.CourseRegistrations)
                .ThenInclude(c => c.Course)
                .Include(s => s.CourseRegistrations)
                .ThenInclude(c => c.Status)
                .Include(s => s.Grades)
                .ThenInclude(g => g.GradeNavigation)
                .ToList();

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

                    var grade = student.Grades
                        .FirstOrDefault(g => g.CourseId == course.CourseId);

                    if (grade?.GradeNavigation != null)
                    {
                        Console.WriteLine($"Grade: {grade.GradeNavigation.GradeName}");
                    }
                    else
                    {
                        Console.WriteLine("Grade: Not graded yet");
                    }
                }
                Console.WriteLine();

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

            Console.Write("Personal number (YYYYMMDD): ");
            newStudent.PersonalNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStudent.PersonalNumber) ||
                newStudent.PersonalNumber.Length != 8 ||
                !newStudent.PersonalNumber.All(char.IsDigit))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.Write("Class ID: ");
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

            var chooseCourse = context.Courses.Where(c => c.IsActive).ToList();
            Console.WriteLine("Press the Course ID number the student will take ");

            foreach (var course in chooseCourse)
            {
                Console.WriteLine($"{course.Id} = {course.CourseName}");
            }

            Console.Write("Press number then enter: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
            {
                Console.WriteLine("That course does not exsist");
                return;
            }

            var selectedCourse = chooseCourse.FirstOrDefault(c => c.Id == courseId);

            if (selectedCourse == null)
            {
                Console.WriteLine("Course does not exsist");
                return;
            }

            var courseStatus = context.CourseStatuses.FirstOrDefault(s => s.StatusName == "Ongoing");

            if (courseStatus == null)
            {
                Console.WriteLine("Invalid option");
                return;
            }

            context.Students.Add(newStudent);
            context.SaveChanges();

            var newRegistration = new CourseRegistration
            {
                StudentId = newStudent.Id,
                CourseId = selectedCourse.Id,
                RegistrationDate = DateOnly.FromDateTime(DateTime.Today),
                StatusId = courseStatus.Id
            };

            context.CourseRegistrations.Add(newRegistration);
            context.SaveChanges();
            Console.WriteLine("The student has been added");
        }

        public static void AddGrade(SchoolDBContext context)
        {
            try
            {
                Console.Write("Enter student ID: ");
                if (!int.TryParse(Console.ReadLine(), out int studentId))
                {
                    Console.WriteLine("Invalid option only use numbers");
                    return;
                }

                Console.Write("Enter course ID: ");
                if (!int.TryParse(Console.ReadLine(), out int courseId))
                {
                    Console.WriteLine("Invalid option only use numbers");
                    return;
                }

                Console.Write("Enter teacher ID: ");
                if (!int.TryParse(Console.ReadLine(), out int teacherId))
                {
                    Console.WriteLine("Invalid option only use numbers");
                    return;
                }

                Console.Write("Enter grade (A-F)");
                string gradeInput = Console.ReadLine().ToUpper() ?? "";

                Console.Write("Enter grade date (YYYY-MM-DD): ");

                if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly gradeDate))
                {
                    Console.WriteLine("Invalid date! Use YYYY-MM-DD.");
                    return;
                }

                var student = context.Students.FirstOrDefault(s => s.Id == studentId);

                if (student == null)
                {
                    Console.WriteLine("Student does not exsist");
                    return;
                }

                var course = context.Courses.FirstOrDefault(c => c.Id == courseId);

                if (course == null)
                {
                    Console.WriteLine("Course does not exsist");
                    return;
                }

                var teacher = context.Staff.FirstOrDefault(s => s.Id == teacherId);

                if (teacher == null)
                {
                    Console.WriteLine("Teacher does not exsist");
                    return;
                }

                var grade = context.GradeTypes.FirstOrDefault(g => g.GradeName == gradeInput);

                if (grade == null)
                {
                    Console.WriteLine("Invalid Grade, grades are from A-F");
                    return;
                }

                var newGrade = new Grade
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    TeacherId = teacherId,
                    GradeId = grade.Id,
                    GradeDate = gradeDate

                };

                context.Add(newGrade);
                course.IsActive = false;

                context.SaveChanges();

                Console.WriteLine("Grade has been added!");
                Console.WriteLine();
                Console.WriteLine("Press Enter to continue");
                Console.ReadLine();
            }
            catch(Exception exception)
            {
                Console.WriteLine($"Error! {exception.Message}");
            }
        }
    }
}   
