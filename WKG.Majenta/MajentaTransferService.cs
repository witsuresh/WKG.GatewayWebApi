using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.Majenta.Interfaces;
using WKG.Transfer.Core;
using WKG.Transfer.Core.Domain;

namespace WKG.Majenta
{
    public class MajentaTransferService: IMajentaTransferService
    {
        #region properties
        ILogger<MajentaTransferService> _logger = null;
        Config _configInfo = null;
        #endregion

        #region classes
        public class MajentaAvalRq
        {
            public string bookingDateType { get; set; }
            public string secondNumber { get; set; }
            public string bookingDate { get; set; }
            public string phone { get; set; }
            public string email { get; set; }
            public string customerAccountNumber { get; set; }
            public List<_stopRecordList> stopRecordList { get; set; } 
            public ArrayList services { get; set; }
            public List<_extrasRecordList> extrasRecordList { get; set; }
            public List<_passengerRecordList> passengerRecordList { get; set; }

            private string _bookingNotes = String.Empty;
            public string bookingNotes
            {
                get { return _bookingNotes; }
                set { _bookingNotes = value; }
            }

        }

        public class MajentaCancelRq
        {
            public string bookingId { get; set; }
        }

        public class _stopRecordList
        {
            public string type { get; set; }
            public string address { get; set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
            public string postcode { get; set; }
        }

        public class _passengerRecordList
        {
            public string fullName { get; set; }
        }

        public class _extrasRecordList
        {
            private string _id;
            public string id
            {
                get { return _id; }
                set { _id = value; }
            }
            private string _value;
            public string value
            {
                get { return _value; }
                set { _value = value; }
            }
        }
        #endregion

        #region constructor
        public MajentaTransferService(ILogger<MajentaTransferService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }
        #endregion

        #region PublicMethods

        /*Method to get Majenta availability details*/
        public async Task<TransferOutput<TransferAvailabilityResponse>> GetAvailabilityAsync(TransferAvailabilityRequest input)
        {
            var output = new TransferOutput<TransferAvailabilityResponse>();
            output.Log = new List<ApiLogItem>();
            try
            {
                var result = await ExecuteMJAPI("bookings/getPriceForServiceList" + "?apiKey=" + this._configInfo.end_pnt_key1, this._configInfo.json_txt);
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = this._configInfo.json_txt;
                Request.Logdt = DateTime.Now; // logging the request date & time 
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now; // logging the response date and time 
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                List<TAError> errors = new List<TAError>();
                string error = "";
                if (result != "" && !result.Contains("×"))
                {
                    MajentaAvailabilityRequest mr = JsonConvert.DeserializeObject<MajentaAvailabilityRequest>(this._configInfo.json_txt);

                    ArrayList vch_id = new ArrayList();
                    vch_id = mr.services;
                    MajentaAvailabilityResponse majentaAvailabilityResponse = JsonConvert.DeserializeObject<MajentaAvailabilityResponse>(result);
                    if(majentaAvailabilityResponse != null)
                    {
                        if(majentaAvailabilityResponse.errors != null)
                        {
                            if(majentaAvailabilityResponse.errors.Count > 0)
                            {
                                error=majentaAvailabilityResponse.errors[0].message.ToString();
                            }
                        }
                    }
                    TAResult tAResult = new TAResult();
                    List<SupplierVehicles> supplierVehicleslst = new List<SupplierVehicles>();
                    SupplierVehicles supplierVehicles = new SupplierVehicles();
                    List<Vehicles> Vehicles = new List<Vehicles>();

                    if (input.Poscd == "SSM")
                    {
                        foreach (var i in majentaAvailabilityResponse.rows)
                        {
                            if (vch_id.Contains(i.serviceId.ToString()))
                            {
                                if (i.totalPrice != null)
                                {
                                    Vehicles Vehicles1 = new Vehicles();
                                    Vehicles1.VehicleId = i.serviceId.ToString();
                                    Vehicles1.Price = i.totalPrice == null ? "" : i.totalPrice.ToString();
                                    foreach (var j in i.errors)
                                    {
                                        Vehicles1.Message = j.message.ToString();
                                    }
                                    Vehicles.Add(Vehicles1);
                                }
                            }                               
                        }
                    }
                    else
                    {
                        foreach (var i in majentaAvailabilityResponse.rows)
                        {
                            if (this._configInfo.VehicleDetails.Contains(i.serviceId.ToString()))
                            {
                                if (i.totalPrice != null)
                                {
                                    Vehicles Vehicles1 = new Vehicles();
                                    Vehicles1.VehicleId = i.serviceId.ToString();
                                    Vehicles1.Price = i.totalPrice == null ? "" : i.totalPrice.ToString();
                                    foreach (var j in i.errors)
                                    {
                                        Vehicles1.Message = j.message.ToString();
                                    }
                                    Vehicles.Add(Vehicles1);
                                }
                            }
                        }
                    }
                    var modfdate = "";
                    /*If no vehicles available at the moment, then do majenta availabilty retry by adding five minutes to the originally requested availability time.*/
                    if (Vehicles.Count == 0)
                    {
                        foreach (var i in majentaAvailabilityResponse.rows)
                        {
                            if (this._configInfo.VehicleDetails.Contains(i.serviceId.ToString()))
                            {
                                if (i.netPrice == null && i.errors.Count > 0)
                                {
                                    string smsg = "";
                                    if (i.errors[0].message != null && i.errors[0].message != "")
                                    {
                                        try
                                        {
                                            string[] sarrmsg = Regex.Split(i.errors[0].message, "area is");
                                            if (sarrmsg.Length > 0)
                                            {

                                                string[] dtarr = Regex.Split(sarrmsg[1].Trim(), " ");
                                                string sdt = WKG.General.Extensions.FormatDate(dtarr[0], "DD/MM/YYYY", "dd-MMM-yyyy");

                                                DateTime dt = Convert.ToDateTime(sdt + " " + dtarr[1]);

                                                /*Adding five minutes*/
                                                dt = dt.AddMinutes(5);

                                                smsg = Convert.ToDateTime(dt).ToString("dd-MMM-yyyy HH:mm");
                                                smsg = "Our next available vehicle is at " + smsg;
                                                modfdate = Convert.ToDateTime(dt).ToString("dd-MMM-yyyy HH:mm");
                                            }
                                        }
                                        catch { smsg = ""; }
                                    }
                                }
                            }
                        }

                        if(modfdate!="" && modfdate != null)
                        {
                            MajentaAvailabilityRequest mr2 = JsonConvert.DeserializeObject<MajentaAvailabilityRequest>(this._configInfo.json_txt);
                            mr2.bookingDate = WKG.General.Extensions.FormatDate(WKG.General.Extensions.DateSplit(modfdate, new char[] { ' ' }, 0), "DD-MMM-YYYY", "dd/MM/yyyy").Replace("-", "/") + " " + WKG.General.Extensions.DateSplit(modfdate, new char[] { ' ' }, 1);
                            this._configInfo.json_txt = JsonConvert.SerializeObject(mr2);
                            var result1 = await ExecuteMJAPI("bookings/getPriceForServiceList" + "?apiKey=" + this._configInfo.end_pnt_key1, this._configInfo.json_txt);
                            ApiLogItem apiLogItem1 = new ApiLogItem();
                            ApiRequest Request1 = new ApiRequest();
                            Request1.RequestType = ApiRequestTypes.ApiRequest;
                            Request1.RequestStr = this._configInfo.json_txt;
                            Request1.Logdt = DateTime.Now; //logging request date & time 
                            apiLogItem1.Request = Request1;
                            ApiResponse Response1 = new ApiResponse();
                            Response1.ResponseType = ApiResponseTypes.ApiResponse;
                            Response1.ResponseStr = result1;
                            Response1.Logdt = DateTime.Now; // logging response date & time 
                            apiLogItem1.Response = Response1;
                            output.Log.Add(apiLogItem1);
                            if (result1 != "" && !result1.Contains("×"))
                            {
                                MajentaAvailabilityRequest mr1 = JsonConvert.DeserializeObject<MajentaAvailabilityRequest>(this._configInfo.json_txt);
                                ArrayList vch_id1 = new ArrayList();
                                vch_id1 = mr1.services;
                                MajentaAvailabilityResponse majentaAvailabilityResponse1 = JsonConvert.DeserializeObject<MajentaAvailabilityResponse>(result1);
                                if (input.Poscd == "SSM")
                                {
                                    foreach (var t in majentaAvailabilityResponse1.rows)
                                    {
                                        if (vch_id.Contains(t.serviceId.ToString()))
                                        {
                                            if (t.totalPrice != null)
                                            {
                                                Vehicles Vehicles2 = new Vehicles();
                                                Vehicles2.VehicleId = t.serviceId.ToString();
                                                Vehicles2.Price = t.totalPrice == null ? "" : t.totalPrice.ToString();
                                                foreach (var j in t.errors)
                                                {
                                                    Vehicles2.Message = j.message.ToString();
                                                }
                                                Vehicles.Add(Vehicles2);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var t in majentaAvailabilityResponse1.rows)
                                    {
                                        if (this._configInfo.VehicleDetails.Contains(t.serviceId.ToString()))
                                        {
                                            if (t.totalPrice != null)
                                            {
                                                Vehicles Vehicles2 = new Vehicles();
                                                Vehicles2.VehicleId = t.serviceId.ToString();
                                                Vehicles2.Price = t.totalPrice == null ? "" : t.totalPrice.ToString();
                                                foreach (var j in t.errors)
                                                {
                                                    Vehicles2.Message = j.message.ToString();
                                                }
                                                Vehicles.Add(Vehicles2);
                                            }
                                        }
                                    }
                                }


                                if (Vehicles.Count == 0)
                                {
                                    foreach (var i in majentaAvailabilityResponse1.rows)
                                    {
                                        if (this._configInfo.VehicleDetails.Contains(i.serviceId.ToString()))
                                        {
                                            Vehicles Vehicles1 = new Vehicles();
                                            if (i.totalPrice != null)
                                            {
                                                Vehicles1.VehicleId = i.serviceId.ToString();
                                                Vehicles1.Price = i.totalPrice == null ? "" : i.totalPrice.ToString();
                                            }
                                            if (i.netPrice == null && i.errors.Count > 0)
                                            {
                                                string smsg = "";
                                                if (i.errors[0].message != null && i.errors[0].message != "")
                                                {
                                                    try
                                                    {
                                                        string[] sarrmsg = Regex.Split(i.errors[0].message, "area is");
                                                        if (sarrmsg.Length > 0)
                                                        {

                                                            string[] dtarr = Regex.Split(sarrmsg[1].Trim(), " ");
                                                            string sdt = WKG.General.Extensions.FormatDate(dtarr[0], "DD/MM/YYYY", "dd-MMM-yyyy");

                                                            DateTime dt = Convert.ToDateTime(sdt + " " + dtarr[1]);
                                                            dt = dt.AddMinutes(5);
                                                            smsg = Convert.ToDateTime(dt).ToString("dd-MMM-yyyy HH:mm");
                                                            smsg = "Our next available vehicle is at " + smsg;
                                                        }
                                                    }
                                                    catch { smsg = ""; }
                                                }
                                                Vehicles1.Message = smsg.ToString();
                                                Vehicles.Add(Vehicles1);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (error != "")
                            {
                                TAError tAError=new TAError();
                                tAError.ErrorText=error;
                                errors.Add(tAError);
                            }
                        }
                    }
                    tAResult.ModifiedPickupTime = modfdate;
                    supplierVehicles.SuppMapId = "MJ";
                    supplierVehicles.Vehicles = Vehicles;
                    supplierVehicleslst.Add(supplierVehicles);
                    tAResult.SupplierVehicles = supplierVehicleslst;
                    output.Result = new TransferAvailabilityResponse() { TransferAvailabilityRS = tAResult, Errors= errors };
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
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "MajentaTransferServices/GetAvailabilityAsync",Logdt= DateTime.Now   } });
            }

            return await Task.FromResult<TransferOutput<TransferAvailabilityResponse>>(output);
        }


        /*Method to Add booker details*/
        public async Task<TransferOutput<string>> AddBookerDetails(string input)
        {
            var output = new TransferOutput<string>();
            try
            {
                var CntResult = await ExecuteMJAPI("contacts/update" + "?apiKey=" + this._configInfo.end_pnt_key1, input);
                output.Result = CntResult.ToString();
                if (CntResult != "" && !CntResult.Contains("×"))
                {
                }
            }
            catch (Exception ex)
            {
                output.Result = ex.Message;
            }
            return await Task.FromResult<TransferOutput<string>>(output);
        }


        /*Method to do Majenta vehicle booking*/
        public async Task<TransferOutput<List<SuppOutput>>> TransferBookAsync(BookingInput input, int cnt)
        {
            var output = new TransferOutput<List<SuppOutput>>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            output.Log = new List<ApiLogItem>();
            SuppOutput suppOutput = new SuppOutput();
            try
            {
                var result = await ExecuteMJAPI("bookings/update" + "?apiKey=" + this._configInfo.end_pnt_key1, this._configInfo.json_txt);
                suppOutput.js_res = result.ToString();
                ApiLogItem apiLogItem = new ApiLogItem();
                ApiRequest Request = new ApiRequest();
                Request.RequestType = ApiRequestTypes.ApiRequest;
                Request.RequestStr = this._configInfo.json_txt;
                Request.Logdt = DateTime.Now; // logging the request date & time 
                apiLogItem.Request = Request;
                ApiResponse Response = new ApiResponse();
                Response.ResponseType = ApiResponseTypes.ApiResponse;
                Response.ResponseStr = result;
                Response.Logdt = DateTime.Now; // logging the response date & time 
                apiLogItem.Response = Response;
                output.Log.Add(apiLogItem);
                suppOutput.js_req = this._configInfo.json_txt.ToString();
                suppOutput.req_cnt = cnt;
                if (result != "" && !result.Contains("×"))
                {
                    MajentaBookingResponse majentaBookingResponse = JsonConvert.DeserializeObject<MajentaBookingResponse>(result);
                    output.Status = true;

                    if (majentaBookingResponse.errors.Count > 0)
                    {
                        suppOutput.SuppMapId = "MJ";
                        suppOutput.Errors = majentaBookingResponse.errors[0].message.ToString();
                        this._logger.LogError("MAJENTA:area is"+ majentaBookingResponse.errors[0].message.ToString());                        
                        if (majentaBookingResponse.errors[0].message.ToString().ToLower().Contains("area is") && majentaBookingResponse.errors[0].message.ToString().ToLower().Contains("earliest time"))
                        {
                            string[] sarrmsg = Regex.Split(majentaBookingResponse.errors[0].message.ToString().ToLower(), "area is");
                            /*If booking failed and the error message has "area is" words in it, then retry booking by adding 5 minutes*/ 
                            if (sarrmsg.Length > 0)
                            {
                                MajentaBookingRequest majentaBookingRequest = JsonConvert.DeserializeObject<MajentaBookingRequest>(this._configInfo.json_txt.ToString());

                                TimeSpan ts = new TimeSpan();
                                DateTime dt = new DateTime();
                                string sdt_fr = string.Empty;
                                try
                                {
                                    string[] dtarr = Regex.Split(sarrmsg[1].Trim(), " ");
                                    string sdt = WKG.General.Extensions.FormatDate(dtarr[0], "DD/MM/YYYY", "dd-MMM-yyyy");
                                    sdt_fr = sdt + " " + dtarr[1];
                                    this._logger.LogError("MAJENTA:Formated date" + sdt_fr);
                                    dt = Convert.ToDateTime(sdt + " " + dtarr[1]);

                                    /*Adding 5 minutes*/
                                    dt = dt.AddMinutes(5);

                                    string _errorstr = ",dt:" + dt.ToString();
                                    _errorstr += ",Dttm:" + majentaBookingRequest.bookingDate.ToString();

                                    if (majentaBookingRequest.bookingDate != "")
                                    {
                                        ts = dt - Convert.ToDateTime(WKG.General.Extensions.FormatDate(majentaBookingRequest.bookingDate.Split(' ')[0], "DD/MM/YYYY", "dd-MMM-yyyy")+" "+ majentaBookingRequest.bookingDate.Split(' ')[1]); //Convert.ToDateTime(majentaBookingRequest.bookingDate);
                                    }
                                    _errorstr += ",TotalMinutes:" + ts.TotalMinutes.ToString();

                                    this._logger.LogError("MAJENTA:_errorstr" + _errorstr);
                                }
                                catch (Exception ex)
                                {
                                    this._logger.LogError(ex, $"DateConversion: {ex.ToString()}");

                                }
                                this._logger.LogError("MAJENTA:TotalMinutes" + ts.TotalMinutes.ToString());
                                /*If new date after adding 5 minutes is less than or equal to 40 minutes then retry booking*/
                                if (ts.TotalMinutes <= 40)
                                {
                                    string date= WKG.General.Extensions.FormatDate(Convert.ToDateTime(dt).ToString("dd-MMM-yyyy"), "DD-MMM-YYYY", "dd/MM/yyyy").Replace("-", "/") + " " + Convert.ToDateTime(dt).ToString("HH:mm:ss");
                                    this._logger.LogError("MAJENTA:date" + date);
                                    MajentaBookingResponse majentaBookingResponse1 = new MajentaBookingResponse();
                                    majentaBookingRequest.bookingDate = date; //dt.ToString(); //WKG.General.Extensions.FormatDate(dt.ToString, "DD/MM/YYYY", "dd-MMM-yyyy") +' ' + Convert.ToDateTime(dt).ToString("HH:mm:ss");
                                    var result1 = await ExecuteMJAPI("bookings/update" + "?apiKey=" + this._configInfo.end_pnt_key1, JsonConvert.SerializeObject(majentaBookingRequest));

                                    suppOutput.js_req_stp2 = this._configInfo.json_txt;
                                    suppOutput.js_res_stp2 = result;
                                    suppOutput.js_res = result1;
                                    suppOutput.js_req = JsonConvert.SerializeObject(majentaBookingRequest);
                                    ApiLogItem apiLogItem1 = new ApiLogItem();
                                    ApiRequest Request1 = new ApiRequest();
                                    Request1.RequestType = ApiRequestTypes.ApiRequest;
                                    Request1.RequestStr = JsonConvert.SerializeObject(majentaBookingRequest);
                                    Request1.Logdt = DateTime.Now;  //logging the request1 date and time 
                                    apiLogItem1.Request = Request1;
                                    ApiResponse Response1 = new ApiResponse();
                                    Response1.ResponseType = ApiResponseTypes.ApiResponse;
                                    Response1.ResponseStr = result1;
                                    Response1.Logdt = DateTime.Now;// logging the response1 date & time 
                                    apiLogItem1.Response = Response1;
                                    output.Log.Add(apiLogItem1);
                                    if (result1 != "" && !result1.Contains("×"))
                                    {
                                        majentaBookingResponse1 = JsonConvert.DeserializeObject<MajentaBookingResponse>(result1);
                                        output.Status = true;
                                        if (majentaBookingResponse1.errors.Count > 0)
                                        {
                                            suppOutput.SuppMapId = "MJ";
                                            suppOutput.Errors = majentaBookingResponse1.errors[0].message.ToString();
                                        }
                                        else
                                        {
                                            int r = 1;
                                            foreach (var i in input.CartDtls)
                                            {
                                                if (cnt == r)
                                                {
                                                    if (i.SuppMapId == "MJ")
                                                    {
                                                        suppOutput.Errors = null;
                                                        suppOutput.WkgId = i.WkgId;
                                                        suppOutput.SuppMapId = "MJ";
                                                        suppOutput.ProductId = i.TransferDtls.VhclId.ToString();
                                                        suppOutput.JourneyTyp = this._configInfo.jrn_typ.ToString();
                                                        suppOutput.OthSrlNo = "1";
                                                        suppOutput.req_cnt = cnt;
                                                        suppOutput.PickupTime = sdt_fr.ToString();
                                                        suppOutput.optLock = majentaBookingResponse1.rows[0].optLock.ToString();
                                                        suppOutput.job_price = majentaBookingResponse1.rows[0].netPrice.ToString();
                                                        suppOutput.VAT = majentaBookingResponse1.rows[0].VAT.ToString();
                                                        suppOutput.TicketNo = majentaBookingResponse1.rows[0].id.ToString();
                                                        suppOutput.secondNumber = majentaBookingResponse1.rows[0].secondNumber.ToString();
                                                        suppOutput.js_res = result1.ToString();
                                                    }
                                                }
                                                r = r + 1;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        suppOutput.SuppMapId = "MJ";
                                        suppOutput.js_res = result1.ToString();
                                        JObject errmsg = JObject.Parse(result1.Substring(1).ToString());
                                        suppOutput.Errors = errmsg["message"].ToString();
                                        output.Status = false;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        int r = 1;
                        foreach (var i in input.CartDtls)
                        {                           
                            if (cnt == r)
                            {
                                if (i.SuppMapId == "MJ" && i.TransferDtls.JourneyTyp == this._configInfo.jrn_typ.ToString())
                                {
                                    suppOutput.WkgId = i.WkgId;
                                    suppOutput.SuppMapId = "MJ";
                                    suppOutput.ProductId = i.TransferDtls.VhclId.ToString();
                                    suppOutput.JourneyTyp = this._configInfo.jrn_typ.ToString();
                                    suppOutput.OthSrlNo = "1";
                                    suppOutput.req_cnt = cnt;
                                    suppOutput.PickupTime = (i.TransferDtls.PickUpDt == null ? "" : i.TransferDtls.PickUpDt) + " " + (i.TransferDtls.PickUpTm == null ? "" : i.TransferDtls.PickUpTm);
                                    suppOutput.optLock = majentaBookingResponse.rows[0].optLock.ToString();
                                    suppOutput.job_price = majentaBookingResponse.rows[0].netPrice.ToString();
                                    suppOutput.VAT = majentaBookingResponse.rows[0].VAT.ToString();
                                    suppOutput.TicketNo = majentaBookingResponse.rows[0].id.ToString();
                                    suppOutput.secondNumber = majentaBookingResponse.rows[0].secondNumber.ToString();
                                }
                            }
                            r = r + 1;
                        }
                    }
                }
                else
                {
                    try
                    {
                        suppOutput.SuppMapId = "MJ";
                        suppOutput.js_res = result.ToString();
                        suppOutput.req_cnt = cnt;
                        JObject errmsg = JObject.Parse(result.Substring(1).ToString());
                        suppOutput.Errors = errmsg["message"].ToString();
                        output.Status = false;
                    }
                    catch(Exception ex)
                    {
                        suppOutput.SuppMapId = "MJ";
                        suppOutput.js_res = result.ToString();
                        suppOutput.req_cnt = cnt;
                        suppOutput.Errors = result != "" ? result.Substring(1) : "Result from Api is Empty";
                        output.Status = false;
                    }
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.SuppMapId = "MJ";
                suppOutput.req_cnt = cnt;
                suppOutput.Errors = ex.Message;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "MajentaTransferServices/TransferBookAsync",Logdt=DateTime.Now } });

            }
            finally
            {
                suppOutputs.Add(suppOutput);
                output.Result = suppOutputs;
            }
            return await Task.FromResult<TransferOutput<List<SuppOutput>>>(output);
        }


        /*Method to cancel Majenta booking*/
        public async Task<TransferOutput<SupplierCancelOutput>> CancelCartAsync(CancelInput input)
        {
            var output = new TransferOutput<SupplierCancelOutput>();
            output.Log = new List<ApiLogItem>();
            SupplierCancelOutput suppOutput = new SupplierCancelOutput();
            List<LogDetails> LogDetailss = new List<LogDetails>();
            try
            {
                suppOutput.OthSrlNo = input.OthSrlNo;
                suppOutput.OthSrvRqstNo = input.OthSrvRqstNo;
                var result = await ExecuteMJAPI("bookings/getById/" + this._configInfo.BasketId + "?apiKey=" + this._configInfo.end_pnt_key1);
                if (result != "" && !result.Contains("×"))
                {
                    output.Status = true;
                    MajentaBookingResponse response = JsonConvert.DeserializeObject<MajentaBookingResponse>(result);
                    if (response.success)
                    {
                        foreach (var item in response.rows)
                        {
                            /*If booking status is either BOOKED oe ALLOCATED, then the booking can be cancelled*/
                            if (item.status.ToUpper() == "BOOKED" || item.status.ToUpper() == "ALLOCATED")
                            {
                                MajentaCancelRq majentaCancelRq = new MajentaCancelRq();
                                majentaCancelRq.bookingId = this._configInfo.BasketId;
                                string jsontext = JsonConvert.SerializeObject(majentaCancelRq);
                                var result1 = await ExecuteMJAPI("bookings/cancel" + "?apiKey=" + this._configInfo.end_pnt_key1, jsontext);
                                LogDetails logDetails = new LogDetails();
                                logDetails.Request = jsontext;
                                logDetails.Response = result1;
                                LogDetailss.Add(logDetails);
                                suppOutput.LogDetails = LogDetailss;
                                ApiLogItem apiLogItem = new ApiLogItem();
                                ApiRequest Request = new ApiRequest();
                                Request.RequestType = ApiRequestTypes.ApiRequest;
                                Request.RequestStr = jsontext;
                                Request.Logdt = DateTime.Now; //logging the request date and time 
                                apiLogItem.Request = Request;
                                ApiResponse Response = new ApiResponse();
                                Response.ResponseType = ApiResponseTypes.ApiResponse;
                                Response.ResponseStr = result1;
                                Response.Logdt = DateTime.Now; //logging the response date and time 
                                apiLogItem.Response = Response;
                                output.Log.Add(apiLogItem);
                                if (result1 != "" && !result1.Contains("×"))
                                {
                                    MajentaBookingResponse response1 = JsonConvert.DeserializeObject<MajentaBookingResponse>(result1);
                                    if (response1.success)
                                    {
                                        suppOutput.Status = "C";
                                    }
                                }
                                else
                                {
                                    output.Status = false;
                                    suppOutput.Error = result;
                                }
                            }
                            else
                            {
                                suppOutput.Status = "C";
                                suppOutput.Error = "Booking already cancelled";

                            }
                        }
                    }
                }
                else
                {
                    suppOutput.Error = result;
                    output.Status = false;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                suppOutput.Error = ex.Message;
                this._logger.LogError(ex, $"Input: {input?.ToJsonText()}");
                output.Log.Add(new ApiLogItem() { Error = new ErrorLog { ErrorType = ErrorLogTypes.Exception, ErrorMessage = ex.Message, ErrorDetail = ex.ToString(), ErrorMethodName = "MajentaTransferServices/TransferBookAsync",Logdt= DateTime.Now } });
            }
            output.Result = suppOutput;
            return await Task.FromResult<TransferOutput<SupplierCancelOutput>>(output);
        }
        /*Method to Fetch Status of Majenta booking*/
        public async Task<TransferOutput<MajentaApiResponse>> FetchStatusMajenta( string jobId )
        {
            var output = new TransferOutput<MajentaApiResponse>
            {
                Log = new List<ApiLogItem>(),
                Status = false,
                Result = null
            };
            try
            {
                // Construct the API endpoint
                string endpoint = $"bookings/getById/{jobId}?apiKey={this._configInfo.end_pnt_key1}";

                // Call the API using the GET method
                var result = await ExecuteMJAPI(endpoint);

                // Log the API request and response
                var apiLogItem = new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = endpoint,
                        Logdt = DateTime.Now
                    },
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = result,
                        Logdt = DateTime.Now
                    }
                };
                output.Log.Add(apiLogItem);

                if (!string.IsNullOrEmpty(result) && !result.StartsWith("×"))
                {
                    // Deserialize the API response
                    //var majentaResponse = JsonConvert.DeserializeObject<dynamic>(result);
                    //string jobStatus = string.Empty;

                    //if (majentaResponse != null && majentaResponse.rows != null && majentaResponse.rows.Count > 0)
                    //{
                    //    jobStatus = majentaResponse.rows[0].status ?? string.Empty;

                        output.Result = new MajentaApiResponse
                        {
                            ApiReponse = result,
                        };
                        output.Status = true;
                    //}
                    //else
                    //{
                    //    output.Result = new MajentaApiResponse
                    //    {
                    //        Error = "Invalid response structure or empty list"
                    //    };
                    //    apiLogItem.Error = new ErrorLog
                    //    {
                    //        ErrorType = ErrorLogTypes.ApiError,
                    //        ErrorMessage = "Invalid response structure or empty list",
                    //        ErrorMethodName = nameof(FetchStatusMajenta),
                    //        Logdt = DateTime.Now
                    //    };
                    //}
                }
                else
                {
                    output.Result = new MajentaApiResponse
                    {
                        Error = result.StartsWith("×") ? result.Substring(1) : "Api Result Empty"
                    };
                    apiLogItem.Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.ApiError,
                        ErrorMessage = result.StartsWith("×") ? result.Substring(1) : "Empty response from the API",
                        ErrorMethodName = nameof(FetchStatusMajenta),
                        Logdt = DateTime.Now
                    };
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Log.Add(new ApiLogItem
                {
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = ex.Message,
                        ErrorDetail = ex.StackTrace,
                        ErrorMethodName = nameof(FetchStatusMajenta),
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        #endregion

        #region Calling majenta supplier services

        /*Post Method*/
        public async Task<string> ExecuteMJAPI(string Url,string txt)
        {
            try
            {
                using var client = new HttpClient();
                HttpContent content = new StringContent(txt, Encoding.UTF8, "application/json");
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

        /*Get Method*/
        public async Task<string> ExecuteMJAPI(string Url)
        {
            var output = "";
            try
            {
                using var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, _configInfo.end_pnt_url + Url);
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