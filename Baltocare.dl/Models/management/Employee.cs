using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.management
{
    public class Employee : baseentity
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public decimal Salary { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
    }

}
