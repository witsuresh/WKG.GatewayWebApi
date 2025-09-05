using Microsoft.AspNetCore.Mvc;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.General.Core;
using WKG.General.Core.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMCartService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public CartController(ISSMCartService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion

        /*Controller method to book cart*/
        [HttpPost("BookCart")]
        public async Task<BookingOutput> BookCartAsync([FromBody] BookingInput input)
        {
            return await this._service.BookAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get voucher details*/
        [HttpPost("GetVoucherDetails")]
        public async Task<List<VoucherDetails>> GetVoucherDetailsAsync([FromBody] VoucherInput input)
        {
            return await this._service.GetVoucherDetailsAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to Cancel cart*/
        [HttpPost("CancelCart")]
        public async Task<CancelOutput> CancelCartAsync([FromBody] CancelInput input)
        {
            return await this._service.CancelCartAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller method to get Refund policy*/
        [HttpPost("GetRefundPolicy")]
        public async Task<RefundOutput> GetRefundPolicy([FromBody] CancelInput input)
        {
            return await this._service.GetRefundPolicy(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Common Controller method to get Refund policy*/
        [HttpPost("GetAllRefundPolicy")]
        public async Task<RefundOutputAll> GetAllRefundPolicy([FromBody] CancelInput input)
        {
            return await this._service.GetAllRefundPolicy(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to get Refund policy*/
        [HttpPost("GetDbRefundPolicy")]
        public async Task<DbRefundOutput> GetDbRefundPolicy( [FromBody] DbRefundInput input )
        {
            return await this._service.DbCancellationCondition(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Booking status refresh*/
        [HttpPost("TicketRetry")]
        public async Task<TicketRetryOutput> TicketRetry([FromBody] TicketRetryInput input)
        {
            return await this._service.TicketRetry(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller method to Backend entry of Void payment*/
        [HttpPost("AutoVoidPayment")]
        public async Task<VoidPaymentOutput> AutoVoidPayment([FromBody] VoidPaymentInput input)
        {
            return await this._service.AutoVoidPayment(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
    }
}
