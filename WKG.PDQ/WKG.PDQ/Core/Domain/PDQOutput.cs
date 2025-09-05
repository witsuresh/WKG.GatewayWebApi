using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.PDQ.Core.Domain
{
    public class PDQOutput
    {
        public string StatusMessage { get; set; } = string.Empty;
        public string TransactionResultId { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        public List<string> Errors {  get; set; } = new List<string>();
    }

    //{"statusMessage":"Operation Accepted","transactionResultId":"1640069819-1721393626176",
    //"transactionReference":"bf34d97f-01d5-4057-9d74-bf040f041d0c"}
    public class ApiPDQOutput
    {
        public string statusMessage { get; set;}
        public string transactionResultId { get; set;}
        public string transactionReference { get; set;}
        public List<string> Errors { get; set; } = new List<string>();
    }
}
