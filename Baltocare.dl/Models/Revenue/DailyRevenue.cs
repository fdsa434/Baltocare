using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Models.Revenue
{
    public class DailyRevenue : baseentity
    {
        public int DailyRevenueId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal TotalCostOfGoods { get; set; }
        public decimal NetProfit { get; set; }
      
    }

}
