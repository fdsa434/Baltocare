using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.PurshasesDtos.updateDto
{
    public class EditPurchaseItemDto
    {
        public int PurchaseItemId { get; set; }

        public string Name { get; set; }
        //نسبة خصم
        public decimal discoundrate { get; set; }
        //السعر اللي اشترى بيه
        public decimal CostPrice { get; set; }
        public decimal TotalAmount { get; set; }

        //سعر الجمهور
        public decimal peoplePrice { get; set; }
        public decimal Quantity{ get; set; }
        public DateTime? prod_date { get; set; }
        public DateTime? ex_date { get; set; }
    }
}
