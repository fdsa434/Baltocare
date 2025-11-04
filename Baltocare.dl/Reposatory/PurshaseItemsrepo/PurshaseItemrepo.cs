using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Purchases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.PurshaseItemsrepo
{
    public class PurshaseItemrepo: Genericrepo.GenenricRepo<PurchaseItem>,Ipurshaeitemrepo
    {
        private readonly baltocontexst c;

        public PurshaseItemrepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
    }
}
