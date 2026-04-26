using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace User_profile_COnsole_APP.Domain
{
    public class School
    {
        public int id{get; set;}

       public string name{get; set;}
       public string location{get; set;}
       public List<int> faculties{get; set;}    
    }
}