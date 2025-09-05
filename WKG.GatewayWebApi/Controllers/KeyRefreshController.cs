using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.GatewayWebApi.Core;
using WKG.GatewayWebApi.Model;
using WKL.Data;

namespace WKG.GatewayWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KeyRefreshController : WKLBaseController
    {
        private readonly ISSMService _service;
        private readonly IConfiguration _configurationSource;

        public KeyRefreshController(ISSMService service, IConfiguration configurationSource)
        {
            this._service = service;
            _configurationSource = configurationSource;
        }


        [HttpGet("AddSSMConfiguration")]
        public string AddSSMConfiguration()
        {
            try
            {

                var configurationManager = this._configurationSource as IConfigurationRoot;
                configurationManager.Reload();

                //await Task.Delay(10000);
                //var settingsSection = this._configurationSource.GetSection("NAME");
                //if (settingsSection != null)
                //{
                //    try
                //    {
                //        var ss = settingsSection.Get<string>();
                //    }
                //    catch { }
                //}



            }
            catch (Exception ex)
            {
            }
            return "Configuration updated successfully.";
        }



        //[HttpGet("UpdateConfiguration")]
        //public async Task<string> UpdateConfiguration()
        //{
        //    try
        //    {         

        //        var configurationManager =this._configurationSource as IConfigurationRoot;
        //        configurationManager.Reload();

        //        await Task.Delay(10000);
        //        var settingsSection = this._configurationSource.GetSection("NAME");
        //        if (settingsSection != null)
        //        {
        //            try
        //            {
        //                var ss = settingsSection.Get<string>();
        //            }
        //            catch { }
        //        }



        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //    return "Configuration updated successfully.";
        //}

    }
}
