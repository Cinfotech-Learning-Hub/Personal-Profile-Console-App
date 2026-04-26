using User_profile_COnsole_APP.Domain.Entity;
using User_profile_COnsole_APP.Domain.Enums;
using User_profile_COnsole_APP.Logic;

class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("WWelcome to the Student Profile Management System!");
        while (true)
        {
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Add School");
            Console.WriteLine("2. Add Faculty");
            Console.WriteLine("3. Add Department");
            Console.WriteLine("4. Add Student");

            Console.WriteLine("5. View School");
            Console.WriteLine("6. View Faculties");
            Console.WriteLine("7. View Faculty");
            Console.WriteLine("8. View Departments");
            Console.WriteLine("9. View Department");
            Console.WriteLine("10. View Students");
            Console.WriteLine("11. View Student");
            Console.WriteLine("12. Register Student Courses");
            Console.WriteLine("13. Exit");
            var optionReceived = Console.ReadLine();
            switch (optionReceived)
            {
                case "1":
                    Console.WriteLine("Enter school name:");
                    var schoolName = Console.ReadLine();
                    Console.WriteLine("Enter school location:");
                    var schoolLocation = Console.ReadLine();
                    Console.WriteLine("Enter school id:");
                    var schoolId = int.Parse(Console.ReadLine());
                    if(MainLogic.AddSchool(schoolName, schoolLocation, schoolId))
                    {
                        Console.WriteLine("School added successfully!");
                    }
                    
                    break;
                case "2":
                    Console.WriteLine("Enter faculty name:");
                    var facultyName = Console.ReadLine();
                    Console.WriteLine("Enter dean name:");
                    string? deanName = Console.ReadLine();
                    if(MainLogic.AddFaculty(facultyName, deanName) != 0)
                    {
                        Console.WriteLine("Faculty added successfully!");
                    }
                    break;
                case "3":
                    Console.WriteLine("Enter department name:");
                    var departmentName = Console.ReadLine();
                    Console.WriteLine("Enter head of department name:");
                    string? headDepartment = Console.ReadLine();
                    Console.WriteLine("Enter highest level allowed in the department:");
                    Console.WriteLine("1. 100 level");
                    Console.WriteLine("2. 200 level");
                    Console.WriteLine("3. 300 level");
                    Console.WriteLine("4. 400 level");  
                    Console.WriteLine("5. 500 level");
                    var highestLevel = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter faculty id:");
                    var facultyId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter number of courses to register:");
                    var numberOfCoursesIntended = int.Parse(Console.ReadLine());
                    var allowedCourses = new List<int>();
                    for (int i = 0; i < numberOfCoursesIntended; i++)
                    {
                        Console.WriteLine($"Enter no {i+1} course id to register:");
                        var courseId = int.Parse(Console.ReadLine());
                        allowedCourses.Add(courseId);
                    }
                    if(MainLogic.AddDepartment(departmentName, headDepartment, (AllowLevel)highestLevel, facultyId,allowedCourses) != 0)
                    {
                        Console.WriteLine("Department added successfully!");
                    }
                    break;
                case "4":
                    Console.WriteLine("Enter student matric number:");
                    var matricNo = Console.ReadLine();
                    Console.WriteLine("Enter student first name:");
                    var firstName = Console.ReadLine();
                    Console.WriteLine("Enter student last name:");
                    var lastName = Console.ReadLine();
                    Console.WriteLine("Enter student age:");
                    var age = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter student level:");
                    Console.WriteLine("1. 100 level");
                    Console.WriteLine("2. 200 level");
                    Console.WriteLine("3. 300 level");
                    Console.WriteLine("4. 400 level");  
                    Console.WriteLine("5. 500 level");
                    var level = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter student department id:");
                    var departmentId = int.Parse(Console.ReadLine());
                    var courses = MainLogic.GetCourses(departmentId);
                    Console.WriteLine("Courses offered in the department:");
                    foreach (var course in courses)
                    {
                        
                        Console.WriteLine($"Course id: {course.courseCode}, Course name: {course.courseTitle}");
                    }
                    Console.WriteLine("Enter number of courses to register:");
                    var numberOfCourses = int.Parse(Console.ReadLine());
                    var coursesToRegister = new List<int>();
                    for (int i = 0; i < numberOfCourses; i++)
                    {
                        Console.WriteLine($"Enter no {i+1} course id to register:");
                        var courseId = int.Parse(Console.ReadLine());
                        coursesToRegister.Add(courseId);
                    }

                    var result = MainLogic.AddStudent(matricNo, firstName, lastName, age, coursesToRegister, (AllowLevel)level, departmentId);
                    Console.WriteLine(result);
                    break;
                case "5":
                    var school = MainLogic.ViewSchool();
                    Console.WriteLine($"School id: {school.id}, School name: {school.name}, School location: {school.location}");
                    break;
                case "6":
                    var faculties = MainLogic.ViewFaculties();
                    foreach (var faculty in faculties)                    {
                        Console.WriteLine($"Faculty id: {faculty.id}, Faculty name: {faculty.name}, Dean name: {faculty.dean}");
                    }
                    break;
                case "7":
                    Console.WriteLine("Enter faculty id:");
                    var facultyIdToView = int.Parse(Console.ReadLine());
                    var facultyToView = MainLogic.ViewFaculty(facultyIdToView);
                    Console.WriteLine($"Faculty id: {facultyToView.id}, Faculty name: {facultyToView.name}, Dean name: {facultyToView.dean}");
                    break;
                case "8":
                    var departments = MainLogic.ViewDepartments();
                    foreach (var department in departments)                    {
                        Console.WriteLine($"Department id: {department.id}, Department name: {department.name}, Head of department name: {department.headOfDepartment}, Highest level allowed: {department.highestLevel.ToString() }");      
                    }
                break;

                case "9":
                    Console.WriteLine("Enter department id:");
                    var departmentIdToView = int.Parse(Console.ReadLine());
                    var departmentToView = MainLogic.ViewDepartment(departmentIdToView);
                    Console.WriteLine($"Department id: {departmentToView.id}, Department name: {departmentToView.name}, Head of department name: {departmentToView.headOfDepartment}, Highest level allowed: {departmentToView.highestLevel.ToString() }");
                    break;
                case "10":
                    var students = MainLogic.ViewStudents();
                    foreach (var student in students)                    {
                        Console.WriteLine($"Student matric number: {student.matricNumber}, Student name: {student.firstName} {student.lastName}, Student age: {student.age}, Student level: {student.Level.ToString() }, Student department id: {student.department}");      
                    }
                    break;
                case "11":
                    Console.WriteLine("Enter student matric number:");
                    var matricNoToView = Console.ReadLine();
                    var studentToView = MainLogic.ViewStudent(matricNoToView);
                    Console.WriteLine($"Student matric number: {studentToView.matricNumber}, Student name: {studentToView.firstName} {studentToView.lastName}, Student age: {studentToView.age}, Student level: {studentToView.Level .ToString() }");
                    break;
                case "12":
                    Console.WriteLine("Enter student matric number:");
                    var matricNoToRegister = Console.ReadLine();   
                    var studentToRegister = MainLogic.ViewStudent(matricNoToRegister);
                    Console.WriteLine("Enter course id:");
                    var departmentIdOffered = int.Parse(Console.ReadLine());
                    var coursesOffered = MainLogic.GetCourses(departmentIdOffered);
                    Console.WriteLine("Courses offered in the department:");
                    foreach (var course in coursesOffered)
                    {
                        
                        Console.WriteLine($"Course id: {course.courseCode}, Course name: {course.courseTitle}");
                    }
                    Console.WriteLine("Enter number of courses to register:");
                    var numberOfCoursesToRegister = int.Parse(Console.ReadLine());
                    var coursesToRegisterForStudent = new List<int>();
                    for (int i = 0; i < numberOfCoursesToRegister; i++)                   
                     {
                        Console.WriteLine($"Enter no {i+1} course id to register:");
                        var courseId = int.Parse(Console.ReadLine());
                        coursesToRegisterForStudent.Add(courseId);
                     }
                     MainLogic.RegisterStudeCourses(matricNoToRegister, coursesToRegisterForStudent);
                     Console.WriteLine("Courses registered successfully!");
                     break;
                    case"13":
                     Console.WriteLine("Thank you for using the Student Profile Management System. Goodbye!");
                     Environment.Exit(0);
                     break;
                default:
                    Console.WriteLine("Invalid option selected. Please try again.");
                    break;

            }
        }
    }
}