using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class BookingOutput
    {
        public BookingResult CartDtls { get; set; }
    }

    public class BookingError
    {
        public string ErrorText { get; set; }
    }
    public class BookingResult
    {
        public string SaleRef { get; set; }
        public List<Item> Item { get; set; }
        public List<BookingError> Errors { get; set; }
    }

    public class Item
    {
        public string SuppMapId { get; set; }
        public string WkgId { get; set; }
        public string ProductId { get; set; }
        public string JourneyTyp { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public string TicketNo { get; set; }
        public string PickupTime { get; set; }
        [JsonIgnore]
        public string OrderId { get; set; }
        public string Errors { get; set; }
    }

    public class SuppOutput 
    {
        public string SuppMapId { get; set; }
        public string WkgId { get; set; }
        public string ProductId { get; set; }
        public string optLock { get; set; }
        public string JourneyTyp { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string job_price { get; set; }
        public string secondNumber { get; set; }
        public string VAT { get; set; }
        public string OthSrlNo { get; set; }
        public string TicketNo { get; set; }
        public string PickupTime { get; set; }
        public string Errors { get; set; }
        public int req_cnt { get; set; }
        public string js_req { get; set; }
        public string js_res { get; set; }
        public string OrderId { get; set; }
        public string prfm_dt { get; set; }
        public string prfm_tm { get; set; }
        public string venueId { get; set; }
        public string OfflnCnclPlcy { get; set; }
        public string OfflnCnclRfnd { get; set; }
        public string OnlnCnclPlcy { get; set; }
        public string js_req_stp2 { get; set; }
        public string js_res_stp2 { get; set; }
        public string price { get; set; }
        public string DeliveryTypeId {  get; set; }
        public string crrg_bkng_no {  get; set; }
        public string dstrbsn_bkng_no {  get; set; }
        public string bkng_stat {  get; set; }
        public string bkng_id {  get; set; }
        public string dprtDttm {  get; set; }
        public Dictionary<string,string> passengers { get; set; }
        public Dictionary<string,string> segments { get; set; }
    }

    public class VoucherDetails
    {
        public string SuppMapId { get; set; }
        public string order_id { get; set; }
        public string bskt_itm_id { get; set; }
        public string uuid { get; set; }
        public string ticket { get; set; }
        public string voucher { get; set; }
        public string Barcode { get; set; }
        public string BarcodeType { get; set; }
        public string Status { get; set; }
        public string bskt_Status { get; set; }
    }
}
