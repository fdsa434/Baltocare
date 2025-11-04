using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.SalesDtos.GetDtos
{
    public class GetsellsitemsdetailsDto
    {
        public int SalesItemId { get; set; }
        public int SaleId { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

    }
}
