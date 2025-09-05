using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class GoldenToursDetails
    {
        public string SuppMapId { get; set; }
        public List<GT_Tour> Tour { get; set; }
        public List<GTError> Errors { get; set; }
    }

    public class GTError
    {
        public string ErrorText { get; set; }
    }

    public class GT_Tour
    {
        public string Lang { get; set; }
        public GT_Product Product { get; set; }
    }

    public class GT_Product
    {
        //public string tckt_bkng_fee { get; set; }
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string gt_max_tckts { get; set; }
        public string AvalMntsFor { get; set; }
        public List<GT_ProdDtls> ProdDtls { get; set; }
    }

    public class GT_ProdDtls
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string shortDescription { get; set; }
        public string availabilityType { get; set; }
        public string cover_image_url { get; set; }
        public List<string> included { get; set; }
        public List<string> excluded { get; set; }
        public List<string> highlights { get; set; }
        public string instantConfirmation { get; set; }
        public string instantDelivery { get; set; }
        public string duration { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        //public string prod_featrd { get; set; }
        //public string excptn_sort { get; set; }
        //public string ovrd_sort { get; set; }
        public string CancellationPolicy { get; set; }
        public string OnlineCancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
        public List<GT_option> options { get; set; }
        public List<GTpickupPoints> pickupPoints { get; set; }
    }


    public class GTpickupPoints
    {

        public string id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string street { get; set; }
        public string postalCode { get; set; }
    }

    public class GT_units
    {
        public string id { get; set; }
        public string internalName { get; set; }
        public string minAge { get; set; }
        public string maxAge { get; set; }
        public string paxCount { get; set; }
        public string Price { get; set; }
    }

    public class GT_option
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<GT_units> units { get; set; }
    }
}
