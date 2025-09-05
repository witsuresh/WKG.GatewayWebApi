using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;
using WKG.PDQ.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMPDQService
    {
        Task<PDQOutput> Sale(SessionInfo sessionInfo, PDQInput input);
        Task<PDQReversalOutput> SaleReversal(SessionInfo sessionInfo, PDQReversalInput input);
        Task<PDQStatusOutput> GetResult(SessionInfo sessionInfo, PDQStatusInput input);
    }
}
