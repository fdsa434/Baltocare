using Baltocare.dl.Models.Revenue;
using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Genericrepo
{
    public interface IcustomerRepo: IgenericRepo<Customer>
    {
        public IQueryable<Customer> searchbyname(string? name);


    }
}
