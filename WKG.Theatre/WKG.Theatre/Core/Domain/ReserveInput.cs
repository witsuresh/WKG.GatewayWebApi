using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class ReserveInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public List<string> Tickets { get; set; }
    }
    public class Ticket
    {
        public List<string> Tickets { get; set; }
    }
}
