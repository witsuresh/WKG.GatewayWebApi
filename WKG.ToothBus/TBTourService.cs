using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Text;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.ToothBus.Interfaces;
using WKG.Tour.Core.Domain;
using WKG.Transfer.Core.Domain;

namespace WKG.ToothBus
{
    public class TBTourService : ITBTourService
    {
        ILogger<TBTourService> _logger = null;
        Config _configInfo = null;

        #region Contructor

        public TBTourService(ILogger<TBTourService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion
       

        public async Task<TourOutput<TourAvailabilityOutput>> GetAvailabilityAsync(TourAvailabilityInput input)
        {
            TourAvailabilityOutput tourAvailabilityOutput = new TourAvailabilityOutput();
            var output = new TourOutput<TourAvailabilityOutput>();
            TBAvailabilityInput inputTB = new TBAvailabilityInput();
            inputTB = input.TBAvailabilityInput;
            output.Log = new List<ApiLogItem>();
            try
            {
                ApiRequest req = new ApiRequest();
                req.RequestType = ApiRequestTypes.ApiRequest;
                var request = new ApiTBInput();
                request.productId = input.TBAvailabilityInput.ProductId;
                request.optionId = input.TBAvailabilityInput.OptionId;
                request.localDate = DateOnly.Parse(input.TBAvailabilityInput.Date).ToString("yyyy-MM-dd");

                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "availability" + JsonConvert.SerializeObject(request), Logdt = DateTime.Now } });

                //calling the ExecuteGTAsync method to get the API response 
                var resultApires = await ExecuteTBAsync("availability", request.ToJsonText());
                List<TBResult> TBResultList = new List<TBResult>();
                // checking for whether the api response is null 
                if (resultApires != "" && !resultApires.Contains("×"))
                {
                    TBAvailabilityOutput TBAvailabilityOutput = new TBAvailabilityOutput();
                    var response = JsonConvert.DeserializeObject<List<TBAvailabilityApi>>(resultApires);

                    foreach (var result in response)
                    {
                        TBResult tbr = new TBResult();
                        tbr.Id = result.id;
                        tbr.MaxUnits = result.maxUnits > 0 ? result.maxUnits.ToString() : string.Empty;
                        tbr.TimeCaption = (input.TBAvailabilityInput.ProductType == TBProductType.START_TIME && !string.IsNullOrEmpty(result.localDateTimeStart) ? result.localDateTimeStart.Split('T')[1].Substring(0, 5) : string.Empty);
                        tbr.TimeStart = (result.localDateTimeStart != null ? result.localDateTimeStart.Split('T')[1].Substring(0, 5) : string.Empty);
                        tbr.TimeEnd = (input.TBAvailabilityInput.ProductType == TBProductType.START_TIME || (input.TBAvailabilityInput.ProductType == TBProductType.OPENING_HOURS && !string.IsNullOrEmpty(result.localDateTimeEnd))) ? result.localDateTimeEnd.Split('T')[1].Substring(0, 5) : string.Empty;

                        switch (result.status)
                        {
                            case "AVAILABLE":
                                tbr.Vacancies = result.vacancies;
                                break;
                            case "FREESALE":
                                tbr.Vacancies = 35;
                                break;
                            case "SOLD_OUT":
                                tbr.Vacancies = 0;
                                break;
                            case "LIMITED":
                                tbr.Vacancies = 20;
                                break;
                            default:
                                tbr.Vacancies = 0;
                                break;
                        }
                        tbr.MeetingPoint = result.meetingPoint;
                        List<TBUnitPricing> upList = new List<TBUnitPricing>();
                        tbr.PickupPointReq = result.pickupRequired;
                        List<TBPickupPoint> pickupList = new List<TBPickupPoint>();

                        foreach (var upfor in result.unitPricing)
                        {
                            TBUnitPricing up = new TBUnitPricing();
                            up.UnitId = upfor.unitId;
                            up.RetailPrice = WKG.General.Extensions.LfRoundAmount(((upfor.retail / Math.Pow(10, upfor.currencyPrecision)).ToString()));
                            upList.Add(up);
                        }

                        foreach (var PuP in result.pickupPoints)
                        {
                            TBPickupPoint pickup = new TBPickupPoint();
                            pickup.Id = PuP.id;
                            pickup.Name = PuP.name;
                            pickup.Address = PuP.address;
                            pickup.Latitude = PuP.latitude.ToString();
                            pickup.Longitude = PuP.longitude.ToString();
                            pickup.PickupFrom = PuP.localDateTime != null ? PuP.localDateTime.Split('T')[1].Substring(0, 5) : string.Empty;
                            pickup.PickupTo = PuP.localDateTimeTo != null ? PuP.localDateTimeTo.Split('T')[1].Substring(0, 5) : string.Empty;
                            pickupList.Add(pickup);
                        }
                        tbr.UnitPricing = upList;
                        tbr.PickupPoint = pickupList;
                        TBResultList.Add(tbr);
                    };
                    TBAvailabilityOutput.Result = TBResultList;
                    tourAvailabilityOutput.TBAvailabilityOutput = TBAvailabilityOutput;
                    output.Result = tourAvailabilityOutput;
                    output.Status = true;

                }
                else
                {
                    tourAvailabilityOutput.TBAvailabilityOutput = new TBAvailabilityOutput() { Errors = new List<TB_Error> { new TB_Error { ErrorText = resultApires } } };
                    output.Result = tourAvailabilityOutput;
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = resultApires, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TBTourAvailability/GetAvailabilityAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TourAvailabilityOutput>>(output);
        }

        public async Task<TourOutput<TBAvailabilityDatesOutput>> TBTourAvailabilityDates(TBAvailabilityDatesInput input)
        {

            var output = new TourOutput<TBAvailabilityDatesOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                TBAvailabilityDatesOutput tbAvailabilityDates = new TBAvailabilityDatesOutput();
                ApiRequest req = new ApiRequest();
                req.RequestType = ApiRequestTypes.ApiRequest;
                var request = new TBAvailabilityDatesInputAPI();
                request.productId = input.productId;
                request.optionId = input.optionId;

                // Converting available month to interger value 
                int dtint = Convert.ToInt32(input.AvalMnths);

                // Calculate DateFrom by adding cutoff days from configuration
                var DateFrom = DateTime.Now.AddDays(Convert.ToInt32(this._configInfo.json_txt));
                if (DateFrom < DateTime.Now)
                {
                    DateFrom = DateTime.Now;
                }
                string dtfrom = DateFrom.ToString("yyyy-MM-dd");

                // Set dtto as the last day of the month after adding dtint months
                var dtto = new DateTime(DateFrom.Year, DateFrom.Month, 1).AddMonths(dtint - 1);
                var lastDayOfMonth = DateTime.DaysInMonth(DateFrom.Year, DateFrom.Month);

                // Adjust last day based on days in the target month
                if (DateTime.DaysInMonth(DateFrom.Year, DateFrom.Month) > DateTime.DaysInMonth(dtto.Year, dtto.Month))
                {
                    lastDayOfMonth = DateTime.DaysInMonth(dtto.Year, dtto.Month);
                }
                else
                {
                    lastDayOfMonth = DateTime.DaysInMonth(DateFrom.Year, DateFrom.Month);
                }
                // Calculate DateTo as the last day in the dtto month range
                var DateTo = new DateTime(DateFrom.Year, DateFrom.Month, lastDayOfMonth).AddMonths(dtint - 1).ToString("yyyy-MM-dd");

                // Set calculated dates in the request object
                request.localDateStart = dtfrom;
                request.localDateEnd = DateTo;

                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "availability/calendar" + JsonConvert.SerializeObject(request), Logdt = DateTime.Now } });

                // Execute API request
                var resultApires = await ExecuteTBAsync("availability/calendar", request.ToJsonText());

                List<TBMonth> resultList = new List<TBMonth>();
                List<TBMonthDate> tbMonthDates = new List<TBMonthDate>();
                tbAvailabilityDates.ProductId = input.productId;
                tbAvailabilityDates.OptionId = input.optionId;
                
                if (!string.IsNullOrEmpty(resultApires) && !resultApires.Contains("×"))
                {
                    List<TBDateApi> response = JsonConvert.DeserializeObject<List<TBDateApi>>(resultApires);
                    foreach (var res in response)
                    {
                        if (res.Status != "SOLD_OUT" && res.Status != "CLOSED")
                        {
                            TBMonthDate tbMonthDate = new TBMonthDate();
                            tbMonthDate.TBDay = res.LocalDate;
                            string tbMonth = WKG.General.Extensions.FormatDate(res.LocalDate, "YYYY-MM-DD", "dd-MMM-yyyy");
                            tbMonthDate.TBMonth = tbMonth.Substring(3, 3);
                            tbMonthDates.Add(tbMonthDate);
                        }

                    }
                    foreach (var t in tbMonthDates)
                    {
                        var exists = 0;
                        foreach (var r in resultList)
                        {
                            if (r.MonthName == t.TBMonth)
                            {
                                exists = 1;
                            }
                        }
                        if (exists == 0)
                        {
                            List<string> vs = new List<string>();
                            TBMonth results = new TBMonth();
                            results.MonthName = t.TBMonth;
                            foreach (var k in tbMonthDates)
                            {
                                if (t.TBMonth == k.TBMonth)
                                {
                                    vs.Add(WKG.General.Extensions.FormatDate(k.TBDay, "YYYY-MM-DD", "dd-MMM-yyyy"));
                                }
                            }
                            results.Dates = vs;
                            resultList.Add(results);
                        }
                    }
                    tbAvailabilityDates.Month = resultList;
                    output.Result = tbAvailabilityDates;
                    output.Status = true;
                }
                else
                {
                    string errres = "";
                    try
                    {
                        JObject errmsg = JObject.Parse(resultApires.Substring(1).ToString());
                        if (errmsg.ContainsKey("errorMessage"))
                        {
                            errres = errmsg["errorMessage"].ToString();
                        }
                        else
                        {
                            errres = resultApires.ToString();
                        }
                    }
                    catch
                    {
                        errres = resultApires.Substring(1).ToString();
                    }
                    output.Result = new TBAvailabilityDatesOutput() { Errors = new List<TBAD_Error> { new TBAD_Error { ErrorText = errres } }, ProductId = input.productId, OptionId = input.optionId };
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = resultApires, Logdt = DateTime.Now } });

            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TBTourService/TBTourAvailabilityDates", Logdt = DateTime.Now } });
            }
            return await Task.FromResult(output);
        
    }
        
        /*Method to Cancel TB tickets*/
        public async Task<TourOutput<SupplierCancelOutput>> CancelCartAsync( CancelInput input )
        {
            var output = new TourOutput<SupplierCancelOutput>();
            output.Log = new List<ApiLogItem>();
            List<LogDetails> LogDetailss = new List<LogDetails>();
            SupplierCancelOutput suppOutput = new SupplierCancelOutput();
            try
            {
                var result = await ExecuteApiDelete("bookings/" + this._configInfo.BasketId);
                LogDetails logDetails = new LogDetails();
                logDetails.Request = "bookings/" + this._configInfo.BasketId;
                logDetails.Response = result;
                LogDetailss.Add(logDetails);
                suppOutput.LogDetails = LogDetailss;
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = "bookings/" + this._configInfo.BasketId.ToString();
                Request.Logdt = DateTime.Now;
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now;
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                suppOutput.OthSrvRqstNo = input.OthSrvRqstNo;
                suppOutput.OthSrlNo = input.OthSrlNo;
                if (result != "" && !result.Contains("×"))
                {
                    TBReserveResponse cancelResponse = JsonConvert.DeserializeObject<TBReserveResponse>(result);
                    output.Status = true;
                    suppOutput.Status = cancelResponse!.status == "CANCELLED" ? "C" : "F";
                    suppOutput.Error = cancelResponse!.status == "CANCELLED" ? "" : cancelResponse.status;
                }
                else
                {
                    try
                    {
                        JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                        if (errmsg.ContainsKey("errorMessage"))
                        {
                            suppOutput.Error = errmsg["errorMessage"].ToString();
                        }
                        else
                        {
                            suppOutput.Error = result.ToString();
                        }
                    }
                    catch {
                        suppOutput.Error = result.Substring(1).ToString();
                    }
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.Error = ex.Message.ToString();
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TBOtherService/CancelCartAsync", Logdt = DateTime.Now } });
            }

            output.Result = suppOutput;
            return output;
        }

        /*Method to book TB tickets*/
        public async Task<TourOutput<List<SuppOutput>>> TourBookAsync(BookingInput input, int req_cnt)
        {
            var output = new TourOutput<List<SuppOutput>>();
            output.Log = new List<ApiLogItem>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            SuppOutput suppOutput = new SuppOutput();
            try
            {
                var result = await ExecuteTBAsync("bookings/" + this._configInfo.BasketId + "/confirm", this._configInfo.json_txt);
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
                suppOutput.SuppMapId = _configInfo.supp_map_id;
                suppOutput.js_req = this._configInfo.json_txt.ToString();
                suppOutput.req_cnt = req_cnt;
                suppOutput.OfflnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclPlcy).ToString();
                suppOutput.OfflnCnclRfnd = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclRfnd.ToString()).ToString();
                suppOutput.OnlnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OnlnCnclPlcy).ToString();
                output.Log.Add(apiLogItem);
                result = result.ToString();
                List<BigBusResult> resultList = new List<BigBusResult>();
                if (result != "" && !result.Contains("×"))
                {
                    BookingResult bigBusReserveResult = new BookingResult();
                    TBReserveResponse reserveResponse = JsonConvert.DeserializeObject<TBReserveResponse>(result);

                    suppOutput.OthSrlNo = "1";
                    suppOutput.TicketNo = reserveResponse.supplierReference.ToString();
                    suppOutput.OthSrlNo = "1";
                    suppOutput.bkng_stat = reserveResponse.status.ToUpper().ToString();
                    output.Status = true;
                }
                else
                {
                    try
                    {
                        JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                        if (errmsg.ContainsKey("errorMessage"))
                        {
                            suppOutput.Errors = errmsg["errorMessage"].ToString();
                        }
                        else
                        {
                            suppOutput.Errors = result.ToString();

                        }
                        output.Status = false;
                    }
                    catch (Exception ex)
                    {
                        suppOutput.Errors = result;
                        output.Status = false;
                    }
                }
                suppOutput.js_res = result.ToString();
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "GTOtherService/TourBookAsync", Logdt = DateTime.Now } });
            }

            suppOutputs.Add(suppOutput);
            output.Result = suppOutputs;
            return output;
        }

        /*Method to reserve TB tickets*/
        public async Task<TourOutput<TourReserveOutput>> TourReserveAsync( TourReserveInput input1 )
        {
            TourReserveOutput tourReserveOutput = new TourReserveOutput();
            var output = new TourOutput<TourReserveOutput>();
            TBReserveInput input = new TBReserveInput();
            input = input1.TBReserveInput;
            output.Log = new List<ApiLogItem>();
            try
            {
                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;

                /*Building TB Reserve Request*/
                TBInput tbInput = new TBInput();
                tbInput.productId = input.ProductId.ToString();
                tbInput.availabilityId = input.AvalablityId.ToString();
                tbInput.optionId = input.OptnId;
                if (!string.IsNullOrEmpty(input.PickupId))
                {
                    tbInput.pickupRequested = true;
                    tbInput.pickupPointId = input.PickupId;
                }
                List<TBInputunitItems> tbInputunitItems = new List<TBInputunitItems>();
                foreach (var k in input.UnitItems)
                {
                    TBInputunitItems _Units_ = new TBInputunitItems();
                    _Units_.unitId = k.unitId;
                    tbInputunitItems.Add(_Units_);
                }
                tbInput.unitItems = tbInputunitItems;

                var result = await ExecuteTBAsync("bookings", tbInput.ToJsonText());

                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "availability" + JsonConvert.SerializeObject(tbInput), Logdt = DateTime.Now } });
                result = result.ToString();
                List<TBResult> resultList = new List<TBResult>();
                if (result != "" && !result.Contains("×"))
                {
                    TBReserveResult gtReserveResult = new TBReserveResult();
                    TBReserveResponse reserveResponse = JsonConvert.DeserializeObject<TBReserveResponse>(result);
                    TBReserveOutput gtReserveOutput = new TBReserveOutput();
                    gtReserveOutput.Result = gtReserveResult;
                    tourReserveOutput.TBReserveOutput = reserveResponse;
                    output.Status = true;
                }
                else
                {
                    tourReserveOutput.TBReserveOutput = new TBReserveResponse() { Errors = new List<TBReserveError> { new TBReserveError { ErrorText = result } } };
                    output.Status = false;
                }
                output.Result = tourReserveOutput;
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TBOtherService/TourReserveAsync", Logdt = DateTime.Now } });
            }
            return output;
        }

        /*Method to get TB tickets voucher details*/
        public async Task<TourOutput<List<VoucherDetails>>> GetVoucherDetailsAsync( VoucherInput input )
        {
            string result;
            var output = new TourOutput<List<VoucherDetails>>();
            List<VoucherDetails> voucherDetails1 = new List<VoucherDetails>();
            output.Log = new List<ApiLogItem>();
            try
            {
                result = await ExecuteApi("bookings/" + input.OrderId);
                output.OriginalApiResponse = result;
                output.ApiRequest = "bookings/" + input.OrderId; ;
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = "bookings/" + input.OrderId;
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
                    TBReserveResponse tbresponse = JsonConvert.DeserializeObject<TBReserveResponse>(result);
                    if (tbresponse != null)
                    {
                        var pdfOption = tbresponse?.unitItems?
                                        .FirstOrDefault()?.ticket?.deliveryOptions?
                                        .FirstOrDefault(i => i.deliveryFormat == "PDF_URL");
                        foreach (var j in tbresponse.unitItems)
                        {
                            VoucherDetails voucherDetails = new VoucherDetails();
                            voucherDetails.SuppMapId = "BG";
                            voucherDetails.ticket = j.supplierReference;
                            voucherDetails.bskt_itm_id = j.uuid;
                            voucherDetails.order_id = tbresponse.uuid;
                            voucherDetails.Status = tbresponse.status;
                            voucherDetails.bskt_Status = j.status;

                            if (string.IsNullOrEmpty(pdfOption?.deliveryValue))
                            {
                                foreach (var k in tbresponse?.voucher?.deliveryOptions)
                                {
                                    if (k.deliveryFormat == "PDF_URL")
                                    {
                                        voucherDetails.bskt_itm_id = j.uuid;
                                        voucherDetails.ticket = j.supplierReference;
                                        voucherDetails.voucher = k.deliveryValue;
                                        voucherDetails1.Add(voucherDetails);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var k in j.ticket.deliveryOptions)
                                {
                                    if (k.deliveryFormat == "PDF_URL")
                                    {
                                        voucherDetails.bskt_itm_id = j.uuid;
                                        voucherDetails.ticket = j.supplierReference;
                                        voucherDetails.voucher = k.deliveryValue;
                                        voucherDetails1.Add(voucherDetails);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    output.Status = false;
                }
                output.Result = voucherDetails1;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "GTOtherService/GetVoucherDetailsAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<List<VoucherDetails>>>(output);
        }

        public Task<TourOutput<RefundOutput>> GetRefundPolicy( CancelInput input )
        {
            throw new NotImplementedException();
        }

        #region Private Method

        /*GET method for TB*/
        public async Task<string> ExecuteApi( string url )
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    httpClient.BaseAddress = new Uri(_configInfo.end_pnt_url);
                    httpClient.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/content");
                    httpClient.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/pricing");
                    httpClient.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/pickups");
                    httpClient.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/offers");
                    httpClient.DefaultRequestHeaders.Add("Octo-Env", _configInfo.end_pnt_key2);
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_key1);

                    var response = await httpClient.GetAsync(url);
                    var result = await response.Content.ReadAsStringAsync();
                    return result;
                }
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        /*Post method for TB*/
        private async Task<string> ExecuteTBAsync(string url, string tBAvailabilityInput)
        {
            try
            {
                using var client = new HttpClient();
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/content,octo/pricing,octo/pickups,octo/offers");
                client.DefaultRequestHeaders.Add("Octo-Env", _configInfo.end_pnt_key2);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_key1);
                HttpContent content = new StringContent(tBAvailabilityInput, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(_configInfo.end_pnt_url + url, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return responseContent;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return "×" + errorContent;
                }
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        /*Delete method for TB*/
        private async Task<string> ExecuteApiDelete( string Url )
        {
            var output = "";
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Delete, _configInfo.end_pnt_url + Url);
                request.Headers.Add("Octo-Capabilities", "octo/content");
                request.Headers.Add("Octo-Capabilities", "octo/pricing");
                request.Headers.Add("Octo-Capabilities", "octo/pickups");
                request.Headers.Add("Octo-Capabilities", "octo/offers");
                request.Headers.Add("Octo-Env", _configInfo.end_pnt_key2);
                request.Headers.Add("Authorization", "Bearer " + _configInfo.end_pnt_key1);
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                if (response.IsSuccessStatusCode)
                {
                    output = await response.Content.ReadAsStringAsync();
                    response.Dispose();
                    client.Dispose();
                }
                else
                {
                    output = "×";
                    output += await response.Content.ReadAsStringAsync();
                }
                return output.ToString();
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        #endregion
    }
}
