using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIDatesOutput
    {
        public string day { get; set; }
        public string sold_out { get; set; }
        public retail_price retail_price { get; set; }
        public retail_price retail_price_without_service_fee { get; set; }
        public retail_price service_fee { get; set; }
        public retail_price original_retail_price { get; set; }
        public retail_price original_retail_price_without_service_fee { get; set; }
        public retail_price discount_amount { get; set; }
        public retail_price merchant_price { get; set; }
    }

    public class retail_price
    {
        public string currency { get; set; }
        public float? value { get; set; }
        public string formatted_value { get; set; }
        public string formatted_iso_value { get; set; }
    }
}
