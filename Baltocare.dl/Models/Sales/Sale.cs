using Baltocare.dl.Models.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Sales
{
    public class Sale : baseentity
    {
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime DateTime { get; set; }
        public int? CustomerId { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } 

        public Customer Customer { get; set; }
        public ICollection<SalesItem> SalesItems { get; set; }
        public ICollection<Return> Returns { get; set; } = new List<Return>();
    }

}
