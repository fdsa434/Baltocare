using Baltocare.bl.DTOS.PurshasesDtos.GetDto;
using Baltocare.bl.DTOS.PurshasesDtos.updateDto;
using Baltocare.bl.DTOS.PurshasesDtos.Adddto;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.bl.Services.PurchaseService
{
    public interface IPurchaseService
    {
        public IEnumerable<GetallPurshasesDto> GetAllPurchasesService();
        public GetPurchaseItemsbyidDto GetAllPurchasesitemdetailsService(int id);

        public int AddPurchaseService(AddPurchaseDto dto);
        public int UpdatePurchaseService(EditPurchaseDto dto);

        public int deletePurchaseService(int? id);
    }
}
