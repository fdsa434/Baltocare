using Baltocare.dl.Models.Revenue;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.InventoryTransactionrepo
{
    public interface IInventoryTransactionrepo:IgenericRepo<InventoryTransaction>
    {
        public IQueryable<InventoryTransaction> searchbydate(DateTime? date);

    }
}
