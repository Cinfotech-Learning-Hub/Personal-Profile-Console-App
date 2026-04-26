using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain;
using User_profile_COnsole_APP.Domain.Entity;
using User_profile_COnsole_APP.Domain.Enums;

namespace User_profile_COnsole_APP.Logic
{
    public static class DepartmentLogic
    {        
        public static List<Department> departments=new List<Department>();
        public static int  AddDepartment(string name, string? headOfDepartment, AllowLevel alowedLevel)
        {
            var department=new   Department();
            department.id= departments.Any()?departments.Last().id++:1;
            department.highestLevel=alowedLevel;
            department.name=name;
            department.headOfDepartment=headOfDepartment;
            return departments.Last().id++;
        }
        public static bool AddStudent(string matricNo,int departmentId)
        {
            (departments.First(u=>u.id==departmentId)).students.Add(matricNo);
            return true;
        } 
       public static bool AddCourse(int courseCode,int departmentId)
        {
            (departments.First(u=>u.id==departmentId)).coursesOffered.Add(courseCode);
            return true;
        }   
               public static List<int> GetCourse(int departmentId)
        {
            return (departments.First(u=>u.id==departmentId)).coursesOffered;
        }   

        public static List<Department> GetDepartments()
        {
            return departments;
        }
        public static Department GetDepartment(int departmentId)
        {

            return departments.First(u => u.id == departmentId);
        }
         public static int GetHighestLevel(int departmentId)
        {

           return (int) (departments.First(u => u.id == departmentId).highestLevel);
        }
    }
}

//singleton , transient , scope , 