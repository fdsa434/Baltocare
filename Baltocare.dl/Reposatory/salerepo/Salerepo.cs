using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.sell
{
    public class Salerepo: GenenricRepo<Sale>,IsellRepo
    {
        private readonly baltocontexst c;

        public Salerepo(baltocontexst c):base(c)
        {
            this.c = c;
        }

        public IQueryable<Sale> searchbydate(DateOnly? date)
        {
            return c.Sales.Where(p => p.DateTime == date);
        }
    }
}
