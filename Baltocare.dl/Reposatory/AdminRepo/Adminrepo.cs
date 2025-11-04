using Baltocare.dl.contexsts;
using Baltocare.dl.Models.management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.AdminRepo
{
    public class Adminrepo:Genericrepo.GenenricRepo<Admin>,Iadminrepo
    {
        private readonly baltocontexst c;

        public Adminrepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
    }
}
