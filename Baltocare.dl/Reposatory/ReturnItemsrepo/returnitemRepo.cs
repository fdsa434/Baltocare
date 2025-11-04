using Baltocare.dl.contexsts;
using Baltocare.dl.Models.inventory;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.ReturnItemsrepo
{
    public class returnitemRepo:GenenricRepo<ReturnItem>, IreturnitemRepo
    {
        private readonly baltocontexst c;

        public returnitemRepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
    }
}
