using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class BookingInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string GstLname { get; set; }
        public string GstFname { get; set; }
        public string? GstTitle { get; set; }
        public string? GstMobile { get; set; }
        public string? GstDialcd { get; set; }
        public string? GstCntrycd { get; set; }
        public string? GstEmail { get; set; }
        public string TotalAmt { get; set; }
        public string? AuthRef { get; set; }
        public string? AuthChrgAmt { get; set; }
        public string? AuthCrncy { get; set; }
        public List<CartDtls> CartDtls { get; set; }
        public PdqDtls PdqDtls { get; set; }
        public string? Language { get; set; }
        public string? Currency { get; set; }
        public string? Custcd { get; set; }
        public string? Outlet { get; set; }
        public string? Empcd { get; set; }
        public string? SaleRef { get; set; }
    }

    public class CartDtls
    {
        public string SuppMapId { get; set; }
        public string WkgId { get; set; }
        public string? Amount { get; set; }
        public string? BkngFee { get; set; }
        public string? DiscntCd { get; set; }
        public string? TotDiscnt { get; set; }
        public string? DiscntVal { get; set; }
        public string? DiscntInd { get; set; }
        public string? LPrice { get; set; }
        public string? LCurrency { get; set; }
        public string? ConvRate { get; set; }
        public TransferDtls? TransferDtls { get; set; }
        public TourDtls? TourDtls { get; set; }
        public TheatreDtls? TheatreDtls { get; set; }
        public TourPassDtls? TourPassDtls { get; set; }
        public DbBookingDtls? DBDtls { get; set; }
        public CoachBookingDtls? CoachDtls { get; set; }
    }

    public class TransferDtls
    {
        public string? JourneyTyp { get; set; }
        public string? SsId { get; set; }
        public string? PickUpDt { get; set; }
        public string? PickUpTm { get; set; }
        public string? VhclId { get; set; }
        public string? SpclIns { get; set; }
        public string? NoOfPssngr { get; set; }
        public string? NoOfLugg { get; set; }
        public string? NoOfHandLugg { get; set; }
        public string? PrvdrId { get; set; }
        public string? Asap { get; set; }
        public UberDtls? UberDtls { get; set; }
        public List<Stops>? Stops { get; set; }
    }

    public class UberDtls
    {
        public string? ProductId { get; set; }
        public string? JobPriceType { get; set; }
        public string? FareId { get; set; }
        public string? UberRateType { get; set; }
        public string? MastId { get; set; }
        public string? SubZoneId { get; set; }
        public string? ApntId { get; set; }
        public string? ApntLabel { get; set; }
        public string? ApntLatitude { get; set; }
        public string? ApntLongitude { get; set; }
        public string? ApntNote { get; set; }
        public bool UberPin { get; set; }
    }
    public class Stops
    {
        public string StopNo { get; set; }
        public string StopAddr { get; set; }
        public string StopLat { get; set; }
        public string StopLong { get; set; }
        public string StopPost { get; set; }
        public string FlightNo { get; set; }
    }
    public class TourDtls
    {
        public string? ProductId { get; set; }
        public string? BasketId { get; set; }
        public string? OfflnCnclPlcy { get; set; }
        public string? OfflnCnclRfnd { get; set; }
        public string? OnlnCnclPlcy { get; set; }
        public List<BKNGGuestInfo>? GuestInfo { get; set; }
        public List<BKNGGuestInfo>? ExtraInfo { get; set; }
        public List<BKNGPrtcpntInfo>? PrtcpntInfo { get; set; }
    }

    public class BKNGGuestInfo
    {
        public string ExtraId { get; set; }
        public string ExtraValue { get; set; }
        public string? ExtraTitle { get; set; }
        public string? ExtraName { get; set; }
        public string? Pattern { get; set; }
    }
    public class BKNGPrtcpntInfo
    {
        public string BasketItemId { get; set; }
        public List<BKNGPrtcpntItemInfo> PrtcpntItemInfo { get; set; }
    }
    public class BKNGPrtcpntItemInfo
    {
        public string TicketSrl { get; set; }
        public List<TicketPrtcpntDtls> TicketPrtcpntDtls { get; set; }
    }
    public class TicketPrtcpntDtls
    {
        public string PrtcpntId { get; set; }
        public string PrtcpntValue { get; set; }
        public string? PrtcpntTitle { get; set; }
        public string? PrtcpntName { get; set; }
        public string? Pattern { get; set; }
    }
    public class TheatreDtls
    {
        public string? ProductId { get; set; }
        public string? BasketId { get; set; }
        public bool TicketPlanPrice { get; set; }
        public string? PerformanceId { get; set; }
        public string? OfflnCnclPlcy { get; set; }
        public string? OfflnCnclRfnd { get; set; }
    }

    public class TourPassDtls
    {
        public string? ProductId { get; set; }
        public string? OfflnCnclPlcy { get; set; }
        public string? OfflnCnclRfnd { get; set; }
        public List<DiffDtls>? DiffDtls { get; set; }
    }

    public class DiffDtls
    {
        public string? id { get; set; }
        public string? qty { get; set; }
        public string? price { get; set; }
    }

    public class PdqDtls
    {
        public string? Dcc { get; set; }
        public string? PdqInternalErrorStr { get; set; }
        public bool PdqInternalError { get; set; }
        public bool PdqResponseStatus { get; set; }
        public string? RESPONSECODE { get; set; }
        public string? LCustomerMileage { get; set; }
        public string? LTransactionRefNo { get; set; }
        public string? LCashbackAmount { get; set; }
        public string? StrCustomerRegNo { get; set; }
        public string? StrSchemeName { get; set; }
        public string? StrCustomerReceipt { get; set; }
        public string? StrPanLast4Digits { get; set; }
        public string? StrPanFirst6Digits { get; set; }
        public string? StrTerminalId_ { get; set; }
        public string? StrMerchantNo { get; set; }
        public string? StrEmvAppicationLabel { get; set; }
        public string? StrEmvAppicationId { get; set; }
        public string? StrCurrencyCode { get; set; }
        public string? StrAuthorisationCode { get; set; }
        public string? CUSTOMERVERIFICATION { get; set; }
        public string? DATAENTRYMETHOD { get; set; }
        public string? BPrintFuelBunkerTotal { get; set; }
        public string? CARDCLASS { get; set; }
        public string? TransactionAmount { get; set; }
        public string? OrginalResponse { get; set; }
        public string? PaymentProvider { get; set; }
        public string? PriorRef { get; set; }
    }

    public class DbBookingDtls
    {
        public string? RsvnId { get; set; }
        public string? LangCd { get; set; }
        public string? Crncy { get; set; }
    }
    public class CoachBookingDtls
    {
        public string? FareOfferID { get; set; }
        public string? FareCode { get; set; }
        public string? JrnyTyp { get; set; }
        public string? TotalPrice { get; set; }
        public dynamic? Jdtls { get; set; }
        public List<StopDetail>? Stop { get; set; }
        public List<DifferentialDetail>? Diff { get; set; }
        public List<ExtraDetail>? Extra { get; set; }
    }
    public class StopDetail
    {
        public int? StopSrl { get; set; }
        public string? DprtLocCd { get; set; }
        public string? ArvlLocCd { get; set; }
        public string? DprtDttm { get; set; }
        public string? JrnyTyp { get; set; }
        public dynamic? Jdtls { get; set; }
    }
    public class DifferentialDetail
    {
        public string? JrnyTyp { get; set; }
        public string? DiffCd { get; set; }
        public string? DiffQty { get; set; }
    }
    public class ExtraDetail
    {
        public string? JrnyTyp { get; set; }
        public string? ExtraCd { get; set; }
        public string? ExtraQty { get; set; }
        public string? ExtraAmt { get; set; }
        public dynamic? Jdtls { get; set; }
    }
}
