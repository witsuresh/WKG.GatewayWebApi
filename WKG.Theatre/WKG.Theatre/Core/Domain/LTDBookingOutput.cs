using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class LTDBookingOutput
    { 
        public LTDBookingResult Result { get; set; }
        public List<LTDBookingError> Errors { get; set; }
    }

    public class LTDBookingError
    {
        public string ErrorText { get; set; }
    }
    public class LTDBookingResult
    {
        public string ProductId { get; set; }
    }
}
