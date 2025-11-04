using Baltocare.dl.contexsts;
using Baltocare.dl.Models.inventory;
using Baltocare.dl.Reposatory.Genericrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.reterns
{
    public class returnrepo:GenenricRepo<Return>,IreturnRepo
    {
        private readonly baltocontexst c;

        public returnrepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
    }
}
