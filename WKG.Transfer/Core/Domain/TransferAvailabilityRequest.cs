using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class TransferAvailabilityRequest
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public List<SuppDtls> SuppDtls { get; set; }
        public string? UberRateType { get; set; }
        public string? Reserve { get; set; }
        public string PickupTime { get; set; }
        public string? Pax { get; set; }
        public string? Luggage { get; set; }
        public string? SmallLuggage { get; set; }
        public string? XLItems { get; set; }
        public string? Handlg { get; set; }
        public List<StopList> StopList { get; set; }
        public string? Language { get; set; }
        public string? Currency { get; set; }
    }
    public class SuppDtls
    {
        public string SuppMapId { get; set; }
        public string JourneyTyp { get; set; }
        public string ProductId { get; set; }

    }
    public class StopList
    {
        public string Order { get; set; }
        public string Address { get; set; }
        public string Postcode { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }
}