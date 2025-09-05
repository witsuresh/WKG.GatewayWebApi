using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class GTReserveOutput
    {
        public GTReserveResult Result { get; set; }
        public List<GTReserveError> Errors { get; set; }
    }

    public class GTReserveError
    {
        public string ErrorText { get; set; }
    }
    public class GTReserveResult
    {
        public string ProductId { get; set; }
        public string BasketId { get; set; }
        public string BasketSuppRef { get; set; }
        public string BasketStatus { get; set; }
        public List<GTReserveResultBasket> BasketItem { get; set; }
        public string TotalPrice { get; set; }
        public string ExpiryMinutes { get; set; }
    }
    public class GTReserveResultBasket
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
