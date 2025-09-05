using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TBAvailabilityDatesInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string productId { get; set; }
        public string optionId { get; set; }
        public string AvalMnths { get; set; }
    }
   
    public class TBAvailabilityDatesInputAPI
    {
        public string productId { get; set; }
        public string optionId { get; set; }
        public string localDateStart { get; set; }
        public string localDateEnd { get; set; }
    }
}
