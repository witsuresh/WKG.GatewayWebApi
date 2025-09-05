using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class BigBusReserveInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public string AvalablityId { get; set; }
        public string? PickupId { get; set; }
        public string? PickupLocNam { get; set; }
        public string? PickupLocAddr { get; set; }
        public string? PickupLat { get; set; }
        public string? PickupLon { get; set; }
        public string? OptnId { get; set; }
        public string? TicketDt {get; set; }
        public string? TicketTm { get; set; }
        public List<BigBusReserveunits> UnitItems { get; set; }
    }

    public class BigBusReserveunits
    {
        public string unitId { get; set; }
    }
}
