using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIAvailabilityDatesOutput
    {
        public string ProductId { get; set; }
        public List<_Month> Month { get; set; }
        public List<TUIAD_Error> Errors { get; set; }
    }

    public class TUIAD_Error
    {
        public string ErrorText { get; set; }
    }

    public class _Month
    {
        public string MonthName { get; set; }
        public List<string> Dates { get; set; }
    }

    public class TUIMonthDate
    {
        public string TUIMonth { get; set; }
        public string TUIDay { get; set; }
    }
}
