using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;

namespace WKG.Tour.Core
{
    public interface IGTServiceOthers
    {
        //Task<TourOutput<TourAvailabilityOutput>> GetAvailabilityAsync(TourAvailabilityInput input);

        Task<TourOutput<GTAvailabilityDatesOutput>> GTTourAvailabilityDates(GTAvailabilityDatesInput input);

        Task<TourOutput<List<VoucherDetails>>> GetVoucherDetailsAsync( VoucherInput input );
    }
}
