using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : WKLBaseController
    {
        #region Private Elements

        private readonly IAIService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion
        public AIController(IAIService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }
        /*Controller Method to get AI product Details*/
        [HttpGet("GetProductsDetails")]
        public async Task<AIProductsDetails> GetProductsDetails( [Required] string SSMId, string EncodeRequired = "True")
        {
            return await this._service.GetProductsDetails(this.GetSessionInfo(), SSMId, EncodeRequired).ConfigureAwait(false);
        }
    }
}
