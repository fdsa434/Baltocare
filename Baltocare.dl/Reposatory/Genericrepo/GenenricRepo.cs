using Baltocare.dl.contexsts;
using Baltocare.dl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Genericrepo
{
   public class GenenricRepo<t> : IgenericRepo<t>where t:baseentity
    {
        private readonly baltocontexst c;

        public GenenricRepo(baltocontexst c)
        {
            this.c = c;
        }
        public void create(t item)
        {
            c.Set<t>().Add(item);
        }

        public void delete(int id)
        {
             var res=c.Set<t>().Find(id);
            if (res != null)
                c.Set<t>().Remove(res);
           
        }

        public IQueryable<t> getall()
        {
           return c.Set<t>();
        }

        public t getallbyid(int id)
        {
            return c.Set<t>().Find(id);
        }

      

        public void update(t item)
        {
            c.Set<t>().Update(item);
        }
    }
}
