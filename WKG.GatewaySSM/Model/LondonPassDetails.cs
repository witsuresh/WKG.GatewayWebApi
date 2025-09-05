using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class LondonPassDetails
    {
        public string SuppMapId { get; set; }
        public List<TourPass> TourPass { get; set; }
        public List<LondonPassError> Errors { get; set; }
    }

    public class LondonPassError
    {
        public string ErrorText { get; set; }
    }
    public class TourPass
    {
        public string Lang { get; set; }
        public TourPassDtls TourPassDtls { get; set; }
    }
    public class TourPassDtls
    {
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string lp_bkng_fee { get; set; }
        public string CancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string title { get; set; }
        public string descriptionhead { get; set; }
        public string description { get; set; }
        public string cover_image_url { get; set; }
        public string MaxTckts { get; set; }
        public List<string> notes { get; set; }
        public LP_Product Product { get; set; }
    }


    public class LP_Product
    {
        public List<LPProdDtls> ProdDtls { get; set; }


    }
    public class LPProdDtls
    {
        public string id { get; set; }
        public string title { get; set; }
        public string excptn_sort { get; set; }
        public string ovrd_sort { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
        public List<DiffDtls> DiffDtls { get; set; }
    }

    public class DiffDtls
    {
        public string id { get; set; }
        public string name { get; set; }
        public string price { get; set; }
    }
}
