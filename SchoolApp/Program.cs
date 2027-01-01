using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.WriteLine("Välkommen till skolan!");
            Console.WriteLine("Välj mellan alternativen på listan");
            bool isRunning = true;
            while (isRunning)
            {
                using SchoolDBContext context = new SchoolDBContext();

                Console.WriteLine("1. Se alla elever");
                Console.WriteLine("2. Lägg till nya elever");
                Console.WriteLine("3. Visa klasser");
                Console.WriteLine("4. Se alla i personalen");
                Console.WriteLine("5. Lägg till ny personal");
                Console.WriteLine("6. Allämn skol info");
                Console.WriteLine("7. Avsluta");
                Console.WriteLine();
                Console.Write("Tryck in siffra sen Enter: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        ShowStudents(context);
                        break;
                    case "2":
                        AddStudents(context);
                        break;
                    case "3":
                        ShowClasses(context);
                        break;
                    case "4":
                        ShowStaff(context);
                        break;
                    case "5":
                        AddStaff(context);
                        break;
                    case "6":
                        SchoolInfo(context);
                        break;
                    case "7":
                        Console.WriteLine("Hej då tack för din tid!");
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("error alternativet finns inte");
                        break;
                }
            }
        }


        public static void ShowStudents(SchoolDBContext context)
        {
            var students = context.Students.Include(s => s.CourseRegistrations).ThenInclude(c => c.Course).Include(s => s.CourseRegistrations).ThenInclude(c => c.Status).ToList();

            Console.WriteLine("Elev Menyn");
            Console.WriteLine("1. Sortera på förnamn");
            Console.WriteLine("2. Sortera på efternamn");
           

            var sortInput = Console.ReadLine();

            if (sortInput != "1" && sortInput != "2")
            {
                Console.WriteLine("Ogiltigt val! välj mellan 1 och 2 ");
                return;
            }

            Console.WriteLine("Vill du sortera det från A - Ö eller Ö - A?");
            Console.Write("Skriv in A eller Ö: ");
            var input = Console.ReadLine().ToUpper();

            switch (sortInput)
            {

                case "1":

                    switch (input)
                    {
                        case "A":
                            students = students.OrderBy(s => s.FirstName).ToList();
                            break;
                        case "Ö":
                           students = students.OrderByDescending(s => s.FirstName).ToList();
                            break;
                        default:
                            Console.WriteLine("Error alternativet finns inte");
                            return;
                    }
                    break;
                case "2":
       
                    switch (input)
                    {
                        case "A":
                            students = students.OrderBy(s => s.LastName).ToList();
                            break;
                        case "Ö":
                            students = students.OrderByDescending(s => s.LastName).ToList();
                            break;
                        default:
                            Console.WriteLine("Error alternativet finns inte");
                            return;

                    }
                    break;
                default:
                    Console.WriteLine("error alternativet finns inte");
                    Console.WriteLine("tryck enter för att gå vidare");
                    Console.ReadLine();
                    return;
            }

            foreach (var student in students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");

                if (!student.CourseRegistrations.Any())
                {
                    Console.WriteLine("Inga registrerade kurser.");
                    continue;
                }

                foreach (var course in student.CourseRegistrations)
                {
                    if (course.Course == null || course.Status == null)
                    {
                        Console.WriteLine("Kurs eller status saknas!");
                        continue;
                    }

                    Console.WriteLine($"Kurs: {course.Course.CourseName}");
                    Console.WriteLine($"Status: {course.Status.StatusName}");
                }

                Console.WriteLine();
            }
        
            Console.WriteLine();
            Console.WriteLine("tryck enter för att gå vidare");
            Console.ReadLine();
        }
        public static void AddStudents(SchoolDBContext context)
        {
            var studentsToAdd = context.Students.ToList();
            var newStudent = new Student();
            Console.WriteLine("Vi behöver lite information om studenten");

            Console.Write("Förnamn: ");
            newStudent.FirstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newStudent.FirstName) || !newStudent.FirstName.All(char.IsLetter))
            {
                Console.WriteLine("felaktig inmatning");
                return;
            }

            Console.Write("Efternamn: ");
            newStudent.LastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStudent.LastName) || !newStudent.LastName.All(char.IsLetter))
            {
                Console.WriteLine("felaktig inmatning");
                return;
            }

            Console.Write("Personnummer (YYYYMMDDXXXX): ");
            newStudent.PersonalNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStudent.PersonalNumber) ||
                newStudent.PersonalNumber.Length != 12 ||
                !newStudent.PersonalNumber.All(char.IsDigit))
            {
                Console.WriteLine("felaktig inmatning");
                return;
            }

            Console.Write("Klass: ");
            if (int.TryParse(Console.ReadLine(), out int classId))
            {
                if (context.Classes.Any(c => c.Id == classId))
                {
                    newStudent.ClassId = classId;
                }
                else
                {
                    Console.WriteLine("Tyvärr den klassen finns inte");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Det är inte ett gilltigt klass ID nummer");
            }
            

            context.Add(newStudent);
            context.SaveChanges();

            Console.WriteLine("Eleven har blivit tillagd");
        }
        private static void ShowClasses(SchoolDBContext context)
        {
            Console.WriteLine("Klass Meny");
            Console.WriteLine("1. Visa elever i klass NET26");
            Console.WriteLine("2. Visa elever i klass NET25");
            Console.WriteLine("3. Sök själv");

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
                        Console.WriteLine("Klassen finns inte");
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Error alternativet finns inte");
                    Console.WriteLine("tryck enter för att gå vidare");
                    Console.ReadLine();
                    return;
            }

            foreach (var student in studentClasses)
            {

                Console.WriteLine($"{student.FirstName} {student.LastName} {student.Class.ClassName}");
            }
            Console.WriteLine();
            Console.WriteLine("tryck enter för att gå vidare");
            Console.ReadLine();
        }
        public static void ShowStaff(SchoolDBContext context)
        {
            var staffList = context.Staff.Include(s => s.Position).ToList();
            Console.WriteLine("Personal Menyn");
            Console.WriteLine("1. Visa all personal");
            Console.WriteLine("2. Visa alla lärare");
            Console.WriteLine("3. Visa alla admin");
            Console.WriteLine("4. Vår Rektor");
            Console.WriteLine("5. Avdelnings info");
            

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
                case "5":
                    staffList = staffList.Where(p => p.PositionId == 1).ToList();
                    break;
                default:
                    Console.WriteLine("Error alternativet finns inte");
                    Console.WriteLine("tryck enter för att gå vidare");
                    Console.ReadLine();
                    return;
            }
            foreach (var staff in staffList)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName} {staff.Position.PositionName}");
            }
            Console.WriteLine();
            Console.WriteLine("tryck enter för att gå vidare");
            Console.ReadLine();
        }

        private static void AddStaff(SchoolDBContext context)
        {
            var staffToAdd = context.Staff.ToList();
            var newStaff = new Staff();
            Console.WriteLine("Vi behöver lite information om den nyanställda");

            Console.Write("Förnamn: ");
            newStaff.FirstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newStaff.FirstName) || !newStaff.FirstName.All(char.IsLetter))
            {
                Console.WriteLine("felaktig inmatning");
                return;
            }

            Console.Write("Efternamn: ");
            newStaff.LastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newStaff.LastName) || !newStaff.LastName.All(char.IsLetter))
            {
                Console.WriteLine("felaktig inmatning");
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
                    Console.WriteLine("Tyvärr den positonen finns inte");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Det är inte ett gilltigt Positions ID nummer");
            }

            context.Add(newStaff);
            context.SaveChanges();

            Console.WriteLine("Personalen har blivit tillagd");

        }
        private static void SchoolInfo(SchoolDBContext context)
        {
            var deparmentInfo = context.Staff.ToList();
            Console.WriteLine("Allämn skol info");
            Console.WriteLine("1. Avdelningar och deras lärare");
            Console.WriteLine("2. Elev info" );
            Console.WriteLine("3. Aktiva kurser" );
        }

    }
}

//Data Source=DANNESDATOR;Database = SchoolDB; Integrated Security=True;Encrypt=True;Trust Server Certificate=True;