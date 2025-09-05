using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class TransferFilter
    {
        public string Avalpostcd { get; set; }
        public int? DefaultHotel { get; set; }
        public int? DefaultAirport { get; set; }
        public int? Eshuttle { get; set; }
    }
}
