using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.TourPass.Core.Domain
{
    public class LondonPassBookingReq
    {
        public customer customer { get; set; }
        public List<cartItems> cartItems { get; set; }
        public details details { get; set; }
    }

    public class customer
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
    }
    public class cartItems
    {
        public string itemCode { get; set; }
        public skuOptions skuOptions { get; set; }
    }
    public class skuOptions
    {
        public string adult { get; set; }
        public string child { get; set; }

    }
    public class details
    {
        public string travelDate { get; set; }
        public string externalOrderNumber { get; set; }

    }


}
