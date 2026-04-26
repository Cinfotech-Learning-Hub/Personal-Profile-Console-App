using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain.Enums;

namespace User_profile_COnsole_APP.Domain
{
    public class Department
    {
        public int id{get; set;}
        public string name{get; set;}
        public string? headOfDepartment{get; set;}
        public AllowLevel highestLevel{get; set;}
        public List<int> coursesOffered{get; set;}
        public List<string> students{get; set;}
    }
}