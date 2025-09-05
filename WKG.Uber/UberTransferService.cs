using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Text;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.Transfer.Core.Domain;
using WKG.Uber.Interfaces;
using static WKG.Transfer.Core.Domain.UberPickupResponse;


namespace WKG.Uber
{
    public class UberTransferService : IUberTransferService
    {
        #region elements

        ILogger<UberTransferService> _logger = null;
        Config _configInfo = null;
        IConfiguration _iconfig = null;

        #endregion

        #region Constructor
        public UberTransferService(ILogger<UberTransferService> logger, Config configJson, IConfiguration iconfig)
        {
            this._logger = logger;
            this._configInfo = configJson;
            this._iconfig = iconfig;
        }

        #endregion

        #region public Methods

        /*Method to get uber availability details*/
        public async Task<TransferOutput<TransferAvailabilityResponse>> GetAvailabilityAsync(TransferAvailabilityRequest input)
        {
            var output = new TransferOutput<TransferAvailabilityResponse>();
            output.Log = new List<ApiLogItem>();
            try
            {
                // Building uber availability request
                StringBuilder JsonData = new StringBuilder();
                JsonData.Append("{");
                foreach (var item in input.StopList)
                {
                    if (item.Order == "1")
                    {
                        JsonData.Append("\"pickup\":{");
                        JsonData.Append("\"latitude\":" + item.Latitude + ",");
                        JsonData.Append("\"longitude\":" + item.Longitude + "");
                        JsonData.Append("},");
                    }
                    else
                    {
                        JsonData.Append("\"dropoff\":{");
                        JsonData.Append("\"latitude\":" + item.Latitude + ",");
                        JsonData.Append("\"longitude\":" + item.Longitude + "");
                        JsonData.Append("}");
                    }
                }
                if (input.UberRateType.ToUpper().ToString() != "OR")
                {
                    if (input.UberRateType.ToUpper().ToString() == "SR")
                    {
                        DateTime dt = DateTime.ParseExact(input.PickupTime, "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
                        var time = (dt.ToUniversalTime() - new DateTime(1970, 1, 1));
                        var totms = Convert.ToInt64(time.TotalMilliseconds);
                        JsonData.Append(",\"scheduling\":{");
                        JsonData.Append("\"pickup_time\":" + totms + "");
                        JsonData.Append("}");
                    }
                    else if (input.UberRateType.ToUpper().ToString() == "FR")
                    {
                        JsonData.Append(",\"deferred_ride_options\":{");
                        JsonData.Append("\"pickup_day\":\"" + WKG.General.Extensions.FormatDate(WKG.General.Extensions.DateSplit(input.PickupTime, new char[] { ' ' }, 0), "DD-MMM-YYYY", "yyyy-MM-dd") + "\"");
                        JsonData.Append("}");
                    }
                }
                JsonData.Append("}");
                var result = await ExecuteUberAvailabilityApi(this._configInfo.end_pnt_url + "v1/guests/trips/estimates", JsonData.ToString(), input.Language,input.Currency);
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = JsonData.ToString();
                Request.Logdt = DateTime.Now; // Logging the request date and time
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now; // Logging the response date and time
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                if (result != "" && !result.Contains("×"))
                {
                    UberAvailabilityResponse uberAvailabilityResponse = JsonConvert.DeserializeObject<UberAvailabilityResponse>(result);
                    TAResult tAResult = new TAResult();
                    List<SupplierVehicles> supplierVehicleslst = new List<SupplierVehicles>();
                    SupplierVehicles supplierVehicles = new SupplierVehicles();
                    List<Vehicles> Vehicles = new List<Vehicles>();
                    if (uberAvailabilityResponse.fares_unavailable == false)
                    {
                        foreach (var i in uberAvailabilityResponse.product_estimates)
                        {
                            if (i.product.display_name != null && this._configInfo.VehicleDetails.Contains(General.Extensions.ReplaceWhiteSpaces(i.product.display_name.ToString())) && (input.UberRateType == "OR" || (i.product.display_name.ToString().ToLower().Replace(" ", "") != "access" && i.product.display_name.ToString().ToLower().Replace(" ", "") != "assist")))
                            {

                                if ((input.UberRateType == "FR" && i.product.advance_booking_type != null && i.product.advance_booking_type.ToUpper() == "FLEXIBLE")
                                    || (input.UberRateType == "FR" && i.product.advance_booking_type == null)
                                    || (input.UberRateType == "SR" && i.product.advance_booking_type != null && (i.product.advance_booking_type.ToUpper() == "SCHEDULED" || i.product.advance_booking_type.ToUpper() == "RESERVE"))
                                    || (input.UberRateType == "SR" && i.product.advance_booking_type == null)
                                    || (input.UberRateType == "OR"))
                                {

                                    bool breserve = false;
                                    if (input.UberRateType == "SR")
                                    {
                                        if (input.Reserve.ToUpper() == "TRUE")
                                        {
                                            breserve = i.product.reserve_info.enabled;
                                        }
                                        else
                                        {
                                            if (i.product.scheduling_enabled == null)
                                            {
                                                breserve = false;
                                            }
                                            else
                                            {
                                                if (i.product.scheduling_enabled)
                                                {
                                                    breserve = true;
                                                }
                                                else
                                                {
                                                    breserve = false;
                                                }
                                            }
                                        }
                                        try
                                        {
                                            var iconfigSection = _iconfig.GetSection("WKL:WklConfig:ValidateUberBlockType").Value;                                            
                                            if (!string.IsNullOrEmpty(iconfigSection) && iconfigSection.ToUpper() == "TRUE")
                                            {
                                                if (i.fulfillment_indicators != null && i.fulfillment_indicators.request_blocker != null && i.fulfillment_indicators.request_blocker.block_type != null)
                                                {
                                                    if (i.fulfillment_indicators.request_blocker.block_type.ToUpper() == "WARN" || i.fulfillment_indicators.request_blocker.block_type.ToUpper() == "BLOCK")
                                                    {
                                                        breserve = false;
                                                    }

                                                }
                                            }
                                        }
                                        catch { }
                                    }
                                    else if (input.UberRateType == "OR")
                                    {
                                        if (i.product.reserve_info.enabled || (i.estimate_info.pickup_estimate != null && i.estimate_info.pickup_estimate > 0))
                                        {
                                            breserve = true;
                                        }
                                    }

                                    if ((input.UberRateType == "OR" && breserve) || input.UberRateType == "FR" || ((input.UberRateType == "SR") && breserve))
                                    {
                                        Vehicles Vehicles1 = new Vehicles();
                                        Vehicles1.ProductId = i.product.product_id.ToString();
                                        Vehicles1.VehicleId = General.Extensions.ReplaceWhiteSpaces(i.product.display_name.ToString());  //i.product.display_name.ToString().ToLower().Replace(" ", "");
                                        Vehicles1.VehicleName = i.product.display_name.ToString();
                                        Vehicles1.Description = i.product.description.ToString();
                                        Vehicles1.NoOfSeats = i.product.capacity.ToString();
                                        Vehicles1.ReserveAplcbl = i.product.reserve_info.enabled.ToString();
                                        Vehicles1.ReserveSTM = i.product.reserve_info.scheduled_threshold_minutes.ToString();
                                        Vehicles1.ReserveFCTM = i.product.reserve_info.free_cancellation_threshold_minutes.ToString();
                                        Vehicles1.FareId = i.estimate_info.fare_id.ToString();
                                        Vehicles1.PickupEstimate = i.estimate_info.pickup_estimate.ToString();
                                        if (i.estimate_info.fare != null)
                                        {
                                            Vehicles1.Currency = i.estimate_info.fare.currency_code.ToString();
                                            Vehicles1.Price = i.estimate_info.fare.value.ToString();
                                            Vehicles1.FareExpAt = i.estimate_info.fare.expires_at.ToString();
                                            Vehicles1.FareExpInMin = FormatTimeStampToMinutes(i.estimate_info.fare.expires_at.ToString());
                                            if (i.estimate_info.fare.fare_breakdown != null)
                                            {
                                                foreach (var k in i.estimate_info.fare.fare_breakdown)
                                                {
                                                    Vehicles1.JobPriceType = "Fare";
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Vehicles1.Currency = (i.estimate_info.estimate.currency_code !=null ? i.estimate_info.estimate.currency_code : "");
                                            Vehicles1.Price = i.estimate_info.estimate.high_estimate.ToString();
                                            Vehicles1.JobPriceType = "Estimate";
                                        }
                                        if (i.estimate_info.trip != null)
                                        {
                                            Vehicles1.DistanceUnit = i.estimate_info.trip.distance_unit.ToString();
                                            Vehicles1.Distance = i.estimate_info.trip.distance_estimate.ToString();
                                            Vehicles1.DurationScnds = i.estimate_info.trip.duration_estimate.ToString();
                                        }

                                        Vehicles.Add(Vehicles1);
                                    }

                                }
                            }

                        }
                    }
                    supplierVehicles.SuppMapId = "UB";
                    supplierVehicles.Vehicles = Vehicles;
                    supplierVehicleslst.Add(supplierVehicles);
                    tAResult.SupplierVehicles = supplierVehicleslst;
                    output.Result = new TransferAvailabilityResponse() { TransferAvailabilityRS = tAResult };
                    output.Status = true;
                }
                else
                {
                
                    output.Result = new TransferAvailabilityResponse() { Errors = new List<TAError> { new TAError { ErrorText = result } } };
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Result = new TransferAvailabilityResponse() { Errors = new List<TAError> { new TAError { ErrorText = ex.Message } } };
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "UberTransferServices/GetUberPickupAsync",Logdt = DateTime.Now 
                } });
            }
            return await Task.FromResult<TransferOutput<TransferAvailabilityResponse>>(output);
        }

        /*Method to retry uber availability details*/
        public async Task<string> GetAvailabilityRetryAsync(string JsonData, string Language, string Currency)
        {
            var output = new TransferOutput<TransferAvailabilityResponse>();
            output.Log = new List<ApiLogItem>();
            
            
            
            string res=null;
            try
            {
                var result = await ExecuteUberAvailabilityApi(this._configInfo.end_pnt_url + "v1/guests/trips/estimates", JsonData.ToString(),Language,Currency);
                res = result;
                if (result != "" && !result.Contains("×"))
                {
                    res = result;
                }
                else
                {
                    output.Result = new TransferAvailabilityResponse() { Errors = new List<TAError> { new TAError { ErrorText = result } } };
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Result = new TransferAvailabilityResponse() { Errors = new List<TAError> { new TAError { ErrorText = ex.Message } } };
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "UberTransferServices/GetUberPickupAsync",Logdt=DateTime.Now } });
            }
            return await Task.FromResult<string>(res);
        }
       
        



        /*Method to get uber Pickup details*/
        public async Task<TransferOutput<UberPickupOutput>> GetUberPickupAsync(UberPickupInput input)
        {
            var output = new TransferOutput<UberPickupOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                // If input.UberPin is true, add 'place_provider' to the query parameters, taking its value from a static class.
                string reqestStr = "/v1/guests/zones?latitude=" + input.Latitude + "&longitude=" + input.Longitude + (input.UberPin ? $"&place_provider={APIConfig.UberConfig.UberProviders["G"]}" : "");

                output.Log.Add(new ApiLogItem() 
                { Request = new ApiRequest
                { RequestType = ApiRequestTypes.ApiRequest, RequestStr = reqestStr, Logdt = DateTime.Now } });

                //var result = await ExecuteUberApi(this._configInfo.end_pnt_url + "/v1/guests/zones?latitude=" + input.Latitude + "&longitude=" + input.Longitude,input.Language,input.Currency);
                
                var result = await ExecuteUberApi(this._configInfo.end_pnt_url + reqestStr, input.Language,input.Currency);

                output.Log.Add(new ApiLogItem() 
                { Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = result , Logdt = DateTime.Now  } });
                if (result != "" && !result.Contains("×"))
                {
                    JObject jresult = JObject.Parse(result.ToString());
                    UberPickupResult uberPickupResult = new UberPickupResult();
                    if (jresult.ContainsKey("master_zone"))
                    {
                        UberPickupResponse.UberPickupResponseSubzns uberPickupResponseSubzns = JsonConvert.DeserializeObject<UberPickupResponse.UberPickupResponseSubzns>(result);
                        List<Subzone> subzonelst = new List<Subzone>();
                        uberPickupResult.MastId = uberPickupResponseSubzns.master_zone.id.ToString();

                        // Check the sub_zones in the master_zone is not null build the response,
                        // Other using the access_points in the masterZone
                        if (uberPickupResponseSubzns.master_zone.sub_zones != null)
                        {
                            foreach (var i in uberPickupResponseSubzns.master_zone.sub_zones)
                            {
                                Subzone subzone = new Subzone();
                                subzone.SubZoneId = i.id.ToString();
                                subzone.SubZoneName = i.name.ToString();
                                List<AccessPnt> accessPnts = new List<AccessPnt>();
                                foreach (var k in i.access_points)
                                {
                                    AccessPnt accessPnt = new AccessPnt();
                                    accessPnt.ApntId = k.id.ToString();
                                    accessPnt.ApntLabel = k.label.ToString();
                                    accessPnt.ApntLatitude = k.latitude.ToString();
                                    accessPnt.ApntLongitude = k.longitude.ToString();
                                    accessPnt.ApntNote = k.rider_wayfinding_note.ToString();
                                    accessPnts.Add(accessPnt);
                                }
                                subzone.AccessPnt = accessPnts;
                                subzonelst.Add(subzone);
                            }

                            // If input.SubZoneNam is provided, filter the response to include only matching sub-zones.
                            // Otherwise, include all sub-zones from the response.
                            if (!string.IsNullOrEmpty(input.SubZoneNam))
                            {
                                List<Subzone> matchedSubzone = new List<Subzone>();
                                matchedSubzone = subzonelst
                                                 .Where(z => z.SubZoneName.Trim().ToUpper()
                                                 .Contains(input.SubZoneNam.Trim().ToUpper()))
                                                 .ToList();
                                
                                if (matchedSubzone?.Count > 0)
                                {
                                    subzonelst = matchedSubzone;
                                }
                            }
                            // If input.AccssPntNam is provided, filter the response to include only matching AccessPnt.
                            // Otherwise, include all AccessPnt from the API response.
                            if (!string.IsNullOrEmpty(input.AccssPntNam))
                            {
                                foreach (var subzone in subzonelst)
                                {
                                    List<AccessPnt> matchedAccessPnt = new List<AccessPnt>();
                                    matchedAccessPnt = subzone.AccessPnt
                                                           .Where(ap => ap.ApntLabel.Trim().ToUpper()
                                                           .Contains(input.AccssPntNam.Trim().ToUpper()))
                                                           .ToList();

                                    if (matchedAccessPnt?.Count > 0)
                                    {
                                        subzone.AccessPnt =  matchedAccessPnt;
                                    }
                                   
                                }
                            }
                            uberPickupResult.Subzone = subzonelst;
                        }
                        else if (uberPickupResponseSubzns.master_zone.access_points != null)
                        {
                            List<AccessPnt> accessPnts = new List<AccessPnt>();
                            accessPnts.AddRange(uberPickupResponseSubzns.master_zone.access_points.Select(ap => new AccessPnt
                            {
                                ApntId = ap.id.ToString(),
                                ApntLabel = ap.label,
                                ApntLatitude = ap.latitude.ToString(),
                                ApntLongitude = ap.longitude.ToString(),
                                ApntNote = ap.rider_wayfinding_note
                            }));

                            if (!string.IsNullOrEmpty(input.AccssPntNam))
                            {
                                List<AccessPnt> matchedAccessPnt = new List<AccessPnt>();
                                matchedAccessPnt = accessPnts
                                            .Where(ap => ap.ApntLabel.Trim().ToUpper()
                                            .Contains(input.AccssPntNam.Trim().ToUpper()))
                                            .ToList();

                                if (matchedAccessPnt?.Count > 0)
                                {
                                    accessPnts =  matchedAccessPnt;
                                }
                            }

                            uberPickupResult.AccessPnt = accessPnts;
                        }
                    }
                    else
                    {
                        UberPickupResponse.UberPickupResponseAccs uberPickupResponseAccs = JsonConvert.DeserializeObject<UberPickupResponse.UberPickupResponseAccs>(result);
                        if (uberPickupResponseAccs.access_points != null)
                        {
                            List<AccessPnt> accessPnts = new List<AccessPnt>();

                            // If input.AccssPntNam is provided and matches an access point, filter to include only that matching access point.
                            // Otherwise, include all access points.
                            
                            foreach (var i in uberPickupResponseAccs.access_points)
                            {
                                AccessPnt accessPnt = new AccessPnt();
                                accessPnt.ApntId = i.id.ToString();
                                accessPnt.ApntLabel = i.label.ToString();
                                accessPnt.ApntLatitude = i.latitude.ToString();
                                accessPnt.ApntLongitude = i.longitude.ToString();
                                accessPnt.ApntNote = i.rider_wayfinding_note.ToString();
                                accessPnts.Add(accessPnt);
                            }

                            if (!string.IsNullOrEmpty(input.AccssPntNam))
                            {
                                List<AccessPnt> matchedAccessPnt = new List<AccessPnt>();
                                matchedAccessPnt = accessPnts
                                            .Where(ap => ap.ApntLabel.Trim().ToUpper()
                                            .Contains(input.AccssPntNam.Trim().ToUpper()))
                                            .ToList();

                                if (matchedAccessPnt?.Count > 0)
                                {
                                    accessPnts = matchedAccessPnt;
                                }
                            }
                            uberPickupResult.AccessPnt = accessPnts;
                        }
                    }
                    output.Result = new UberPickupOutput() { Result = uberPickupResult };
                    output.Status = true;
                }
                else
                {
                    output.Result = new UberPickupOutput() { Errors = new List<UberPickupError> { new UberPickupError { ErrorText = result } } };
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Result = new UberPickupOutput() { Errors = new List<UberPickupError> { new UberPickupError { ErrorText = ex.Message } } };
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "UberTransferServices/GetUberPickupAsync", Logdt = DateTime.Now } });
            }
            return await Task.FromResult<TransferOutput<UberPickupOutput>>(output);
        }

  




        /*Method to do uber vehicle booking*/
        public async Task<TransferOutput<List<SuppOutput>>> TransferBookAsync(BookingInput input, int cnt)
        {
            var output = new TransferOutput<List<SuppOutput>>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            output.Log = new List<ApiLogItem>();
            try
            {
                List<Item> items = new List<Item>();
                SuppOutput suppOutput = new SuppOutput();

                var result = await ExecuteUberAvailabilityApi(this._configInfo.end_pnt_url + "v1/guests/trips", this._configInfo.json_txt,input.Language,input.Currency);
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = this._configInfo.json_txt.ToString();
                Request.Logdt = DateTime.Now; // logging the request time and date . 
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now; // logging the response time and time .
                apiLogItem.Response = Response;
                suppOutput.js_req = this._configInfo.json_txt.ToString();
                output.Log.Add(apiLogItem);
                int k = 1;
                foreach (var i in input.CartDtls)
                {
                    if (cnt == k)
                    {
                        if (i.SuppMapId == "UB")
                        {
                            suppOutput.ProductId = i.TransferDtls.VhclId.ToString();
                            suppOutput.JourneyTyp = i.TransferDtls.JourneyTyp.ToString();
                            suppOutput.SuppMapId = "UB";
                            suppOutput.WkgId = i.WkgId;
                            suppOutput.req_cnt = cnt;
                            suppOutput.PickupTime = i.TransferDtls.PickUpDt + " " + i.TransferDtls.PickUpTm;
                        }
                    }
                    k = k + 1;
                }
                if (result != "" && !result.Contains("×"))
                {
                    output.Status = true;
                    UberBookingResponse uberBookingResponse = JsonConvert.DeserializeObject<UberBookingResponse>(result);
                    suppOutput.OthSrlNo = "1";
                    suppOutput.TicketNo = uberBookingResponse.request_id.ToString();
                    suppOutput.OthSrlNo = "1";
                }
                else
                {
                    try
                    {
                        JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                        if (errmsg.ContainsKey("code"))
                        {
                            var ermsg = errmsg["code"].ToString();
                            if (ermsg.ToUpper() == "INVALID_FARE_ID" || ermsg.ToUpper() == "FARE_EXPIRED")
                            {
                                suppOutput.Errors = ermsg;
                            }
                            else
                            {
                                suppOutput.Errors = errmsg["message"].ToString();
                            }
                        }
                        else
                        {
                            suppOutput.Errors = errmsg["message"].ToString();
                        }
                    }
                    catch(Exception ex)
                    {
                        suppOutput.Errors = result != "" ? result.Substring(1) : "Result from Api is Empty";
                    }
                    output.Status = false;
                }
                suppOutput.js_res = result.ToString();
                suppOutputs.Add(suppOutput);
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "UberTransferServices/TransferBookAsync", Logdt = DateTime.Now } });
            }
            output.Result = suppOutputs;
            return await Task.FromResult<TransferOutput<List<SuppOutput>>>(output);
        }


        /*Method to cancel uber booking*/
        public async Task<TransferOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input)
        {
            var output = new TransferOutput<SupplierCancelOutput>();
            SupplierCancelOutput suppOutput = new SupplierCancelOutput();
            output.Log = new List<ApiLogItem>();
            List<LogDetails> LogDetailss = new List<LogDetails>();
            try
            {
                suppOutput.OthSrvRqstNo = input.OthSrvRqstNo;
                suppOutput.OthSrlNo = input.OthSrlNo;
                var result = await CancelUberCart(this._configInfo.end_pnt_url + "v1/guests/trips/" + this._configInfo.BasketId, input.Language,input.Currency);
                LogDetails logDetails = new LogDetails();
                logDetails.Request = "v1/guests/trips/" + this._configInfo.BasketId;
                logDetails.Response = result;
                LogDetailss.Add(logDetails);
                suppOutput.LogDetails = LogDetailss;
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = "v1/guests/trips/" + this._configInfo.BasketId;
                Request.Logdt = DateTime.Now; // logging the request date and time 
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now; // logging the response date and time 
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                if (result != "" && !result.Contains("×"))
                {
                    output.Status = true;
                    suppOutput.Status = "C";
                }
                else
                {
                    output.Status = false;
                    try
                    {
                        JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                        suppOutput.Error = errmsg["message"].ToString();
                    }
                    catch
                    {
                        suppOutput.Error = result.Substring(1).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "UberTransferServices/TransferBookAsync", Logdt = DateTime.Now } });
            }
            output.Result = suppOutput;
            return await Task.FromResult<TransferOutput<SupplierCancelOutput>>(output);
        }

        public async Task<TransferOutput<UberApiRespone>> FetchStatusUber( string TargetJobId )
        {
            var output = new TransferOutput<UberApiRespone> {
                Log = new List<ApiLogItem>(),
                Status = false,
                Result = new UberApiRespone()
            };
            string request = $"{_configInfo.end_pnt_url}v1/guests/trips/{TargetJobId}";
            try
            {
                string apiResponse = await ExecuteUberApi(request, null, null);
                if(apiResponse != null && !string.IsNullOrEmpty(apiResponse) && !apiResponse.Contains("×"))
                {
                    output.Result = apiResponse.ToJsonObject<UberApiRespone>();
                    output.Status = true;
                    output.Log.Add(new ApiLogItem
                    {
                        Request = new ApiRequest { Logdt = DateTime.Now, RequestStr = request, RequestType = ApiRequestTypes.ApiRequest },
                        Response = new ApiResponse { Logdt = DateTime.Now, ResponseStr = apiResponse, ResponseType = ApiResponseTypes.ApiResponse },
                        Error = null
                    });
                }
                else
                {
                    string temp = apiResponse.Contains("×") ? apiResponse.Substring(1) : "Api Response is Empty";
                    output.Status = false;
                    output.Result.Error = temp;
                    output.Log.Add(new ApiLogItem
                    {
                        Request = new ApiRequest { Logdt = DateTime.Now, RequestStr = request, RequestType = ApiRequestTypes.ApiRequest },
                        Response = new ApiResponse { Logdt = DateTime.Now, ResponseStr = temp, ResponseType = ApiResponseTypes.ApiResponse },
                        Error = new ErrorLog { ErrorDetail = "Api Error",ErrorMessage = "temp",ErrorMethodName = nameof(FetchStatusUber),ErrorType = ErrorLogTypes.ApiError,Logdt = DateTime.Now }
                    });
                }
                
            }
            catch(Exception ex)
            {
                output.Status = false;
                output.Result.Error = ex.Message;
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest { Logdt = DateTime.Now, RequestStr = request, RequestType = ApiRequestTypes.ApiRequest },
                    Response = null,
                    Error = new ErrorLog { ErrorDetail = "Exception in FetchStatusUber", ErrorMessage = ex.Message,ErrorMethodName = nameof(FetchStatusUber),ErrorType = ErrorLogTypes.Exception,Logdt = DateTime.Now }
                });
            }
            return output;
        }

        #endregion

        #region Calling uber supplier services

        /*Get Method*/
        public async Task<string> SetUberAccessToken(string SuppMapId, string Poscd)
        {
            var output = "";
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, this._configInfo.tkn_url + "?scope=" + this._configInfo.end_pnt_key4 + "&client_id=" + this._configInfo.end_pnt_key1 + "&grant_type=" + this._configInfo.end_pnt_key3 + "&client_secret=" + this._configInfo.end_pnt_key2);
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var newres = await response.Content.ReadAsStringAsync();
                JObject result = JObject.Parse(newres.ToString());
                output = result["access_token"].ToString();
                return output;
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        public async Task<string> ExecuteUberApi(string Url, string Language, string Currency)
        {
            var output = "";
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, Url);
                if (this._configInfo.pos_actv_end_pnt == "P")
                {
                    request.Headers.Add("x-uber-organizationuuid", this._configInfo.ubr_org_uuid);
                }
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("currency_code", Currency);

                }
                if (!string.IsNullOrEmpty(Language))
                {
                    client.DefaultRequestHeaders.Add("Accept-Language", Language);
                }
                request.Headers.Add("Authorization", "Bearer " + this._configInfo.end_pnt_tkn);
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

        /*Post Method*/
        public async Task<string> ExecuteUberAvailabilityApi(string Url, string Jsontxt, string Language, string Currency)
        {
            try
            {
                using var client = new HttpClient();
                if (this._configInfo.pos_actv_end_pnt == "P")
                {
                    client.DefaultRequestHeaders.Add("x-uber-organizationuuid", this._configInfo.ubr_org_uuid);
                }
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("currency_code", Currency);

                }                
                if (!string.IsNullOrEmpty(Language))
                {
                    client.DefaultRequestHeaders.Add("Accept-Language", Language);
                }
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + this._configInfo.end_pnt_tkn);
                var json = System.Text.Json.JsonSerializer.Serialize(Jsontxt);
                HttpContent content = new StringContent(Jsontxt, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(Url, content);
                string newres = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    newres = await response.Content.ReadAsStringAsync();
                    response.Dispose();
                    client.Dispose();
                }
                else
                {
                    newres = "×";
                    newres += await response.Content.ReadAsStringAsync();
                }
                return newres.ToString();
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }

        /*Delete Method*/
        public async Task<string> CancelUberCart(string Url, string Language, string Currency)
        {
            var output = "";
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Delete, Url);
                if (this._configInfo.pos_actv_end_pnt == "P")
                {
                    request.Headers.Add("x-uber-organizationuuid", this._configInfo.ubr_org_uuid);
                }
                if (!string.IsNullOrEmpty(Currency))
                {
                    client.DefaultRequestHeaders.Add("currency_code", Currency);

                }
                if (!string.IsNullOrEmpty(Language))
                {
                    client.DefaultRequestHeaders.Add("Accept-Language", Language);
                }
                request.Headers.Add("Authorization", "Bearer " + this._configInfo.end_pnt_tkn);
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                if (response.IsSuccessStatusCode)
                {
                    //output = await response.Content.ReadAsStringAsync();
                    output = "cart Cancelled Successfully";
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


        #region Private Methods 

        private string FormatTimeStampToMinutes(string dateStr)
        {
            if (!long.TryParse(dateStr, out long epochSeconds))
                return "";

            DateTime targetTime = DateTimeOffset.FromUnixTimeSeconds(epochSeconds).UtcDateTime;
            DateTime currentTime = DateTime.UtcNow;

            TimeSpan timeDifference = targetTime - currentTime;
            int totalMinutes = (int)Math.Round(timeDifference.TotalMinutes);

            if (totalMinutes <= 0)
                return "";

            return totalMinutes.ToString();
        }

        #endregion

    }
}