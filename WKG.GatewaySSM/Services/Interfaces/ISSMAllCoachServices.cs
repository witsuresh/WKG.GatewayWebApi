using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMAllCoachServices
    {
        Task<NationalExpDtls> GetNxDetails(SessionInfo sessionInfo, NationalExpInput input);
        Task<CoachAvalRes> GetCoachAvailAsync(SessionInfo sessionInfo, CoachAvalReq input);
        Task<CoachFareOutput> GetCoachFareAsync(SessionInfo sessionInfo, FareReq input);
        Task<SuppOutput> BookCoachTicketAsync(SessionInfo sessionInfo, BookingInput input, CoachBookingDtls BookingInput, string OthSrvReqNo);
        Task<SupplierCancelOutput> CancelAndRefundAsync(SessionInfo sessionInfo, CancelInput input);
        Task<CommonApiResult<RefundOutputAll>> GetRefundPolicyAsync(SessionInfo sessionInfo, CancelInput input);
        Task<TicketRetryOutput> CoachTicketRetry(SessionInfo sessionInfo, TicketRetryInput input, string supp_map_id);

    }
}
