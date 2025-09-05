using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Coach.Core.Domain;
using WKG.General.Core.Domain;

namespace WKG.Coach.Core
{
    public interface INationalExpServiceOthers
    {
        Task<CoachOutput<NXAvalApiResponse>> FindAvailabilityAsync(CoachAvalReq input, Dictionary<string, string> passList, string DbAllLog);
        Task<CoachOutput<NXFareAPIResponse>> FindFareAsync(FareReq input, Dictionary<string, string> passList, string DbAllLog);
        Task<CoachOutput<NXAPIBookingResponse>> BookNXAsync(CoachBookingDtls input, Dictionary<string, object> apiInput, string enableDbLog);
        Task<CoachOutput<NXCancelOutput>> CancelBookingNXAsync(CoachBookingDtls input, string ticketNumber);
        Task<CoachOutput<NXCancelAndRefundOutput>> CancelAndRefundNXAsync(string ticketNumber, string refundAmtInPence, string ticketHash);
        Task<CoachOutput<NXTicketResponse>> GetTravelTicketNXAsync(string ticketNumber);
    }
}
