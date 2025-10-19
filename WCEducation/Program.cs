namespace WCEducation;

using WCEducation.Domain;

class Program
{
    static void Main()
    {
        var CourseRepository = new CourseRepository();
        var StudentRepository = new StudentRepository();
        var filePath = $"JSON";


        bool running = true;

        while (running)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("---Westcoast Education---");
            Console.WriteLine("1. Lägg till kurs");
            Console.WriteLine("2. Lista kurser");
            Console.WriteLine("3. Lägg till Student");
            Console.WriteLine("4. Lista studenter");
            Console.WriteLine("5. Spara kurser till JSON");
            Console.WriteLine("6. Läs in kurser från JSON");
            Console.WriteLine("7. Spara in Studenter från JSON");
            Console.WriteLine("8. Läs in Studenter från JSON");
            Console.WriteLine("0. Avsluta");
            Console.WriteLine("Välj (1-8) eller 0 för att avlsuta");
            var input = Console.ReadLine();
            Console.ResetColor();

            //Lägg till kurser 
            switch (input)
            {
                case "1":
                    Console.WriteLine("Skriv Kursnummret:");
                    var number = Console.ReadLine() ?? "";
                    Console.WriteLine("Titel: ");
                    var title = Console.ReadLine() ?? "";
                    Console.WriteLine("Längd (veckor): ");
                    var weeks = int.Parse(Console.ReadLine() ?? "0");

                    var course = new Course
                    {
                        CourseNumber = number,
                        Title = title,
                        Type = CourseType.Classroom,
                        StartDate = DateTime.Now,
                        EndDate = DateTime.Now.AddMonths(2)
                    };

                    CourseRepository.Add(course);
                    Console.WriteLine("Kursen tillagd");

                    break;

                case "2":
                    CourseRepository.ListCourses();

                    break;

                case "3":
                    Console.WriteLine("Ange ditt Förnamn: ");
                    var FirstName = Console.ReadLine() ?? "";
                    Console.WriteLine("Ange ditt Efternamn:");
                    var LastName = Console.ReadLine() ?? "";
                    Console.WriteLine("Skriv in ditt Personnummer:");
                    var Personnummer = Console.ReadLine() ?? "";
                    var student = new Student { FirstName = FirstName, LastName = LastName, PersonNumber = Personnummer};

                    StudentRepository.AddStudent(student);
                    Console.WriteLine("Student lades till");

                    break;

                case "4":

                    StudentRepository.ListStudents();
                    break;

                case "5":
                    CourseRepository.SaveToFile(filePath);
                    break;

                case "6":
                    CourseRepository.LoadFromFile(filePath);
                    break;
                case "7":
                    StudentRepository.SaveToFile(filePath);
                    break;
                case "8":
                    StudentRepository.LoadFromFile(filePath);
                    break;


                case "0":
                    running = false;
                    break;






                    

        }

        }

        
    }
}
