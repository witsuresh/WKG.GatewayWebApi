using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TourReserveInput
    {
        public ReserveInput TUIReserveInput { get; set; }
        public BigBusReserveInput BigBusReserveInput { get; set; }
        public GTReserveInput GTReserveInput { get; set; }
        public TBReserveInput TBReserveInput { get; set; }
    }
}
