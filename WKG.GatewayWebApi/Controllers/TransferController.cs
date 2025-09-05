using Microsoft.AspNetCore.Mvc;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.General.Core.Domain;
using WKG.Transfer.Core.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransferController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMTransferService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public TransferController(ISSMTransferService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion


        /*Controller method to get transfer availability details*/
        [HttpPost("GetAvailability")]
        public async Task<TransferAvailabilityResponse> GetAvailabilityAsync([FromBody] TransferAvailabilityRequest input)
        {
            return await this._service.TransferAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get Uber Pickup details*/
        [HttpPost("GetUberPickup")]
        public async Task<UberPickupOutput> GetUberPickupAsync([FromBody] UberPickupInput input)
        {
            return await this._service.GetUberPickupAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        [HttpPost("FetchStatusMj")]
        public async Task<MajentaRefreshOutput> FetchStatusMj([FromBody] MajentaRefreshInput input)
        {
            return await this._service.FetchStatusMajenta(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        [HttpPost("FetchStatusUb")]
        public async Task<UberRefreshOutput> FetchStatusUber( [FromBody] UberRefreshInput input )
        {
            return await this._service.FetchStatusUber(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
    }
}