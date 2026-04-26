using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain;
using User_profile_COnsole_APP.Domain.Enums;

namespace User_profile_COnsole_APP.Logic
{
    
    public class StudentLogic
    {
             
        public static List<Student> students=new List<Student>();
        public static bool AddStudent(string matricNo, string firstName, string lastName, int age,List<int> courses, AllowLevel level)
        {
            var student=new   Student()
            {
              matricNumber= matricNo,
                firstName=firstName,
                lastName=lastName,
                age=age,
                Level=level,
                courses=courses
            };
            return true;
        }       
        public List<Student> GetStudents()
        {
            return students;
        }
        public Student GetStudent(string matricNo)
        {

            return students.First(u => u.matricNumber == matricNo);
        }
       public bool RegisterStudeCourses(string matricNo, List<int> courses)
        {

             students.First(u => u.matricNumber == matricNo).courses.AddRange(courses);
             return true;
        }
    }
}