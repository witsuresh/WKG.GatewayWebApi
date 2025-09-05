using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.PDQ.Core;
using WKG.PDQ.Core.Domain;

namespace WKG.HandPoint
{
    public class HandPointService : IPDQService
    {
        #region elements

        ILogger<HandPointService> _logger = null;
        Config _configInfo = null;

        #endregion

        #region Constructor
        public HandPointService( ILogger<HandPointService> logger, Config configJson )
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion



        public async Task<PDQApiCls<ApiPDQStatusOutput>> ApiGetResult( PDQStatusInput input )
        {
            var output = new PDQApiCls<ApiPDQStatusOutput>();
            output.Log = new List<ApiLogItem>();
            string result = string.Empty;
            string request = $"{_configInfo.end_pnt_url}transaction-result/{input.TransactionId}";
            var log = new ApiLogItem();
            try
            {
                result = await ExecuteApiGET($"transaction-result/{input.TransactionId}");
                if (result != "" && !result.Contains("×"))
                {
                    output.Result = result.ToJsonObject<ApiPDQStatusOutput>();
                    output.Status = true;
                    log = AddApiLog(result, request, "HandPointService/ApiGetResult");
                }
                else
                {
                    output.Result = new ApiPDQStatusOutput();
                    string error = HandleApiError(result);
                    output.Result.Errors.Add(error);
                    log = AddApiLog(result, request, "HandPointService/ApiGetResult", true, error, error);
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                log = AddApiLog(result, request, "HandPointService/ApiGetResult", true, ex.Message, ex.ToString());
            }
            finally
            {
                output.Log.Add(log);
            }
            return output;
        }

        public async Task<PDQApiCls<ApiPDQOutput>> ApiSale( PDQInput input )
        {
            var output = new PDQApiCls<ApiPDQOutput>();
            output.Log = new List<ApiLogItem>();
            string result = string.Empty;
            string request = string.Empty;
            var log = new ApiLogItem();
            var apiRequest = new ApiPDQInput
            {
                operation = input.operation,
                serial_number = input.SerialNumber,
                terminal_type = input.TerminalType,
                customerReference = input.CustomerReference,
                transactionReference = input.TransactionReference,
                duplicate_check = true,
                amount = $"{Convert.ToInt32(Convert.ToDouble(input.Amount) * 100)}",
                currency = input.Currency,
                bypassOptions = new ByPassOptions { pinBypass = true, signatureBypass = true }
            };
            try
            {
                result = await ExecuteApiPOST("transactions", apiRequest.ToJsonText());
                request = $"{_configInfo.end_pnt_url}transactions, RequestBody:{apiRequest.ToJsonText()}";
                if (result != "" && !result.Contains("×"))
                {
                    output.Result = result.ToJsonObject<ApiPDQOutput>();
                    output.Status = true;
                    log = AddApiLog(result, request, "HandPointService/ApiSale");
                }
                else
                {
                    output.Result = new ApiPDQOutput();
                    string error = HandleApiError(result);
                    output.Result.Errors.Add(error);
                    log = AddApiLog(result, request, "HandPointService/ApiSale", true, error, error);
                    //output.Log.Add(AddApiLog(result, request, "HandPointService/ApiSale", true, error, error));
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Result = new ApiPDQOutput();
                log = AddApiLog(result, request, "HandPointService/ApiSale", true, ex.Message, ex.ToString());
                output.Log.Add(AddApiLog(result, request, "HandPointService/ApiSale", true, ex.Message, ex.ToString()));
            }
            finally
            {
                output.Log.Add(log);
            }
            return output;
        }

        public async Task<PDQApiCls<ApiPDQReversalOutput>> ApiSaleReversal( PDQReversalInput input )
        {
            var output = new PDQApiCls<ApiPDQReversalOutput>();
            output.Log = new List<ApiLogItem>();
            string result = string.Empty;
            string request = string.Empty;
            var log = new ApiLogItem();
            var apiRequest = new ApiPDQReversalInput
            {
                operation = input.operation,
                serial_number = input.SerialNumber,
                terminal_type = input.TerminalType,
                duplicate_check = true,
                customerReference = input.CustomerReference,
                transactionReference = input.TransactionReference,
                amount = $"{Convert.ToInt32(Convert.ToDouble(input.Amount) * 100)}",
                currency = input.Currency,
                originalTransactionId = input.OriginalTransactionId,
            };
            try
            {
                result = await ExecuteApiPOST("transactions", apiRequest.ToJsonText());
                request = $"{_configInfo.end_pnt_url}transactions, RequestBody:{apiRequest.ToJsonText()}";
                if (result != "" && !result.Contains("×"))
                {
                    output.Result = result.ToJsonObject<ApiPDQReversalOutput>();
                    output.Status = true;
                    log = AddApiLog(result, request, "HandPointService/ApiSaleReversal");
                }
                else
                {
                    output.Result = new ApiPDQReversalOutput();
                    string error = HandleApiError(result);
                    output.Result.Errors.Add(error);
                    log = AddApiLog(result, request, "HandPointService/ApiSaleReversal", true, error, error);
                    output.Status = false;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Result = new ApiPDQReversalOutput();
                log = AddApiLog(result, request, "HandPointService/ApiSaleReversal", true, ex.Message, ex.ToString());
            }
            finally
            {
                output.Log.Add(log);
            }

            return output;
        }


        #region private method

        // Handpoint GET Method
        private async Task<string> ExecuteApiGET( string Url )
        {
            string output = string.Empty;
            try
            {
                using var client = new HttpClient();
                Uri baseUri = new Uri(_configInfo.end_pnt_url);
                Uri fullUri = new Uri(baseUri, Url);
                var request = new HttpRequestMessage(HttpMethod.Get, fullUri.ToString());
                request.Headers.Add("ApiKeyCLoud", _configInfo.end_pnt_key1);
                var response = await client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    output = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    output = "×";
                    output += await response.Content.ReadAsStringAsync();
                }
                response.Dispose();
                client.Dispose();
                return output;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        // Handpoint POST Method
        private async Task<string> ExecuteApiPOST( string Url, string body )
        {
            string output = string.Empty;
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("ApiKeyCLoud", _configInfo.end_pnt_key1);
                HttpContent content = new StringContent(body, Encoding.UTF8, "application/json");
                Uri baseUri = new Uri(_configInfo.end_pnt_url);
                Uri fullUri = new Uri(baseUri, Url);
                var response = await client.PostAsync(fullUri.ToString(), content);
                if (response.IsSuccessStatusCode)
                {
                    output = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    output = "×";
                    output += await response.Content.ReadAsStringAsync();
                }
                response.Dispose();
                client.Dispose();
                return output;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        // Handpoint Error handling
        private string HandleApiError( string result )
        {
            if (string.IsNullOrEmpty(result))
            {
                return "Result from Api is Empty";
            }
            try
            {
                string jsonString = result.StartsWith("×") ? result.Substring(1) : result;
                var errorObject = jsonString.ToJsonObject<JObject>();
                if (errorObject == null)
                {
                    return "Unable to parse error response";
                }
                string[] errorPaths = new string[]{"error.message.message","error.message","message",null};
                foreach (var path in errorPaths)
                {
                    try
                    {
                        if (path == null)
                        {
                            return errorObject.ToString();
                        }

                        var token = errorObject.SelectToken(path);
                        if (token != null)
                        {
                            return token.ToString();
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
                return "Failed to Parse";
            }
            catch (JsonException)
            {
                return $"Failed to parse error response: {result}";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Log Handler
        private ApiLogItem AddApiLog(string Response, string Request, string Method, bool IsError = false,string ErrorMsg = "",string ErrorDetail = "")
        {
            var logItem = new ApiLogItem {
                Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = Response, Logdt = DateTime.Now },
                Request = new ApiRequest { Logdt = DateTime.Now, RequestType = ApiRequestTypes.ApiRequest, RequestStr = Request }
            };
            if (IsError)
            {
                logItem.Error = new ErrorLog
                {
                    ErrorType = ErrorLogTypes.Exception,
                    ErrorMessage = ErrorMsg,
                    ErrorDetail = ErrorDetail,
                    ErrorMethodName = Method,
                    Logdt = DateTime.Now
                };
            }
            return logItem;
        }
        #endregion
    }
}
