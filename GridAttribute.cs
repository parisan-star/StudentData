using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
   
        [AttributeUsageAttribute(AttributeTargets.Property)]
        public class GridAttribute : Attribute
        {

        public string Title { get; }

        public GridAttribute(string title)
        {
            Title = title;
        }
    }
}


