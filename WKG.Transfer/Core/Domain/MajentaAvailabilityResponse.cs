using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class MajentaAvailabilityResponse
    {
        public string success { get; set; }
        public List<errors> errors { get; set; }
        public List<string> warnings { get; set; }
        public List<string> info { get; set; }
        public List<rows> rows { get; set; }
        public decimal? total { get; set; }
    }

    public class rows
    {
        public decimal? totalPrice { get; set; }
        public decimal? meteredPriceEstimate { get; set; }
        public decimal? netPrice { get; set; }
        public decimal? VAT { get; set; }
        public decimal? serviceId { get; set; }
        public decimal? responseTimeInMinutes { get; set; }
        public string  priceCurrency { get; set; }
        public List<errors> errors { get; set; }
        public List<string> warnings { get; set; }
    }

    public class errors
    {
        public string message { get; set; }
        public string type { get; set; }
        public string stack { get; set; }
    }
}
