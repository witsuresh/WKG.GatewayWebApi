using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class UberRefreshInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
        public string? UsrId { get; set; }
        public bool UberPin { get; set; }
    }

    public class UberRefreshOutput
    {
        public string Status { get; set; }
        public string Errors { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
    }

    public class UberApiRespone
    {
        public string request_id { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public string rider_tracking_url { get; set; } = string.Empty;
        public directed_dispatch_info? directed_dispatch_info { get; set; }
        public string Error { get; set; } = string.Empty;
    }

    public class directed_dispatch_info
    {
        public string? dispatch_pin { get; set; } = string.Empty;
    }

}
