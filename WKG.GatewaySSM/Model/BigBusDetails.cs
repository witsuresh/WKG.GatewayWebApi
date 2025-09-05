using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{

    public class BigBus
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public string locale { get; set; }
        public string timeZone { get; set; }
        public bool allowFreesale { get; set; }
        public int freesaleDurationAmount { get; set; }
        public string freesaleDurationUnit { get; set; }
        public bool instantConfirmation { get; set; }
        public bool instantDelivery { get; set; }
        public bool availabilityRequired { get; set; }
        public string availabilityType { get; set; }
        public List<string> deliveryFormats { get; set; }
        public List<string> deliveryMethods { get; set; }
        public List<string> settlementMethods { get; set; }
        public string redemptionMethod { get; set; }
        public List<options> options { get; set; }
        public string title { get; set; }
        public string country { get; set; }
        public string location { get; set; }
        public string subtitle { get; set; }
        public bool pointToPoint { get; set; }
        public string shortDescription { get; set; }
        public string description { get; set; }
        public List<string> highlights { get; set; }
        public string alert { get; set; }
        public List<string> inclusions { get; set; }
        public List<string> exclusions { get; set; }
        public string bookingTerms { get; set; }
        public string privacyTerms { get; set; }
        public string redemptionInstructions { get; set; }
        public string cancellationPolicy { get; set; }
        public destination destination { get; set; }
        public List<BG_categories> categories { get; set; }
        public List<faqs> faqs { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
        public string videoUrl { get; set; }
        public List<galleryImages> galleryImages { get; set; }
        public List<galleryImages> bannerImages { get; set; }
        public string defaultCurrency { get; set; }
        public List<string> availableCurrencies { get; set; }
        public bool includeTax { get; set; }
        public string pricingPer { get; set; }
    }

    public class BG_categories
    {
        public string id { get; set; }
        public bool @default { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
    }

    public class options
    {
        public string id { get; set; }
        public bool @default { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public List<string> availabilityLocalStartTimes { get; set; }
        public string cancellationCutoff { get; set; }
        public int cancellationCutoffAmount { get; set; }
        public string cancellationCutoffUnit { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public restrictions restrictions { get; set; }
        public List<units> units { get; set; }
        public string title { get; set; }
        public string subtitle { get; set; }
        public string language { get; set; }
        public string shortDescription { get; set; }
        public string duration { get; set; }
        public float? durationAmount { get; set; }
        public string durationUnit { get; set; }
        public string coverImageUrl { get; set; }
        public List<itinerary> itinerary { get; set; }
        public string fromPoint { get; set; }
        public string toPoint { get; set; }
        public bool pickupAvailable { get; set; }
        public bool pickupRequired { get; set; }
        public List<pickupPoints> pickupPoints { get; set; }
    }

    public class itinerary
    {
        public string name { get; set; }
        public string type { get; set; }
        public string description { get; set; }
        public string address { get; set; }
        public string googlePlaceId { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }
        public string travelTime { get; set; }
        public string travelTimeAmount { get; set; }
        public string travelTimeUnit { get; set; }
        public string duration { get; set; }
        public float? durationAmount { get; set; }
        public string durationUnit { get; set; }
    }

    public class pickupPoints
    {

        public string id { get; set; }
        public string name { get; set; }
        public string directions { get; set; }
        public string address { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string googlePlaceId { get; set; }
        public string street { get; set; }
        public string postalCode { get; set; }
        public string locality { get; set; }
        public string region { get; set; }
        public string state { get; set; }
        public string country { get; set; }
    }

    public class restrictions
    {
        public int? minUnits { get; set; }
        public int? maxUnits { get; set; }
        public int? minPaxCount { get; set; }
        public int? maxPaxCount { get; set; }
    }

    public class units
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public string type { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public restrictions_un restrictions { get; set; }
        public string title { get; set; }
        public string titlePlural { get; set; }
        public string subtitle { get; set; }
        public List<pricingFrom> pricingFrom { get; set; }
    }
    public class restrictions_un
    {
        public bool required { get; set; }
        public int? minAge { get; set; }
        public int? maxAge { get; set; }
        public bool idRequired { get; set; }
        public int? minQuantity { get; set; }
        public int? maxQuantity { get; set; }
        public int? paxCount { get; set; }
        public List<string> accompaniedBy { get; set; }
    }
    public class pricingFrom
    {
        public int? original { get; set; }
        public int? retail { get; set; }
        public int? net { get; set; }
        public string currency { get; set; }
        public double currencyPrecision { get; set; }
        public List<includedTaxes> includedTaxes { get; set; }
        public offerDiscount offerDiscount { get; set; }
    }

    public class includedTaxes
    {
        public string name { get; set; }
        public int? original { get; set; }
        public int? retail { get; set; }
        public int? net { get; set; }
    }
    public class offerDiscount
    {
        public int? retail { get; set; }
        public int? net { get; set; }
        public List<oincludedTaxes> includedTaxes { get; set; }

    }
    public class oincludedTaxes
    {
        public string name { get; set; }
        public int? retail { get; set; }
        public int? net { get; set; }
    }

    public class destination
    {
        public string id { get; set; }
        public bool @default { get; set; }
        public string name { get; set; }
        public string country { get; set; }
        public contact contact { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }
    }

    public class contact
    {
        public string email { get; set; }
        public string telephone { get; set; }
        public string address { get; set; }
        public string website { get; set; }
    }

    public class faqs
    {
        public string question { get; set; }
        public string answer { get; set; }
    }
    public class galleryImages
    {
        public string url { get; set; }
        public string title { get; set; }
        public string caption { get; set; }
    }


    public class BGS_BigBus
    {
        public string SuppMapId { get; set; }
        public List<BGS_Tour> Tour { get; set; }
        public List<BigBusError> Errors { get; set; }
    }

    public class BigBusError
    {
        public string ErrorText { get; set; }
    }

    public class BGS_Tour
    {
        public string Lang { get; set; }
        public BGS_Product Product { get; set; }
    }

    public class BGS_Product
    {
        //public string tckt_bkng_fee { get; set; }
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string bg_max_tckts { get; set; }        
        public List<BGS_ProdDtls> ProdDtls { get; set; }
    }

    public class BGS_ProdDtls
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string shortDescription { get; set; }
        public string availabilityType { get; set; }
        public string cover_image_url { get; set; }
        public List<string> included { get; set; }
        public List<string> excluded { get; set; }
        public List<string> highlights { get; set; }
        public string instantConfirmation { get; set; }
        public string instantDelivery { get; set; }
        public string duration { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        //public string prod_featrd { get; set; }
        //public string excptn_sort { get; set; }
        //public string ovrd_sort { get; set; }
        public string CancellationPolicy { get; set; }
        public string OnlineCancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
        public List<_option> options { get; set; }
        public List<BGpickupPoints> pickupPoints { get; set; }
    }


    public class BGpickupPoints
    {

        public string id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string street { get; set; }
        public string postalCode { get; set; }
    }

    public class _units
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string minAge { get; set; }
        public string maxAge { get; set; }
        public string paxCount { get; set; }
        public string Price { get; set; }
    }

    public class _option
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<_units> units { get; set; }
    }

}
