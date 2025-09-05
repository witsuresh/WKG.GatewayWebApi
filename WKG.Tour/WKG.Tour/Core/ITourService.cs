using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;

namespace WKG.Tour.Core
{
    public interface ITourService
    {
        Task<TourOutput<TourAvailabilityOutput>> GetAvailabilityAsync(TourAvailabilityInput input);
        Task<TourOutput<TourReserveOutput>> TourReserveAsync(TourReserveInput input);
        Task<TourOutput<List<SuppOutput>>> TourBookAsync(BookingInput input,int req_cnt);
        Task<TourOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input);
        Task<TourOutput<RefundOutput>> GetRefundPolicy(CancelInput input);
    }
}
