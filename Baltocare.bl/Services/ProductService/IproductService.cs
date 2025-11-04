using Baltocare.bl.DTOS.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Services.ProductService
{
    public interface IproductService
    {
        public IEnumerable<GeatallproductsDto> GetallProductService();

        public GetallproductbyidDto GetallProductServicebyid(int id);
        public int Addproductservice(ADDproductDto prod);
        public int Uupdateproductservice(ADDproductDto prod);
        public int Deleteproductservice(int id);
        public IEnumerable<GeatallproductsDto> GetallproductUnderRangeservice();





    }
}
