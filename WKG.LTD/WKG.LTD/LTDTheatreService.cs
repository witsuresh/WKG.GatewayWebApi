using WKG.General.Core.Domain;
using WKG.LTD.Interfaces;
using WKG.Theatre.Core.Domain;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net;
using WKG.General;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Globalization;

namespace WKG.LTD
{
    public class LTDTheatreService : ILTDTheatreService
    {
        #region Elements     
        
        public class LTDBookingReq
        {
            public string BasketId { get; set; }
            public string Email { get; set; }
            public string Name { get; set; }
            public string LastName { get; set; }
            public int DeliveryType { get; set; }
            public string SuccessReturnUrl { get; set; }
            public string FailureReturnUrl { get; set; }
            public bool SendConfirmationEmail { get; set; }
        }

        ILogger<LTDTheatreService> _logger = null;
        Config _configInfo = null;

        #endregion

        #region Contructor

        public LTDTheatreService(ILogger<LTDTheatreService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion

        #region PublicMethods

        /*Method to get theatre availability details*/
        public async Task<TheatreOutput<AvailabilityOutput>> GetAvailabilityAsync(AvailabilityInput input,DateTime start_dt)
        {
            var output = new TheatreOutput<AvailabilityOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                int dtrng = Convert.ToInt32(input.aval_mnths) + 1;

                /*Checking the start date of the event.If the start date is less than todays date then setting start date as todays date.*/
                var DateFrom = start_dt;
                if(DateFrom< DateTime.Now)
                {
                    DateFrom = DateTime.Now;
                }
                string dtfrom=DateFrom.ToString("yyyy-MM-dd");
                var DateTo = new DateTime(DateFrom.Year, DateFrom.Month, 1).AddMonths(+dtrng).ToString("yyyy-MM-dd");

                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "Events/" + input.ProductId + "/Performances?dateFrom=" + dtfrom + "&dateTo=" + DateTo + "",Logdt=DateTime.Now } });
                var result = await ExecuteLTDApi("Events/"+input.ProductId+"/Performances?dateFrom="+ dtfrom + "&dateTo=" + DateTo + "");
                string result1 = result.ToString();
                LTDResult LTDResult = new LTDResult();
                if (result1 != "" && !result1.Contains("×"))
                {
                    LTDAvailability lTDAvailabilities = JsonConvert.DeserializeObject<LTDAvailability>(result1);
                    List<LTDPerformances> PerformancesNewlist = new List<LTDPerformances>();
                    {
                        foreach (var k in lTDAvailabilities.Performances)
                        {
                                LTDPerformances performancesNew = new LTDPerformances();
                                performancesNew.EventId = k.EventId;
                                performancesNew.PerformanceId = k.PerformanceId;
                                performancesNew.PerformanceDate = k.PerformanceDate.ToString("dd-MMM-yyyy");
                                performancesNew.Performancetime = k.PerformanceDate.ToString("HH:mm");
                                performancesNew.TicketCount = k.TicketCount;
                                performancesNew.TotalSeatsCount = k.TotalSeatsCount;
                                performancesNew.TotalAvailableTickesCount = k.TotalAvailableTickesCount;
                                performancesNew.ContainsNoFeeOfferTickets = k.ContainsNoFeeOfferTickets;
                                performancesNew.MinimumTicketPrice = k.MinimumTicketPrice;
                                performancesNew.MaximumConsecutiveSeatsCount = k.MaximumConsecutiveSeatsCount;
                                performancesNew.PairedPerformances = k.PairedPerformances;
                                performancesNew.DirectlyBookablePerformance = k.DirectlyBookablePerformance;
                                PerformancesNewlist.Add(performancesNew);
                        }
                    }
                    List<Performance> EventSchedulelst = new List<Performance>();
                    foreach (var j in PerformancesNewlist)
                    {
                        LTDResult.ProductId = j.EventId.ToString();
                        LTDResult.ClientId = _configInfo.end_pnt_key2;
                        Performance EventSchedule = new Performance();
                        List<_Time> Performanceslist = new List<_Time>();
                        foreach (var k in PerformancesNewlist)
                        {
                            if (k.PerformanceDate == j.PerformanceDate)
                            {
                                EventSchedule.Date = k.PerformanceDate;
                                _Time pDD = new _Time();
                                pDD.Id = k.PerformanceId.ToString();
                                pDD.Time = k.Performancetime.ToString();
                                pDD.MinPrice =k.MinimumTicketPrice.ToString();
                                Performanceslist.Add(pDD);
                            }
                        }
                        EventSchedule.Time = Performanceslist;
                        var exists = 0;

                        /*Grouping availablity slots based on the date*/
                        foreach (var k in EventSchedulelst)
                        {
                            if (k.Date == EventSchedule.Date)
                            {
                                exists = 1;
                            }
                        }
                        if (exists == 0)
                        {
                            EventSchedulelst.Add(EventSchedule);
                        }
                    }
                    LTDResult.Performance = EventSchedulelst;
                    output.Result = new AvailabilityOutput() { Result = LTDResult };
                    output.Status = true;
                }
                else
                {
                    output.Result = new AvailabilityOutput() { Errors = new List<Error> { new Error { ErrorText = result1 } } };
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1,Logdt = DateTime.Now   } });                
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "LTDTheatreService/GetAvailabilityAsync",Logdt=DateTime.Now } });
            }
            return await Task.FromResult<TheatreOutput<AvailabilityOutput>>(output);
        }


        /*Method to Reserve theatre tickets*/
        public async Task<TheatreOutput<ReserveOutput>> TheatreReserveAsync(ReserveInput input)
        {
            var output = new TheatreOutput<ReserveOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {

                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "Baskets",Logdt=DateTime.Now } });
                var result1 = await GetBasket("Baskets");
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1, Logdt = DateTime.Now } });
                if (result1 != "" && !result1.Contains("×"))
                {
                    result1 = result1.ToString();

                    Ticket tickets = new Ticket();
                    tickets.Tickets = input.Tickets;
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "Baskets/" + result1 + "/Tickets",Logdt =DateTime.Now } });
                    var result2 = await AddTicketsToBasket<Ticket>("Baskets/"+ result1 + "/Tickets", tickets);
                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result2, Logdt = DateTime.Now } });
                    if (result2 != "" && !result2.Contains("×"))
                    {
                        LTDBasketOutput lTDBasketOutput = JsonConvert.DeserializeObject<LTDBasketOutput>(result2);
                        ReserveResult reserveResult = new ReserveResult();
                        int ReservationValidity = 0;
                        decimal TotalPrice = 0;
                        reserveResult.ProductId= input.ProductId;
                        reserveResult.BasketId= result1;
                        List<BasketItem> basketItems= new List<BasketItem>();
                        if (lTDBasketOutput.Success == true)
                        {

                            foreach (var k in lTDBasketOutput.GetBasketContentResult.Items)
                            {
                                ReservationValidity = k.ReservationValidity;
                                decimal PriceSubTotal = 0;
                                BasketItem BasketItem = new BasketItem();
                                BasketItem.BasketItemId = k.BasketItemId.ToString();
                                BasketItem.AreaName = k.AreaName.ToString();
                                BasketItem.ReservationValidity = k.ReservationValidity;

                                List<TicketItem> ticketItems = new List<TicketItem>();
                                foreach (var j in k.Tickets)
                                {
                                    TicketItem ticketItem = new TicketItem();
                                    ticketItem.TicketId = j.TicketId.ToString();
                                    ticketItem.TicketName1 = j.TicketName1.ToString();
                                    ticketItem.TicketName2 = j.TicketName2.ToString();
                                    ticketItem.SellingPrice = WKG.General.Extensions.LfRoundAmount(j.SellingPrice.ToString());
                                    ticketItem.FaceValue = WKG.General.Extensions.LfRoundAmount(j.FaceValue.ToString());
                                    ticketItem.IsRestrictedView = j.IsRestrictedView;
                                    ticketItem.RestrictionDescription = j.RestrictionDescription == null ? "" : j.RestrictionDescription.ToString();
                                    PriceSubTotal = PriceSubTotal + j.SellingPrice;
                                    TotalPrice = TotalPrice + j.SellingPrice;
                                    ticketItems.Add(ticketItem);
                                }
                                BasketItem.TicketItem = ticketItems;
                                BasketItem.PriceSubTotal = WKG.General.Extensions.LfRoundAmount(PriceSubTotal.ToString());
                                basketItems.Add(BasketItem);
                            }
                            reserveResult.TotalPrice = WKG.General.Extensions.LfRoundAmount(TotalPrice.ToString());
                            reserveResult.BasketItem = basketItems;                        
                        }
                        output.Result = new ReserveOutput() { Result = reserveResult };
                        output.Status = true;
                    }
                    else
                    {
                        output.Result = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result2 } } };
                        output.Status = false;
                    }
                }
                else
                {
                    output.Result = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result1 } } };
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "LTDTheatreService/TheatreReserveAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TheatreOutput<ReserveOutput>>(output);
        }


        /*Method to book theatre tickets*/
        public async Task<TheatreOutput<List<SuppOutput>>> TheatreBookAsync(BookingInput input,int req_cnt)
        {
            var output = new TheatreOutput<List<SuppOutput>>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            SuppOutput suppOutput = new SuppOutput();
            output.Log = new List<ApiLogItem>();
            try
            {
                LTDBookingReq lTDBookingReq=JsonConvert.DeserializeObject<LTDBookingReq>(this._configInfo.json_txt);
                ApiRequest reqcls = new ApiRequest();
                reqcls.RequestType = ApiRequestTypes.ApiRequest;
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "Baskets/" + lTDBookingReq.BasketId + "/SubmitOrder" + this._configInfo.json_txt.ToString(), Logdt = DateTime.Now } });
                int cnt = 0;
                var result1 = "";

                /*Checking API gateway mode(if mode is "T"(Test) then the services are called twice to avoid internal server error from the supplier)*/
                if (this._configInfo.api_gtwy_mode == "T")
                {
                    while (cnt < 2)
                    {
                        result1 = await BookLTD("Baskets/" + lTDBookingReq.BasketId + "/SubmitOrderOnAccount", this._configInfo.json_txt.ToString());
                        cnt++;
                    }
                }
                else
                {
                    result1 = await BookLTD("Baskets/" + lTDBookingReq.BasketId + "/SubmitOrderOnAccount", this._configInfo.json_txt.ToString());
                }

                suppOutput.OfflnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclPlcy).ToString();
                suppOutput.OfflnCnclRfnd = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclRfnd.ToString()).ToString();
                suppOutput.req_cnt = req_cnt;
                suppOutput.SuppMapId = "LTD";
                suppOutput.OrderId = lTDBookingReq.BasketId;
                suppOutput.OthSrlNo = "1"; 
                suppOutput.js_req = this._configInfo.json_txt; 
                suppOutput.js_res = result1;
                suppOutput.DeliveryTypeId = _configInfo.DeliveryTypeId;
                if (result1 != "" && !result1.Contains("×"))
                {
                    result1 = result1.ToString();
                    LTDBookingResponse lTDBookingResponse=JsonConvert.DeserializeObject<LTDBookingResponse>(result1);
                    var res2 =await ExecuteLTDApi("Baskets/" + lTDBookingReq.BasketId + "/SubmittedBasketSummary");
                    LTDBarcodeTicketDetails barcodeTicketDetails = JsonConvert.DeserializeObject<LTDBarcodeTicketDetails>(res2);
                    suppOutput.TicketNo = lTDBookingResponse.BookingReference;
                    foreach (var items in barcodeTicketDetails.BasketItems)
                    {
                        suppOutput.venueId = items.VenueId.ToString();
                        var dateTime = DateTime.ParseExact(items.PerformanceDate.ToString(), "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

                        suppOutput.prfm_dt = dateTime.ToString("dd-MMM-yyyy");
                        suppOutput.prfm_tm = dateTime.ToString("HH:mm:ss");
                    }
                    suppOutput.secondNumber = lTDBookingResponse.TransactionReference.ToString();
                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1, Logdt = DateTime.Now } });
                    output.Status = true;
                }
                else
                {
                    suppOutput.Errors = result1;
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.Errors = ex.Message;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "LTDTheatreService/TheatreBookAsync",Logdt = DateTime.Now } });
            }
            suppOutputs.Add(suppOutput);
            output.Result = suppOutputs;
            return await Task.FromResult<TheatreOutput<List<SuppOutput>>>(output);
        }


        /*Method to Get Voucher Details*/
        public async Task<TheatreOutput<List<VoucherDetails>>> GetVoucherDetailsAsync(VoucherInput input)
        {
            string result = string.Empty;
            var output = new TheatreOutput<List<VoucherDetails>>();
            List<VoucherDetails> voucherDetails = new List<VoucherDetails>();
            string Eresult = "";
            output.Log = new List<ApiLogItem>();
            ETicketsResponse eTicketsResponse = new ETicketsResponse(); ;
            try
            {
                int cnt = 0;
                if (input.Type != "Booking")
                {
                    result = await ExecuteLTDApi("Baskets/" + input.OrderId + "/ETickets");
                    if (!string.IsNullOrEmpty(result) && !result.Contains("×"))
                    {
                        eTicketsResponse = JsonConvert.DeserializeObject<ETicketsResponse>(result);
                    }
                }
                else
                {
                    /*Adding 5 minutes delay to fetch the voucher details*/
                    while (cnt < 5)
                    {
                        result = await ExecuteLTDApi("Baskets/" + input.OrderId + "/ETickets");
                        if(!string.IsNullOrEmpty(result) && !result.Contains("×"))
                        {
                            eTicketsResponse = JsonConvert.DeserializeObject<ETicketsResponse>(result);
                        }
                        if(eTicketsResponse.Items.Any(res=>res.ETickets.Count > 0 && res.ETickets.Any(etic=>!string.IsNullOrEmpty(etic.DownloadUrl)))) break;
                        await Task.Delay(60000);
                        cnt++;
                    }
                }
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = "Baskets/" + input.OrderId + "/ETickets";
                Request.Logdt = DateTime.Now;
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now;
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                output.ApiRequest = "Baskets/" + input.OrderId + "/ETickets";
                output.ApiResponse = (!string.IsNullOrEmpty(result) && result.Contains("×")) ? result?.Substring(1)?.ToString() : result?.ToString();
                if (result != "" && !result.Contains("×"))
                {

                    foreach (var items in eTicketsResponse.Items)
                    {
                        VoucherDetails voucherDetails1 = new VoucherDetails();
                        foreach (var item in items.ETickets)
                        {
                            voucherDetails1.ticket = items.TicketId.ToString();
                            if (item.Type == "PDF")
                            {
                                voucherDetails1.SuppMapId = "LTD";
                                voucherDetails1.voucher = item.DownloadUrl;
                                voucherDetails.Add(voucherDetails1);
                            }
                        }
                    }

                    /*Checking API gateway mode(if mode is "T"(Test) then the respective serices are called to get barcode and barcodetype)*/
                    if (this._configInfo.api_gtwy_mode == "T")
                    {
                        Eresult = await ExecuteLTDApi("Baskets/" + input.OrderId + "/SubmittedBasketSummary");
                        ApiLogItem apiLogItem1 = new ApiLogItem();
                        ApiRequest Request1 = new ApiRequest();
                        Request1.RequestType = ApiRequestTypes.ApiRequest;
                        Request1.RequestStr = "Baskets/" + input.OrderId + "/SubmittedBasketSummary";
                        Request1.Logdt = DateTime.Now;
                        apiLogItem1.Request = Request1;
                        ApiResponse Response1 = new ApiResponse();
                        Response1.ResponseType = ApiResponseTypes.ApiResponse;
                        Response1.ResponseStr = Eresult;
                        Response1.Logdt = DateTime.Now;
                        apiLogItem1.Response = Response1;
                        output.Log.Add(apiLogItem1);
                        LTDBarcodeTicketDetails barcodeTicketDetails = JsonConvert.DeserializeObject<LTDBarcodeTicketDetails>(Eresult);
                        foreach (var item in barcodeTicketDetails.BasketItems)
                        {
                            foreach (var k in item.Tickets)
                            {
                                foreach (var t in voucherDetails)
                                {
                                    if (k.TicketId == t.ticket)
                                    {
                                        t.Barcode = k.Barcode;
                                        t.BarcodeType = k.BarcodeType;
                                    }
                                }
                            }
                        }
                    }
                    output.Status = true;
                }
                else
                {
                    output.Status = false;

                    VoucherDetails voucherDetails1 = new VoucherDetails();
                    voucherDetails1.bskt_Status = (!string.IsNullOrEmpty(result) && result.Contains("×")) ? result?.Substring(1)?.ToString() : result?.ToString();                   
                    voucherDetails.Add(voucherDetails1);
                }
                output.Result = voucherDetails;
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "LTDTheatreService/GetVoucherDetailsAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TheatreOutput<List<VoucherDetails>>>(output);
        }
        public async Task<TheatreOutput<DeliverTypeResponse>> GetDeliveryType(string BasketId)
        {
            var output = new TheatreOutput<DeliverTypeResponse>();
            var ApiResult = new DeliverTypeResponse();
            try
            {
                var response = await ExecuteLTDApi($"Baskets/{BasketId}/AvailableDeliveries");

                if (!string.IsNullOrEmpty(response) && !response.Contains("×"))
                {
                    output.Status = true;
                    var apiResponse = response.ToJsonObject<DeliveryTypeApiResponse>();
                    ApiResult.ApiResponse = apiResponse;
                    output.Result = ApiResult;
                    return output;
                }
                else
                {
                    if (string.IsNullOrEmpty(response))
                    {
                        ApiResult.Errors.Add(new DeliveryTypeError { ErrorText = "API Response is Empty" });
                    }
                    {
                        ApiResult.Errors.Add(new DeliveryTypeError { ErrorText = response.Substring(1) });
                    }
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                ApiResult.Errors.Add(new DeliveryTypeError { ErrorText = ex.Message });
            }
            output.Result = ApiResult;
            return output;
        }
        #endregion

        #region Calling LTD supplier services
        public async Task<string> GetBasket(string Url)
        {
            try
            {
                string BasketId = null;
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, _configInfo.end_pnt_url + Url);
                request.Headers.Add("Api-Key", _configInfo.end_pnt_key1);
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var newres = await response.Content.ReadAsStringAsync();
                JObject result = JObject.Parse(newres.ToString());
                BasketId = result["BasketId"].ToString();
                response.Dispose();
                client.Dispose();
                return BasketId;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        public async Task<string> AddTicketsToBasket<T>(string Url, T ticketsOutput)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Api-Key", _configInfo.end_pnt_key1);
                var json = System.Text.Json.JsonSerializer.Serialize(ticketsOutput);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + Url, content);
                string result = null;

                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    result += await response.Content.ReadAsStringAsync();
                    JObject newres = JObject.Parse(result.ToString());
                    string FailureReason = "";
                    if (newres.ContainsKey("FailureReasonText"))
                    {
                        FailureReason = newres["FailureReasonText"].ToString();
                    }
                    else
                    {
                        FailureReason = response.ReasonPhrase;
                    }
                    result = "×" + FailureReason;
                }
                return result;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        public async Task<string> BookLTD(string Url, string jsn_tx)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Api-Key", _configInfo.end_pnt_key1);
                HttpContent content = new StringContent(jsn_tx, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + Url, content);
                string result = null;

                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    result += await response.Content.ReadAsStringAsync();
                    JObject newres = JObject.Parse(result.ToString());
                    string FailureReason = "";
                    if (newres.ContainsKey("MessageDetail"))
                    {
                        FailureReason = newres["MessageDetail"].ToString();
                    }
                    else
                    {
                        FailureReason = response.ReasonPhrase;
                    }
                    result = "×" + FailureReason;
                }
                return result;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        public async Task<string> ExecuteLTDApi(string url)
        {
            string result;
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, _configInfo.end_pnt_url + url);
                request.Headers.Add("Api-Key", _configInfo.end_pnt_key1);
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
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