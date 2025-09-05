using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TourReserveOutput
    {
        public ReserveOutput TUIReserveOutput { get; set; }
        public BigBusReserveResponse BigBusReserveOutput { get; set; }
        public GTReserveResponse GTReserveOutput { get; set; }
        public TBReserveResponse TBReserveOutput { get; set; }
    }
}
