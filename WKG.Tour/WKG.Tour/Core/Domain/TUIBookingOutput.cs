using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIBookingOutput
    {
        public TUIBookingResult Result { get; set; }
        public List<TUIBookingError> Errors { get; set; }
    }

    public class TUIBookingError
    {
        public string ErrorText { get; set; }
    }
    public class TUIBookingResult
    {
        public string ProductId { get; set; }
    }
}