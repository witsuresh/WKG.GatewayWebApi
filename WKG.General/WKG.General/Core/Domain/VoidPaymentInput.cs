using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class VoidPaymentInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string SaleRef { get; set; }
        public string PdqTransRef { get; set; } 
    }
}
