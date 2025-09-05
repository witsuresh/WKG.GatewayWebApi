using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class CancelOutput
    {
        public string SaleRef { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public string Status { get; set; }
        public string Error { get; set; }
        public List<NonCancelledItems> NonCancelledItems { get; set; }
    }
    public class SupplierCancelOutput
    {
        public string SaleRef { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public string Status { get; set; }
        public string Error { get; set; }
        public string? CancelReference { get; set; }
        public string? RefundAmount { get; set; }
        public List<NonCancelledItems> NonCancelledItems { get; set; }
        public List<LogDetails> LogDetails { get; set; }
    }

    public class LogDetails
    {
        public string Request { get; set; }
        public string Response { get; set; }
    }

    public class NonCancelledItems
    {
        public string diff_code { get; set;}
        public string tckt_qty { get; set;}
    }

    public class TUITicketDetails
    {
        public string cnfm_bskt_uuid { get; set; }
        public string cnfm_itm_uuid { get; set; }
        public string diff_code { get; set; }
        public string tckt_qty { get; set; }
    }
    public class TUIcancellation
    {
        public string cancellation_reason { get; set; }
    }

}
