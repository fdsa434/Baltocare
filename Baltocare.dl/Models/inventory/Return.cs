using Baltocare.dl.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.inventory
{
    public class Return : baseentity
    {
        public int ReturnId { get; set; }
        public int? SaleId { get; set; }
        public DateTime DateTime { get; set; }
        //سعر
        public decimal TotalAmount { get; set; }

        public Sale Sale { get; set; }
        public ICollection<ReturnItem> ReturnItems { get; set; }
    }

}
