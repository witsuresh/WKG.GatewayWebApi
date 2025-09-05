using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUICancellationPolicyOutput
    {
        public List<C_Result> Results { get; set; }
        public List<CancellationPolicyError> Errors { get; set; }
    }

    public class C_Result
    {
        public string Uuid { get; set; }
        public string Days { get; set; }
        public string Hours { get; set; }
        public string Minutes { get; set; }
        public string PriceType { get; set; }
        public string Price { get; set; }
    }
    public class CancellationPolicyError
    {
        public string ErrorText { get; set; }
    }

    public class CancellationPolicyOutput
    {
        public string uuid { get; set; }
        public string period { get; set; }
        public string type { get; set; }
        public float? value { get; set; }
    }
}
