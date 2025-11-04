using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.SalesDtos.GetDtos
{
    public class GetSellsItemsDtobyId
    {
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime DateTime { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        // السعر
        public decimal Total { get; set; }
        public string Status { get; set; }
       public List<GetsellsitemsdetailsDto> SalesItems { get; set; } = new List<GetsellsitemsdetailsDto>();
    }
}
