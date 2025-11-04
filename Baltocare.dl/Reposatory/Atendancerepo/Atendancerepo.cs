using Baltocare.dl.contexsts;
using Baltocare.dl.Models.management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Atendancerepo
{
    public class Atendancerepo:Genericrepo.GenenricRepo<Attendance>,IattendanceRepo
    {
        private readonly baltocontexst c;

        public Atendancerepo(baltocontexst c):base(c)
        {
            this.c = c;
        }
    }
}
