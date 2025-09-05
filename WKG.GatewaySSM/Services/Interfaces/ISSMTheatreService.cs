using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;
using WKG.Theatre.Core.Domain;


namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMTheatreService
    {
        Task<AvailabilityOutput> GetAvailabilityAsync(SessionInfo sessionInfo, AvailabilityInput input);
        Task<ReserveOutput> TheatreReserveAsync(SessionInfo sessionInfo, ReserveInput input);
        Task<List<SuppOutput>> TheatreBookAsync(SessionInfo sessionInfo, BookingInput input);
        Task<CommonApiResult<List<VoucherDetails>>> GetVoucherDetailsAsync(SessionInfo sessionInfo, VoucherInput input);
        Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id);
        Task<CommonApiResult<RefundOutput>> GetRefundPolicy(SessionInfo sessionInfo, CancelInput input,string supp_map_id);
        Task<List<DeliveryDetails>> GetDeliveryType(string BasketId, string Poscd, string SSMId );
    }
}
