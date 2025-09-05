using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class Ventrata
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public List<string> tags { get; set; }
        public string locale { get; set; }
        public string timeZone { get; set; }
        public bool allowFreesale { get; set; }
        public double? freesaleDurationAmount { get; set; }
        public string freesaleDurationUnit { get; set; }
        public bool instantConfirmation { get; set; }
        public bool instantDelivery { get; set; }
        public bool availabilityRequired { get; set; }
        public string availabilityType { get; set; }
        public List<string> deliveryFormats { get; set; }
        public List<string> deliveryMethods { get; set; }
        public List<string> settlementMethods { get; set; }
        public string redemptionMethod { get; set; }
        public List<Option> options { get; set; }
        public string title { get; set; }
        public string country { get; set; }
        public string location { get; set; }
        public string subtitle { get; set; }
        public string tagline { get; set; }
        public List<string> keywords { get; set; }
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
        public List<FAQ> faqs { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
        public string videoUrl { get; set; }
        public List<GalleryImage> galleryImages { get; set; }
        public List<GalleryImage> bannerImages { get; set; }
        public Destination destination { get; set; }
        public List<Category> categories { get; set; }
        public string defaultCurrency { get; set; }
        public List<string> availableCurrencies { get; set; }
        public bool includeTax { get; set; }
        public string pricingPer { get; set; }
    }

    public class Option
    {
        public string id { get; set; }
        [JsonProperty("default")]
        public bool Default { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public List<string> tags { get; set; }
        public List<string> availabilityLocalStartTimes { get; set; }
        public string cancellationCutoff { get; set; }
        public double? cancellationCutoffAmount { get; set; }
        public string cancellationCutoffUnit { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public Restrictions restrictions { get; set; }
        public List<Unit> units { get; set; }
        public string title { get; set; }
        public string subtitle { get; set; }
        public string language { get; set; }
        public string shortDescription { get; set; }
        public string duration { get; set; }
        public double? durationAmount { get; set; }
        public string durationUnit { get; set; }
        public string coverImageUrl { get; set; }
        public List<Itinerary> itinerary { get; set; }
        public Point fromPoint { get; set; }
        public Point toPoint { get; set; }
        public bool pickupAvailable { get; set; }
        public bool pickupRequired { get; set; }
        public List<PickupPoint> pickupPoints { get; set; }
    }

    public class Unit
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string reference { get; set; }
        public List<string> tags { get; set; }
        public string type { get; set; }
        public List<string> visibleContactFields { get; set; }
        public List<string> requiredContactFields { get; set; }
        public UnitRestrictions restrictions { get; set; }
        public string title { get; set; }
        public string titlePlural { get; set; }
        public string subtitle { get; set; }
        public List<PricingFrom> pricingFrom { get; set; }
    }

    public class Restrictions
    {
        public double? minUnits { get; set; }
        public double? maxUnits { get; set; }
        public double? minPaxCount { get; set; }
        public double? maxPaxCount { get; set; }
    }

    public class UnitRestrictions
    {
        public bool? required { get; set; }
        public double? minAge { get; set; }
        public double? maxAge { get; set; }
        public bool? idRequired { get; set; }
        public double? minQuantity { get; set; }
        public double? maxQuantity { get; set; }
        public double? paxCount { get; set; }
        public List<string> accompaniedBy { get; set; }
    }

    public class PricingFrom
    {
        public double? original { get; set; }
        public double? retail { get; set; }
        public double? net { get; set; }
        public string currency { get; set; }
        public double currencyPrecision { get; set; }
        public List<Tax> includedTaxes { get; set; }
        public OfferDiscount offerDiscount { get; set; }
    }

    public class OfferDiscount
    {
        public double? retail { get; set; }
        public double? net { get; set; }
        public List<Tax> includedTaxes { get; set; }
    }

    public class FAQ
    {
        public string question { get; set; }
        public string answer { get; set; }
    }

    public class GalleryImage
    {
        public string url { get; set; }
        public string title { get; set; }
        public string caption { get; set; }
    }

    public class Destination
    {
        public string id { get; set; }
        [JsonProperty("default")]
        public bool Default { get; set; }
        public string name { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
        public bool featured { get; set; }
        public List<string> tags { get; set; }
        public string country { get; set; }
        public Contact contact { get; set; }
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
        public string googlePlaceId { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
        public string videoUrl { get; set; }
        public string facebookUrl { get; set; }
        public string googleUrl { get; set; }
        public string tripadvisorUrl { get; set; }
        public string twitterUrl { get; set; }
        public string youtubeUrl { get; set; }
        public string instagramUrl { get; set; }
        public string defaultCurrency { get; set; }
        public List<string> availableCurrencies { get; set; }
    }

    public class Contact
    {
        public string email { get; set; }
        public string telephone { get; set; }
        public string address { get; set; }
        public string website { get; set; }
    }

    public class Category
    {
        public string id { get; set; }
        [JsonProperty("default")]
        public bool Default { get; set; }
        public string name { get; set; }
        public string title { get; set; }
        public List<string> tags { get; set; }
        public string shortDescription { get; set; }
        public string coverImageUrl { get; set; }
        public string bannerImageUrl { get; set; }
    }
    public class Tax
    {
        public string name { get; set; }
        public decimal original { get; set; }
        public decimal retail { get; set; }
        public decimal net { get; set; }
    }
    public class PickupPoint
    {
        public string id { get; set; }
        public string name { get; set; }
        public string directions { get; set; }
        public string address { get; set; }
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
        public string googlePlaceId { get; set; }
        public string street { get; set; }
        public string postalCode { get; set; }
        public string locality { get; set; }
        public string region { get; set; }
        public string state { get; set; }
        public string country { get; set; }
    }
    public class Itinerary
    {
        public string name { get; set; }
        public string type { get; set; }
        public string description { get; set; }
        public string address { get; set; }
        public string googlePlaceId { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }
        public string travelTime { get; set; }
        public string travelTimeAmount { get; set; }
        public string travelTimeUnit { get; set; }
        public string duration { get; set; }
        public double durationAmount { get; set; }
        public string durationUnit { get; set; }
    }
    public class Point
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
        public PointGroup pointGroup { get; set; }
    }
    public class PointGroup
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string title { get; set; }
        public string shortDescription { get; set; }
    }
}
