using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace studentApi.Models.Entities
{
    public class Department
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public List<Student> Students { get; set; }
    }
}

