using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class AvailabilityInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public string aval_mnths { get; set; }
    }
}
