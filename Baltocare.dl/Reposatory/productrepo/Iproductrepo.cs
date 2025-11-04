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
    public interface Iproductrepo:IgenericRepo<Product>
    {
        public IQueryable<Product> searchbyname(string? name);

    }
}
