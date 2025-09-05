using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class UberDetails
    {
        public string SuppMapId { get; set; }
        public List<UberTransfer> Transfer { get; set; }
        public List<UberError> Errors { get; set; }
    }

    public class UberError
    {
        public string ErrorText { get; set; }
    }

    public class UberTransfer
    {
        public string Lang { get; set; }
        public TransferDtls TransferDtls { get; set; }
        public List<TransferProduct> Product { get; set; }
        public List<VchlDtls> VchlDtls { get; set; }
    }
    public class TransferDtls
    {
        public string UberBkngFee { get; set; }
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string CancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string UberAllCars { get; set; }
        public string ubr_supp { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
        public string UbrBkngfeeDsply { get; set; }     


    }
    public class TransferProduct
    {
        public string JourneyTyp { get; set; }
        public string ProdId { get; set; }
    }
    public class VchlDtls
    {
        public string VchlId { get; set; }
        public string NoOfLuggage { get; set; }
    }

}
