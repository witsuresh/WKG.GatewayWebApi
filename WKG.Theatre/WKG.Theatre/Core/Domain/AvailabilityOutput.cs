using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class AvailabilityOutput
    {
        public LTDResult Result { get; set; }
        public List<Error> Errors { get; set; }
    }

    public class Error
    {
        public string ErrorText { get; set; }
    }
    public class LTDResult
    {
        public string ProductId { get; set; }
        public string ClientId { get; set; }
        public List<Performance> Performance { get; set; }
    }

    public class Performance
    {
        public string Date { get; set; }
        public List<_Time> Time { get; set; }
    }

    public class _Time
    {
        public string Time { get; set; }
        public string Id { get; set; }
        public string MinPrice { get; set; }
    }

    public class LTDPerformances
    {
        public int? PerformanceId { get; set; }
        public string PerformanceDate { get; set; }
        public string Performancetime { get; set; }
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