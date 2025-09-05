using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class BigBusConfirmAvailabilityInput
    {

        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public string Date { get; set; }
        public string OptionId { get; set; }
        public List<units> units { get; set; }
    }

    public class units
    {
        public string id { get; set; }
        public string RetailPrice { get; set; }
        public string quantity { get; set; }
    }
}