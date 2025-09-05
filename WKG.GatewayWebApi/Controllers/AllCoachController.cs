using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllCoachController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMAllCoachServices _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion


        #region Constructor
        public AllCoachController(ISSMAllCoachServices service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion


        /*Controller Method to get National Express  Details*/
        [HttpPost("GetNXDtls")]
        public async Task<NationalExpDtls> GetNxDetails([FromBody] NationalExpInput input)
        {
            return await this._service.GetNxDetails(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller Method to get Availability*/
        [HttpPost("GetAval")]
        public async Task<CoachAvalRes> GetCoachAvailAsync([FromBody] CoachAvalReq input)
        {
            return await this._service.GetCoachAvailAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller Method to get Availability*/
        [HttpPost("GetFare")]
        public async Task<CoachFareOutput> GetCoachFareAsync([FromBody] FareReq input)
        {
            return await this._service.GetCoachFareAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

    }
}
