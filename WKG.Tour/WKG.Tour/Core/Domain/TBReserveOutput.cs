using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TBReserveOutput
    {
        public TBReserveResult Result { get; set; }
        public List<TBReserveError> Errors { get; set; }
    }

    public class TBReserveError
    {
        public string ErrorText { get; set; }
    }
    public class TBReserveResult
    {
        public string ProductId { get; set; }
        public string BasketId { get; set; }
        public string BasketSuppRef { get; set; }
        public string BasketStatus { get; set; }
        public List<TBReserveResultBasket> BasketItem { get; set; }
        public string TotalPrice { get; set; }
        public string ExpiryMinutes { get; set; }
    }
    public class TBReserveResultBasket
    {
        public string BasketItemId { get; set; }
        public string BasketItemSuppRef { get; set; }
        public string Status { get; set; }
        public string ItemPrice { get; set; }
        public string SuppDiffName { get; set; }
        public string SuppDiffCode { get; set; }
        public string SuppDiffId { get; set; }
    }
}
