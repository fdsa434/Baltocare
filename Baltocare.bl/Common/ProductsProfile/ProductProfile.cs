using AutoMapper;
using Baltocare.bl.DTOS.ProductDtos;
using Baltocare.dl.Models.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Common.ProductsProfile
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<GetallproductbyidDto, Product>().ReverseMap();
            CreateMap<GeatallproductsDto, Product>().ReverseMap();
            CreateMap<UpdateProductDto, Product>().ReverseMap();
            CreateMap<ADDproductDto, Product>().ReverseMap();
        }
    }
}
