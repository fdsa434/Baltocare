using Baltocare.bl.DTOS.PurshasesDtos.Adddto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.SalesDtos.AddDtos
{
    public class AddSellDto
    {
        public string InvoiceNumber { get; set; }
        public DateTime DateTime { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        // السعر
        public decimal Total { get; set; }
        public List<AddsellesItemDto> SalesItems { get; set; } = new();

    }
}
