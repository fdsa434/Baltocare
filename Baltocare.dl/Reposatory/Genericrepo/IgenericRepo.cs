using Baltocare.dl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Reposatory.Genericrepo
{
    public interface IgenericRepo<t>where t:baseentity
    {
        public IQueryable<t> getall();
     


        public t getallbyid(int id);
        public void update(t item);
        public void create(t item);
        public void delete(int id);
    }
}
