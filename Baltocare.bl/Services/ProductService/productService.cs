using AutoMapper;
using Baltocare.bl.DTOS.ProductDtos;
using Baltocare.dl.Models.inventory;
using Baltocare.dl.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Services.ProductService
{
    public class productService : IproductService
    {
        private readonly IUOW uow;
        private readonly IMapper mapper;

        public productService(IUOW uow,IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        public int Addproductservice(ADDproductDto prod)
        {
            if (uow.productrepo.getall().Any(p => p.Name == prod.Name))
                throw new Exception("Product already exists");
            else
            {
                uow.productrepo.create(mapper.Map<Product>(prod));
            }
                
            return uow.cmoplete();
        }

        public int Deleteproductservice(int id)
        {
            uow.productrepo.delete(id);
            return uow.cmoplete();
        }

        public IEnumerable<GeatallproductsDto> GetallProductService()
        {
           return mapper.Map <IEnumerable<GeatallproductsDto>> (uow.productrepo.getall());
        }

        public GetallproductbyidDto GetallProductServicebyid(int id)
        {
            return mapper.Map<GetallproductbyidDto>(uow.productrepo.getallbyid(id));
        }

    

        public IEnumerable<GeatallproductsDto> GetallproductUnderRangeservice()
        {
            return mapper.Map<IEnumerable<GeatallproductsDto>>(uow.productrepo.getall().Where(p=>p.QuantityOnHand<p.QuantityYouNeedtowarn).ToList());
        }

        public int Uupdateproductservice(ADDproductDto prod)
        {
            uow.productrepo.update(mapper.Map<Product>(prod));
            return uow.cmoplete();
        }
    }
}
