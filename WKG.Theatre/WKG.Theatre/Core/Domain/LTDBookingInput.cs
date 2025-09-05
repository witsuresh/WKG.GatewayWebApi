using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class LTDBookingInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string email { get; set; }
        public string musement_newsletter { get; set; }
        public string events_related_newsletter { get; set; }
        public string thirdparty_newsletter { get; set; }
        public string cartid { get; set; }
    }
}
