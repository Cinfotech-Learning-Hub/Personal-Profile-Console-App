using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain.Entity;

namespace User_profile_COnsole_APP.Logic
{
    public class CourseLogic
    {
    public static List<Course> courses = new List<Course>();
        public static int AddCourse(int courseCode, string? name, int departmentId)
        {

            var course = new Course()
            {
                courseCode=courseCode,
                courseTitle=name
                
            };

            courses.Add(course);
            DepartmentLogic.AddCourse(courseCode, departmentId);
            return courses.Last().courseCode++;
        }
        public static List<Course> GetCourse( int departmentID)
        {
           var departmentCOurse =DepartmentLogic.GetCourse(departmentID);
           var coursesRetuned=new List<Course>();
             foreach (var courseCode in departmentCOurse)
            {
                coursesRetuned.Add(courses.First(u => u.courseCode == courseCode));
            }
            return coursesRetuned;
        }
 
    }
}