using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Theatre.Core.Domain;

namespace WKG.Theatre.Core
{
    public interface ITheatreService
    {
        Task<TheatreOutput<AvailabilityOutput>> GetAvailabilityAsync(AvailabilityInput input, DateTime start_dt);
        Task<TheatreOutput<ReserveOutput>> TheatreReserveAsync(ReserveInput input);
        Task<TheatreOutput<List<SuppOutput>>> TheatreBookAsync(BookingInput input, int req_cnt);
        Task<TheatreOutput<List<VoucherDetails>>> GetVoucherDetailsAsync(VoucherInput input);
        Task<TheatreOutput<DeliverTypeResponse>> GetDeliveryType(string BasketId);
    }
}
