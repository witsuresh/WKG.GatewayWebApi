using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.PDQ.Core.Domain;

namespace WKG.PDQ.Core
{
    public interface IPDQService
    {
        Task<PDQApiCls<ApiPDQOutput>> ApiSale(PDQInput input);
        Task<PDQApiCls<ApiPDQReversalOutput>> ApiSaleReversal(PDQReversalInput input);
        Task<PDQApiCls<ApiPDQStatusOutput>> ApiGetResult(PDQStatusInput input);
    }
}
