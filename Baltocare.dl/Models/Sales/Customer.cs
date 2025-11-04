using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Sales
{
    public class Customer : baseentity
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
 
        public ICollection<Sale> Sales { get; set; }
    }

}
