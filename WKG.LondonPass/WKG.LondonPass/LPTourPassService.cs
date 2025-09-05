using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Text;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;
using WKG.TourPass;
using WKG.TourPass.Core.Domain;

namespace WKG.LondonPass
{
    public class LPTourPassService: ITourPassService
    {
        #region elements
        ILogger<LPTourPassService> _logger = null;
        Config _configInfo = null;
        #endregion

        #region Contructor

        public LPTourPassService(ILogger<LPTourPassService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion

        #region PublicMethods

        /*Method to Cancel LondonPass tickets*/
        public async Task<TourPassOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input)
        {
            var output = new TourPassOutput<SupplierCancelOutput>();
            output.Log = new List<ApiLogItem>();
            SupplierCancelOutput suppOutput = new SupplierCancelOutput();
            suppOutput.OthSrvRqstNo = input.OthSrvRqstNo;
            suppOutput.OthSrlNo = input.OthSrlNo;
            try
            {
                List<LogDetails> LogDetailss = new List<LogDetails>();
                string result = await Webapicall("rest/commerce/v1/trade/order/cancel");
                LogDetails logDetails = new LogDetails();
                logDetails.Request = this._configInfo.json_txt.ToString();
                logDetails.Response = result;
                LogDetailss.Add(logDetails);
                suppOutput.LogDetails = LogDetailss;

                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = this._configInfo.json_txt.ToString();
                Request.Logdt = DateTime.Now;
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now;
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                if (result != "" && !result.Contains("×"))
                {
                    output.Status = true;
                    suppOutput.Status = "C";
                }
                else
                {
                    JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                    if (errmsg.ContainsKey("message"))
                    {
                        suppOutput.Error = errmsg["message"].ToString();
                    }
                    else
                    {
                        suppOutput.Error = result;
                    }
                    output.Status = false;
                }
            }

            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.Error = ex.Message.ToString();
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/TourBookAsync", Logdt = DateTime.Now } });
            }
            output.Result = suppOutput;
            return await Task.FromResult<TourPassOutput<SupplierCancelOutput>>(output);
        }


        /*Method to book London pass tickets*/
        public async Task<TourPassOutput<List<SuppOutput>>> TourPassBookAsync(BookingInput input, int req_cnt)
        {
            var output = new TourPassOutput<List<SuppOutput>>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            SuppOutput suppOutput = new SuppOutput();
            output.Log = new List<ApiLogItem>();
            try
            {
                string res=await Webapicall("rest/commerce/v1/trade/order");
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = this._configInfo.json_txt.ToString();
                Request.Logdt = DateTime.Now;
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = res;
                Response.Logdt = DateTime.Now;  
                apiLogItem.Response = Response;
                suppOutput.js_res = res.ToString();
                suppOutput.SuppMapId = "LP";
                suppOutput.js_req = this._configInfo.json_txt.ToString();
                suppOutput.js_res = res;
                suppOutput.OthSrlNo = "1";
                suppOutput.req_cnt = req_cnt;
                suppOutput.OfflnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclPlcy).ToString();
                suppOutput.OfflnCnclRfnd = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclRfnd.ToString()).ToString();
                output.Log.Add(apiLogItem);
                if (res != "" && !res.Contains("×"))
                {

                    LondonPassBkgRes londonPassBkgRes = JsonConvert.DeserializeObject<LondonPassBkgRes>(res);
                    if (londonPassBkgRes.successStatus)
                    {
                        suppOutput.TicketNo = londonPassBkgRes.orderDetails.orderNumber.ToString();
                        output.Status = true;
                    }
                    else
                    {
                        suppOutput.TicketNo = "";
                        suppOutput.Errors = "Booking Failed";
                        output.Status = false;
                    }
                }
                else
                {
                    try
                    {
                        JObject errmsg = JObject.Parse(res.Substring(1).ToString());
                        suppOutput.Errors = errmsg["message"].ToString();
                        output.Status = false;
                    }
                    catch(Exception ex)
                    {
                        output.Status = false;
                        suppOutput.Errors = (res != "" ? res.Replace("×", "") : "Result from Api is Empty");
                    }
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.Errors = ex.Message.ToString();
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/TourBookAsync", Logdt = DateTime.Now } });
            }
            suppOutputs.Add(suppOutput);
            output.Result = suppOutputs;
            return await Task.FromResult<TourPassOutput<List<SuppOutput>>>(output);
        }
        #endregion

        #region Calling London Pass supplier services
        public async Task<string> Webapicall(string url)
        {
            string response = string.Empty;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpContent c = new StringContent(this._configInfo.json_txt, Encoding.UTF8, "application/json");
                var t = Task.Run(() => PostOrder(c, url));
                t.Wait();
                response = t.Result;

            }
            catch (Exception ex)
            {
                return "×" + ex.Message.ToString();
            }
            return response;
        }

        protected async Task<string> PostOrder(HttpContent c, string uripart)
        {
            var response = string.Empty;
            using (var httpClient = new HttpClient())
            {
                HttpRequestMessage request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(this._configInfo.end_pnt_url + uripart.Trim()),
                    Content = c
                };

                var base64authorization = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{this._configInfo.end_pnt_key1}:{this._configInfo.end_pnt_key2}"));
                request.Headers.Add("Authorization", $"Basic {base64authorization}");

                HttpResponseMessage result = await httpClient.SendAsync(request);
                if (result.IsSuccessStatusCode)
                {
                    response = await result.Content.ReadAsStringAsync();
                }
                else
                {
                    response = "×";
                    response += await result.Content.ReadAsStringAsync();
                }
            }
            return response;
        }

        #endregion
    }
}