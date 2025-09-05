using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;
using WKG.Tour.Core.Domain;
using WKG.TUI.Interfaces;
using WKG.General;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using Newtonsoft.Json.Linq;
using System.Net;
using Newtonsoft.Json;
using System.Globalization;
using System.Reflection;

namespace WKG.TUI
{
    public class TUITourService : ITUITourService
    {
        #region Elements
        public class Login_Req
        {
            public string client_id { get; set; }
            public string client_secret { get; set; }
            public string grant_type { get; set; }
        }
        public class TUIGuestInfo
        {
            public string firstname { get; set; }
            public string lastname { get; set; }
            public string email { get; set; }
            public string musement_newsletter { get; set; }
            public string events_related_newsletter { get; set; }
            public string thirdparty_newsletter { get; set; }
        }

        public class TUINoPayment
        {
            public string uuid { get; set; }
        }

        ILogger<TUITourService> _logger = null;
        Config _configInfo = null;

        #endregion

        #region Contructor

        public TUITourService(ILogger<TUITourService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion

        #region Public Methods

        /*Method to get TUI availability details*/
        public async Task<TourOutput<TourAvailabilityOutput>> GetAvailabilityAsync(TourAvailabilityInput input1)
        {
            TourAvailabilityOutput tourAvailabilityOutput = new TourAvailabilityOutput();
            var output = new TourOutput<TourAvailabilityOutput>();
            AvailabilityInput input = new AvailabilityInput();
            input=input1.TUIAvailabilityInput;
            output.Log = new List<ApiLogItem>();
            try
            {
                string result = "";
                string newdate = WKG.General.Extensions.FormatDate(input.Date, "DD-MMM-YYYY", "yyyy-MM-dd");
                if (input.Pickupid != null && input.Pickupid != "")
                {
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.ProductId + "/dates/" + newdate + "?pickup=" + input.Pickupid, Logdt = DateTime.Now   } });
                    result = await ExecuteApi("activities/" + input.ProductId + "/dates/" + newdate + "?pickup=" + input.Pickupid, input.Language,input.Currency);
                }
                else
                {
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.ProductId + "/dates/" + newdate,Logdt = DateTime.Now } });
                    result =await ExecuteApi("activities/" + input.ProductId + "/dates/" + newdate, input.Language, input.Currency);
                }
                if (result != "" && !result.Contains("×"))
                {
                    List<TUIAvailability> tUIAvailabilities = JsonConvert.DeserializeObject<List<TUIAvailability>>(result);


                    List<Output_Result> resultList = new List<Output_Result>();
                    if (tUIAvailabilities.Count > 0)
                    {
                        foreach (var j in tUIAvailabilities)
                        {
                            foreach (var k in j.groups)
                            {
                                Output_Result results = new Output_Result();
                                rateslots rateslots = new rateslots();
                                List<rateslots> rateslotslist = new List<rateslots>();
                                results.ratetypecd = k.feature_code.ToString();                                
                                results.ratetypename = k.name.ToString();
                                List<rate> ratelist = new List<rate>();

                                /*sorting slots based on time*/
                                k.slots = k.slots.OrderBy(x => x.time).ToList();

                                foreach (var l in k.slots)
                                {
                                    rateslots = new rateslots();
                                    ratelist = new List<rate>();
                                    rateslots.time = l.time.ToString();
                                    rateslots.min_buy = l.min_buy.ToString();
                                    rateslots.max_buy = l.max_buy.ToString();
                                    rateslots.availability = l.availability.ToString();
                                    foreach (var m in l.products)
                                    {
                                        rate rate = new rate();
                                        rate.diff_name = m.name;
                                        rate.holder_code = m.holder_code_normalized;
                                        rate.supp_diff_id = m.product_id;
                                        rate.holder_code_id = m.holder_code;
                                        rate.min_buy = m.min_buy.ToString();
                                        rate.max_buy = m.max_buy.ToString();
                                        rate.availability = m.availability.ToString();
                                        rate.currency = m.original_retail_price.currency.ToString();
                                        rate.value = WKG.General.Extensions.LfRoundAmount(m.original_retail_price.value.ToString());
                                        rate.type = m.type.ToString();
                                        ratelist.Add(rate);
                                    }
                                    rateslots.rate = ratelist;
                                    rateslotslist.Add(rateslots);                                       
                                        
                                }
                                results.rateslots = rateslotslist;
                                resultList.Add(results);
                            }
                        }
                    }
                    AvailabilityOutput availabilityOutput = new AvailabilityOutput();
                    availabilityOutput.Result = resultList;
                    tourAvailabilityOutput.TUIAvailabilityOutput = availabilityOutput;
                    //output.Result.TUIAvailabilityOutput = new AvailabilityOutput() { Result = resultList };
                    output.Status = true;
                }
                else
                {
                    JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                    string errres = "";
                    if (errmsg.ContainsKey("message"))
                    {
                        errres = errmsg["message"].ToString();
                    }
                    else
                    {
                        errres = result.ToString();
                    }
                    tourAvailabilityOutput.TUIAvailabilityOutput = new AvailabilityOutput() { Errors = new List<Error> { new Error { ErrorText = errres } } };
                    //output.Result = new AvailabilityOutput() { Errors = new List<Error> { new Error { ErrorText = errres } } };
                    output.Status = false;
                }
                output.Result = tourAvailabilityOutput;
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });                                                            
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/GetAvailabilityAsync",Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TourAvailabilityOutput>>(output);

        }


        /*Method to get TUI Pickup details*/
        public async Task<TourOutput<TUIOtherServiceOutput>> GetTuiPickupAsync(TUIOtherServiceInput input)
        {
            var output = new TourOutput<TUIOtherServiceOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                TUIOtherServiceOutput tUIOtherServiceOutput = new TUIOtherServiceOutput();
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.ProductId + "/pickups", Logdt=DateTime.Now } });
                string result = await ExecuteApi("activities/"+input.ProductId+"/pickups", input.Language, input.Currency);
                List<Result> resultList = new List<Result>();
                if (result != "" && !result.Contains("×"))
                {
                    List<TUIPickup> tUIPickups = JsonConvert.DeserializeObject<List<TUIPickup>>(result);
                    if (tUIPickups.Count > 0)
                    {
                        foreach (var j in tUIPickups)
                        {
                            Result results = new Result();
                            results.Pickupid = j.uuid.ToString();
                            results.type = j.type.ToString();
                            results.name = j.name.ToString();
                            results.latitude = j.latitude.ToString();
                            results.longitude = j.longitude.ToString();
                            resultList.Add(results);
                        }
                    }
                    tUIOtherServiceOutput.Result = resultList;
                    output.Result = new TUIOtherServiceOutput() { Result = resultList };
                    output.Status = true;
                }
                else
                {
                    output.Result = new TUIOtherServiceOutput() { Errors = new List<Errors> { new Errors { ErrorText = result } } };
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/GetTuiPickupAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TUIOtherServiceOutput>>(output);
        }


        /*Method to get TUI Availability Dates*/
        public async Task<TourOutput<TUIAvailabilityDatesOutput>> TUIAvailabilityDates(TUIAvailabilityDatesInput input)
        {
            var output = new TourOutput<TUIAvailabilityDatesOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                TUIAvailabilityDatesOutput tUIAvailabilityDates = new TUIAvailabilityDatesOutput();
                int dtrng = Convert.ToInt32(input.AvalMnths);

                /*Adding cutofftime to DateFrom to get the proper availability dates*/
                var DateFrom = DateTime.Now.AddDays(Convert.ToInt32(this._configInfo.json_txt));
                if (DateFrom < DateTime.Now)
                {
                    DateFrom = DateTime.Now;
                }
                string dtfrom = DateFrom.ToString("yyyy-MM-dd");
                var dtto = new DateTime(DateFrom.Year, DateFrom.Month, 1).AddMonths(+dtrng - 1);
                var lastDayOfMonth = DateTime.DaysInMonth(DateFrom.Year, DateFrom.Month);

                /*condition to get last day of the month*/
                if (DateTime.DaysInMonth(DateFrom.Year, DateFrom.Month)> DateTime.DaysInMonth(dtto.Year, dtto.Month))
                {
                    lastDayOfMonth = DateTime.DaysInMonth(dtto.Year, dtto.Month);
                }
                else
                {
                    lastDayOfMonth = DateTime.DaysInMonth(DateFrom.Year, DateFrom.Month);
                }
                var DateTo = new DateTime(DateFrom.Year, DateFrom.Month, lastDayOfMonth).AddMonths(+dtrng - 1).ToString("yyyy-MM-dd");
                string result = "";
                if (input.Pickupid != null && input.Pickupid != "")
                {
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.ProductId + "/dates?date_from=" + dtfrom + "&date_to=" + DateTo + "&pickup=" + input.Pickupid, Logdt = DateTime.Now } });
                    result = await ExecuteApi("activities/" + input.ProductId + "/dates?date_from=" + dtfrom + "&date_to=" + DateTo+ "&pickup=" + input.Pickupid, input.Language, input.Currency);
                }
                else
                {
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.ProductId + "/dates?date_from=" + dtfrom + "&date_to=" + DateTo , Logdt = DateTime.Now } });
                    result = await ExecuteApi("activities/" + input.ProductId + "/dates?date_from=" + dtfrom + "&date_to=" + DateTo, input.Language, input.Currency);
                }
                List<_Month> resultList = new List<_Month>();
                List<TUIMonthDate> tUIMonthDates = new List<TUIMonthDate>();
                tUIAvailabilityDates.ProductId = input.ProductId;
                if (result != "" && !result.Contains("×"))
                {
                    List<TUIDatesOutput> tUIDatesOutputs = JsonConvert.DeserializeObject<List<TUIDatesOutput>>(result);
                    if (tUIDatesOutputs.Count > 0)
                    {
                        foreach (var j in tUIDatesOutputs)
                        {
                            TUIMonthDate tUIMonthDate=new TUIMonthDate();
                            tUIMonthDate.TUIDay = j.day;
                            string TUIMonth = WKG.General.Extensions.FormatDate(j.day, "YYYY-MM-DD", "dd-MMM-yyyy");
                            tUIMonthDate.TUIMonth = TUIMonth.Substring(3, 3);
                            tUIMonthDates.Add(tUIMonthDate);
                        }
                    }

                    /*Grouping Availability dates based on month*/
                    foreach(var t in tUIMonthDates)
                    {
                        var exists = 0;
                        foreach(var r in resultList)
                        {
                            if (r.MonthName == t.TUIMonth)
                            {
                                exists = 1;
                            }
                        }
                        if (exists == 0)
                        {
                            List<string> vs = new List<string>();
                            _Month results = new _Month();
                            results.MonthName = t.TUIMonth;
                            foreach (var k in tUIMonthDates)
                            {
                                if (t.TUIMonth == k.TUIMonth)
                                {
                                    vs.Add(WKG.General.Extensions.FormatDate(k.TUIDay, "YYYY-MM-DD", "dd-MMM-yyyy"));
                                }
                            }
                            results.Dates = vs;
                            resultList.Add(results);
                        }
                    }
                    tUIAvailabilityDates.Month = resultList;
                    output.Result = tUIAvailabilityDates;
                    output.Status = true;
                }
                else
                {
                    JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                    string errres = "";
                    if (errmsg.ContainsKey("message"))
                    {
                        errres = errmsg["message"].ToString();
                    }
                    else
                    {
                        errres = result.ToString();
                    }
                    output.Result = new TUIAvailabilityDatesOutput() { Errors = new List<TUIAD_Error> { new TUIAD_Error { ErrorText = errres } },ProductId=input.ProductId };
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt = DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/TUIAvailabilityDates",Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TUIAvailabilityDatesOutput>>(output);
        }


        /*Method to Reserve TUI tickets*/
        public async Task<TourOutput<TourReserveOutput>> TourReserveAsync(TourReserveInput input1)
        {
            TourReserveOutput tourReserveOutput = new TourReserveOutput();
            var output = new TourOutput<TourReserveOutput>();
            ReserveInput input = new ReserveInput();
            input = input1.TUIReserveInput;
            output.Log = new List<ApiLogItem>();
            try
            {
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts", Logdt = DateTime.Now } });
                var result1 = await GetBasket("carts",input.Language,input.Currency);
                if (result1 != "" && !result1.Contains("×"))
                {
                    result1 = result1.ToString();                   
                    string cartid = result1;
                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1, Logdt = DateTime.Now } });
                    
                    TUIReserveInput tUIReserveInput= new TUIReserveInput();
                    List<TUIReserve> reserves = new List<TUIReserve>();
                    foreach(var i in input.Tickets)
                    {
                        TUIReserve tUIreserve = new TUIReserve();
                        tUIreserve.type = i.type;
                        tUIreserve.product_identifier = i.supp_diff_id;
                        tUIreserve.quantity = i.quantity;
                        tUIreserve.pickup = input.PickupId == null?"": input.PickupId;
                        reserves.Add(tUIreserve);
                    }
                    tUIReserveInput.TUIReserve = reserves;
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts/" + result1 + "/items "+JsonConvert.SerializeObject(reserves), Logdt = DateTime.Now } });
                    var result2 = await AddTicketsToCart("carts/" + result1 + "/items", reserves, input.Language, input.Currency);
                    if (result2 != "" && !result2.Contains("×"))
                    {
                        output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result2, Logdt = DateTime.Now } });
                        output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts/" + cartid, Logdt = DateTime.Now } });
                        var result3 = await ExecuteApi("carts/" + cartid, input.Language,input.Currency);
                        if (result3 != "" && !result3.Contains("×")) 
                        {
                            TUIAddToCartOutput uIAddToCartOutput = JsonConvert.DeserializeObject<TUIAddToCartOutput>(result3);
                            ReserveResult reserveResult = new ReserveResult();
                            decimal total = 0;
                            //decimal TotalPrice = 0;
                            reserveResult.ProductId = input.ProductId;
                            reserveResult.BasketId = result1;
                            List<RO_BasketItem> basketItems = new List<RO_BasketItem>();
                            foreach (var k in uIAddToCartOutput.items)
                            {
                                //foreach (var l in input.Tickets)
                                //{
                                    /*matching Product id with the supplied supp_diff_id to get the selected ticket reserve details*/
                                    //if (l.supp_diff_id == k.Product.id.ToString() || l.holder_code_id==k.Product.price_tag.ticket_holder_code)
                                    //{
                                        RO_BasketItem rO_BasketItem = new RO_BasketItem();
                                        rO_BasketItem.BasketItemId = k.uuid.ToString();
                                        rO_BasketItem.Status = k.status.ToString();
                                        rO_BasketItem.Quantity = k.quantity.ToString();
                                        rO_BasketItem.PricePerQty = WKG.General.Extensions.LfRoundAmount(k.Product.retail_price.value.ToString());
                                        rO_BasketItem.Type = k.Product.type.ToString();
                                        rO_BasketItem.MaxConfirmTime = k.Product.max_confirmation_time == null ? "" : WKG.General.Extensions.GetDateinFormat(k.Product.max_confirmation_time.ToString());
                                        rO_BasketItem.MaxConfirm_Days = k.Product.max_confirmation_time == null ? "" : WKG.General.Extensions.GetDays(k.Product.max_confirmation_time.ToString());
                                        rO_BasketItem.MaxConfirm_Hours = k.Product.max_confirmation_time == null ? "" : WKG.General.Extensions.GetHours(k.Product.max_confirmation_time.ToString());
                                        rO_BasketItem.MaxConfirm_Minutes = k.Product.max_confirmation_time == null ? "" : WKG.General.Extensions.GetMinutes(k.Product.max_confirmation_time.ToString());
                                        if (k.Product.date != null || k.Product.date != "")
                                        {
                                            string[] words = k.Product.date.Split(' ');
                                            rO_BasketItem.Date = WKG.General.Extensions.FormatDate(words[0].ToString(), "YYYY-MM-DD", "dd-MMM-yyyy");
                                            rO_BasketItem.Time = words[1].ToString();
                                        }
                                        else
                                        {
                                            rO_BasketItem.Date = "";
                                            rO_BasketItem.Time = "";
                                        }
                                        rO_BasketItem.SuppDiffNam = k.Product.price_tag.ticket_holder.ToString();
                                        rO_BasketItem.SuppDiffCode = k.Product.price_tag.ticket_holder_code.ToString(); //l.holder_code;
                                        rO_BasketItem.SuppDiffId = k.Product.id.ToString();
                                        rO_BasketItem.ItemPrice = WKG.General.Extensions.LfRoundAmount(k.total_price.value.ToString());
                                        total = total + k.total_price.value;
                                        basketItems.Add(rO_BasketItem);
                                    //}
                                //}
                            }
                            reserveResult.TotalPrice = WKG.General.Extensions.LfRoundAmount(total.ToString());
                            reserveResult.BasketItem = basketItems;
                            ReserveOutput reserveOutput = new ReserveOutput();
                            reserveOutput.Result = reserveResult;
                            tourReserveOutput.TUIReserveOutput = reserveOutput;
                            //output.Result = new ReserveOutput() { Result = reserveResult };

                            output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result3, Logdt = DateTime.Now } });
                            output.Status = true;
                        }
                        else
                        {
                            tourReserveOutput.TUIReserveOutput = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result3 } } };
                            output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result3, Logdt = DateTime.Now } });
                            output.Status = false;
                        }
                    }
                    else
                    {
                        tourReserveOutput.TUIReserveOutput = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result2 } } };
                        //output.Result = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result2 } } };
                        output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result2, Logdt = DateTime.Now } });
                        output.Status = false;
                    }
                }
                else
                {
                    tourReserveOutput.TUIReserveOutput = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result1 } } };
                    //output.Result = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = result1 } } };
                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1, Logdt = DateTime.Now } });
                    output.Status = false;
                }
                output.Result = tourReserveOutput;
            }
            catch (Exception ex)
            {
                output.Status = false;
                tourReserveOutput.TUIReserveOutput = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = ex.Message } } };
                output.Result = tourReserveOutput;
                //output.Result = new ReserveOutput() { Errors = new List<ReserveError> { new ReserveError { ErrorText = ex.Message } } };
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/TourReserveAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<TourReserveOutput>>(output);
        }


        /*Method to book TUI tickets*/
        public async Task<TourOutput<List<SuppOutput>>> TourBookAsync(BookingInput input,int req_cnt)
        {
            var output = new TourOutput<List<SuppOutput>>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            SuppOutput suppOutput = new SuppOutput();
            output.Log = new List<ApiLogItem>();
            try
            {
                int r = 1;
                string result1 = "";
                StringBuilder jd = new StringBuilder();

                JObject msg = JObject.Parse(this._configInfo.tui_extra_fld.ToString());
                JObject guestProperties = JObject.Parse(msg["properties"].ToString());
                List<ExtraFieldExcldLst> extraFieldExcldLsts = JsonConvert.DeserializeObject<List<ExtraFieldExcldLst>>(this._configInfo.tui_extra_fld_excld);
                List<string> requiredFields = msg["required"].ToString().ToJsonObject<List<string>>();
                
                foreach (var item in input.CartDtls)
                {
                    jd.Append("{");
                    foreach (string required in requiredFields)
                    {
                        if (guestProperties.ContainsKey(required))
                        {
                            if (required == "extra_customer_data")
                            {
                                jd.Append("\"extra_customer_data\": {");
                                JObject extraCusInfo = JObject.Parse(guestProperties[required].ToString());
                                JObject extraCusInfoProp = JObject.Parse(extraCusInfo["properties"].ToString());
                                List<string> extraCusRequired = extraCusInfo["required"].ToString().ToJsonObject<List<string>>();
                                foreach (string cusRequired in extraCusRequired)
                                {
                                    jd.Append($"\"{cusRequired}\":{{");
                                    JObject nestedProperty = JObject.Parse(extraCusInfoProp[cusRequired].ToString());
                                    JObject doubleNestedProperty = JObject.Parse(nestedProperty["properties"].ToString());
                                    List<string> doubleNestedRequired = nestedProperty["required"].ToString().ToJsonObject<List<string>>();
                                    foreach (string nestedReq in doubleNestedRequired)
                                    {
                                        if (extraFieldExcldLsts.Any(exc => exc.excld_id == nestedReq))
                                        {
                                            foreach (var exc in extraFieldExcldLsts)
                                            {
                                                if (exc.excld_id == nestedReq && !string.IsNullOrEmpty(exc.excld_dflt_cd))
                                                {
                                                    jd.Append("\"" + exc.excld_id + "\":\"" + exc.excld_dflt_cd + "\",");
                                                    break;
                                                }
                                                else if (exc.excld_id == nestedReq && string.IsNullOrEmpty(exc.excld_dflt_cd))
                                                {
                                                    JObject EnumProperty = JObject.Parse(doubleNestedProperty[nestedReq].ToString());
                                                    if (EnumProperty.ContainsKey("enum") && EnumProperty.ContainsKey("enum_titles"))
                                                    {
                                                        string DefaultEnumValue = EnumProperty["enum"].ToString().ToJsonObject<List<string>>().FirstOrDefault();
                                                        jd.Append("\"" + exc.excld_id + "\":\"" + DefaultEnumValue + "\",");
                                                        break;
                                                    }
                                                }

                                            }
                                        }
                                        else
                                        {
                                            foreach (var item2 in item.TourDtls.ExtraInfo)
                                            {
                                                if (item2.ExtraId == nestedReq)
                                                {
                                                    jd.Append("\"" + item2.ExtraId + "\":\"" + item2.ExtraValue.ToString() + "\",");
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    jd = jd.Remove(jd.Length - 1, 1);
                                    jd.Append("},");
                                }
                                jd = jd.Remove(jd.Length - 1, 1);
                                jd.Append("},");
                            }
                            else
                            {
                                if (extraFieldExcldLsts.Any(exc => exc.excld_id == required))
                                {
                                    foreach (var exc in extraFieldExcldLsts)
                                    {
                                        if (exc.excld_id == required && !string.IsNullOrEmpty(exc.excld_dflt_cd))
                                        {
                                            jd.Append("\"" + exc.excld_id + "\":\"" + exc.excld_dflt_cd + "\",");
                                            break;
                                        }
                                        else if (exc.excld_id == required && string.IsNullOrEmpty(exc.excld_dflt_cd))
                                        {
                                            if (guestProperties.ContainsKey("enum") && guestProperties.ContainsKey("enum_titles"))
                                            {
                                                string DefaultEnumValue = guestProperties["enum"].ToString().ToJsonObject<List<string>>().FirstOrDefault();
                                                jd.Append("\"" + exc.excld_id + "\":\"" + DefaultEnumValue + "\",");
                                                break;
                                            }
                                        }

                                    }

                                }
                                else
                                {
                                    foreach (var item2 in item.TourDtls.GuestInfo)
                                    {
                                        if (item2.ExtraId == required)
                                        {
                                            jd.Append("\"" + item2.ExtraId + "\":\"" + item2.ExtraValue.ToString() + "\",");
                                            break;
                                        }
                                    }
                                }

                            }
                        }
                    }
                    jd = jd.Remove(jd.Length - 1, 1);
                    jd.Append("}");
                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts/" + this._configInfo.BasketId + "/customer" + jd.ToString(), Logdt = DateTime.Now } });
                    //Api update customer & extra
                    result1 = await AddGuestDetails("carts/" + this._configInfo.BasketId + "/customer", jd.ToString(), input.Language, input.Currency);
                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1, Logdt = DateTime.Now } });
                    //if (r == req_cnt)
                    //{
                    //    jd.Append("{");
                    //    foreach (var item2 in item.TourDtls.GuestInfo)
                    //    {
                    //        jd.Append("\""+item2.ExtraId+"\":\"" + item2.ExtraValue.ToString() + "\",");
                    //    }

                    //    if(this._configInfo.tui_extra_fld_excld != null || this._configInfo.tui_extra_fld_excld != "")
                    //    {
                    //        List<string> exreqrt = JsonConvert.DeserializeObject<List<string>>(msg["required"].ToString());
                    //        if (extraFieldExcldLsts != null)
                    //        {
                    //            if (extraFieldExcldLsts.Count > 0)
                    //            {
                    //                foreach (var extra in extraFieldExcldLsts)
                    //                {
                    //                    if (exreqrt.Contains(extra.excld_id.ToString()))
                    //                    {
                    //                        if (!string.IsNullOrEmpty(extra.excld_dflt_cd.ToString()))
                    //                        {
                    //                            jd.Append("\"" + extra.excld_id.ToString() + "\":\"" + extra.excld_dflt_cd.ToString() + "\",");
                    //                        }
                    //                    }
                    //                }

                    //            }
                    //        }
                    //    }
                    //    if (item.TourDtls.ExtraInfo != null)
                    //    {
                    //        if (item.TourDtls.ExtraInfo.Count > 0)
                    //        {

                    //            JObject _msg = JObject.Parse(msg["properties"].ToString());
                    //            JObject msg1 = JObject.Parse(_msg["extra_customer_data"].ToString());
                    //            JObject msg2 = JObject.Parse(msg1["properties"].ToString());

                    //            List<string> exreqr = JsonConvert.DeserializeObject<List<string>>(msg1["required"].ToString());

                    //            jd.Append("\"extra_customer_data\": {");
                    //            foreach (var exreq in exreqr)
                    //            {
                    //                //Extra dynamic key 1 time loop
                    //                jd.Append("\"" + exreq.ToString() + "\": {");
                    //                JObject msg3 = JObject.Parse(msg2[exreq.ToString()]["properties"].ToString());
                    //                foreach (var item2 in item.TourDtls.ExtraInfo)
                    //                {
                    //                    if (msg2.ContainsKey(exreq.ToString()))
                    //                    {
                    //                        jd.Append("\"" + item2.ExtraId + "\":\"" + item2.ExtraValue.ToString() + "\",");
                    //                        foreach (var excld in extraFieldExcldLsts)
                    //                        {
                    //                            if (msg3.ContainsKey(excld.excld_id) && string.IsNullOrEmpty(excld.excld_dflt_cd))
                    //                            {
                    //                                JObject temp = JObject.Parse(msg3[excld.excld_id].ToString());
                    //                                List<string> enumList = temp["enum"].ToString().ToJsonObject<List<string>>();
                    //                                string defaultVal = enumList.FirstOrDefault() ?? "";
                    //                                jd.Append("\"" + excld.excld_id + "\":\"" + defaultVal + "\",");
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //                jd = jd.Remove(jd.Length - 1, 1);
                    //                jd.Append("}");
                    //            }
                    //            jd.Append("}");
                    //        }
                    //        else
                    //        {
                    //            jd = jd.Remove(jd.Length - 1, 1);
                    //        }
                    //    }
                    //    else
                    //    {
                    //        jd = jd.Remove(jd.Length - 1, 1);
                    //    }
                    //    jd.Append("}");

                    //    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts/" + this._configInfo.BasketId + "/customer" + jd.ToString(), Logdt = DateTime.Now } });
                    //    //Api update customer & extra
                    //    result1 = await AddGuestDetails("carts/" + this._configInfo.BasketId + "/customer", jd.ToString(), input.Language, input.Currency);
                    //    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1, Logdt = DateTime.Now } });
                    //}

                    if (item.TourDtls.PrtcpntInfo != null)
                    {
                        if (item.TourDtls.PrtcpntInfo.Count > 0)
                        {
                            if (r == req_cnt)
                            {
                                foreach (var prct in item.TourDtls.PrtcpntInfo)
                                {
                                    StringBuilder jd1 = new StringBuilder();
                                    jd1.Append("[");
                                    foreach (var item2 in prct.PrtcpntItemInfo)
                                    {
                                        jd1.Append("{");
                                        foreach (var item3 in item2.TicketPrtcpntDtls)
                                        {
                                            jd1.Append("\"" + item3.PrtcpntId + "\":\"" + item3.PrtcpntValue + "\",");
                                        }
                                        jd1 = jd1.Remove(jd1.Length - 1, 1);
                                        jd1.Append("},");
                                    }
                                    jd1 = jd1.Remove(jd1.Length - 1, 1);
                                    jd1.Append("]");

                                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts/" + item.TourDtls.BasketId + "/items/" + prct.BasketItemId + "/participants"+ jd1.ToString(), Logdt = DateTime.Now } });
                                    //var result1 = await AddGuestDetails("carts/" + this._configInfo.BasketId + "/customer", tUIGuestInfo);
                                    //Api update participant info
                                    var resultP = await AddGuestDetails("carts/" + item.TourDtls.BasketId + "/items/" + prct.BasketItemId + "/participants", jd1.ToString(), input.Language, input.Currency);
                                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = resultP, Logdt = DateTime.Now } });

                                }
                            }
                        }
                    }
                }


                //TUIGuestInfo tUIGuestInfo = new TUIGuestInfo();
                //tUIGuestInfo.firstname = input.GstFname;
                //tUIGuestInfo.lastname = input.GstLname;
                //tUIGuestInfo.email = input.GstEmail;
                //tUIGuestInfo.musement_newsletter = "";
                //tUIGuestInfo.events_related_newsletter = "";
                //tUIGuestInfo.thirdparty_newsletter = "";

                //output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "carts/" + this._configInfo.BasketId + "/customer"+ jd.ToString() } });
                ////var result1 = await AddGuestDetails("carts/" + this._configInfo.BasketId + "/customer", tUIGuestInfo);
                //var result1 = await AddGuestDetails("carts/" + this._configInfo.BasketId + "/customer", jd.ToString());
                //output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result1 } });

                suppOutput.SuppMapId = "TUI";
                suppOutput.js_req = this._configInfo.json_txt.ToString();
                suppOutput.OthSrlNo = "1";
                suppOutput.req_cnt = req_cnt;
                suppOutput.OfflnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclPlcy).ToString();
                suppOutput.OfflnCnclRfnd = WKG.General.Extensions.IsReqNull(this._configInfo.OfflnCnclRfnd.ToString()).ToString();
                suppOutput.OnlnCnclPlcy = WKG.General.Extensions.IsReqNull(this._configInfo.OnlnCnclPlcy).ToString();
                if (result1 != "" && !result1.Contains("×"))
                {
                    result1 = result1.ToString();
                    string cartid = result1;

                    //Api order
                    var result2 = await AddBooking("orders", this._configInfo.json_txt, input.Language,input.Currency);
                    ApiLogItem apiLogItem = new ApiLogItem();
                    ApiRequest Request = new ApiRequest();
                    Request.RequestType = ApiRequestTypes.ApiRequest;
                    Request.RequestStr = this._configInfo.json_txt.ToString();
                    Request.Logdt = DateTime.Now; // logging the request date & time 
                    apiLogItem.Request = Request;
                    ApiResponse Response = new ApiResponse();
                    Response.ResponseType = ApiResponseTypes.ApiResponse;
                    Response.ResponseStr = result2;
                    Response.Logdt = DateTime.Now; // logging the response date & time 
                    apiLogItem.Response = Response;
                    suppOutput.js_res = result2.ToString();
                    output.Log.Add(apiLogItem);
                    if (result2 != "" && !result2.Contains("×"))
                    {
                        TUIBookingResponse tUIBookingResponse = JsonConvert.DeserializeObject<TUIBookingResponse>(result2);
                        TUINoPayment tUINoPayment = new TUINoPayment();
                        tUINoPayment.uuid = tUIBookingResponse.uuid;
                        var ress = AddBooking("payments/no/payment", JsonConvert.SerializeObject(tUINoPayment), input.Language, input.Currency);
                        suppOutput.TicketNo = tUIBookingResponse.uuid.ToString();
                        suppOutput.OrderId = tUIBookingResponse.uuid.ToString();
                        output.Status = true;
                    }
                    else
                    {
                        JObject errmsg = JObject.Parse(result2.Substring(1).ToString());
                        suppOutput.Errors = errmsg["message"].ToString();
                        output.Status = false;
                    }
                }
                else
                {
                    try
                    {
                        suppOutput.js_res = result1.ToString();
                        JObject errmsg = JObject.Parse(result1.Substring(1).ToString());
                        suppOutput.Errors = errmsg["message"].ToString();
                        output.Status = false;
                    }
                    catch(Exception ex)
                    {
                        suppOutput.Errors = result1 !="" ? result1.Substring(1) : "Result from Api is Empty";
                        output.Status = false;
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
            return await Task.FromResult<TourOutput<List<SuppOutput>>>(output);
        }


        /*Method to Get Voucher Details*/
        public async Task<TourOutput<List<VoucherDetails>>> GetVoucherDetailsAsync(VoucherInput input)
        {
            string result = "";
            var output = new TourOutput<List<VoucherDetails>>();
            List<VoucherDetails> voucherDetails1 = new List<VoucherDetails>();
            output.Log = new List<ApiLogItem>();
            try
            {
                int cnt = 0;
                if (input.Type != "Booking")
                {
                    result = await ExecuteApi("orders/" + input.OrderId,input.Language,input.Currency);
                }
                else
                {
                    /*Adding 3 minutes delay to fetch the voucher details*/
                    while (cnt < 3)
                    {
                        await Task.Delay(60000);
                        //Thread.Sleep(10000);
                        result = await ExecuteApi("orders/" + input.OrderId, input.Language, input.Currency);
                        cnt++;
                    }
                }
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = "orders/" + input.OrderId;
                Request.Logdt = DateTime.Now; // LOGGING REQUEST DATE AND TIME 
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now; // LOGGING THE RESPONSE DATE AND TIME 
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                output.OriginalApiResponse = (!string.IsNullOrEmpty(result) && result.Contains("×")) ? result?.Substring(1)?.ToString() : result?.ToString();
                output.ApiRequest = "orders/" + input.OrderId;

                if (result != "" && !result.Contains("×"))
                {
                    output.Status = true;
                    
                    TUIBookingResponse tUIBookingResponse = JsonConvert.DeserializeObject<TUIBookingResponse>(result);
                    if (tUIBookingResponse != null)
                    {
                        foreach (var j in tUIBookingResponse.items)
                        {
                            VoucherDetails voucherDetails = new VoucherDetails();
                            voucherDetails.order_id = input.OrderId;
                            voucherDetails.bskt_itm_id = j.cart_item_uuid;
                            voucherDetails.uuid = j.uuid;
                            voucherDetails.SuppMapId = "TUI";
                            voucherDetails.ticket = j.transaction_code;
                            voucherDetails.Status = j.status;
                            voucherDetails.bskt_Status = tUIBookingResponse.status;
                            foreach (var k in j.vouchers)
                            {
                                voucherDetails.voucher = k.url;
                            }
                            voucherDetails1.Add(voucherDetails);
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
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/GetVoucherDetailsAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<List<VoucherDetails>>>(output);
        }


        /*Method to Cancel Tour tickets*/
        public async Task<TourOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input)
        {
            List<NonCancelledItems> nonCancelledItems1 = new List<NonCancelledItems>();
            List<TUITicketDetails> tUITicketDetails = JsonConvert.DeserializeObject<List<TUITicketDetails>>(this._configInfo.BasketId);
            var output = new TourOutput<SupplierCancelOutput>();
            output.Log = new List<ApiLogItem>();
            SupplierCancelOutput suppOutput = new SupplierCancelOutput();
            suppOutput.OthSrvRqstNo = input.OthSrvRqstNo;
            suppOutput.OthSrlNo = input.OthSrlNo;
            List<LogDetails> LogDetailss=new List<LogDetails>();
            try
            {
                foreach (var k in tUITicketDetails)
                {
                    var result = await CancelTUICart("orders/" + k.cnfm_bskt_uuid + "/items/" + k.cnfm_itm_uuid,input.Language,input.Currency);
                    LogDetails logDetails = new LogDetails();
                    logDetails.Request = this._configInfo.json_txt.ToString();
                    logDetails.Response = result;
                    LogDetailss.Add(logDetails);
                    suppOutput.LogDetails = LogDetailss;
                    ApiLogItem apiLogItem = new ApiLogItem();
                    ApiRequest Request = new ApiRequest();
                    Request.RequestType = ApiRequestTypes.ApiRequest;
                    Request.RequestStr = this._configInfo.json_txt.ToString();
                    Request.Logdt = DateTime.Now; // LOGGING THE REQUEST DATE AND TIME 
                    apiLogItem.Request = Request;
                    ApiResponse Response = new ApiResponse();
                    Response.ResponseType = ApiResponseTypes.ApiResponse;
                    Response.ResponseStr = result;
                    Response.Logdt = DateTime.Now; // LOGGGING THE RESPONSE DATE AND TIME 
                    apiLogItem.Response = Response;
                    output.Log.Add(apiLogItem);
                    if (result != "" && !result.Contains("×"))
                    {
                        output.Status = true;
                        suppOutput.Status = "C";
                    }
                    else
                    {
                        NonCancelledItems nonCancelledItems = new NonCancelledItems();
                        nonCancelledItems.tckt_qty = k.tckt_qty;
                        nonCancelledItems.diff_code = k.diff_code;
                        nonCancelledItems1.Add(nonCancelledItems);
                        JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                        if (errmsg.ContainsKey("message"))
                        {
                            suppOutput.Error = errmsg["message"].ToString();
                        }
                        else
                        {
                        }
                        output.Status = false;
                    }
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.Error = ex.Message.ToString();
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "BigBusOtherService/TourBookAsync",Logdt=DateTime.Now } });
            }

            suppOutput.NonCancelledItems = nonCancelledItems1;
            output.Result = suppOutput;
            return await Task.FromResult<TourOutput<SupplierCancelOutput>>(output);
        }


        /*Method to Get TUI RefundPolicy Details*/
        public async Task<TourOutput<RefundOutput>> GetRefundPolicy(CancelInput input)
        {
            var output = new TourOutput<RefundOutput>();
            output.Log = new List<ApiLogItem>();
            RefundOutput refundOutput = new RefundOutput();
            refundOutput.OthSrvRqstNo = input.OthSrvRqstNo;
            refundOutput.OthSrlNo = input.OthSrlNo;
            List<TicketDtls> ticketDtls = new List<TicketDtls>();
            try
            {
                Decimal TotalCnclChrg = 0;

                List<RefundTicketDetails> tUITicketDetails = JsonConvert.DeserializeObject<List<RefundTicketDetails>>(this._configInfo.BasketId);
                foreach (var k in tUITicketDetails)
                {

                    output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "orders/" + k.cnfm_bskt_uuid + "/items/" + k.cnfm_itm_uuid + "/refund-policies",Logdt= DateTime.Now } });
                    string result = await ExecuteApi("orders/" + k.cnfm_bskt_uuid + "/items/" + k.cnfm_itm_uuid+ "/refund-policies",input.Language,input.Currency);
                    List<Result> resultList = new List<Result>();
                    if (result != "" && !result.Contains("×"))
                    {
                        List<SupplierRefundPolicy> supplierRefunds = JsonConvert.DeserializeObject<List<SupplierRefundPolicy>>(result);
                        if (supplierRefunds.Count > 0)
                        {
                            foreach (var j in supplierRefunds)
                            {
                                string[] vs = j.applicable_until.Split(" ");
                                string appdate= WKG.General.Extensions.FormatDate(vs[0], "YYYY-MM-DD", "dd-MMM-yyyy"); ;
                                appdate= appdate+" "+vs[1];
                                TicketDtls ticketDtls1=new TicketDtls();
                                ticketDtls1.DiffCode = k.diff_code;

                                /*calculating cancellation charge based on whether the refund type is either percentage or Fixed*/
                                ticketDtls1.CnclChrgAmt = DateTime.Now>Convert.ToDateTime(j.applicable_until)?(j.type.ToUpper()== "PERCENTAGE"? Convert.ToString(Convert.ToDecimal(k.Amount)*(Convert.ToDecimal(j.value)/ Convert.ToDecimal(100.00))) : j.value.ToString()):"0";
                                ticketDtls1.CnclRuleChrgAmt = j.type.ToUpper()== "PERCENTAGE"? Convert.ToString(Convert.ToDecimal(k.Amount)*(Convert.ToDecimal(j.value)/ Convert.ToDecimal(100.00))) : j.value.ToString();
                                
                                ticketDtls1.CnclUntil = appdate.ToString();
                                ticketDtls1.CnclType = j.type.ToString();
                                ticketDtls1.CnclPeriod = WKG.General.Extensions.GetDateinFormat(j.period.ToString());
                                ticketDtls.Add(ticketDtls1);

                                /*Calculating total cancellation charge*/
                                TotalCnclChrg = TotalCnclChrg + Convert.ToDecimal(ticketDtls1.CnclChrgAmt);
                            }
                        }
                        output.Status = true;
                    }
                    else
                    {
                        refundOutput.Error = result;
                        output.Status = false;
                    }
                    output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result,Logdt=DateTime.Now } });

                }
                refundOutput.TotalCnclChrg = TotalCnclChrg.ToString();
                refundOutput.TicketDtls = ticketDtls;
                output.Result = refundOutput;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/GetTuiPickupAsync",Logdt=DateTime.Now } });
            }
            return await Task.FromResult<TourOutput<RefundOutput>>(output);
        }


        /*Method to Get TUI CancellationPolicy Details*/
        public async Task<TourOutput<TUICancellationPolicyOutput>> TUICancellationPolicy(TUICancellationPolicyInput input)
        {
            var output = new TourOutput<TUICancellationPolicyOutput>();
            output.Log = new List<ApiLogItem>();
            TUICancellationPolicyOutput tUICancellationPolicyOutput = new TUICancellationPolicyOutput();
            try
            {
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.ProductId + "/refund-policies",Logdt=DateTime.Now } });
                string result = await ExecuteApi("activities/"+input.ProductId+"/refund-policies",input.Language,input.Currency);
                List<C_Result> c_Results = new List<C_Result>();
                if (result != "" && !result.Contains("×"))
                {
                    List<CancellationPolicyOutput> cancellationPolicyOutputs = JsonConvert.DeserializeObject<List<CancellationPolicyOutput>>(result);
                    foreach(var item in cancellationPolicyOutputs)
                    {
                        C_Result c_Result=new C_Result();
                        c_Result.Uuid = item.uuid;
                        c_Result.Days = Convert.ToInt32(WKG.General.Extensions.GetDays(item.period) == "" ? 0 : WKG.General.Extensions.GetDays(item.period)).ToString();
                        c_Result.Hours = Convert.ToInt32(WKG.General.Extensions.GetHours(item.period) == "" ? 0 : WKG.General.Extensions.GetHours(item.period)).ToString();
                        c_Result.Minutes = Convert.ToInt32(WKG.General.Extensions.GetMinutes(item.period) == "" ? 0 : WKG.General.Extensions.GetMinutes(item.period)).ToString();
                        c_Result.PriceType = item.type.ToUpper() == "PERCENTAGE" ? "P":"F";
                        c_Result.Price = item.value.ToString();
                        c_Results.Add(c_Result);
                    }
                    tUICancellationPolicyOutput.Results = c_Results;
                    output.Result = tUICancellationPolicyOutput;
                    output.Status = true;
                }
                else
                {
                    string error = "";
                    error = result;
                    JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                    if (errmsg.ContainsKey("message"))
                    {
                        error = errmsg["message"].ToString();
                    }
                    output.Result = new TUICancellationPolicyOutput() { Errors = new List<CancellationPolicyError> { new CancellationPolicyError { ErrorText = error } } };
                    output.Status = false;
                    output.Status = false;
                }
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result,Logdt=DateTime.Now } });
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/TUICancellationPolicy",Logdt=DateTime.Now } });
            }
            return await Task.FromResult(output);

        }


        /*Method to Get TUI Customer and Participant info schema Details*/
        public async Task<TourOutput<ExtraParticipantInfo>> TUIExtraParticipantInfo(ExtraParticipantInfoInput input)
        {
            var output = new TourOutput<ExtraParticipantInfo>();
            ExtraParticipantInfo extraParticipantInfo=new ExtraParticipantInfo();
            ExtraParticipantInfoOutput extraParticipantInfoOutput1=new ExtraParticipantInfoOutput();
            output.Log = new List<ApiLogItem>();
            ExtraParticipantInfoOutput extraParticipantInfoOutput = new ExtraParticipantInfoOutput();
            try
            {
                List<BsktInfo> bsktInfos=new List<BsktInfo>();
                List<GuestInfo> guestInfos = new List<GuestInfo>();
                List<ExtraInfo> extraInfos = new List<ExtraInfo>();
                List<PrtcpntInfo> prtcpntInfos = new List<PrtcpntInfo>();
                EPIResult ePIResult =new EPIResult();
                ePIResult.ProductId=input.ProductId;
                ePIResult.BasketId=input.BasketId;
                BsktInfo bsktInfo=new BsktInfo();
                output.Log.Add(new ApiLogItem() { Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "activities/" + input.BasketId + "/customer/schema",Logdt=DateTime.Now } });
                string result = await ExecuteApi("carts/" + input.BasketId + "/customer/schema",input.Language,input.Currency);

                bsktInfo.BasketItemId = "";
                bsktInfo.BasketId = input.BasketId.ToString();
                bsktInfo.Response = result.ToString();
                bsktInfos.Add(bsktInfo);
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result,Logdt=DateTime.Now } });
                if (result != "" && !result.Contains("×"))
                {
                    output.Status = true;
                    JObject resultmsg = JObject.Parse(result.ToString());
                    JObject propjson = JObject.Parse(resultmsg["properties"].ToString());

                    List<string> propreq = JsonConvert.DeserializeObject<List<string>>(resultmsg["required"].ToString());
                    foreach (var items in propreq)
                    {
                        if (!this._configInfo.tui_extra_fld_excld_lst.Contains(items))
                        {
                            if (propjson.ContainsKey(items))
                            {
                                JObject propitems = JObject.Parse(propjson[items.ToString()].ToString());

                                if (items.ToString() == "extra_customer_data")
                                {
                                    List<string> exreqr = JsonConvert.DeserializeObject<List<string>>(propitems["required"].ToString());
                                    foreach(var r in exreqr)
                                    {
                                        JObject extrcustdatajson = JObject.Parse(propitems["properties"].ToString());
                                        JObject extrcustdataitem = JObject.Parse(extrcustdatajson[r.ToString()].ToString());
                                        if (extrcustdataitem.ContainsKey("required"))
                                        {
                                            List<string> exreq = JsonConvert.DeserializeObject<List<string>>(extrcustdataitem["required"].ToString());
                                            if (exreq.Count > 0)
                                            {
                                                JObject extrcustdataprop = JObject.Parse(extrcustdataitem["properties"].ToString());
                                                foreach (var req in exreq)
                                                {
                                                    if (extrcustdataprop.ContainsKey(req.ToString()) && !this._configInfo.tui_extra_fld_excld_lst.Contains(req.ToString()))
                                                    {
                                                        JObject extrcustdatainf = JObject.Parse(extrcustdataprop[req.ToString()].ToString());

                                                        ExtraInfo extraInfo = new ExtraInfo();
                                                        extraInfo.ExtraId = req.ToString();
                                                        extraInfo.ExtraTitle = extrcustdatainf["title"].ToString();
                                                        extraInfo.DataType = extrcustdatainf["type"].ToString();
                                                        if (extrcustdatainf.ContainsKey("format"))
                                                        {
                                                            extraInfo.Format = extrcustdatainf["format"].ToString();
                                                        }
                                                        if(extrcustdatainf.ContainsKey("enum") && extrcustdatainf.ContainsKey("enum_titles"))
                                                        {
                                                            extraInfo.Select = new List<SelectBox>();
                                                            List<string> valueEnum = extrcustdatainf["enum"].ToString().ToJsonObject<List<string>>();
                                                            List<string> titleEnum = extrcustdatainf["enum_titles"].ToString().ToJsonObject<List<string>>();
                                                            for(int i = 0;i< valueEnum.Count; i++)
                                                            {
                                                                extraInfo.Select.Add(new SelectBox { Name = titleEnum[i], Value = valueEnum[i] });
                                                            }
                                                        }
                                                        if (extrcustdatainf.ContainsKey("attr"))
                                                        {
                                                            Dictionary<string,string> extraCusDtlsAtr = extrcustdatainf["attr"].ToString().ToJsonObject<Dictionary<string,string>>();
                                                            extraInfo.Placeholder = extraCusDtlsAtr.ContainsKey("placeholder") ? extraCusDtlsAtr["placeholder"] : null;
                                                            extraInfo.Pattern = extraCusDtlsAtr.ContainsKey("pattern") ? extraCusDtlsAtr["pattern"] : null;
                                                        }
                                                        
                                                        extraInfos.Add(extraInfo);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    GuestInfo guestInfo = new GuestInfo();
                                    guestInfo.ExtraId = items.ToString();
                                    guestInfo.ExtraTitle = propitems["title"].ToString();
                                    guestInfo.DataType = propitems["type"].ToString();
                                    if (propitems.ContainsKey("format"))
                                    {
                                        guestInfo.Format = propitems["format"].ToString();
                                    }
                                    if (propitems.ContainsKey("enum") && propitems.ContainsKey("enum_titles"))
                                    {
                                        guestInfo.Select = new List<SelectBox>();
                                        List<string> valueEnum = propitems["enum"].ToString().ToJsonObject<List<string>>();
                                        List<string> titleEnum = propitems["enum_titles"].ToString().ToJsonObject<List<string>>();
                                        for(int i = 0;i < valueEnum.Count; i++)
                                        {
                                            guestInfo.Select.Add(new SelectBox { Name = titleEnum[i], Value = valueEnum[i] });
                                        }
                                    }
                                    if (propitems.ContainsKey("attr"))
                                    {
                                        Dictionary<string, string> extraCusDtlsAtr = propitems["attr"].ToString().ToJsonObject<Dictionary<string, string>>();
                                        guestInfo.Placeholder = extraCusDtlsAtr.ContainsKey("placeholder") ? extraCusDtlsAtr["placeholder"] : null;
                                        guestInfo.Pattern = extraCusDtlsAtr.ContainsKey("pattern") ? extraCusDtlsAtr["pattern"] : null;
                                    }
                                    guestInfos.Add(guestInfo);
                                }
                            }
                        }
                    }
                    ePIResult.GuestInfo = guestInfos;
                    ePIResult.ExtraInfo = extraInfos;
                }
                else
                {
                    output.Status = false;
                }

                List<BasketDetails> basketDetails = JsonConvert.DeserializeObject<List<BasketDetails>>(this._configInfo.BasketId);
                if(basketDetails != null)
                {
                    if (basketDetails.Count > 0)
                    {
                        foreach (var basket in basketDetails)
                        {
                            PrtcpntInfo prtcpntInfo = new PrtcpntInfo();
                            prtcpntInfo.BasketItemId = basket.BasketItemId;
                            List<PrtcpntItemInfo> prtcpntItemInfos = new List<PrtcpntItemInfo>();
                            string result1 = await ExecuteApi("carts/" + input.BasketId + "/items/" + basket.BasketItemId + "/participants/schema", input.Language, input.Currency); ;

                            BsktInfo bsktInfo1 = new BsktInfo();
                            bsktInfo1.BasketId = input.BasketId.ToString();
                            bsktInfo1.BasketItemId = basket.BasketItemId.ToString();
                            bsktInfo1.Response = result1.ToString();
                            bsktInfos.Add(bsktInfo1);
                            ApiLogItem apiLogItem = new ApiLogItem();
                            ApiRequest Request = new ApiRequest();
                            Request.RequestType = ApiRequestTypes.ApiRequest;
                            Request.RequestStr = "carts/" + input.BasketId + "/items/" + basket.BasketItemId + "/participants/schema";
                            Request.Logdt = DateTime.Now; // logging request date and time 
                            apiLogItem.Request = Request;
                            ApiResponse Response = new ApiResponse();
                            Response.ResponseType = ApiResponseTypes.ApiResponse;
                            Response.ResponseStr = result1;
                            Response.Logdt = DateTime.Now; // logging the response date and time 
                            apiLogItem.Response = Response;
                            output.Log.Add(apiLogItem);
                            if (result1 != "" && !result1.Contains("×"))
                            {
                                JObject prtcpntjson = JObject.Parse(result1);
                                JObject prtcpntprop = JObject.Parse(prtcpntjson["properties"].ToString());
                                if (prtcpntprop.ContainsKey("participants"))
                                {
                                    JObject prtcpnts = JObject.Parse(prtcpntprop["participants"].ToString());
                                    JObject prtcpntsitems = JObject.Parse(prtcpnts["items"].ToString());
                                    if (prtcpntsitems.ContainsKey("required"))
                                    {
                                        List<string> exreq = JsonConvert.DeserializeObject<List<string>>(prtcpntsitems["required"].ToString());
                                        if (exreq.Count > 0)
                                        {
                                            JObject prtcpntsitemsprop = JObject.Parse(prtcpntsitems["properties"].ToString());
                                            foreach (var i in exreq)
                                            {
                                                if (prtcpntsitemsprop.ContainsKey(i.ToString()))
                                                {
                                                    JObject prtcpntsitemsinfo = JObject.Parse(prtcpntsitemsprop[i.ToString()].ToString());
                                                    PrtcpntItemInfo prtcpntItemInfo = new PrtcpntItemInfo();
                                                    prtcpntItemInfo.PrtcpntId = i.ToString();
                                                    prtcpntItemInfo.PrtcpntTitle = prtcpntsitemsinfo["title"].ToString();
                                                    prtcpntItemInfo.DataType = prtcpntsitemsinfo["type"].ToString();
                                                    if (prtcpntsitemsinfo.ContainsKey("format"))
                                                    {
                                                        prtcpntItemInfo.Format = prtcpntsitemsinfo["format"].ToString();
                                                    }
                                                    if (prtcpntsitemsinfo.ContainsKey("enum") && prtcpntsitemsinfo.ContainsKey("enum_titles"))
                                                    {
                                                        prtcpntItemInfo.Select = new List<SelectBox>();
                                                        List<string> valueEnum = prtcpntsitemsinfo["enum"].ToString().ToJsonObject<List<string>>();
                                                        List<string> titleEnum = prtcpntsitemsinfo["enum_titles"].ToString().ToJsonObject<List<string>>();
                                                        for(int j = 0;j< valueEnum.Count; j++)
                                                        {
                                                            prtcpntItemInfo.Select.Add(new SelectBox { Name = titleEnum[j], Value = valueEnum[j] });
                                                        }
                                                    }
                                                    if (prtcpntsitemsinfo.ContainsKey("attr"))
                                                    {
                                                        Dictionary<string, string> extraCusDtlsAtr = prtcpntsitemsinfo["attr"].ToString().ToJsonObject<Dictionary<string, string>>();
                                                        prtcpntItemInfo.Placeholder = extraCusDtlsAtr.ContainsKey("placeholder") ? extraCusDtlsAtr["placeholder"] : null;
                                                        prtcpntItemInfo.Pattern = extraCusDtlsAtr.ContainsKey("pattern") ? extraCusDtlsAtr["pattern"] : null;
                                                    }
                                                    prtcpntItemInfos.Add(prtcpntItemInfo);
                                                }

                                            }
                                        }
                                    }
                                }
                            }
                            prtcpntInfo.PrtcpntItemInfo = prtcpntItemInfos;
                            prtcpntInfos.Add(prtcpntInfo);
                        }
                    }
                }

                ePIResult.PrtcpntInfo = prtcpntInfos;
                output.Log.Add(new ApiLogItem() { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result, Logdt=DateTime.Now } });
                extraParticipantInfoOutput.Result = ePIResult;
                extraParticipantInfo.ExtraParticipantInfoOutput = extraParticipantInfoOutput;
                extraParticipantInfo.BsktInfo = bsktInfos;
                output.Result= extraParticipantInfo;
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "TUITourService/TUICancellationPolicy", Logdt=DateTime.Now } });
            }
            return await Task.FromResult(output);
        }


        /*Method to Get TUI Access Token*/
        public async Task<string> SetTUIAccessToken(string SuppMapId, string Poscd)
        {
            var output = "";
            try
            {
                string LoginURL = _configInfo.end_pnt_url + "login";
                Login_Req login_Req = new Login_Req();
                login_Req.client_id = _configInfo.end_pnt_key1;
                login_Req.client_secret = _configInfo.end_pnt_key2;
                login_Req.grant_type = "client_credentials";
                string token = null;
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                client.DefaultRequestHeaders.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                var json = System.Text.Json.JsonSerializer.Serialize(login_Req);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = client.PostAsync(LoginURL, content).ContinueWith(responseTask =>
                {
                    HttpResponseMessage result1 = responseTask.Result;
                    if (result1.IsSuccessStatusCode)
                    {
                        var newres = result1.Content.ReadAsStringAsync();
                        JObject result = JObject.Parse(newres.Result.ToString());
                        token = result["access_token"].ToString();
                        output = token;
                    }
                });
                response.Wait();
                response.Dispose();
                client.Dispose();
                return output;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        #endregion

        #region Calling TUI supplier services

        /*Get Method*/
        public async Task<string> ExecuteApi(string url,string Language,string Currency)
        {
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, _configInfo.end_pnt_url + url);
                request.Headers.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                request.Headers.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    request.Headers.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    request.Headers.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                if (!string.IsNullOrEmpty(Language))
                {
                    request.Headers.Add("Accept-Language", Language);
                }
                else
                {
                    request.Headers.Add("Accept-Language", "en-GB");
                }
                request.Headers.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);
                var response = await client.SendAsync(request);
                string result = "";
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
                return "×"+ex.Message;
            }
        }

        public async Task<string> GetBasket(string Url, string Language, string Currency)
        {   
            try
            {
                string BasketId = null;
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                client.DefaultRequestHeaders.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                if (!string.IsNullOrEmpty(Language))
                {
                    client.DefaultRequestHeaders.Add("Accept-Language", Language);
                }
                else
                {
                    client.DefaultRequestHeaders.Add("Accept-Language", _configInfo.end_pnt_lang);
                }
                //client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                //client.DefaultRequestHeaders.Add("Accept-Language", _configInfo.end_pnt_lang);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);
                customer customer = new customer();
                var json = System.Text.Json.JsonSerializer.Serialize(customer);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + Url, content);
                string newres = await response.Content.ReadAsStringAsync(); 
                if (response.IsSuccessStatusCode)
                {
                    newres = await response.Content.ReadAsStringAsync();
                    JObject result = JObject.Parse(newres.ToString());
                    BasketId = result["uuid"].ToString();
                    response.Dispose();
                    client.Dispose();
                }
                else
                {
                    BasketId = "×";
                    BasketId += await response.Content.ReadAsStringAsync();
                }
                return BasketId;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        /*Post Method*/
        public async Task<string> AddTicketsToCart(string Url, List<TUIReserve> tUIReserveInput, string Language, string Currency)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                client.DefaultRequestHeaders.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                
                //client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);
                var json = System.Text.Json.JsonSerializer.Serialize(tUIReserveInput);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + Url, content);
                string result = null;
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

        /*Put Method*/
        public async Task<string> AddGuestDetails(string Url, TUIGuestInfo tUIBook, string Language, string Currency)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                client.DefaultRequestHeaders.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                //client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);
                var json = System.Text.Json.JsonSerializer.Serialize(tUIBook);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync(_configInfo.end_pnt_url + Url, content);
                string result = null;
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

        public async Task<string> AddGuestDetails(string Url, string tUIBook, string Language, string Currency)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                client.DefaultRequestHeaders.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                //client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);
                HttpContent content = new StringContent(tUIBook, Encoding.UTF8, "application/json");

                var response = await client.PutAsync(_configInfo.end_pnt_url + Url, content);
                string result = null;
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

        /*Post Method*/
        public async Task<string> AddBooking(string Url, string tUIBook, string Language, string Currency)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                client.DefaultRequestHeaders.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                //client.DefaultRequestHeaders.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);
                HttpContent content = new StringContent(tUIBook, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_configInfo.end_pnt_url + Url, content);
                string result = null;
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

        /*Delete Method*/
        public async Task<string> CancelTUICart(string Url, string Language, string Currency)
        {
            var output = "";
            try
            {
                TUIcancellation tUIcancellation=JsonConvert.DeserializeObject<TUIcancellation>(this._configInfo.json_txt);
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Delete, _configInfo.end_pnt_url + Url);
                request.Content = new StringContent(this._configInfo.json_txt, Encoding.UTF8, "application/json");

                request.Headers.Add("X-Musement-Application", _configInfo.end_pnt_key3);
                request.Headers.Add("X-Musement-Version", _configInfo.end_pnt_vrsn);
                if (!string.IsNullOrEmpty(Currency))
                {
                    request.Headers.Add("X-Musement-Currency", Currency);

                }
                else
                {
                    request.Headers.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                }
                if (!string.IsNullOrEmpty(Language))
                {
                    request.Headers.Add("Accept-Language", Language);
                }
                else
                {
                    request.Headers.Add("Accept-Language", _configInfo.end_pnt_lang);
                }
                //request.Headers.Add("X-Musement-Currency", _configInfo.end_pnt_crncy);
                //request.Headers.Add("Accept-Language", _configInfo.end_pnt_lang);
                request.Headers.Add("Authorization", "Bearer " + _configInfo.end_pnt_tkn);

                var response = await client.SendAsync(request);
                string newres = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    output = "Cancelled";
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