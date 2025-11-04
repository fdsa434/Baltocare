using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.inventory
{
    public class Type:baseentity
    {
        public int TypeID { get; set; }
        public int name { get; set; }
        public virtual ICollection<Product>? prod { get; set; } = new HashSet<Product>();


    }
}
