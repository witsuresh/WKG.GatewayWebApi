using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;

namespace WKG.Tour.Core
{
    public interface ITUIServiceOthers
    {
        Task<TourOutput<TUIOtherServiceOutput>> GetTuiPickupAsync(TUIOtherServiceInput input);
        Task<string> SetTUIAccessToken(string SuppMapId,string Poscd);
        Task<TourOutput<List<VoucherDetails>>> GetVoucherDetailsAsync(VoucherInput input);
        Task<TourOutput<TUIAvailabilityDatesOutput>> TUIAvailabilityDates(TUIAvailabilityDatesInput input);
        Task<TourOutput<TUICancellationPolicyOutput>> TUICancellationPolicy(TUICancellationPolicyInput input);
        Task<TourOutput<ExtraParticipantInfo>> TUIExtraParticipantInfo(ExtraParticipantInfoInput input);
    }
}
