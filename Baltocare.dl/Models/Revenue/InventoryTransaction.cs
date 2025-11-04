using Baltocare.dl.Models.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Revenue
{
    public class InventoryTransaction : baseentity
    {
        public int InventoryTransactionId { get; set; }
        public int? ProductId { get; set; }
        public string TransactionType { get; set; } // Purchase, Sale, Return, Adjustment
        public int? ReferenceId { get; set; } // Polymorphic link
        public decimal QuantityChange { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime DateTime { get; set; }

        public Product? Product { get; set; }
    }

}
