
using System.Reflection;
using System.Runtime.CompilerServices;
using User_profile_COnsole_APP.Domain;
using User_profile_COnsole_APP.Domain.Entity;
using User_profile_COnsole_APP.Domain.Enums;
using User_profile_COnsole_APP.Logic;

public static class MainLogic
{

    public static bool AddSchool(string name, string location, int id)
    {
        return SchoolLogic.AddSchool(id, name, location);

    }
    public static int AddFaculty(string name, string? deanName)
    {
        var facultyId = FucultyLogic.AddFaculty(name, deanName);
        SchoolLogic.AddFaculty(facultyId);
        return facultyId;
    }
    public static int AddDepartment(string name, string headDepartment, AllowLevel highestLevel, int facultyId, List<int> coursesOffered)
    {
        var departId = DepartmentLogic.AddDepartment(name, headDepartment, highestLevel);
        FucultyLogic.AddDepartment(facultyId, departId);
        foreach (var course in coursesOffered)
        {
            DepartmentLogic.AddCourse(course, departId);
        }
        return departId;
    }
    public static List<Course> GetCourses(int departmentId)
    {
        return CourseLogic.GetCourse(departmentId);
    }
    public static string AddStudent(string matricNo, String firstName, string LastName, int age, List<int> courses, AllowLevel level, int departmentId)
    {
        var departmentHighestLevel = DepartmentLogic.GetHighestLevel(departmentId);
        if (departmentHighestLevel < (int)level)
        {
            return "Student level is higher than department highest level";
        }
        var studentMatricNo = StudentLogic.AddStudent(matricNo, firstName, LastName, age, courses, level);
        return studentMatricNo ? "Student added successfully" : "Failed to add student";
    }
    public static bool RegisterStudeCourses(string matricNo, List<int> courses)
    {
        var studentLogic = new StudentLogic();
        return studentLogic.RegisterStudeCourses(matricNo, courses);
    }
    public static School ViewSchool()
    {
        return SchoolLogic.GetSchool();

    }
    public static List<Faculty> ViewFaculties()
    {
        return FucultyLogic.GetFaculties();
    }
    public static Faculty ViewFaculty(int facultyId)
    {

        return FucultyLogic.GetFaculty(facultyId);
    }
    public static List<Department> ViewDepartments()
    {

        return DepartmentLogic.GetDepartments();
    }
    public static Department ViewDepartment(int departmentId)
    {
        return DepartmentLogic.GetDepartment(departmentId);
    }
    public static List<Student> ViewStudents()
    {
        var studentLogic = new StudentLogic();
        return studentLogic.GetStudents();
    }
    public static Student ViewStudent(string matricNo)
    {
        var studentLogic = new StudentLogic();
        return studentLogic.GetStudent(matricNo);
    }
}