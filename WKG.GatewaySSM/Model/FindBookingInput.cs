using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class FindBookingInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string lang_cd { get; set; }
        public string RefNo { get; set; }
        public string Email { get; set; }
    }
}
