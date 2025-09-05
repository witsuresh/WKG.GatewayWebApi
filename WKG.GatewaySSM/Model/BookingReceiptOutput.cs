using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class BookingReceiptOutput
    {
        public string SaleRef { get; set; }
        public List<BRCartDtls> CartDtls { get; set; }
        public List<BookingReceiptError> Errors { get; set; }
    }

    public class BookingReceiptError
    {
        public string ErrorText { get; set; }
    }

    public class BRCartDtls
    {
        public string service { get; set; }
        public string pick_up_addr { get; set; }
        public string drop_addr { get; set; }
        public string pick_up_dt { get; set; }
        public string pick_up_tm { get; set; }
        public string sale_Amount { get; set; }
        public string bkng_fee { get; set; }
        public string sale_total { get; set; }
        public string AncItem { get; set; }
        public string AmountandBkngFee { get; set; }
        public string OthReqNum { get; set; }
        public string OthSrlNum { get; set; }
        public string jobno { get; set; }
        public string Pickup_date { get; set; }
        public string no_of_passngr { get; set; }
        public string luggage { get; set; }
        public string handluggage { get; set; }
        public string cncl_rfnd_tm { get; set; }
        public string crncy_cd { get; set; }
        public string CntryCd { get; set; }
        public string CmpnyNam { get; set; }
        public string CmpnyAddr1 { get; set; }
        public string CmpnyAddr2 { get; set; }
        public string CmpnyVatDtls { get; set; }
        public string CustSrvcEmail { get; set; }
        public string CustSrvcTel { get; set; }
        public string CmpnyRcptNote { get; set; }
        public string CmpnyRcptInfo { get; set; }
        public string CmpnyRcptNam { get; set; }
        public string CustSrvcDmn { get; set; }
        public string CustsrvcCntrlrTel { get; set; }
        public bool pin_bkng { get; set; }
        public string pin_no { get; set; }
    }
}