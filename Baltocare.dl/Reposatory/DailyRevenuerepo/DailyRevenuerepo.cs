using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Revenue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Baltocare.dl.Reposatory.DailyRevenuerepo
{
    public class DailyRevenuerepo:Genericrepo.GenenricRepo<DailyRevenue>,IDailyRevenuerepo
    {
        private readonly baltocontexst c;

        public DailyRevenuerepo(baltocontexst c):base (c)
        {
            this.c = c;
        }

        public IQueryable<DailyRevenue> searchbydate(DateTime? date)
        {
            return c.DailyRevenues.Where(p => p.Date == date);
        }

      
    }
}
