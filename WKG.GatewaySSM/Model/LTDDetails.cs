using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    
    public class LTDProductDetails
    {
        public string SuppMapId { get; set; }
        public List<Theatre> Theatre { get; set; }
        public List<LTDError> Errors { get; set; }
    }

    public class LTDError
    {
        public string ErrorText { get; set; }
    }

    public class Theatre
    {
        public string Lang { get; set; }
        public TheatreDtls TheatreDtls { get; set; }
        public Product Product { get; set; }
    }
    public class TheatreDtls
    {
        public string max_tckts { get; set; }
        public string aval_mnths { get; set; }
        public string rsrv_expry_min { get; set; }
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string CancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string tckt_pln_prc { get; set; }
        public string tckt_bkng_fee { get; set; }
        public List<EvntTyp> EvntTyp { get; set; }
        public List<DlvryTyp> DlvryTyp { get; set; }
    }
    public class EvntTyp
    {
        public string evnt_typ_id { get; set; }
        public string evnt_typ_nam { get; set; }
    }
    public class DlvryTyp
    {
        public string dlvry_typ_id { get; set; }
        public string dlvry_typ_nam { get; set; }
        public string dlvry_price { get; set; }
    }
    public class Product
    {
        public List<ProdDtls> ProdDtls { get; set; }
    }
    public class ProdDtls
    {
        public string EventId { get; set; }
        public string evnt_typ_nam { get; set; }
        public string Name { get; set; }
        public string EventType { get; set; }
        public string VenueId { get; set; }
        public string VenueName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Postcode { get; set; }
        public string NearestTube { get; set; }
        public string Train { get; set; }
        public string TagLine { get; set; }
        public string EventMinimumPrice { get; set; }
        public string MainImageUrl { get; set; }
        public string Description { get; set; }
        public string ImportantNotice { get; set; }
        public string RunningTime { get; set; }
        public string MinimumAge { get; set; }
        public string prod_featrd { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string excptn_sort { get; set; }
        public string ovrd_sort { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
    }

    public class Event
    {
        public int EventId { get; set; }
        public string EventType { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int VenueId { get; set; }
        public string RunningTime { get; set; }
        public string MinimumAge { get; set; }
        public string ImportantNotice { get; set; }
        public string MainImageUrl { get; set; }
        public string SmallImageUrl { get; set; }
        public string SpecialGraphics { get; set; }
        public string ShortOfferText { get; set; }
        public string LongOfferText { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal OfferPrice { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal EventMinimumPrice { get; set; }
        public List<Images> Images { get; set; }
        public List<MultimediaContent> MultimediaContent { get; set; }
        public string EventDetailUrl { get; set; }
        public string TagLine { get; set; }
        public bool PrintAtHomeTicketsEnabled { get; set; }
        public bool SeatingPlanSupported { get; set; }
    }
    public class MultimediaContent
    {
        public int Type { get; set; }
        public string Url { get; set; }
    }
    public class Images
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string Url { get; set; }
    }

    public class Venue
    {
        public int VenueId { get; set; }
        public string Name { get; set; }
        public string Info { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Postcode { get; set; }
        public string Telephone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string NearestTube { get; set; }
        public string Train { get; set; }
        public string PlanLink { get; set; }
        public string ImageUrl { get; set; }
    }
    public class features
    {
        public string code { get; set; }
        public string name { get; set; }
    }
}