using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.PDQ.Core.Domain
{
    public class PDQStatusInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string TransactionId { get; set; }
        public string? SaleRef { get; set; }
    }
}
