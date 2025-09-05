using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class MajentaDetails
    {
        public string SuppMapId { get; set; }
        public List<MajentaTransferDetails> Transfer { get; set; }
        public List<MajentaError> Errors { get; set; }
    }

    public class MajentaError
    {
        public string ErrorText { get; set; }
    }

    public class MajentaTransferDetails
    {
        public string Lang { get; set; }
        public MajentaTransferDtls TransferDtls { get; set; }
        public List<TransferProduct> Product { get; set; }
        public List<MajentaVchlDtls> VchlDtls { get; set; }
    }

    public class MajentaTransferDtls
    {
        public string MaxPax { get; set; }
        public string MaxCheckin { get; set; }
        public string MaxCheckinSmall { get; set; }
        public string MaxXl { get; set; }
        public string MaxHandLuggage { get; set; }
        public string MajBkngFee { get; set; }
        public string email_req { get; set; }
        public string mobile_req { get; set; }
        public string ShrdVchlId { get; set; }
        public string CancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
    }
    public class MajentaVchlDtls
    {
        public string VchlId { get; set; }
        public string VchlDesc { get; set; }
        public string RtrnVchl { get; set; }
        public string SortOrder { get; set; }
        public string CarEco { get; set; }
        public string NoOfPassenger { get; set; }
        public string NoOfLuggage { get; set; }
        public string NoOfHandLuggage { get; set; }
        public string CarImage { get; set; }
        public string JourneyTime { get; set; }
    }
}
