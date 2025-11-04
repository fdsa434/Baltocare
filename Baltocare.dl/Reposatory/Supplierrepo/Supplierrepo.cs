using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Purchases;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Supplierrepo
{
    public class Supplierrepo:GenenricRepo<Supplier>, IsupplierRepo
    {
        private readonly baltocontexst c;

        public Supplierrepo(baltocontexst c):base(c)
        {
            this.c = c;
        }

        public IQueryable<Supplier> searchbyname(string? name)
        {
            return c.Suppliers.Where(p => p.Name == name);
        }
    }
}
