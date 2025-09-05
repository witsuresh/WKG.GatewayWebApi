using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Theatre.Core.Domain
{
    public class DeliverTypeResponse
    {
        public DeliveryTypeApiResponse ApiResponse { get; set; } = new DeliveryTypeApiResponse();
        public List<DeliveryTypeError> Errors { get; set; } = new List<DeliveryTypeError>();
    }

    //"DeliveryTypes": [
    //    {
    //        "DeliveryTypeId": 5,
    //        "DeliveryTypeName": "E-Tickets",
    //        "DeliveryTypePrice": 0.0000
    //    }
    //]
    public class DeliveryTypeApiResponse
    {
        public List<DeliveryType> DeliveryTypes { get; set; } = new List<DeliveryType>();
    }

    public class DeliveryType
    {
        public string DeliveryTypeId { get; set; }
        public string DeliveryTypeName { get; set; }
        public double DeliveryTypePrice { get; set; }
    }

    public class DeliveryTypeError
    {
        public string ErrorText { get; set; }
    }

}
