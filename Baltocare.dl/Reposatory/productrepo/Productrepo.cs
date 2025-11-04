using Baltocare.dl.contexsts;
using Baltocare.dl.Models.inventory;
using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.product
{
    public class Productrepo:GenenricRepo<Product>, Iproductrepo
    {
        private readonly baltocontexst c;

        public Productrepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
        public IQueryable<Product> searchbyname(string? name)
        {
           return c.Products.Where(p => p.Name == name);
        }
    }
}
