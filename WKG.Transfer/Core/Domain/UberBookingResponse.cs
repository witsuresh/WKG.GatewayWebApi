using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class UberBookingResponse
    {
        public string request_id { get; set; }
        public string product_id { get; set; }
        public string status { get; set; }
        public guest guest { get; set; }
    }

    public class guest
    { 
        public string guest_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phone_number { get; set; }
        public string email { get; set; }
        public string locale { get; set; }
    }
}
