using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class BigBusAvailabilityInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public string Date { get; set; }
        public string OptionId { get; set; }
    }
}
