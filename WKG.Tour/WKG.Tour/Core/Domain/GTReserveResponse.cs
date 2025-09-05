using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class GTReserveResponse
    {
        public string id { get; set; }
        public string uuid { get; set; }
        public bool testMode { get; set; }
        public string alias { get; set; }
        public string resellerReference { get; set; }
        public string supplierReference { get; set; }
        public string settlementMethod { get; set; }
        public string status { get; set; }
        public string rebookingUuid { get; set; }
        public string utcRebookedAt { get; set; }
        public string originalRebookingUuid { get; set; }
        public string utcCreatedAt { get; set; }
        public string utcUpdatedAt { get; set; }
        public string utcExpiresAt { get; set; }
        public string utcRedeemedAt { get; set; }
        public string utcNoshowedAt { get; set; }
        public string utcConfirmedAt { get; set; }
        public string productId { get; set; }
        public GTReserveProduct product { get; set; }
        public string optionId { get; set; }
        public List<GTReserveOptions> options { get; set; }
        public GTReserveOptions option { get; set; }
        public bool cancellable { get; set; }
        public bool confirmable { get; set; }
        public GTcancellation cancellation { get; set; }
        public bool freesale { get; set; }
        public string availabilityId { get; set; }
        public GTAvailability availability { get; set; }
        public GTcontact contact { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public string notes { get; set; }
        public List<string> deliveryMethods { get; set; }
        public GTvoucher voucher { get; set; }
        public List<GTUnitItems> unitItems { get; set; }
        public string meetingPoint { get; set; }
        public string meetingPointCoordinates { get; set; }
        public string meetingLocalDateTime { get; set; }
        public string duration { get; set; }
        public decimal? durationAmount { get; set; }
        public string durationUnit { get; set; }
        public bool termsAccepted { get; set; }
        public List<GTnotices> notices { get; set; }
        public GTpricing pricing { get; set; }
        public bool pickupRequested { get; set; }
        public string pickupPointId { get; set; }
        public string pickupHotel { get; set; }
        public string pickupHotelRoom { get; set; }
        public string pickupNotes { get; set; }
        public GTpickupPoints pickupPoint { get; set; }
        public string offerCode { get; set; }
        public string offerTitle { get; set; }
        public List<GTofferComparisons> offerComparisons { get; set; }
        public bool offerIsCombination { get; set; }
        public GToffer offer { get; set; }
        public List<GToffer> offers { get; set; }

        public List<GTReserveError> Errors { get; set; } = new List<GTReserveError>();
    }


    public class GTofferComparisons
    {
        public string productId { get; set; }
        public string optionId { get; set; }
        public List<GTofferComparisonsunits> offerComparisonsunits { get; set; }
    }

    public class GTofferComparisonsunits
    {
        public string unitId { get; set; }
        public string unitType { get; set; }
        public int? quantity { get; set; }
    }


    public class GTitinerary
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

    public class GTcancellation
    {
        public string refund { get; set; }
        public string reason { get; set; }
        public string utcCancelledAt { get; set; }
    }

    public class GTUnitItems
    {
        public string id { get; set; }
        public string uuid { get; set; }
        public string alias { get; set; }
        public string resellerReference { get; set; }
        public string supplierReference { get; set; }
        public string unitId { get; set; }
        public string unitType { get; set; }
        public GTunits unit { get; set; }
        public string status { get; set; }
        public string rebookingUuid { get; set; }
        public string rebookingUnitItemUuid { get; set; }
        public string utcRebookedAt { get; set; }
        public string originalRebookingUuid { get; set; }
        public string originalRebookingUnitItemUuid { get; set; }
        public string utcRedeemedAt { get; set; }
        public string utcNoshowedAt { get; set; }
        public GTcontact contact { get; set; }
        public GTvoucher ticket { get; set; }
        public GTpricing pricing { get; set; }

    }

    public class GTvoucher
    {
        public string redemptionMethod { get; set; }
        public string utcRedeemedAt { get; set; }
        public string utcNoshowedAt { get; set; }
        public List<GTdeliveryOptions> deliveryOptions { get; set; }
    }

    public class GTdeliveryOptions
    {
        public string deliveryFormat { get; set; }
        public string deliveryValue { get; set; }
    }

    public class GTcontact
    {
        public string fullName { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string emailAddress { get; set; }
        public string phoneNumber { get; set; }
        public List<string> locales { get; set; }
        public string streetAddress { get; set; }
        public string postalCode { get; set; }
        public string country { get; set; }
        public string notes { get; set; }
        public bool allowMarketing { get; set; }
    }

    public class GTReserveProduct
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public string locale { get; set; }
        public string timeZone { get; set; }
        public bool allowFreesale { get; set; }
        public decimal? freesaleDurationAmount { get; set; }
        public string freesaleDurationUnit { get; set; }
        public bool instantConfirmation { get; set; }
        public bool instantDelivery { get; set; }
        public bool availabilityRequired { get; set; }
        public string availabilityType { get; set; }
        public List<string> deliveryFormats { get; set; }
        public List<string> deliveryMethods { get; set; }
        public List<string> settlementMethods { get; set; }
        public string redemptionMethod { get; set; }
        public List<GTReserveOptions> options { get; set; }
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
        public GTDestination destination { get; set; }
        public List<GT_categories> categories { get; set; }
        public List<GTFaqs> faqs { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
        public string videoUrl { get; set; }
        public List<GTGalleryimages> galleryimages { get; set; }
        public List<GTGalleryimages> bannerImages { get; set; }
        public string defaultCurrency { get; set; }
        public List<string> availableCurrencies { get; set; }
        public bool includeTax { get; set; }
        public string pricingPer { get; set; }
    }

    public class GT_categories
    {
        public string id { get; set; }
        public bool @default { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
    }

    public class GTGalleryimages
    {
        public string url { get; set; }
        public string title { get; set; }
        public string caption { get; set; }

    }

    public class GTFaqs
    {
        public string question { get; set; }
        public string answer { get; set; }
    }

    public class GTDestination
    {
        public string id { get; set; }
        public bool @default { get; set; }
        public string name { get; set; }
        public string country { get; set; }
        public GTAcontact contact { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }

    }
    public class GTAcontact
    {
        public string email { get; set; }
        public string telephone { get; set; }
        public string address { get; set; }
        public string website { get; set; }

    }

    public class GTReserveOptions
    {
        public string id { get; set; }
        public bool @default { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public List<string> availabilityLocalStartTimes { get; set; }
        public string cancellationCutoff { get; set; }
        public decimal? cancellationCutoffAmount { get; set; }
        public string cancellationCutoffUnit { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public GTRestrictions restrictions { get; set; }
        public List<GTunits> units { get; set; }
        public string title { get; set; }
        public string subtitle { get; set; }
        public string language { get; set; }
        public string shortDescription { get; set; }
        public string duration { get; set; }
        public decimal? durationAmount { get; set; }
        public string durationUnit { get; set; }
        public string coverImageUrl { get; set; }
        //public List<itinerary> itinerary { get; set; }
        public string fromPoint { get; set; }
        public string toPoint { get; set; }
        public bool pickupAvailable { get; set; }
        public bool pickupRequired { get; set; }
        //public List<pickupPoints> pickupPoints { get; set; }
    }
    public class GTpickupPoints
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

    public class GTRestrictions
    {
        public int? minUnits { get; set; }
        public int? maxUnits { get; set; }
        public int? minPaxCount { get; set; }
        public int? maxPaxCount { get; set; }
    }

    public class GTunits
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public string type { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public int? maxPaxCount { get; set; }
        public GTUnitsRestrictions restrictions { get; set; }
        public string title { get; set; }
        public string titlePlural { get; set; }
        public string subtitle { get; set; }
        public List<GTpricing> pricing { get; set; }
    }

    public class GTUnitsRestrictions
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

    public class GTpricing
    {
        public decimal? original { get; set; }
        public double retail { get; set; }
        public decimal? net { get; set; }
        public string currency { get; set; }
        public double currencyPrecision { get; set; }
        public List<GTincludedTaxes> includedTaxes { get; set; }
        public GTOfferDiscount offerDiscount { get; set; }
    }

    public class GTincludedTaxes
    {
        public string name { get; set; }
        public int? original { get; set; }
        public int? retail { get; set; }
        public int? net { get; set; }
    }

    public class GTOfferDiscount
    {
        public decimal? original { get; set; }
        public decimal? retail { get; set; }
        public List<GToincludedTaxes> includedTaxes { get; set; }
    }
    public class GToincludedTaxes
    {
        public string name { get; set; }
        public int? retail { get; set; }
        public int? net { get; set; }
    }


    public class GTnotices
    {
        public string id { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
        public string coverImageUrl { get; set; }
    }

    public class GToffer
    {
        public string title { get; set; }
        public string label { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string netDiscount { get; set; }
        public GToffersRestrictions restrictions { get; set; }
        public bool usable { get; set; }
        public string unusableReason { get; set; }
    }

    public class GToffersRestrictions
    {
        public int? minUnits { get; set; }
        public int? maxUnits { get; set; }
        public int? minPaxCount { get; set; }
        public int? maxPaxCount { get; set; }
        public List<string> unitIds { get; set; }
    }

    public class GTInput
    {
        public string productId { get; set; }
        public string availabilityId { get; set; }
        public string? optionId { get; set; }
        public bool? pickupRequested { get; set; }
        public string? pickupPointId { get; set; }
        public List<GTInputunitItems> unitItems { get; set; }
    }

    public class GTInputunitItems
    {
        public string unitId { get; set; }
    }
}
