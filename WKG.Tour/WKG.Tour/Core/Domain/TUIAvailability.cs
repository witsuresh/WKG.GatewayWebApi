using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIAvailability
    {
        public List<groups> groups { get; set; }
    }
    public class groups
    {
        public string feature_code { get; set; }
        public string name { get; set; }
        public bool @default { get; set; }
        public string type { get; set; }
        public List<slots> slots { get; set; }
    }
    public class slots
    {
        public string min_buy { get; set; }
        public string max_buy { get; set; }
        public string availability { get; set; }
        public string time { get; set; }
        public List<languages> languages { get; set; }
        public List<Avail_Products> products { get; set; }
        public List<string> tags { get; set; }
    }
    public class languages
    {
        public string code { get; set; }
        public string name { get; set; }
    }
    public class Avail_Products
    {
        public string holder_code_normalized { get; set; }
        public original_retail_price service_fee { get; set; }
        public string holder_code { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public bool @default { get; set; }
        public string product_id { get; set; }
        public int min_buy { get; set; }
        public int max_buy { get; set; }
        public int availability { get; set; }
        //public List<string> language_codes { get; set; }
        public original_retail_price original_retail_price { get; set; }
        public original_retail_price original_retail_price_without_service_fee { get; set; }
        public original_retail_price discount_amount { get; set; }
        public original_retail_price retail_price { get; set; }
        public original_retail_price retail_price_without_service_fee { get; set; }
        public original_retail_price merchant_price { get; set; }
        public string activity_uuid { get; set; }
    }
    public class TUI_pickups
    {
        public string uuid { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public float latitude { get; set; }
        public float longitude { get; set; }
        public List<tags> tags { get; set; }
    }
    public class tags
    {
        public string id { get; set; }
        public string type { get; set; }
    }

    public class original_retail_price
    {
        public string currency { get; set; }
        public string formatted_iso_value { get; set; }
        public string formatted_value { get; set; }
        public decimal value { get; set; }
    }    
}