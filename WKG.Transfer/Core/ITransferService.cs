using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Transfer.Core.Domain;

namespace WKG.Transfer.Core
{
    public interface ITransferService
    {
        Task<TransferOutput<TransferAvailabilityResponse>> GetAvailabilityAsync(TransferAvailabilityRequest input);
        Task<TransferOutput<List<SuppOutput>>> TransferBookAsync(BookingInput input,int cnt);
        Task<TransferOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input);
    }
}
