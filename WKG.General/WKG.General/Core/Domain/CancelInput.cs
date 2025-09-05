using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class CancelInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public string? CancelCharge { get; set; }
        public string? CancelRefundAmt { get; set; }
        public string? TicketReference { get; set; }
        public string? Language { get; set; }
        public string? Currency { get; set; }
        public string? Outlet { get; set; }
        public string? Empcd { get; set; }
    }
}
