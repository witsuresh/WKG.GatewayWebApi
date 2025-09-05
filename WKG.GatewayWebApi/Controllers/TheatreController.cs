using Microsoft.AspNetCore.Mvc;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.Theatre.Core.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TheatreController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMTheatreService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public TheatreController(ISSMTheatreService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion

        /*Controller method to get theatre availability details*/
        [HttpPost("TheatreAvailability")]
        public async Task<AvailabilityOutput> GetAvailabilityAsync([FromBody] AvailabilityInput input)
        {
            return await this._service.GetAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to Reserve Theatre Ticket*/
        [HttpPost("TheatreReserveTicket")]
        public async Task<ReserveOutput> TheatreReserveAsync([FromBody] ReserveInput input)
        {
            return await this._service.TheatreReserveAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
    }
}