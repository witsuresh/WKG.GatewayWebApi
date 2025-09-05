using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class VoidPaymentOutput
    {
        public bool Status { get; set; }
        public string? Error { get; set; }
    }
}
