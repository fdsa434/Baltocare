using Baltocare.bl.DTOS.PurshasesDtos.GetDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.PurshasesDtos.updateDto
{
    public class EditPurchaseDto
    {
        public int PurchaseId { get; set; }
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }

        public string SupplierName { get; set; }  // اسم المورد فقط
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public List<EditPurchaseItemDto> PurchaseItems { get; set; } = new();

    }
}
