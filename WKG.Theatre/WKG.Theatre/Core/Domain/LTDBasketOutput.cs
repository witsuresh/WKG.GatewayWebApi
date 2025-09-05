using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class LTDBasketOutput
    {
        public bool Success { get; set; }
        public int FailureReason { get; set; }
        public GetBasketContentResult GetBasketContentResult { get; set; }
    }

    public class GetBasketContentResult
    {
        public string BasketId { get; set; }
        public string MinExpirationDate { get; set; }
        public string DeliveryInformation { get; set; }
        public List<Items> Items { get; set; }
        public string DiscountInformation { get; set; }
    }
    public class Items
    {
        public int BasketItemId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public string ImageUrl { get; set; }
        public string PerformanceDate { get; set; }
        public string AreaName { get; set; }
        public List<string> Seats { get; set; }
        public List<Tickets> Tickets { get; set; }
        public int VenueId { get; set; }
        public string VenueName { get; set; }
        public string VenueAddress { get; set; }
        public string VenueCity { get; set; }
        public string VenuePostCode { get; set; }
        public decimal PriceSubTotal { get; set; }
        public int ReservationValidity { get; set; }
        public string ExpirationDate { get; set; }
    }
    public class Tickets
    {
        public int TicketId { get; set; }
        public string TicketName1 { get; set; }
        public string TicketName2 { get; set; }
        public decimal FaceValue { get; set; }
        public decimal SellingPrice { get; set; }
        public bool IsRestrictedView { get; set; }
        public string RestrictionDescription { get; set; }
        public string Barcode { get; set; }
        public string BarcodeType { get; set; }
        public DateTime? ScheduledOn { get; set; }
    }
}
