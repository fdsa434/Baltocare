using Baltocare.bl.DTOS.PurshasesDtos.GetDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.DTOS.ProductDtos
{
    public class GeatallproductsDto
    {
        public int ProductId { get; set; }

        public string Name { get; set; }

        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal QuantityOnHand { get; set; }
        public DateOnly prod_date { get; set; }
        public DateOnly? ex_date { get; set; }
        public int typeid { get; set; }
        public string typename { get; set; }


    }
}
