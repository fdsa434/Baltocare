using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Purchases
{
    public class Purchase : baseentity
    {
        public int PurchaseId { get; set; }
        public int SupplierId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        //السعر
        public decimal TotalAmount { get; set; }

        public Supplier Supplier { get; set; }
        public ICollection<PurchaseItem> PurchaseItems { get; set; }
    }

}
