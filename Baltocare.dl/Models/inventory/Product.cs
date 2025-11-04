using Baltocare.dl.Models.Purchases;
using Baltocare.dl.Models.Revenue;
using Baltocare.dl.Models.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.inventory
{
    public class Product : baseentity
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
       public decimal SalePrice { get; set; }
        //الكميه فالمخزن
        public decimal QuantityOnHand { get; set; }
        //انذار المخزن
        public decimal QuantityYouNeedtowarn { get; set; }
        public DateTime? prod_date { get; set; }
        public DateTime? ex_date { get; set; }
        // Navigation
        public ICollection<ReturnItem> ReturnItems { get; set; } = new List<ReturnItem>();
        public ICollection<PurchaseItem> PurchaseItems { get; set; }
        public ICollection<SalesItem> SalesItems { get; set; }
        public ICollection<InventoryTransaction> InventoryTransactions { get; set; }
        [ForeignKey("cat")]
        public int Typeid { get; set; }
        [InverseProperty("prod")]
        public virtual Type cat { get; set; }
    }
}
