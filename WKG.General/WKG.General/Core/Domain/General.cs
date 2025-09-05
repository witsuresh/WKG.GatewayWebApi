using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public class DeliveryDetails
    {
        public string DeliveryCode { get; set; }
        public string DeliveryDescription { get; set; }
    }

    public class CommonApiResult<T>
    {
        public bool Status { get; set; }
        public T Result { get; set; }
    }
}
