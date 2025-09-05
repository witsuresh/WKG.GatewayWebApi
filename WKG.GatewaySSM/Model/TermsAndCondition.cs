using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class TermsAndCondition
    {
        public List<ErrorTc> Errors { get; set; } = new List<ErrorTc>();
        public List<TCItem> TrmsAndCndtn { get; set; } = new List<TCItem>();
    }
    public class ErrorTc
    {
        public string ErrorText { get; set; }
    }

    public class TCItem
    {
        public string Lang { get; set; }
        public string Desc { get; set; }
    }
}
