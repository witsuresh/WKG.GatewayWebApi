using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.General.Core;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMCartService
    {
        Task<BookingOutput> BookAsync(SessionInfo sessionInfo, BookingInput input);
        Task<List<VoucherDetails>> GetVoucherDetailsAsync(SessionInfo sessionInfo,VoucherInput input);
        Task<CancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input);
        Task<RefundOutput> GetRefundPolicy(SessionInfo sessionInfo, CancelInput input);
        Task<RefundOutputAll> GetAllRefundPolicy(SessionInfo sessionInfo, CancelInput input);
        Task<TicketRetryOutput> TicketRetry(SessionInfo sessionInfo, TicketRetryInput input);
        Task<VoidPaymentOutput> AutoVoidPayment(SessionInfo sessionInfo, VoidPaymentInput input);
        Task<DbRefundOutput> DbCancellationCondition( SessionInfo sessionInfo, DbRefundInput input );
    }
}
