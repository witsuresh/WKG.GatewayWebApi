using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class GTAvailability
    {
        public List<GTAAvaiRes> BigBusAvaiRes { get; set; }
    }

    public class GTAAvaiRes
    {
        public string id { get; set; }
        public string localDateTimeStart { get; set; }
        public string localDateTimeEnd { get; set; }
        public bool allDay { get; set; }
        public bool available { get; set; }
        public string status { get; set; }
        public string vacancies { get; set; }
        public string capacity { get; set; }
        public int? paxCount { get; set; }
        public int? maxUnits { get; set; }
        public int? maxPaxCount { get; set; }
        public string utcCutoffAt { get; set; }
        public List<GTAopeningHours> openingHours { get; set; }
        public string meetingPoint { get; set; }
        public string meetingPointCoordinates { get; set; }
        public string meetingPointLatitude { get; set; }
        public string meetingPointLongitude { get; set; }
        public string meetingLocalDateTime { get; set; }
        public string tourGroup { get; set; }
        public List<GTAnotices> notices { get; set; }
        public List<GTA_unitPricing_> unitPricing { get; set; }
        public GTA_Pricing_ _Pricing_ { get; set; }
        public List<GTAoffers> offers { get; set; }
        public string offerCode { get; set; }
        public string offerTitle { get; set; }
        public GTAoffers offer { get; set; }
        public bool pickupAvailable { get; set; }
        public bool pickupRequired { get; set; }
        //public List<string> pickupPoints { get; set; }
    }

    public class GTAopeningHours
    {
        public string from { get; set; }
        public string to { get; set; }
        public string frequency { get; set; }
        public string frequencyAmount { get; set; }
        public string frequencyUnit { get; set; }
    }

    public class GTAnotices
    {
        public string id { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
        public string coverImageUrl { get; set; }
    }

    public class GTA_unitPricing_
    {
        public string unitId { get; set; }
        public int original { get; set; }
        public int retail { get; set; }
        public int net { get; set; }
        public string currency { get; set; }
        public int currencyPrecision { get; set; }
        public List<GTincludedTaxes> includedTaxes { get; set; }
        public GTAofferDiscount offerDiscount { get; set; }
    }
    
    public class GTA_Pricing_
    {
        public int original { get; set; }
        public int retail { get; set; }
        public int net { get; set; }
        public List<string> includedTaxes { get; set; }
        public GTAofferDiscount offerDiscount { get; set; }
        public string currency { get; set; }
        public int currencyPrecision { get; set; }
    }

    public class GTAofferDiscount
    {
        public string retail { get; set; }
        public string net { get; set; }
        public List<GToincludedTaxes> includedTaxes { get; set; }
    }

    public class GTAoffers
    {
        public string title { get; set; }
        public string label { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string netDiscount { get; set; }
        public GTArestrictions restrictions { get; set; }
        public bool usable { get; set; }
        public string unusableReason { get; set; }
    }

    public class GTArestrictions
    {
        public int? minUnits { get; set; }
        public int? maxUnits { get; set; }
        public int? minTotal { get; set; }
        public int? maxTotal { get; set; }
        public List<string> unitIds { get; set; }
    }
}
