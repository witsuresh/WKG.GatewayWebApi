using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;
using WKG.TourPass.Core.Domain;

namespace WKG.TourPass
{
    public interface ITourPassService
    {
        Task<TourPassOutput<List<SuppOutput>>> TourPassBookAsync(BookingInput input, int req_cnt);
        Task<TourPassOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input);
    }
}
