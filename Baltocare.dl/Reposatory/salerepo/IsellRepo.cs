using Baltocare.dl.Models.Sales;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.sell
{
    public interface IsellRepo:IgenericRepo<Sale>
    {
        public IQueryable<Sale> searchbydate(DateOnly? date);

    }
}
