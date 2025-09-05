using Microsoft.AspNetCore.Mvc;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.PDQ.Core.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PDQController : WKLBaseController
    {       

        #region Private Elements

        private readonly ISSMPDQService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public PDQController(ISSMPDQService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion

        [HttpPost("Sale")]
        public async Task<PDQOutput> Sale([FromBody] PDQInput input)
        {
            return await this._service.Sale(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        [HttpPost("SaleReversal")]
        public async Task<PDQReversalOutput> SaleReversal([FromBody] PDQReversalInput input)
        {
            return await this._service.SaleReversal(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        [HttpPost("GetResult")]
        public async Task<PDQStatusOutput> GetResult([FromBody] PDQStatusInput input)
        {
            return await this._service.GetResult(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


    }
}
