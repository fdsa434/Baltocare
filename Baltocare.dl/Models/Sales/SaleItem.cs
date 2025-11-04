using Baltocare.dl.Models.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Sales
{
    public class SalesItem : baseentity
    {
        public int SalesItemId { get; set; }
        public int SaleId { get; set; }
        public int? ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;

        public Sale Sale { get; set; }
        public Product Product { get; set; }
    }

}
