using Baltocare.bl.DTOS.SalesDtos.AddDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.SalesDtos
{
    public class EditSellDto
    {
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime DateTime { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        // السعر
        public decimal Total { get; set; }
        public List<AddsellesItemDto> SalesItems { get; set; } = new();
    }
}
