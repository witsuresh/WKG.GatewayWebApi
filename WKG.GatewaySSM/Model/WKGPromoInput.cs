using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class WKGPromoInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string DiscntCd { get; set; }
        public List<PromoDiffDtls> DiffDtls { get; set; }
    }

    public class PromoDiffDtls
    {
        public string ProductIndex { get; set; }
        public string ProductCd { get; set; }
        public string ItemQty { get; set; }
        public string ItemPrice { get; set; }
        public string DiffrtCd { get; set; }
        public string SuppMapId { get; set; }
        public string BasketId { get; set; }
    }
}
