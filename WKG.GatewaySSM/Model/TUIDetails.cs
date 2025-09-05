using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKL.Data;

namespace WKG.GatewaySSM.Model
{
    public class TUIProductDetails
    {
        public string SuppMapId { get; set; }
        public List<Tour> Tour { get; set; }
        public List<TUIError> Errors { get; set; }
    }

    public class TUIError
    {
        public string ErrorText { get; set; }
    }
    public class Tour
    {
        public string Lang { get; set; }
        public TourDtls TourDtls { get; set; }
        public TUI_Product Product { get; set; }
    }
    public class TourDtls
    {
        public string TuiMaxTckts { get; set; }
        public string TuiDfltFlds { get; set; }
        //public string tckt_bkng_fee { get; set; }
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string tui_aval_mnts_for { get; set; }
        public string CancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        //public List<Currency> Currency { get; set; }
        //public List<TourTyp> TourTyp { get; set; }
        //public List<TourTyp> ActvtsTyp { get; set; }
    }
    public class Currency
    {
        public string crncy_cd { get; set; }
        public string crncy_symbl { get; set; }
    }
    public class TourTyp
    {
        public string tui_ctgry_id { get; set; }
        public string tui_ctgry_nam { get; set; }
    }
    public class TUI_Product
    {
        public List<TUI_ProdDtls> ProdDtls { get; set; }
    }
    public class TUI_ProdDtls
    {
        public string Id { get; set; }
        public string title { get; set; }
        public string booking_type { get; set; }
        public string cutoff_time { get; set; }
        public string cutoff_Days { get; set; }
        public string cutoff_Hours { get; set; }
        public string cutoff_Minutes { get; set; }
        public string description { get; set; }
        //public string CategoryTypes { get; set; }
        //public string TourTyp { get; set; }
        //public string ActvtsTyp { get; set; }
        public string retail_price { get; set; }
        public string currency { get; set; }
        public string cover_image_url { get; set; }
        public string about { get; set; }
        public string about_markdown { get; set; }
        public List<string> included { get; set; }
        public List<string> not_included { get; set; }
        public List<string> highlights { get; set; }
        public string operational_days { get; set; }
        public string voucher_access_usage { get; set; }
        public string duration_range { get; set; }
        public List<features> features { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string meeting_point { get; set; }
        //public string prod_featrd { get; set; }
        public List<string> order_box_elements { get; set; }
        public string free_cancellation { get; set; }
        //public string excptn_sort { get; set; }
        //public string ovrd_sort { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
        public string PssngrInfoReq { get; set; }
        public string ExtraDataReq { get; set; }
    }
    public class TUI_Activity
    {
        public string slug_id { get; set; }
        public string max_confirmation_time { get; set; }
        public string cutoff_time { get; set; }
        public string booking_type { get; set; }
        public features seller_gateway { get; set; }
        public string uuid { get; set; }
        public _city city { get; set; }
        public int? saves { get; set; }
        public string title { get; set; }
        public int? relevance { get; set; }
        public int? relevance_venue { get; set; }
        public bool must_see { get; set; }
        public bool last_chance { get; set; }
        public bool top_seller { get; set; }
        public string voucher_access_usage { get; set; }
        public bool temporary { get; set; }
        public string description { get; set; }
        public string about { get; set; }
        public string about_markdown { get; set; }
        public string about_html { get; set; }
        public string meeting_point { get; set; }
        public string meeting_point_markdown { get; set; }
        public string meeting_point_html { get; set; }
        public string operational_days { get; set; }
        public string duration { get; set; }
        //public duration_range duration_range { get; set; }
        public string validity { get; set; }
        public bool numbered_seats { get; set; }
        public bool has_price_info_on_date { get; set; }
        public bool open { get; set; }
        public bool ticket_not_included { get; set; }
        public bool likely_to_sell_out { get; set; }
        public bool special_offer { get; set; }
        public bool exclusive { get; set; }
        public bool best_price { get; set; }
        public bool daily { get; set; }
        public List<features> languages { get; set; }
        public List<features> group_size { get; set; }
        public List<features> food { get; set; }
        public List<features> services { get; set; }
        public bool translated { get; set; }
        public bool automatically_translated { get; set; }
        public List<features> features { get; set; }
        public List<string> highlights { get; set; }
        public List<string> included { get; set; }
        public List<string> not_included { get; set; }
        public bool is_available_today { get; set; }
        public bool is_available_tomorrow { get; set; }
        public bool has_multiple_options { get; set; }
        public string cover_image_url { get; set; }
        public original_retail_price service_fee { get; set; }
        public original_retail_price retail_price { get; set; }
        public original_retail_price retail_price_without_service_fee { get; set; }
        public original_retail_price original_retail_price_without_service_fee { get; set; }
        public original_retail_price original_retail_price { get; set; }
        public int discount { get; set; }
        public List<categories> categories { get; set; }
        public int reviews_number { get; set; }
        public decimal reviews_avg { get; set; }
        public reviews_aggregated_info reviews_aggregated_info { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }
        public string url { get; set; }
        public List<flavours> flavours { get; set; }
        public List<verticals> verticals { get; set; }
        public List<string> order_box_elements { get; set; }
        public bool sold_out { get; set; }
        public bool giftcard { get; set; }
        public string info { get; set; }
        public string reduced { get; set; }
        public supplier supplier { get; set; }
        public List<TUI_Venue> venues { get; set; }
        public duration_range duration_range { get; set; }
        public bool giftable { get; set; }
        public bool has_passenger_info { get; set; }
        public bool has_extra_customer_data { get; set; }
        public int buy_multiplier { get; set; }
        public merchant_price merchant_price { get; set; }
        public string slug { get; set; }
        public string meta_title { get; set; }
        public string meta_description { get; set; }
        public string supplier_currency { get; set; }
        public bool ticket { get; set; }
        public bool needs_voucher { get; set; }
        public bool voucher_always_include_ours { get; set; }
        public bool free_cancellation { get; set; }
        public string lang_cd { get; set; }
    }
    public class TUI_Venue
    {
        public int id { get; set; }
        public string name { get; set; }
        public string meta_title { get; set; }
        public string meta_description { get; set; }
        public string headline { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string description { get; set; }
        public string address { get; set; }
        public string cover_image_url { get; set; }
        public string url { get; set; }
    }
    public class supplier
    {
        public string uuid { get; set; }
        public string company_name { get; set; }
    }
    public class _city
    {
        public int id { get; set; }
        public string name { get; set; }
        public _country country { get; set; }
        public string cover_image_url { get; set; }
        public string url { get; set; }
        public string time_zone { get; set; }
    }
    public class _country
    {
        public int id { get; set; }
        public string name { get; set; }
        public string iso_code { get; set; }
    }
    public class duration_range
    {
        public string max { get; set; }
    }
    public class original_retail_price
    {
        public string currency { get; set; }
        public string formatted_iso_value { get; set; }
        public string formatted_value { get; set; }
        public decimal value { get; set; }
    }
    public class categories
    {
        public string code { get; set; }
        public string cover_image_url { get; set; }
        public string event_image_url { get; set; }
        public int? id { get; set; }
        public string level { get; set; }
        public string name { get; set; }
        public string url { get; set; }
    }
    public class TUI_categories
    {
        public int? id { get; set; }
        public string name { get; set; }
        public string level { get; set; }
        public string code { get; set; }
        public string event_image_url { get; set; }
        public string cover_image_url { get; set; }
        public string url { get; set; }
        public int? parent_id { get; set; }
        public string lang_cd { get; set; }
    }
    public class TUI_categories_IU
    {
        public string tui_ctgry_id { get; set; }
        public string lang_cd { get; set; }
        public string tui_ctgry_nam { get; set; }
        public string tui_ctgry_lvl { get; set; }
        public string tui_ctgry_cd { get; set; }
        public string tui_prnt_id { get; set; }
    }
    public class reviews_aggregated_info
    {
    }
    public class flavours
    {
        public bool active { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
    }
    public class verticals
    {
        public int id { get; set; }
        public string name { get; set; }
        public bool active { get; set; }
        public string code { get; set; }
        public string slug { get; set; }
        public string url { get; set; }
        public string meta_title { get; set; }
        public string meta_description { get; set; }
        public string cover_image_url { get; set; }
        public int relevance { get; set; }
    }
    public class merchant_price
    {
        public string currency { get; set; }
        public decimal value { get; set; }
        public string formatted_value { get; set; }
        public string formatted_iso_value { get; set; }
    }

}