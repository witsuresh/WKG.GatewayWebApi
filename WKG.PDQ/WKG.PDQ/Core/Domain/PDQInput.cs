using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.PDQ.Core.Domain
{
    public class PDQInput
    {
        public string Poscd { get; set; } = string.Empty;
        public string SSMId { get; set; } = string.Empty;
        public string operation { get; set; } = string.Empty;

        public string SerialNumber { get; set; } = string.Empty;
        public string TerminalType { get; set; } = string.Empty;

        public string CustomerReference { get; set; } = string.Empty;

        public string? TransactionReference { get; set; } = string.Empty;
        public string Amount { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
    }

    public class ApiPDQInput
    {
        public string operation { get; set; }
        public string serial_number { get; set; }
        public string terminal_type { get; set; }
        public string customerReference { get; set; }
        public string transactionReference { get; set; }
        public bool duplicate_check { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public ByPassOptions bypassOptions { get; set; }
    }

    public class ByPassOptions
    {
        public bool signatureBypass { get; set; }
        public bool pinBypass { get; set; }
    }
 }
