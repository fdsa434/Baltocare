using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Purchases;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Purshasrepo
{
    public class PurshaseRepo: GenenricRepo<Purchase>,IpurshaseRepo
    {
        private readonly baltocontexst c;

        public PurshaseRepo(baltocontexst c):base(c)
        {
            this.c = c;
        }

        public IQueryable<Purchase> searchbydate(DateTime? date)
        {
            return c.Purchases.Where(p => p.Date == date);
        }
    }
}
