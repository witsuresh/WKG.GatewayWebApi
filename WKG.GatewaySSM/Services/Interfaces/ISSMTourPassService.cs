using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMTourPassService
    {
        Task<List<SuppOutput>> TourPassBookAsync(SessionInfo sessionInfo, BookingInput input, string othsno);
        Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id);
    }
}
