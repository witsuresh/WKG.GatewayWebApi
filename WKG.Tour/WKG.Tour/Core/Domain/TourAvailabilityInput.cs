using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TourAvailabilityInput
    {
        public AvailabilityInput TUIAvailabilityInput { get; set; }
        public BigBusAvailabilityInput BigBusAvailabilityInput { get; set; }

        public GTAvailabilityInput GTAvailabilityInput { get; set; }
        public TBAvailabilityInput TBAvailabilityInput { get; set; }

    }
}
