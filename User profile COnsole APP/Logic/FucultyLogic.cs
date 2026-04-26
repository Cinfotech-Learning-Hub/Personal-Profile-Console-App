using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain;

namespace User_profile_COnsole_APP.Logic
{
    public static class FucultyLogic
    {
        public static List<Faculty> faculties = new List<Faculty>();
        public static int AddFaculty(string name, string? deanName)
        {
            var faculty = new Faculty()
            {
                
                id =faculties.Any ()?faculties.Last().id:1,
                dean = deanName,
                name = name,
            };
            faculties.Add(faculty);
            return faculties.Last().id++;
        }
        public static bool AddDepartment(int facultyId, int departmentID)
        {
            (faculties.First(u => u.id == facultyId)).departments.Add(departmentID);
            return true;
        }
        public static List<Faculty> GetFaculties()
        {
            return faculties;
        }
        public static Faculty GetFaculty(int facultyId)
        {

            return faculties.First(u => u.id == facultyId);
        }
    }
}