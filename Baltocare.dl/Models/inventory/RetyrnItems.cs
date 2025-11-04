using Baltocare.dl.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.inventory
{
    public class ReturnItem : baseentity
    {
        public int ReturnItemId { get; set; }
        public int ReturnId { get; set; }
        public int? SalesItemId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;

        public Return Return { get; set; }
        public Product Product { get; set; }
        public SalesItem SalesItem { get; set; }
    }

}
