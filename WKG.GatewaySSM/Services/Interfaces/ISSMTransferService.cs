using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;
using WKG.Transfer.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMTransferService
    {
        Task<TransferAvailabilityResponse> TransferAvailabilityAsync(SessionInfo sessionInfo, TransferAvailabilityRequest input);
        Task<UberPickupOutput> GetUberPickupAsync(SessionInfo sessionInfo, UberPickupInput input);
        Task<string> SetUberAccessToken(SessionInfo sessionInfo, string SuppMapId, string Poscd,string SSMId );
        Task<List<SuppOutput>> TransferBookAsync(SessionInfo sessionInfo, BookingInput input,string Sale_ref,string OthSrvRqstNo, int req_count);
        Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id);
        Task<MajentaRefreshOutput> FetchStatusMajenta(SessionInfo sessionInfo, MajentaRefreshInput input);
        Task<UberRefreshOutput> FetchStatusUber( SessionInfo sessionInfo, UberRefreshInput input, int retryCount=0);
    }
}
