using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class ReserveInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public string? PickupId { get; set; }
        public string? PickupLocNam { get; set; }
        public string? PickupLat { get; set; }
        public string? PickupLon { get; set; }
        public string? tckt_typ_cd { get; set; }
        public string? tckt_typ_nam { get; set; }
        public string? slot_tm { get; set; }
        public List<Tickets> Tickets { get; set; }
        public string? Language { get; set; }
        public string? Currency { get; set; }
    }

    public class Tickets
    {
        public string type { get; set; }
        public string supp_diff_id { get; set; }
        public string holder_code { get; set; }
        public string holder_code_id { get; set; }
        public string quantity { get; set; }
    }

    public class TUIReserveInput
    {
        public List<TUIReserve> TUIReserve { get; set; }
    }

    public class TUIReserve
    {
        public string type { get; set; }
        public string product_identifier { get; set; }
        public string quantity { get; set; }
        public string? pickup { get; set; }
    }
    public class customer
    {
        public string email { get; set;}
        public string firstname { get; set;}
        public string lastname { get; set;}
    }
}