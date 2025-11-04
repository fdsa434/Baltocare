using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.SalesItems
{
    public class Saleitemsrepo: GenenricRepo<SalesItem>,Isaleitemsrepo
    {
        private readonly baltocontexst c;

        public Saleitemsrepo(baltocontexst c):base(c)
        {
            this.c = c;
        }

        public IQueryable<SalesItem> searchbyname(string? name)
        {
            return c.SalesItems.Where(p => p.Product.Name == name);
        }

       
    }
}
