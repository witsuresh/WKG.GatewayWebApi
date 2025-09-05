using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIBookingResponse
    {
        public string identifier { get; set; }
        public string uuid { get; set; }
        public string date { get; set; }
        public string status { get; set; }
        public string trustpilot_url { get; set; }
        public TUIBookingcustomer customer { get; set; }
        public List<TUIBookingitems> items{ get; set; }
        public original_retail_price total_price { get; set; }
        public original_retail_price discount_amount { get; set; }
        public affiliate affiliate { get; set; }
        public string market { get; set; }
        public bool is_agency { get; set; }
        public bool is_paid { get; set; }
    }

    public class affiliate
    {
        public string code { get; set; }
    }

    public class TUIBookingcustomer
    {
        public int id { get; set; }
        public string created_at { get; set; }
        public string email { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
    }

    public class TUIBookingitems
    {
        public string uuid { get; set; }
        public string cart_item_uuid { get; set; }
        public string transaction_code { get; set; }
        public TUIBookingProducts product { get; set; }
        public string quantity { get; set; }
        public original_retail_price retail_price_in_order_currency { get; set; }
        public original_retail_price total_retail_price_in_order_currency { get; set; }
        public original_retail_price b2b_price { get; set; }
        public string  status { get; set; }
        public List<vouchers> vouchers { get; set; }
        public List<extra_customer_data_k> extra_customer_data { get; set; }
        public bool is_error_status { get; set; }
    }

    public class extra_customer_data_k
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class vouchers
    {
        public string url { get; set; }
    }
    public class TUIBookingProducts
    {
        public string type { get; set; }
        public string max_confirmation_time { get; set; }
        public price_tag price_tag { get; set; }
        public string date { get; set; }
        public string id { get; set; }
        public string title { get; set; }
        public string activity_uuid { get; set; }
        public string api_url { get; set; }
        public string url { get; set; }
        public string cover_image_url { get; set; }
        public pickup pickup { get; set; }
        public original_retail_price original_retail_price { get; set; }
        public original_retail_price original_retail_price_without_service_fee { get; set; }
        public original_retail_price retail_price { get; set; }
        public original_retail_price retail_price_without_service_fee { get; set; }
        public original_retail_price discount_amount { get; set; }
        public original_retail_price service_fee { get; set; }
    }

}
