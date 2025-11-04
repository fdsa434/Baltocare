using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.SalesItems
{
    public interface Isaleitemsrepo : IgenericRepo<SalesItem>
    {

        public IQueryable<SalesItem> searchbyname(string? name);

    }
}
