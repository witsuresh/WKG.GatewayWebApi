using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMTourService
    {
        Task<AvailabilityOutput> GetAvailabilityAsync(SessionInfo sessionInfo, AvailabilityInput input);
        Task<BigBusAvailabilityOutput> GetBigBusAvailabilityAsync(SessionInfo sessionInfo, BigBusAvailabilityInput input);
        Task<TUIOtherServiceOutput> GetTuiPickupAsync(SessionInfo sessionInfo, TUIOtherServiceInput input);
        Task<ReserveOutput> TourReserveAsync(SessionInfo sessionInfo, ReserveInput input);
        Task<BigBusConfirmAvailabilityOutput> GetConfirmAvailabilityAsync(SessionInfo sessionInfo, BigBusConfirmAvailabilityInput input);
        Task<string> SetTUIAccessToken(SessionInfo sessionInfo, string SuppMapId, string Poscd);
        Task<BigBusReserveOutput> BigBusTourReserveAsync(SessionInfo sessionInfo, BigBusReserveInput input);
        //Task<BookingOutput> TUITourBookAsync(SessionInfo sessionInfo, BookingInput input);
        //Task<BookingOutput> BigBusTourBookAsync(SessionInfo sessionInfo, BookingInput input);
        Task<List<SuppOutput>> TourBookAsync(SessionInfo sessionInfo, BookingInput input,string Sale_ref);
        Task<CommonApiResult<List<VoucherDetails>>> GetVoucherDetailsAsync(SessionInfo sessionInfo, VoucherInput input);
        Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input,string  supp_map_id);
        Task<CommonApiResult<RefundOutput>> GetRefundPolicy(SessionInfo sessionInfo, CancelInput input,string supp_map_id);
        Task<TUIAvailabilityDatesOutput> TUIAvailabilityDates(SessionInfo sessionInfo, TUIAvailabilityDatesInput input);
        Task<TUICancellationPolicyOutput> TUICancellationPolicy(SessionInfo sessionInfo, TUICancellationPolicyInput input);
        Task<ExtraParticipantInfoOutput> TUIExtraParticipantInfo(SessionInfo sessionInfo, ExtraParticipantInfoInput input);
        Task<GTAvailabilityOutput> GetGTAvailabilityAsync(SessionInfo sessionInfo, GTAvailabilityInput input);
        Task<GTAvailabilityDatesOutput> GTAvailabilityDatesAsync(SessionInfo sessionInfo, GTAvailabilityDatesInput input);
        Task<TBAvailabilityOutput> GetTBAvailabilityAsync(SessionInfo sessionInfo, TBAvailabilityInput input);
        Task<TBAvailabilityDatesOutput> TBAvailabilityDatesAsync(SessionInfo sessionInfo, TBAvailabilityDatesInput input);
        Task<GTReserveOutput> GTTourReserveAsync( SessionInfo sessionInfo, GTReserveInput input );
        Task<TBReserveOutput> TBTourReserveAsync( SessionInfo sessionInfo, TBReserveInput input );

    }
}
