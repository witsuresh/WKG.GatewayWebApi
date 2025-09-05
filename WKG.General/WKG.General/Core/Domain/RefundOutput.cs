using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class RefundOutput
    {
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public List<TicketDtls> TicketDtls { get; set; }
        public string TotalCnclChrg { get; set; }
        public string Error { get; set; }
    }
    public class TicketDtls
    {
        public string DiffCode { get; set; }
        public string CnclChrgAmt { get; set; }
        public string CnclRuleChrgAmt { get; set; }
        public string CnclUntil { get; set; }
        public string CnclPeriod { get; set; }
        public string CnclType { get; set; }
    }

    public class RefundTicketDetails
    {
        public string cnfm_bskt_uuid { get; set; }
        public string cnfm_itm_uuid { get; set; }
        public string diff_code { get; set; }
        public string tckt_qty { get; set; }
        public string Amount { get; set; }
    }
    public class RefundOutputAll
    {
        public string? TicketReference { get; set; }
        public bool isRefundable { get; set; }
        public bool isAmendable { get; set; }
        public string? cancelRefund{ get; set; }
        public string? cancelCharge{ get; set; }
        public string? Error { get; set; }
    }
}
