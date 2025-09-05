using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.General.Core.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SSMController : WKLBaseController
    {
        #region Private Elements

        private readonly ISSMService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public SSMController(ISSMService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion

        #region Notifications
        /*         
         {
            "Name":"PROD",
            "Text": "welcome"
         }        
        */
        [HttpPost("SendMessage")]
        public async Task SendMessageAsync([FromBody] ChatMessageInput input)
        {
            await this._signalRNotifierService.SendMessageAsync<string>(input.Name, input.Text);
        }

        /*         
            {
                "Name":"PROD",
                "Text": "welcome user",
                "Groups":
                 [ 
                    "wit001",
                    "wit002"
                 ]
            }        
        */
        [HttpPost("SendGroupMessage")]
        public async Task SendGroupMessageAsync([FromBody] ChatMessageInput input)
        {
            await this._signalRNotifierService.SendMessageAsync<string>(input.Groups, input.Name, input.Text);
        }


        /*Controller Method to Update SSM Refresh Details called from signalR*/
        [HttpGet("ReceiveMessage")]
        public async Task ReceiveMessageAsync([Required] string SSMId, [Required] string MessageType, [Required] bool Status)
        {
            await this._service.ReceiveMessageAsync(this.GetSessionInfo(), SSMId, MessageType, Status).ConfigureAwait(false);
        }
        #endregion

        /*Controller Method to get LTD Product Details*/
        [HttpGet("GetLTDProductDetails")]
        public async Task<LTDProductDetails> GetLTDProductDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired="True")
        {
            return await this._service.GetLTDProductDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get TUI Product Details*/
        [HttpGet("GetTUIProductDetails")]
        public async Task<TUIProductDetails> GetTUIProductDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetTUIProductDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Home Page Details*/
        [HttpGet("GetHomeDetails")]
        public async Task<HomeDetails> GetHomeDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetHomeDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Flight Details*/
        [HttpGet("GetFlightDetails")]
        public async Task<FlightDetails> GetFlightDetails([Required] string Poscd, [Required] string SSMId, string? ArptIata, string EncodeRequired = "True")
        {
            return await this._service.GetFlightDetails(this.GetSessionInfo(), Poscd, SSMId, ArptIata, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Big Bus Details*/
        [HttpGet("GetBigBusDetails")]
        public async Task<BGS_BigBus> GetBigBusDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetBigBusDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Uber Details*/
        [HttpGet("GetUberDetails")]
        public async Task<UberDetails> GetUberDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetUberDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Majenta Details*/
        [HttpGet("GetMajentaDetails")]
        public async Task<MajentaDetails> GetMajentaDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetMajentaDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get LondonPass Details*/
        [HttpGet("GetLondonPassDetails")]
        public async Task<LondonPassDetails> GetLondonPassDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetLondonPassDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get ExplorerPass Details*/
        [HttpGet("GetExplorerPassDetails")]
        public async Task<LondonPassDetails> GetExplorerPassDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetExplorerPassDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Booking Details*/
        [HttpPost("FindBookings")]
        public async Task<FindBookingOutput> FindBookings([FromBody] FindBookingInput input)
        {
            return await this._service.FindBookings(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller Method to get Booking Details to print*/
        [HttpPost("BookingReceipt")]
        public async Task<BookingReceiptOutput> BookingReceipt([FromBody] BookingReceiptInput input)
        {
            return await this._service.BookingReceipt(this.GetSessionInfo(), input).ConfigureAwait(false);
        }


        /*Controller Method to get label Details*/
        [HttpGet("GetLabelDetails")]
        [Produces("application/json")]
        public async Task<Dictionary<string, object>> GetLabelDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetLabelDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Dial Code Details*/
        [HttpGet("GetDialCode")]
        public async Task<List<DialCode>> GetDialCode([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetDialCode(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }


        /*Controller Method to get Transfer Hybrid Filter Details*/
        [HttpGet("TransferHybridFilter")]
        public async Task<List<TransferFilter>> TransferHybridFilter([Required] string Poscd, [Required] string SSMId)
        {
            return await this._service.TransferHybridFilter(this.GetSessionInfo(), Poscd, SSMId).ConfigureAwait(false);
        }


        /*Controller Method to get Transfer EShuttle Filter Details*/
        [HttpGet("TransferEshuttleFilter")]
        public async Task<List<TransferFilter>> TransferEshuttleFilter([Required] string Poscd, [Required] string SSMId)
        {
            return await this._service.TransferEshuttleFilter(this.GetSessionInfo(), Poscd, SSMId).ConfigureAwait(false);
        }

        [HttpPost("WKGDiscount")]
        public async Task<WKGPromoOutput> WKGDiscount([FromBody] WKGPromoInput input)
        {
            return await this._service.WKGDiscount(this.GetSessionInfo(), input).ConfigureAwait(false);
        }

        /*Controller Method to get Golden Tours Details*/
        [HttpGet("GetGTDetails")]
        public async Task<GoldenToursDetails> GetGoldenToursDetails( [Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True" )
        {
            return await this._service.GetGoldenToursDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }

        /*Controller Method to get Tooth Bus Details*/
        [HttpGet("GetTBDetails")]
        public async Task<ToothBusDetails> GetToothBusDetails( [Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True" )
        {
            return await this._service.GetToothBusDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }

        /*Controller Method to get TourCatergory Details*/
        [HttpGet("TourCategories")]
        public async Task<TourCategoryDetails> TourCategories( [Required] string Poscd, [Required] string SSMId, [Required] string Langcd, string EncodeRequired = "True" )
        {
            return await this._service.TourCategories(this.GetSessionInfo(), Poscd, SSMId, Langcd, EncodeRequired).ConfigureAwait(false);
        }

        /*Controller Method to get Dynamic Config Details*/
        [HttpGet("GetDynamicConfigDetails")]
        public async Task<DynamicConfig> GetDynamicConfigDetails([Required] string Poscd, [Required] string SSMId)
        {
            return await this._service.GetDynamicConfigDetails(this.GetSessionInfo(), Poscd, SSMId).ConfigureAwait(false);
        }

        /*Controller Method to get Distribusion Details*/
        [HttpGet("GetDbDetails")]
        public async Task<DistribusionDetails> GetDistribusionDetails([Required] string Poscd, [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetDistribusionDetails(this.GetSessionInfo(), Poscd, SSMId, EncodeRequired).ConfigureAwait(false);
        }

        /*Controller Method to get Terms and Condition Details*/
        [HttpGet("SSMTrmsAndCndtn")]
        public async Task<TermsAndCondition> GetTermsAndCondition([Required] string Poscd, [Required] string SSMId, [Required] string SuppMapId)
        {
            return await this._service.GetTermsAndCondition(this.GetSessionInfo(), Poscd, SSMId, SuppMapId).ConfigureAwait(false);
        }

    }
}
