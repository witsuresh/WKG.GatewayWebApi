using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class FindBookingOutput
    {
        public string SaleRef { get; set; }
        public string Message { get; set; }
        public string GstFname { get; set; }
        public string GstLname { get; set; }
        public string GstEmail { get; set; }
        public string TotalAmt { get; set; }
        public string TotalBkngFee { get; set; }
        public string Status { get; set; }
        public List<FindBookingCartDtls> CartDtls { get; set; }
        public List<FindBookingError> Errors { get; set; }
    }

    public class FindBookingError
    {
        public string ErrorText { get; set; }
    }

    public class FindBookingCartDtls
    {
        public string SuppMapId { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public string WkgId { get; set; }
        public string WkgName { get; set; }
        public string Amount { get; set; }
        public string BkngFee { get; set; }
        public string? PromoCode { get; set; }
        public string? DiscountAmt { get; set; }
        public FBTransferDtls TransferDtls { get; set; }
        public FBTourDtls TourDtls { get; set; }
        public FBTheatreDtls TheatreDtls { get; set; }
        public FBTourPassDtls TourPassDtls { get; set; }
        public FBDBDtls DistribusionDtls { get; set; }
    }

    public class FBTransferDtls
    {
        public string JourneyTyp { get; set; }
        public string PickUpDt { get; set; }
        public string PickUpTm { get; set; }
        public string VhclId { get; set; }
        public string VhclName { get; set; }
        public string PrvdrId { get; set; }
        public UberDtls UberDtls { get; set; }
        public List<Stops> Stops { get; set; }
        public string CancelPolicy { get; set; }
        public string CancelRefund { get; set; }
    }

    public class UberDtls
    {
        public string ProductId { get; set; }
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

    public class FBTourDtls
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string PickUpDt { get; set; }
        public string PickUpTm { get; set; }
        public string TotalTickets { get; set; }
        public List<TicketDtls> TicketDtls { get; set; }
        public string CancelPolicy { get; set; }
        public string CancelRefund { get; set; }

    }
    public class TicketDtls
    {
        public string DiffName { get; set; }
        public string Quantity { get; set; }

    }
    public class FBTheatreDtls
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string PickUpDt { get; set; }
        public string PickUpTm { get; set; }
        public string TotalTickets { get; set; }
        public string TicketPlanPrice { get; set; }
        public string CancelPolicy { get; set; }
        public string CancelRefund { get; set; }
    }

    public class FBTourPassDtls
    {
        public string ProductId { get; set;}
        public string ProductName { get; set;}
        public string ProductType { get; set;}
        public string TotalTickets { get; set;}
        public List<FBDiffDtls> DiffDtls { get; set; }
        public string CancelPolicy { get; set; }
        public string CancelRefund { get; set; }
    }

    public class FBDiffDtls
    {
        public string DiffName { get; set;}
        public string Quantity { get; set;}
    }

    public class FBDBDtls
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public bool IsRoundTrip { get; set; }
        public string FareName { get; set; }
        public int PsngrCnt { get; set; }
        public string? OnwardDprtDttm { get; set; }
        public string? OnwardArvlDttm { get; set; }
        public string? ReturnDprtDttm { get; set; }
        public string? ReturnArvlDttm { get; set; }
        public int? Onwardsgmnts { get; set; }
        public int? Returnsgmnts { get; set; }
        public string? OnwardDprtStn { get; set; }
        public string? OnwardArvlStn { get; set; }
        public string? ReturnDprtStn { get; set; }
        public string? ReturnArvlStn { get; set; }
    }
}
