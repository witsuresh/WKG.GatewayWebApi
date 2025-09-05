using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIAddToCartOutput
    {
        public string uuid { get; set; }
        public List<items> items { get; set; }
    }

    public class items
    {
        public string uuid { get; set; }
        public string status { get; set; }
        public int quantity { get; set; }
        public total_price total_price { get; set; }
        public total_price total_price_without_service_fee { get; set; }
        public Product Product { get; set; }
    }

    public class total_price
    {
        public string currency { get; set; }
        public decimal value { get; set; }
        public string formatted_value { get; set; }
        public string formatted_iso_value { get; set; }
    }

    public class Product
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
        public total_price original_retail_price { get; set; }
        public total_price original_retail_price_without_service_fee { get; set; }
        public total_price retail_price { get; set; }
        public total_price retail_price_without_service_fee { get; set; }
        public total_price discount_amount { get; set; }
        public total_price service_fee { get; set; }
    }
    public class price_tag
    {
        public string price_feature { get; set; }
        public string ticket_holder { get; set; }
        public string price_feature_code { get; set; }
        public string ticket_holder_code { get; set; }
    }

    public class pickup
    {
        public string uuid { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }
        public List<string> tags { get; set; }

    }
}
