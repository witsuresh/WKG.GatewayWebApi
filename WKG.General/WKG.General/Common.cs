using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General
{
    public static class Common
    {
        public static class SupplierMapId
        {
            public static string Bigbus { get; } = "BG";
            public static string Majenta { get; } = "MJ";
            public static string TUI { get; } = "TUI";
            public static string LondonTheatreDirect { get; } = "LTD";
            public static string Uber { get; } = "UB";
            public static string LondonPass { get; } = "LP";
            public static string GoldenTours { get; } = "GT2";
            public static string ToothBus { get; } = "TB";
            public static string HandPoint { get; } = "HP";
            public static string FreedomPay { get; } = "FP";
            public static string Elavon { get; } = "EV";

            public static string Distribusion { get; } = "DB";
            public static string NationalExpress { get; } = "NX";
            public static List<string> ventrataTours = new List<string> { Bigbus, GoldenTours, ToothBus };
        }

        public static class Messages
        {
            public static string InvalidRefNo { get; } = "Invalid reference number.";
            public static string InvalidEmail { get; } = "Invalid Email.";
            public static string AlreadyCancelled { get; } = "Sorry this booking is already cancelled.";
            public static string CannotBeCancelled { get; } = "Booking cannot be cancelled. Please contact us.";

            // Messages for promo codes
            public static string InvalidProp { get; } = "Invalid Promocode";
            public static string ExpiredPromo { get; } = "Promocode Expired";
            public static string NotApplicable { get; } = "Promocode Not Applicable";
            public static string MinmumBskAmt { get; } = "Promocode applicable for sale above ";

            // Distribusion Messages
            public static string NonRefundable { get; } = "Non refundable...";
            public static string NonAmendable { get; } = "The ticket is not amendable...";
        }
        public static class DbParam
        {

        }
        public static Dictionary<string, string> MessageCollection = new Dictionary<string, string>
        {
            { "1", "Exp:Getting Delivery Type Failed" },
        };
    }
    public static class WkgConfig
    {
        public static string UsrId { get; } = "13036";
        public static string ENGBLangCd { get; } = "en-GB";
    }

    public static class DistribusionBookingSchema
    {
        //dynamic booking fields
        public static HashSet<string> KnownFields = new HashSet<string> { "marketing_carrier",
                "departure_station",
                "arrival_station",
                "departure_time",
                "arrival_time",
                "return_departure_time",
                "return_arrival_time",
                "retailer_partner_number",
                //"execute_payment",
                //"payment_method",
                "passengers",
                "terms_accepted",
                "locale",
                "currency",
                "total_price",
                "send_customer_email",
                "first_name",
                "last_name",
                //"street_and_number",
                //"zip_code",
                //"city",
        };

        //date format fields
        public static HashSet<string> DateFields = new HashSet<string>
        {
            "birthdate"
        };
    }

}
