using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;
using WKL.Service.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TourController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMTourService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public TourController(ISSMTourService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion


        /*Controller method to get TUI tour availability details*/
        [HttpPost("TourAvailability")]
        public async Task<AvailabilityOutput> GetAvailabilityAsync([FromBody] AvailabilityInput input)
        {
            return await this._service.GetAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get BigBus tour availability details*/
        [HttpPost("BigBusTourAvailability")]
        public async Task<BigBusAvailabilityOutput> GetBigBusAvailabilityAsync([FromBody] BigBusAvailabilityInput input)
        {
            return await this._service.GetBigBusAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get TUI Pickup details*/
        [HttpPost("PickUp")]
        public async Task<TUIOtherServiceOutput> GetTuiPickupAsync([FromBody] TUIOtherServiceInput input)
        {
            return await this._service.GetTuiPickupAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get BigBus Confirm Availability details*/
        [HttpPost("BigBusConfirmAvailability")]
        public async Task<BigBusConfirmAvailabilityOutput> GetConfirmAvailabilityAsync([FromBody] BigBusConfirmAvailabilityInput input)
        {
            return await this._service.GetConfirmAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get TUI tickets Reserve details*/
        [HttpPost("ReserveTour")]
        public async Task<ReserveOutput> TourReserveAsync([FromBody] ReserveInput input)
        {
            return await this._service.TourReserveAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get BigBus tickets Reserve details*/
        [HttpPost("BigBusReserveTour")]
        public async Task<BigBusReserveOutput> BigBusTourReserveAsync([FromBody] BigBusReserveInput input)
        {
            return await this._service.BigBusTourReserveAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get TUI Availability Dates details*/
        [HttpPost("TUIAvailabilityDates")]
        public async Task<TUIAvailabilityDatesOutput> TUIAvailabilityDates([FromBody] TUIAvailabilityDatesInput input)
        {
            return await this._service.TUIAvailabilityDates(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get TUICancellation Policy details*/
        [HttpPost("TUICancellationPolicy")]
        public async Task<TUICancellationPolicyOutput> TUICancellationPolicy([FromBody] TUICancellationPolicyInput input)
        {
            return await this._service.TUICancellationPolicy(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        [HttpPost("TUIExtraParticipantInfo")]
        public async Task<ExtraParticipantInfoOutput> TUIExtraParticipantInfo([FromBody] ExtraParticipantInfoInput input)
        {
            return await this._service.TUIExtraParticipantInfo(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to get Golden tour availability details*/
        [HttpPost("GTTourAvailability")]
        public async Task<GTAvailabilityOutput> GetGoldenTourAvailabilityAsync([FromBody] GTAvailabilityInput input)
        {
            return await this._service.GetGTAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        /*Controller method to get Golden tours Availability Dates details*/
        [HttpPost("GTAvailabilityDates")]
        public async Task<GTAvailabilityDatesOutput> GTAvailabilityDatesAsync([FromBody] GTAvailabilityDatesInput input)
        {
            return await this._service.GTAvailabilityDatesAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        /*Controller method to get Tooth bus availability details*/
        [HttpPost("TBTourAvailability")]
        public async Task<TBAvailabilityOutput> GetBigTourAvailabilityAsync([FromBody] TBAvailabilityInput input)
        {
            return await this._service.GetTBAvailabilityAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        /*Controller method to get Tooth bus Availability Dates details*/
        [HttpPost("TBAvailabilityDates")]
        public async Task<TBAvailabilityDatesOutput> TBAvailabilityDatesAsync([FromBody] TBAvailabilityDatesInput input)
        {
            return await this._service.TBAvailabilityDatesAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to get GT tickets Reserve details*/
        [HttpPost("GTReserveTour")]
        public async Task<GTReserveOutput> GTTourReserveAsync( [FromBody] GTReserveInput input )
        {
            return await this._service.GTTourReserveAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to get TB tickets Reserve details*/
        [HttpPost("TBReserveTour")]
        public async Task<TBReserveOutput> TBTourReserveAsync( [FromBody] TBReserveInput input )
        {
            return await this._service.TBTourReserveAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
    }
}
