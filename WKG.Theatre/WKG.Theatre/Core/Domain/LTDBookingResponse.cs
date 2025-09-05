using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class LTDBookingResponse
    {
        public bool success { get; set; }
        public float TransactionReference { get; set; }
        public string BookingReference { get; set; }
    }

    public class ETicketsResponse
    {
        public List<EItems> Items { get; set; }
    }

    public class EItems
    {
        public double? TicketId { get; set; }
        public List<ETickets> ETickets { get; set; }
    }

    public class ETickets
    {
        public string Type { get; set; }
        public string DownloadUrl { get; set; }
    }

    public class LTDBarcodeTicketDetails
    {
        public string TransactionReference { get; set; }
        public string BasketId { get; set; }
        public List<BasketItems> BasketItems { get; set; }
        public string BookingReference { get; set; }

    }

    public class BasketItems
    {
        public List<BTickets> Tickets { get; set; }
        public string PerformanceDate { get; set; }
        public int? VenueId { get; set; }
    }

    public class BTickets
    {
        public string TicketId { get; set; }
        public string Barcode { get; set; }
        public string BarcodeType { get; set; }
    }
}
