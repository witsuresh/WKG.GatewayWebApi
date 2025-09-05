using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using Microsoft.AspNetCore.Mvc;
using WKL.Service.Domain;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController : WKLBaseController
    {
        #region Private Elements

        private readonly ISampleService _service;
        private readonly ISignalRNotifierService _signalRNotifierService;
        #endregion

        #region Constructor

        public SampleController(ISampleService service, ISignalRNotifierService signalRNotifierService)
        {
            this._service = service;
            this._signalRNotifierService = signalRNotifierService;
        }

        #endregion

        #region Public Methods

        [HttpPost("GetPageDataAsync")]
        public async Task<PageInfo<BaseObject<string>>> GetPageDataAsync([FromBody] ProductObject.PageSearchInfo input)
        {
            return await this._service.GetPageDataAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        [HttpPost("GetSearchDataAsync")]
        public async Task<List<BaseObject<string>>> GetSearchDataAsync([FromBody] ProductObject.SimpleSearchInput input)
        {
            return await this._service.GetSearchDataAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        [HttpPost("GetProductsAsync")]
        public async Task<List<ProductObject.Product>> GetProductsAsync([FromBody] ProductObject.SearchInput input)
        {
            return await this._service.GetProductsAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        [HttpPost("SaveAsync")]
        public async Task<OperationStatus> SaveAsync([FromBody] ProductObject.Product input)
        {
            return await this._service.SaveAsync(this.GetSessionInfo(), input).ConfigureAwait(false);
        }
        [HttpPost("SendMessage")]
        public async Task SendMessageAsync([FromBody] ChatMessageInput input)
        {
            await this._signalRNotifierService.SendMessageAsync<string>(input.Name, input.Text);
        }

        #endregion
    }
}
