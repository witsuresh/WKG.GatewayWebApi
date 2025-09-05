using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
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
        public List<RO_BasketItem> BasketItem { get; set; }
        public string TotalPrice { get; set; }
    }

    public class RO_BasketItem
    {
        public string BasketItemId { get; set; }
        public string Status { get; set; }
        public string Quantity { get; set; }
        public string PricePerQty { get; set; }
        public string Type { get; set; }
        public string MaxConfirmTime { get; set; }
        public string MaxConfirm_Days { get; set; }
        public string MaxConfirm_Hours { get; set; }
        public string MaxConfirm_Minutes { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string SuppDiffNam { get; set; }
        public string SuppDiffCode { get; set; }
        public string SuppDiffId { get; set; }
        public string ItemPrice { get; set; }
    }
}
