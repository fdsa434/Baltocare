using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Revenue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.InventoryTransactionrepo
{
    public class InventoryTransactionrepo:Genericrepo.GenenricRepo<InventoryTransaction>, IInventoryTransactionrepo
    {
        private readonly baltocontexst c;

        public InventoryTransactionrepo(baltocontexst c):base(c)
        {
            this.c = c;
     
        }
        public IQueryable<InventoryTransaction> searchbydate(DateTime? date)
        {
            return c.InventoryTransactions.Where(p => p.DateTime == date);

        }

    }
}
