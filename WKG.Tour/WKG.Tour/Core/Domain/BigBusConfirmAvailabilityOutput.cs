using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class BigBusConfirmAvailabilityOutput
    {
        public List<BigBusResult> Result { get; set; }
        public List<BGC_Error> Errors { get; set; }
    }
    public class BGC_Error
    {
        public string ErrorText { get; set; }

    }

    public class BigBusResult
    {
        public string Id { get; set; }
        public string maxUnits { get; set; }
        public int Vacancies { get; set; }
        public List<BG_unitPricing> unitPricing { get; set; }
        public List<PickupPoint> PickupPoint { get; set; }
    }

    public class BG_unitPricing
    {
        public string unitId { get; set; }
        public string OldRetailPrice { get; set; }
        public string RetailPrice { get; set; }
        public string PriceChange { get; set; }
    }
}