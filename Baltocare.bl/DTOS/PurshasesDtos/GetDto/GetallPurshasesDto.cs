using Baltocare.dl.Models.inventory;
using Baltocare.dl.Models.Purchases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.PurshasesDtos.GetDto
{
    public class GetallPurshasesDto
    {
        public int PurchaseId { get; set; }
        public string SupplierName { get; set; }  // اسم المورد فقط
        public int SupplierId { get; set; }

        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        //السعر
        public decimal TotalAmount { get; set; }
    }

}
