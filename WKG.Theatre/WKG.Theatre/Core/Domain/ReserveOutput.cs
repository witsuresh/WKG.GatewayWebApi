using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class ReserveOutput
    {
        public ReserveResult Result { get; set; }
        public List<ReserveError> Errors { get; set; }
    }

    public class ReserveError
    {
        public string ErrorText { get; set; }
    }

    public class ReserveResult
    {
        public string ProductId { get; set; }
        public string BasketId { get; set; }
        public List<BasketItem> BasketItem { get; set; }
        public string TotalPrice { get; set; }
    }
    public class BasketItem
    {
        public string BasketItemId { get; set; }
        public string AreaName { get; set; }
        public List<TicketItem> TicketItem { get; set; }
        public string PriceSubTotal { get; set; }
        public int ReservationValidity { get; set; }
    }
    public class TicketItem
    {
        public string TicketId { get;set; }
        public string TicketName1 { get;set; }
        public string TicketName2 { get;set; }
        public string SellingPrice { get;set; }
        public string FaceValue { get;set; }
        public bool IsRestrictedView { get;set; }
        public string RestrictionDescription { get;set; }
        public string ScheduledOn { get;set; }
    }
}
