using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.PurshasesDtos.GetDto
{
    public class GetPurchaseItemDto
    {
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        //نسبة خصم
        public decimal discoundrate { get; set; }
        public DateTime? prod_date { get; set; }
        public DateTime? ex_date { get; set; }
        //اشتريت بكام
        public decimal UnitCost { get; set; }
        //سعر جمهور
        public decimal peoplePrice { get; set; }
        public decimal LineTotal => Quantity * UnitCost;
    }
}
