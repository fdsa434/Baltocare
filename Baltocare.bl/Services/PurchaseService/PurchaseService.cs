using AutoMapper;
using Baltocare.bl.DTOS.ProductDtos;
using Baltocare.bl.DTOS.PurshasesDtos;
using Baltocare.bl.DTOS.PurshasesDtos.Adddto;
using Baltocare.bl.DTOS.PurshasesDtos.GetDto;
using Baltocare.bl.DTOS.PurshasesDtos.updateDto;
using Baltocare.dl.Models.Purchases;
using Baltocare.dl.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Services.PurchaseService
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IUOW uow;
        private readonly IMapper mapper;

        public PurchaseService(IUOW uow,IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        public int AddPurchaseService(AddPurchaseDto dto)
        {
            var supplier = uow.supplierrepo.getallbyid(dto.SupplierId);
            dto.SupplierId = supplier.SupplierId;
            dto.SupplierName = supplier.Name;
            var purchase = mapper.Map<Purchase>(dto);

            dto.TotalAmount = dto.PurchaseItems.Sum(i => i.CostPrice * i.Quantity);

            uow.purshaserepo.create(mapper.Map<Purchase>(dto));

            foreach (var item in purchase.PurchaseItems)
            {
                var product = uow.productrepo.getallbyid(item.ProductId.Value);
                if (product != null)
                {
                    product.QuantityOnHand += item.Quantity;
                    uow.productrepo.update(product);
                }
            }
            return uow.cmoplete();
        }

        public int deletePurchaseService(int? id)
        {
            uow.purshaserepo.delete(id.Value);
            return uow.cmoplete();
        }

        public GetPurchaseItemsbyidDto GetAllPurchasesitemdetailsService(int id)
        {
            var purchase = uow.purshaserepo.getallbyid(id);
            if (purchase == null)
                return null;

            return mapper.Map<GetPurchaseItemsbyidDto>(purchase);
        }

        public IEnumerable<GetallPurshasesDto> GetAllPurchasesService()
        {

            return mapper.Map<IEnumerable<GetallPurshasesDto>>(uow.purshaserepo.getall());
        }

        public int UpdatePurchaseService(EditPurchaseDto dto)
        {

            var supplier = uow.supplierrepo.getallbyid(dto.SupplierId);
            if (supplier == null)
                throw new Exception("Supplier not found");

            dto.SupplierId = supplier.SupplierId;
            dto.SupplierName = supplier.Name;

            var purchase = mapper.Map<Purchase>(dto);
            purchase.PurchaseId = dto.PurchaseId;
            purchase.TotalAmount = dto.PurchaseItems.Sum(i => i.CostPrice * i.Quantity);

            var oldPurchase = uow.purshaserepo.getallbyid(dto.PurchaseId);

            foreach (var item in purchase.PurchaseItems)
            {
                if (item.ProductId.HasValue)
                {
                    var product = uow.productrepo.getallbyid(item.ProductId.Value);
                    if (product != null)
                    {
                        var oldItem = oldPurchase.PurchaseItems.FirstOrDefault(i => i.ProductId == item.ProductId);

                        decimal oldQty = oldItem?.Quantity ?? 0;
                        decimal newQty = item.Quantity;
                        decimal difference = newQty - oldQty;

                        product.QuantityOnHand += difference; 
                        uow.productrepo.update(product);
                    }
                }
            }

            uow.purshaserepo.update(purchase);

            return uow.cmoplete();
        }
    }
}
