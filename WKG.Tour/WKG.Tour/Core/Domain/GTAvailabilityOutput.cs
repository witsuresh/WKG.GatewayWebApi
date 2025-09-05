using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class GTAvailabilityOutput
    {
        public List<GTResult> Result { get; set; }
        public List<GT_Error> Errors { get; set; }
    }
   
    public class GTResult
    {
        public string Id { get; set; }
        public string MaxUnits { get; set; }
        public string TimeCaption { get; set; }
        public string TimeStart { get; set; }
        public string TimeEnd { get; set; }
        public int? Vacancies { get; set; }
        public string MeetingPoint { get; set; }
       
        public List<UnitPricing> UnitPricing { get; set; }
        public bool PickupPointReq { get; set; }
        public List<PickupPoint> PickupPoint { get; set; }
    }

    public class UnitPricing
    {
        public string UnitId { get; set; }
        public string RetailPrice { get; set; }
    }

    public class PickupPoint
    {
        public string Id { get; set; }
        public string Name { get; set; }       
        public string Address { get; set; }   
        public string Latitude { get; set; }   
        public string Longitude { get; set; } 
        public string PickupFrom { get; set; }
        public  string PickupTo { get; set; }
    }
    public class GT_Error
    {
        public string ErrorText { get; set; }
    }

public class GTAvailabilityApi
    {
        public string id { get; set; }
        public string localDateTimeStart { get; set; }
        public string localDateTimeEnd { get; set; }
        public bool allDay { get; set; }
        public bool available { get; set; }
        public string status { get; set; }
        public int? vacancies { get; set; }
        public int? capacity { get; set; }
        public int  paxCount { get; set; }
        public int? maxUnits { get; set; }
        public int? maxPaxCount { get; set; }
        public string utcCutoffAt { get; set; }
        public List<OpeningHour> openingHours { get; set; } = new List<OpeningHour>();
        public string meetingPoint { get; set; }
        public string? meetingPointCoordinates { get; set; }
        public string? meetingPointLatitude { get; set; }
        public string ?meetingPointLongitude { get; set; }
        public string? meetingLocalDateTime { get; set; }
        public string? tourGroup { get; set; }
        public Fare? fare { get; set; }
        public List<string> notices { get; set; } = new List<string>();
        public List<UnitPricingoutput> unitPricing { get; set; } = new List<UnitPricingoutput>();
        public List<GToffers> offers { get; set; } = new List<GToffers>();
        public string? offerCode { get; set; }
        public string ?offerTitle { get; set; }
        public GToffers offer { get; set; }
        public Pricing pricing { get; set; }
        public bool pickupAvailable { get; set; }
        public bool pickupRequired { get; set; }
        public List<GTPickupPoint> pickupPoints { get; set; } = new List<GTPickupPoint>();
    }

    public class GToffers
    {
        public string title { get; set; }
        public string label { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string netDiscount { get; set; }
        public restrictions restrictions { get; set; }
        public bool usable { get; set; }
        public string unusableReason { get; set; }
    }

    public class GTrestrictions
    {
        public int? minUnits { get; set; }
        public int? maxUnits { get; set; }
        public int? minTotal { get; set; }
        public int? maxTotal { get; set; }
        public List<string> unitIds { get; set; }
    }

    public class GTPickupPoint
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


    public class OpeningHour
    {
        public string from { get; set; }
        public string to { get; set; }
        public string frequency { get; set; }
        public string frequencyAmount { get; set; }
        public string frequencyUnit { get; set; }
    }

    public class Fare
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
    }

    public class UnitPricingoutput
    {
        public string unitId { get; set; }
        public string unitType { get; set; }
        public int original { get; set; }
        public int retail { get; set; }
        public int net { get; set; }
        public string currency { get; set; }
        public int currencyPrecision { get; set; }
        public List<string> includedTaxes { get; set; } = new List<string>();
        public OfferDiscount offerDiscount { get; set; }
    }

    public class OfferDiscount
    {
        public int retail { get; set; }
        public int net { get; set; }
        public List<string> includedTaxes { get; set; } = new List<string>();
    }

    public class Pricing
    {
        public int original { get; set; }
        public int retail { get; set; }
        public int net { get; set; }
        public List<string> includedTaxes { get; set; } = new List<string>();
        public OfferDiscount offerDiscount { get; set; }
        public string currency { get; set; }
        public int currencyPrecision { get; set; }
    }


}
