using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.PDQ.Core.Domain
{
    public class PDQReversalInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string operation { get; set; }

        public string SerialNumber { get; set; }
        public string TerminalType { get; set; }
        public string CustomerReference { get; set; }
        public string? TransactionReference { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }
        public string OriginalTransactionId { get; set; }
    }

    public class ApiPDQReversalInput
    {
        public string operation { get; set; }
        public string serial_number { get; set; }
        public string terminal_type { get; set; }
        public bool duplicate_check { get; set; }
        public string customerReference { get; set; }
        public string transactionReference { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string originalTransactionId { get; set; }
    }
}
