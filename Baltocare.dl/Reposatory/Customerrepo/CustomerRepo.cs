using Baltocare.dl.contexsts;
using Baltocare.dl.Models.Revenue;
using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Customerrepo
{
    public class CustomerRepo:GenenricRepo<Customer>,IcustomerRepo
    {
        private readonly baltocontexst c;

        public CustomerRepo(baltocontexst c):base(c)
        {
            this.c = c;
        }

        public IQueryable<Customer> searchbyname(string? name)
        {
            return c.Customers.Where(p => p.Name == name);
        }

       
    }
}
