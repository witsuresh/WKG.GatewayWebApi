using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.PDQ.Core.Domain
{
    public class PDQReversalOutput
    {
        public string StatusMessage { get; set; } = string.Empty;
        public string TransactionResultId { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        public List<string> Errors = new List<string>();
    }

    public class ApiPDQReversalOutput
    {
        public string statusMessage { get; set; }
        public string transactionResultId { get; set; }
        public string transactionReference { get; set; }
        public List<string> Errors = new List<string>();
    }
}
