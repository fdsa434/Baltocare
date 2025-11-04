using AutoMapper;
using Baltocare.bl.DTOS.PurshasesDtos.Adddto;
using Baltocare.bl.DTOS.PurshasesDtos.updateDto;
using Baltocare.bl.DTOS.SalesDtos.AddDtos;
using Baltocare.bl.DTOS.SalesDtos.GetDtos;
using Baltocare.dl.Models.Purchases;
using Baltocare.dl.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Common.SalesProfile
{
    public class SalesProfile:Profile
    {
        public SalesProfile()
        {
            CreateMap<Sale, GetallsalesDto>().ForMember(des => des.CustomerName, src => src.MapFrom(p => p.Customer.Name)).ReverseMap();
            CreateMap<SalesItem, GetsellsitemsdetailsDto>().ForMember(des => des.ProductName, src => src.MapFrom(p => p.Product.Name)).ReverseMap();
            CreateMap<Sale, GetSellsItemsDtobyId>().ForMember(des => des.CustomerName, src => src.MapFrom(p => p.Customer.Name)).ReverseMap();
           

        


        }
    }
}
