using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class LTDAvailability
    {
        public int? EventId { get; set; }
        public List<Performances> Performances { get; set; }
    }

    public class Performances
    {
        public int? PerformanceId { get; set; }
        public DateTime PerformanceDate { get; set; }
        public int? TicketCount { get; set; }
        public int? TotalSeatsCount { get; set; }
        public int? TotalAvailableTickesCount { get; set; }
        public bool ContainsDiscountOfferTickets { get; set; }
        public bool ContainsNoFeeOfferTickets { get; set; }
        public float? MinimumTicketPrice { get; set; }
        public int? MaximumConsecutiveSeatsCount { get; set; }
        public int? EventId { get; set; }
        public List<string> PairedPerformances { get; set; }
        public bool DirectlyBookablePerformance { get; set; }
    }
}
