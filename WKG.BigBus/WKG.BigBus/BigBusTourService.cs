using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Text;
using System.Xml.Linq;
using WKG.BigBus.Interfaces;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.Tour.Core;
using WKG.Tour.Core.Domain;

namespace WKG.BigBus
{
    public class BigBusTourService : IBigBusTourService
    {

        #region Elements


        ILogger<BigBusTourService> _logger = null;
        Config _configInfo = null;
        public class BigBusTourCA
        {
            public string productId { get; set; }
            public string localDate { get; set; }
            public string optionId { get; set; }
            public List<_units_> units { get; set; }
        }
        public class _units_
        {
            public string id { get; set; }
            public string quantity { get; set; }
        }

        public class VentrataBookingRequest
        {
            public string resellerReference { get; set; }
            public VentrataBookingRequestContact contact { get; set; }
        }
        public class VentrataBookingRequestContact
        {
            public string fullName { get; set; }
            public string firstName { get; set; }
            public string lastName { get; set; }
            public string emailAddress { get; set; }
            public string phoneNumber { get; set; }
            public List<string> locales { get; set; }
            public string country { get; set; }
            public string postalCode { get; set; }
            public string notes { get; set; }
        }

        #endregion

        #region Contructor

        public BigBusTourService(ILogger<BigBusTourService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion

        #region Publicmethods

        /*Method to get BigBus Tour availability details*/
        public async Task<TourOutput<TourAvailabilityOutput>> GetAvailabilityAsync(TourAvailabilityInput input)
        {
            TourAvailabilityOutput tourAvailabilityOutput = new TourAvailabilityOutput();
            var output = new TourOutput<TourAvailabilityOutput>();
            BigBusAvailabilityInput input1 = new BigBusAvailabilityInput();
            input1 = input.BigBusAvailabilityInput;
            output.Log = new List<ApiLogItem>();
            try
            {
                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;
                BigBusTourCA bigBusTourCA = new BigBusTourCA();
                List<_units_> units = new List<_units_>();
                bigBusTourCA.productId = input1.ProductId;
                string newdate = WKG.General.Extensions.FormatDate(input1.Date, "DD-MMM-YYYY", "yyyy-MM-dd");
                bigBusTourCA.localDate = newdate;
                bigBusTourCA.units = units;
                bigBusTourCA.optionId = input1.OptionId;
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "availability" + JsonConvert.SerializeObject(bigBusTourCA),Logdt=DateTime.Now } });
                var result = await ExecuteBGApi<BigBusTourCA>("availability", bigBusTourCA);
                result = result.ToString();
                List<BG_Result> resultList = new List<BG_Result>();
                if (result != "" && !result.Contains("×"))
                {
                    BigBusAvailabilityOutput bigBusAvailabilityOutput = new BigBusAvailabilityOutput();
                    List<BigBusAvaiRes> bigBusAvailabilities = JsonConvert.DeserializeObject<List<BigBusAvaiRes>>(result);
                    if (bigBusAvailabilities.Count > 0)
                    {
                        foreach (var j in bigBusAvailabilities)
                        {
                            BG_Result bG_Result = new BG_Result();
                            bG_Result.Id = j.id.ToString();
                            bG_Result.maxUnits = j.maxUnits?.ToString() ?? "";
                            switch (j.status)
                            {
                                case "AVAILABLE":
                                    bG_Result.Vacancies = j.vacancies ?? 0;
                                    break;
                                case "FREESALE":
                                    bG_Result.Vacancies = 35;
                                    break;
                                case "SOLD_OUT":
                                    bG_Result.Vacancies = 0;
                                    break;
                                case "LIMITED":
                                    bG_Result.Vacancies = 20;
                                    break;
                                default:
                                    bG_Result.Vacancies = 0;
                                    break;
                            }
                            List<unitPricing> unitPricingList = new List<unitPricing>();
                            foreach (var i in j.unitPricing)
                            {
                                unitPricing unitPricing = new unitPricing();
                                unitPricing.unitId = i.unitId.ToString();
                                unitPricing.RetailPrice = WKG.General.Extensions.LfRoundAmount(((i.retail / Math.Pow(10, i.currencyPrecision)).ToString()));
                                unitPricingList.Add(unitPricing);
                            }
                            List<PickupPoint> pickupList = new List<PickupPoint>();
                            foreach (var pickup in j.pickupPoints)
                            {
                                pickupList.Add(new PickupPoint
                                {
                                    Id = pickup.id,
                                    Name = pickup.name,
                                    Address = pickup.address,
                                    Latitude = pickup.latitude.ToString(),
                                    Longitude = pickup.longitude.ToString(),
                                    PickupFrom = pickup.localDateTime != null ? pickup.localDateTime.Split('T')[1].Substring(0, 5) : string.Empty,
                                    PickupTo = pickup.localDateTimeTo != null ? pickup.localDateTimeTo.Split('T')[1].Substring(0, 5) : string.Empty,
                                });
                            }
                            bG_Result.unitPricing = unitPricingList;
                            bG_Result.PickupPoint = pickupList;
                            resultList.Add(bG_Result);
                        }
                    }
                    bigBusAvailabilityOutput.Result = resultList;
                    tourAvailabilityOutput.BigBusAvailabilityOutput = bigBusAvailabilityOutput;
                    output.Result = tourAvailabilityOutput;
                    output.Status = true;
                }
                else
                {
                    tourAvailabilityOutput.BigBusAvailabilityOutput = new BigBusAvailabilityOutput() { Errors = new List<BG_Error> { new BG_Error { ErrorText = result } } };
                    //output.Result.BigBusAvailabilityOutput = new BigBusAvailabilityOutput() { Errors = new List<BG_Error> { new BG_Error { ErrorText = result } } };
                    output.Result = tourAvailabilityOutput;
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusTourServices/GetAvailabilityAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TourAvailabilityOutput>>(output);
        }


        /*Method to get BigBus Confirm Availability details*/
        public async Task<TourOutput<BigBusConfirmAvailabilityOutput>> GetConfirmAvailabilityAsync(BigBusConfirmAvailabilityInput input)
        {
            var output = new TourOutput<BigBusConfirmAvailabilityOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;
                BigBusTourCA bigBusTourCA = new BigBusTourCA();
                List<_units_> units = new List<_units_>();
                bigBusTourCA.productId = input.ProductId;
                bigBusTourCA.localDate = WKG.General.Extensions.FormatDate(input.Date, "DD-MMM-YYYY", "yyyy-MM-dd");
                bigBusTourCA.units = units;
                bigBusTourCA.optionId = input.OptionId;
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "availability" + JsonConvert.SerializeObject(bigBusTourCA), Logdt = DateTime.Now } });
                var result = await ExecuteBGApi<BigBusTourCA>("availability", bigBusTourCA);
                result = result.ToString();
                BigBusConfirmAvailabilityOutput bigBusAvailabilityOutput = new BigBusConfirmAvailabilityOutput();
                List<BigBusResult> resultList = new List<BigBusResult>();
                if (result != "" && !result.Contains("×"))
                {
                    List<PickupPoint> pickupList = new List<PickupPoint>();
                    List<BigBusAvaiRes> bigBusAvailabilities = JsonConvert.DeserializeObject<List<BigBusAvaiRes>>(result);
                    if (bigBusAvailabilities.Count > 0)
                    {
                        foreach (var j in bigBusAvailabilities)
                        {
                            BigBusResult bG_Result = new BigBusResult();
                            bG_Result.Id = j.id.ToString();
                            bG_Result.maxUnits = j.maxUnits?.ToString() ?? "";
                            bG_Result.maxUnits = j.maxUnits?.ToString() ?? "";
                            switch (j.status)
                            {
                                case "AVAILABLE":
                                    bG_Result.Vacancies = j.vacancies ?? 0;
                                    break;
                                case "FREESALE":
                                    bG_Result.Vacancies = 35;
                                    break;
                                case "SOLD_OUT":
                                    bG_Result.Vacancies = 0;
                                    break;
                                case "LIMITED":
                                    bG_Result.Vacancies = 20;
                                    break;
                                default:
                                    bG_Result.Vacancies = 0;
                                    break;
                            }
                            List<BG_unitPricing> unitPricingList = new List<BG_unitPricing>();
                            foreach (var i in j.unitPricing)
                            {
                                foreach (var l in input.units)
                                {
                                    if (l.id == i.unitId)
                                    {
                                        BG_unitPricing unitPricing = new BG_unitPricing();
                                        unitPricing.unitId = i.unitId.ToString();
                                        unitPricing.OldRetailPrice = l.RetailPrice.ToString();
                                        unitPricing.RetailPrice = WKG.General.Extensions.LfRoundAmount(((i.retail / Math.Pow(10, i.currencyPrecision)).ToString()));
                                        unitPricing.PriceChange = Convert.ToDouble(l.RetailPrice) != Convert.ToDouble((i.retail / Math.Pow(10, i.currencyPrecision))) ? "True" : "False";
                                        unitPricingList.Add(unitPricing);

                                    }
                                }

                            }
                            foreach(var pickup in j.pickupPoints)
                            {
                                pickupList.Add(new PickupPoint {
                                    Id = pickup.id,
                                    Name = pickup.name,
                                    Address = pickup.address,
                                    Latitude = pickup.latitude.ToString(),
                                    Longitude = pickup.longitude.ToString(),
                                    PickupFrom = pickup.localDateTime != null ? pickup.localDateTime.Split('T')[1].Substring(0, 5) : string.Empty,
                                    PickupTo = pickup.localDateTimeTo != null ? pickup.localDateTimeTo.Split('T')[1].Substring(0, 5) : string.Empty,
                                });
                            }
                            bG_Result.unitPricing = unitPricingList;
                            bG_Result.PickupPoint = pickupList;
                            resultList.Add(bG_Result);
                        }
                    }
                    output.Result = new BigBusConfirmAvailabilityOutput() { Result = resultList };
                    output.Status = true;
                }
                else
                {
                    output.Result = new BigBusConfirmAvailabilityOutput() { Errors = new List<BGC_Error> { new BGC_Error { ErrorText = result } } };
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/GetConfirmAvailabilityAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<BigBusConfirmAvailabilityOutput>>(output);
        }


        /*Method to reserve big bus tickets*/
        public async Task<TourOutput<TourReserveOutput>> TourReserveAsync(TourReserveInput input1)
        {
            TourReserveOutput tourReserveOutput = new TourReserveOutput();
            var output = new TourOutput<TourReserveOutput>();
            BigBusReserveInput input = new BigBusReserveInput();
            input = input1.BigBusReserveInput;
            output.Log = new List<ApiLogItem>();
            try
            {
                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;

                /*Building BigBus Reserve Request*/
                BigBusInput bigBusInput = new BigBusInput();
                bigBusInput.productId = input.ProductId.ToString();
                bigBusInput.availabilityId = input.AvalablityId.ToString();
                bigBusInput.optionId = input.OptnId;
                if (!string.IsNullOrEmpty(input.PickupId))
                {
                    bigBusInput.pickupRequested = true;
                    bigBusInput.pickupPointId = input.PickupId;
                }
                List<BigBusInputunitItems> bigBusInputunitItems = new List<BigBusInputunitItems>();
                foreach (var k in input.UnitItems)
                {
                    BigBusInputunitItems _Units_ = new BigBusInputunitItems();
                    _Units_.unitId = k.unitId;
                    bigBusInputunitItems.Add(_Units_);
                }
                bigBusInput.unitItems = bigBusInputunitItems;

                var result = await ExecuteBGApi<BigBusInput>("bookings", bigBusInput);

                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "availability" + JsonConvert.SerializeObject(bigBusInput), Logdt = DateTime.Now } });
                result = result.ToString();
                List<BigBusResult> resultList = new List<BigBusResult>();
                if (result != "" && !result.Contains("×"))
                {
                    BigBusReserveResult bigBusReserveResult = new BigBusReserveResult();
                    BigBusReserveResponse reserveResponse = JsonConvert.DeserializeObject<BigBusReserveResponse>(result);
                    BigBusReserveOutput bigBusReserveOutput = new BigBusReserveOutput();
                    bigBusReserveOutput.Result = bigBusReserveResult;
                    tourReserveOutput.BigBusReserveOutput = reserveResponse;
                    //output.Result = new BigBusReserveOutput() { Result = bigBusReserveResult };
                    output.Status = true;
                }
                else
                {
                    tourReserveOutput.BigBusReserveOutput = new BigBusReserveResponse() { Errors = new List<BigBusReserveError> { new BigBusReserveError { ErrorText = result } } };
                    //output.Result = new BigBusReserveOutput() { Errors = new List<BigBusReserveError> { new BigBusReserveError { ErrorText = result } } };
                    output.Status = false;
                }
                output.Result = tourReserveOutput;
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/TourReserveAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TourReserveOutput>>(output);
        }


        /*Method to book BigBus tickets*/
        public async Task<TourOutput<List<SuppOutput>>> TourBookAsync(BookingInput input, int req_cnt)
        {

            var output = new TourOutput<List<SuppOutput>>();
            output.Log = new List<ApiLogItem>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            SuppOutput suppOutput = new SuppOutput();
            try
            {
                var result = await BookBG("bookings/" + this._configInfo.BasketId + "/confirm", this._configInfo.json_txt);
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
                suppOutput.SuppMapId = "BG";
                suppOutput.js_req = this._configInfo.json_txt.ToString();
                suppOutput.req_cnt = req_cnt;
                suppOutput.OfflnCnclPlcy =WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclPlcy).ToString();
                suppOutput.OfflnCnclRfnd = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclRfnd.ToString()).ToString();
                suppOutput.OnlnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OnlnCnclPlcy).ToString();
                output.Log.Add(apiLogItem);
                result = result.ToString();
                List<BigBusResult> resultList = new List<BigBusResult>();
                if (result != "" && !result.Contains("×"))
                {
                    BookingResult bigBusReserveResult = new BookingResult();
                    BigBusReserveResponse reserveResponse = JsonConvert.DeserializeObject<BigBusReserveResponse>(result);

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
                    catch(Exception ex)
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
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/TourBookAsync", Logdt = DateTime.Now } });
            }

            suppOutputs.Add(suppOutput);
            output.Result = suppOutputs;
            return await Task.FromResult<TourOutput<List<SuppOutput>>>(output);
        }


        /*Method to Cancel BigBus tickets*/
        public async Task<TourOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input)
        {
            var output = new TourOutput<SupplierCancelOutput>();
            output.Log = new List<ApiLogItem>();
            List<LogDetails> LogDetailss = new List<LogDetails>();
            SupplierCancelOutput suppOutput = new SupplierCancelOutput();
            try
            {
                var result = await CancelBigBusCart("bookings/" + this._configInfo.BasketId);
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
                    BigBusReserveResponse cancelResponse = JsonConvert.DeserializeObject<BigBusReserveResponse>(result);
                    output.Status = true;
                    suppOutput.Status = cancelResponse!.status == "CANCELLED" ? "C":"F";
                    suppOutput.Error = cancelResponse!.status == "CANCELLED" ? "": cancelResponse.status;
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
                    catch
                    {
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
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/CancelCartAsync", Logdt = DateTime.Now } });
            }

            output.Result = suppOutput;
            return await Task.FromResult<TourOutput<SupplierCancelOutput>>(output);
        }


        /*Method to get BigBus tickets voucher details*/
        public async Task<TourOutput<List<VoucherDetails>>> GetVoucherDetailsAsync(VoucherInput input)
        {
            string result;
            var output = new TourOutput<List<VoucherDetails>>();
            List<VoucherDetails> voucherDetails1 = new List<VoucherDetails>();
            output.Log = new List<ApiLogItem>();
            try
            {
                result = ExecuteApi("bookings/" + input.OrderId);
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
                    BigBusReserveResponse bgresponse = JsonConvert.DeserializeObject<BigBusReserveResponse>(result);
                    if (bgresponse != null)
                    {
                        var pdfOption = bgresponse?.unitItems?
                                        .FirstOrDefault()?.ticket?.deliveryOptions?
                                        .FirstOrDefault(i => i.deliveryFormat == "PDF_URL");
                        foreach (var j in bgresponse.unitItems)
                        {
                            VoucherDetails voucherDetails = new VoucherDetails();
                            voucherDetails.SuppMapId = "BG";
                            voucherDetails.ticket = j.supplierReference;
                            voucherDetails.bskt_itm_id = j.uuid;
                            voucherDetails.order_id = bgresponse.uuid;
                            voucherDetails.Status = bgresponse.status;
                            voucherDetails.bskt_Status = j.status;

                            if (string.IsNullOrEmpty(pdfOption?.deliveryValue))
                            {
                                foreach (var k in bgresponse?.voucher?.deliveryOptions)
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
                    else
                    {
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
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/GetVoucherDetailsAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<List<VoucherDetails>>>(output);
        }

        public async Task<TourOutput<RefundOutput>> GetRefundPolicy(CancelInput input)
        {
            throw new NotImplementedException();
        }


        #endregion

        #region calling BigBus supplier services

        /*Get Method to execute Bigbus API*/
        public string ExecuteApi(string url)
        {
            try
            {
                WebRequest request = HttpWebRequest.Create(_configInfo.end_pnt_url + url);
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                request.Headers.Add("Octo-Capabilities", "octo/content");
                request.Headers.Add("Octo-Capabilities", "octo/pricing");
                request.Headers.Add("Octo-Capabilities", "octo/pickups");
                request.Headers.Add("Octo-Capabilities", "octo/offers");
                request.Headers.Add("Octo-Env", _configInfo.end_pnt_key2);
                request.Headers.Add("Authorization", "Bearer " + _configInfo.end_pnt_key1);
                WebResponse response = request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string result = reader.ReadToEnd();
                response.Close();
                reader.Dispose();
                return result;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        /*Delete Method to execute Bigbus API*/
        public async Task<string> CancelBigBusCart(string Url)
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

        /*Post Method to execute Bigbus API*/
        public async Task<string> ExecuteBGApi<T>(string url, T bigBusTourCA)
        {
            try
            {
                string result = "";
                using var client = new HttpClient();
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/content");
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/pricing");
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/pickups");
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/offers");
                client.DefaultRequestHeaders.Add("Octo-Env", _configInfo.end_pnt_key2);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_key1);

                var json = System.Text.Json.JsonSerializer.Serialize(bigBusTourCA);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + url, content);
                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    result = "×";
                    result += await response.Content.ReadAsStringAsync();
                }
                return result;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        /*Post Method to execute Bigbus API*/
        public async Task<string> BookBG(string url, string bigBusTourCA)
        {
            try
            {
                string result = "";
                using var client = new HttpClient();
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/content");
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/pricing");
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/pickups");
                client.DefaultRequestHeaders.Add("Octo-Capabilities", "octo/offers");
                client.DefaultRequestHeaders.Add("Octo-Env", _configInfo.end_pnt_key2);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_key1);

                var json = System.Text.Json.JsonSerializer.Serialize(bigBusTourCA);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + url, content);
                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    result = "×";
                    result += await response.Content.ReadAsStringAsync();
                }
                return result;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }
        #endregion

    }
}