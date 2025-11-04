using Baltocare.dl.contexsts;
using Baltocare.dl.Models.management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Employeerepo
{
    public class Employeerepo:Genericrepo.GenenricRepo<Employee>,Iemployeerepo
    {
        private readonly baltocontexst c;

        public Employeerepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
    }
}
