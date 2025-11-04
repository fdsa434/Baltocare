using Baltocare.dl.Models.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Purchases
{
    public class PurchaseItem : baseentity
    {
        public int PurchaseItemId { get; set; }
        public int PurchaseId { get; set; }
        public int? ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal peoplePrice { get; set; }

        public decimal LineTotal => Quantity * UnitCost;
        public decimal discoundrate { get; set; }
        public DateTime? prod_date { get; set; }
        public DateTime? ex_date { get; set; }
        public Purchase Purchase { get; set; }
        public Product Product { get; set; }
    }

}
