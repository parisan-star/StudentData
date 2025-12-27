using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class Student
    {
        public List<Student> GetAll()
        {  
            return new List<Student>();
           
        }
        [Grid("کد دانش‌آموزی")]
        public string StudentCode { get; set; }

        [Grid("نام")]
        public string Name { get; set; }
        [Grid("نام خانوادگی")]
        public string LastName { get; set; }

    }
}
