namespace WKG.Coach.Core.Domain;

public class DbVoucherDetailsInput
{
    public string SSMId { get; set; }
    public string Poscd { get; set; }
    public string SaleRef { get; set; }
    public bool Retry { get; set; }
}

public class DbVoucherDetailsOutput
{
    public string AmtPaid { get; set; }
    public string Crncy { get; set; }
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

    public string SaleRef { get; set; }
    public List<DbVoucherDetailsOutputTickets> Tickets { get; set; } = new List<DbVoucherDetailsOutputTickets>();
    public List<DbReservationError> Errors { get; set; } = new List<DbReservationError>();
    public string TicketHeight { get; set; }
    public List<DbVoucherSegmentDetails> Segment { get; set; } = new List<DbVoucherSegmentDetails>();

}

public class DbVoucherDetailsOutputTickets
{
    public string CarrierName { get; set; }
    public string ImgNam { get; set; }
    public string QrCd { get; set; }
    public string CarrierBkngNum { get; set; }
    public string DstBkngNum { get; set; }
    public string DprtStn { get; set; }
    public string ArvlStn { get; set; }
    public string OutletCd { get; set; }
    public string Dttm { get; set; }
    public string Fare { get; set; }
    public string PsngrTyp { get; set; }
    public string OthSrvReqNo { get; set; }
    public string OthSrlNo { get; set; }
    public string SaleAmt { get; set; }
    public string BkngFee { get; set; }
    public string LegTyp { get; set; }

    public string DprtStnNam { get; set; }
    public string DprtStnAddress { get; set; }
    public string DprtStnDt { get; set; }
    public string DprtStnTm { get; set; }
    public string DprtStnTmTyp { get; set; }    
    public string ArvlStnNam { get; set; }
    public string ArvlStnAddress { get; set; }
    public string TcktBase64 { get; set; }
    public string GstNam { get; set; }
    public string ValidPeriod { get; set; }
    public string BkdDate { get; set; }
    public string PurchaseFrm { get; set; }
    public string TripAmendAmen { get; set; }
    public string TripAmendName { get; set; }
    public string TripRefundNref { get; set; }
    public string TripRefundRefu { get; set; }
    public string TripRefundPref { get; set; }

}

public class DbVoucherSegmentDetails
{
    public string CarrierName { get; set; }
    public string LegTyp { get; set; }
    public string DprtStnNam { get; set; }
    public string DprtStnAddress { get; set; }
    public string DprtStnDt { get; set; }
    public string DprtStnTm { get; set; }
    public string DprtStnTmTyp { get; set; }
    public string ArvlStnNam { get; set; }
    public string ArvlStnAddress { get; set; }
    public string WaitHrMin { get; set; }
    public string CrrgVchlNo { get; set; }    

}
public class DbVoucherDetailsPassengerCount
{
    public int Count { get; set; }
}