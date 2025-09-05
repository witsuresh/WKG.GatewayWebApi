using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TourAvailabilityOutput
    {
        public AvailabilityOutput TUIAvailabilityOutput { get; set; }
        public BigBusAvailabilityOutput BigBusAvailabilityOutput { get; set; }
        public GTAvailabilityOutput GTAvailabilityOutput { get; set; }
        public TBAvailabilityOutput TBAvailabilityOutput { get; set; }
    }
}
