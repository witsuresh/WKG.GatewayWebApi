using Microsoft.AspNetCore.Mvc;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.Transfer.Core.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMCoachService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion


        #region Constructor
        public CoachController(ISSMCoachService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion


        /*Controller method to get Connected Station details*/
        [HttpPost("DbConnectedStnDtls")]
        public async Task<DbConnectedStationOutput> GetConnectedStationDtlsAsync([FromBody] DbConnectedStationInput input)
        {
            return await this._service.GetConnectedStationDtlsAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Search Trips*/
        [HttpPost("DBAvailablity")]
        public async Task<DbAvailablityOutput> DBAvailablity( [FromBody] DbAvailablityInput input )
        {
            return await this._service.DBAvailablity(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Check for Vacancy or trip and Ancillary options*/
        [HttpPost("DBTripVacancy")]
        public async Task<DbVacancyOutput> DBTripVacancy( [FromBody] DbVacancyInput input )
        {
            return await this._service.DbTripVacancy(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Reserve trip*/
        [HttpPost("DBTripReservation")]
        public async Task<DbReservationOutput> DBTripReservation( [FromBody] DbReservationInput input )
        {
            return await this._service.DbTripReservation(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Reserve cancel*/
        [HttpPost("DBReservationCancel")]
        public async Task<DbReservationCancelOuput> DBReservationCancel( [FromBody] DbReservationCancelInput input )
        {
            return await this._service.DBReservationCancel(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Booking status refresh*/
        [HttpPost("DbBookingStatusRefresh")]
        public async Task<DbBookingDetailsOutput> DbBookingStatusRefresh( [FromBody] DbBookingDetailsInp input )
        {
            return await this._service.DbBookingStatusRefresh(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Reserve cancel*/
        [HttpPost("DbVoucherDetails")]
        public async Task<DbVoucherDetailsOutput> DbVoucherDetails( [FromBody] DbVoucherDetailsInput input )
        {
            return await this._service.DbVoucherDetails(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
    }
}
