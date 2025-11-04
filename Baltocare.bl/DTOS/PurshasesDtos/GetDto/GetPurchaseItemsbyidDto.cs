using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.PurshasesDtos.GetDto
{
    public class GetPurchaseItemsbyidDto
    {
        public int PurchaseId { get; set; }
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }

        public string SupplierName { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }

        public List<GetPurchaseItemDto> PurchaseItems { get; set; } = new();
    }
}
