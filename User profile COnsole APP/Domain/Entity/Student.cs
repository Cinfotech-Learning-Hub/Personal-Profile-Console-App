using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using User_profile_COnsole_APP.Domain.Enums;

namespace User_profile_COnsole_APP.Domain
{
    public class Student
    {
        public string matricNumber{get; set;}

        public string firstName{get; set;}
        public string lastName{get; set;}
        private string fullName{get{return firstName + " " + lastName;}}
        public int age{get; set;}
        public string? MarritalStatus{get; set;}
        public AllowLevel Level{get; set;}
    
        public string faculty{get; set;}
        public string department{get; set;}
        public List<int>? courses{get; set;}

    }
}