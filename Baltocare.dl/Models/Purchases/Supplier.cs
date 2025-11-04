using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Purchases
{
    public class Supplier : baseentity
    {
        public int SupplierId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public ICollection<Purchase> Purchases { get; set; }
    }
}
