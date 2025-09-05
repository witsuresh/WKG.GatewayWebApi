using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class TransferAvailabilityResponse
    {
        public TAResult TransferAvailabilityRS { get; set; }
        public List<TAError> Errors { get; set; }
    }

    public class TAError
    {
        public string ErrorText { get; set; }
    }
    public class TAResult
    {
        public string Ssin { get; set; }
        public string ModifiedPickupTime { get; set; }
        public List<SupplierVehicles> SupplierVehicles { get; set; }
    }

    public class SupplierVehicles
    {
        public string SuppMapId { get; set; }
        public string LCurrency { get; set; }
        public string ConvRate { get; set; }
        public List<Vehicles> Vehicles { get; set; }
    }
    public class Vehicles
    {
        public string ProductId { get; set; }
        public string VehicleId { get; set; }
        public string VehicleName { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
        public string NoOfSeats { get; set; }
        public string ReserveAplcbl { get; set; }
        public string ReserveSTM { get; set; }
        public string ReserveFCTM { get; set; }
        public string FareId { get; set; }
        public string PickupEstimate { get; set; }
        public string Price { get; set; }
        public string LPrice { get; set; }
        public string JobPriceType { get; set; }
        public string FareExpAt { get; set; }
        public string FareExpInMin { get; set; }
        public string DistanceUnit { get; set; }
        public string Distance { get; set; }
        public string DurationScnds { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}