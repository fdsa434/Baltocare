using Baltocare.dl.Models.Purchases;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Supplierrepo
{
    public interface IsupplierRepo:IgenericRepo<Supplier>
    {
        public IQueryable<Supplier> searchbyname(string? name);
    }
}
