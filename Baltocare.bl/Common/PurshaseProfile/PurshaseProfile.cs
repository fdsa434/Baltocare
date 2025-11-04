using AutoMapper;
using Baltocare.bl.DTOS.ProductDtos;
using Baltocare.bl.DTOS.PurshasesDtos.Adddto;
using Baltocare.bl.DTOS.PurshasesDtos.GetDto;
using Baltocare.bl.DTOS.PurshasesDtos.updateDto;
using Baltocare.dl.Models.inventory;
using Baltocare.dl.Models.Purchases;
using Baltocare.dl.Reposatory.PurshaseItemsrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Common.PurshaseProfile
{
    public class PurshaseProfile:Profile
    {
        public PurshaseProfile()
        {
            // Mapping بين Purchase <-> DTO
            CreateMap<Purchase, GetPurchaseItemsbyidDto>()
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
                .ForMember(dest => dest.PurchaseItems, opt => opt.MapFrom(src => src.PurchaseItems))
                .ReverseMap();

            CreateMap<PurchaseItem, GetPurchaseItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.LineTotal, opt => opt.MapFrom(src => src.Quantity * src.UnitCost))
                .ReverseMap();

            CreateMap<AddPurchaseDto, Purchase>()
           
              .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src =>
                  src.PurchaseItems.Sum(i => i.Quantity * i.CostPrice))) // المجموع الكلي من البنود
              .ReverseMap();

            CreateMap<AddPurchaseItemDto, PurchaseItem>()
                .ForMember(dest => dest.UnitCost, opt => opt.MapFrom(src => src.CostPrice)) // السعر الفعلي للشراء
                .ForMember(dest => dest.peoplePrice, opt => opt.MapFrom(src => src.peoplePrice)) // سعر الجمهور
                
                .ReverseMap();

            CreateMap<EditPurchaseDto, Purchase>()
             .ForMember(dest => dest.Supplier, opt => opt.Ignore())
             .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src =>
                 src.PurchaseItems.Sum(i => i.Quantity * i.CostPrice))) // المجموع الكلي من البنود
             .ReverseMap();

            
            CreateMap<EditPurchaseItemDto, PurchaseItem>()
                .ForMember(dest => dest.UnitCost, opt => opt.MapFrom(src => src.CostPrice)) // السعر الفعلي للشراء
                .ForMember(dest => dest.peoplePrice, opt => opt.MapFrom(src => src.peoplePrice)) // سعر الجمهور
             
                .ReverseMap();
        }
    }
}
