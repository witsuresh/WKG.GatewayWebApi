using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class RefundPolicyOutput
    {
        public string uuid { get;set; }
    }
    public class SupplierRefundPolicy
    {
        public string uuid { get;set; }
        public string period { get;set; }
        public string type { get;set; }
        public float? value { get;set; }
        public string applicable_until { get;set; }
        public string remaining_time { get;set; }
    }
}
