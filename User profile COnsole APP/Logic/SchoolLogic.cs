using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain;

namespace User_profile_COnsole_APP.Logic
{
    public static class SchoolLogic
    {
        private static School school = new School();
        public static bool AddSchool(int id, string name, string location)
        {
school.id = id;
            school.name = name;
            school.location = location;
            return true;
        }
        public static bool AddFaculty(int facultyId)
        {
            school.faculties.Add(facultyId);
            return true;
        }
        public static School GetSchool()
        {
            return school;
        }
    }
}
// accessModifier rturnType methodName(parameters)
// {
