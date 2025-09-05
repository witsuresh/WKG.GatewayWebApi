using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TBAvailabilityOutput
    {
        public List<TBResult> Result { get; set; }
        public List<TB_Error> Errors { get; set; }
    }
    public class TBResult
    {
        public string Id { get; set; }
        public string MaxUnits { get; set; }
        public string TimeCaption { get; set; }
        public string TimeStart { get; set; }
        public string TimeEnd { get; set; }
        public int? Vacancies { get; set; }
        public string MeetingPoint { get; set; }

        public List<TBUnitPricing> UnitPricing { get; set; }
        public bool PickupPointReq { get; set; }
        public List<TBPickupPoint> PickupPoint { get; set; }
    }

    public class TBUnitPricing
    {
        public string UnitId { get; set; }
        public string RetailPrice { get; set; }
    }

    public class TBPickupPoint
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string PickupFrom { get; set; }
        public string PickupTo { get; set; }
    }
    public class TB_Error
    {
        public string ErrorText { get; set; }
    }

    public class TBAvailabilityApi
    {
        public string id { get; set; }
        public string localDateTimeStart { get; set; }
        public string localDateTimeEnd { get; set; }
        public bool allDay { get; set; }
        public bool available { get; set; }
        public string status { get; set; }
        public int? vacancies { get; set; }
        public int? capacity { get; set; }
        public int paxCount { get; set; }
        public int? maxUnits { get; set; }
        public int? maxPaxCount { get; set; }
        public string utcCutoffAt { get; set; }
        public List<TBOpeningHourOutput> openingHours { get; set; } = new List<TBOpeningHourOutput>();
        public string meetingPoint { get; set; }
        public string? meetingPointCoordinates { get; set; }
        public string? meetingPointLatitude { get; set; }
        public string? meetingPointLongitude { get; set; }
        public string? meetingLocalDateTime { get; set; }
        public string? tourGroup { get; set; }
        public TBFare? fare { get; set; }
        public List<string> notices { get; set; } = new List<string>();
        public List<TBUnitPricingoutput> unitPricing { get; set; } = new List<TBUnitPricingoutput>();
        public List<TBoffers> offers { get; set; } = new List<TBoffers>();
        public string? offerCode { get; set; }
        public string? offerTitle { get; set; }
        public TBoffers offer { get; set; }
        public TBPricing pricing { get; set; }
        public bool pickupAvailable { get; set; }
        public bool pickupRequired { get; set; }
        public List<TBPickupPointOutput> pickupPoints { get; set; } = new List<TBPickupPointOutput>();
    }

    public class TBoffers
    {
        public string title { get; set; }
        public string label { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string netDiscount { get; set; }
        public TBrestrictions restrictions { get; set; }
        public bool usable { get; set; }
        public string unusableReason { get; set; }
    }

    public class TBrestrictions
    {
        public int? minUnits { get; set; }
        public int? maxUnits { get; set; }
        public int? minTotal { get; set; }
        public int? maxTotal { get; set; }
        public List<string> unitIds { get; set; }
    }

    public class TBPickupPointOutput
    {
        public string id { get; set; }
        public string name { get; set; }
        public string directions { get; set; }
        public string address { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public string localDateTime { get; set; }
        public string localDateTimeTo { get; set; }
        public string googlePlaceId { get; set; }
        public string street { get; set; }
        public string postalCode { get; set; }
        public string locality { get; set; }
        public string region { get; set; }
        public string state { get; set; }
        public string country { get; set; }
    }


    public class TBOpeningHourOutput
    {
        public string from { get; set; }
        public string to { get; set; }
        public string frequency { get; set; }
        public string frequencyAmount { get; set; }
        public string frequencyUnit { get; set; }
    }

    public class TBFare
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
    }

    public class TBUnitPricingoutput
    {
        public string unitId { get; set; }
        public string unitType { get; set; }
        public int original { get; set; }
        public int retail { get; set; }
        public int net { get; set; }
        public string currency { get; set; }
        public int currencyPrecision { get; set; }
        public List<string> includedTaxes { get; set; } = new List<string>();
        public TBOfferDiscount offerDiscount { get; set; }
    }

    public class TBOfferDiscount
    {
        public int retail { get; set; }
        public int net { get; set; }
        public List<string> includedTaxes { get; set; } = new List<string>();
    }

    public class TBPricing
    {
        public int original { get; set; }
        public int retail { get; set; }
        public int net { get; set; }
        public List<string> includedTaxes { get; set; } = new List<string>();
        public TBOfferDiscount offerDiscount { get; set; }
        public string currency { get; set; }
        public int currencyPrecision { get; set; }
    }

}
