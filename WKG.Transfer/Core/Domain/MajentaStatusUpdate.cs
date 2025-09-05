using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{    
    public class MajentaRefreshInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
    }

    public class MajentaRefreshOutput
    {
        public string Status { get; set; }
        public string Errors { get; set; }
        public string OthSrvRqstNo { get; set; }
        public string OthSrlNo { get; set; }
    }

    public class MajentaApiResponse
    {
        public string ApiReponse { get; set; }
        public string Error { get; set; }
    }
}
