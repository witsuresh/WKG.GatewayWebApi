using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKG.Majenta.Interfaces;
using WKG.Transfer.Core;
using WKG.Transfer.Core.Domain;
using WKG.Uber.Interfaces;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;

namespace WKG.GatewaySSM.Services
{
    public class SSMTransferService : WKLServiceManger, ISSMTransferService
    {
        #region elements
            private readonly string enableDbLog;
        #endregion


        #region Constructor

        public SSMTransferService(IServiceProvider serviceProvider, ILogger<SSMTransferService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }
        #endregion

        #region PublicMethods


        /*Method to get transfer availability details*/
        public async Task<TransferAvailabilityResponse> TransferAvailabilityAsync(SessionInfo sessionInfo, TransferAvailabilityRequest input)
        {
            bool hasError = false;
            var output = new TransferAvailabilityResponse();
            List<LogDets> log = new List<LogDets>();
            List<SupplierVehicles> supplierVehicles = new List<SupplierVehicles>();
            TAResult tAResult = new TAResult();
            List<TAError> errors = new List<TAError>();
            try
            {
                var tasks = new List<Task<TransferOutput<TransferAvailabilityResponse>>>();

                /*Getting supplier config details*/
                var providersAll = await GetConfigDetails(input.Poscd,input.SSMId);

                List<Config> providers = new List<Config>();
                var sJourneyTyp = "";

                var dbParamters = new DBParameters();
                foreach (var i in input.SuppDtls)
                {
                    if (i.SuppMapId == "UB")
                    {
                        foreach (var provider in providersAll)
                        {
                            if (provider.supp_map_id == "UB")
                            {
                                /*Getting Uber Available vehicle details*/
                                string query_MJ = $"SELECT LTRIM(RTRIM(vchl_id))vchl_id FROM rps_supp_vchl_dtls where supp_cd in (select uber_supp_cd from rps_cntrl_param_mast) AND act_inact_ind='A'";
                                DataSet ds_Mj = await this.DBUtils(true).GetDataSetAsync(query_MJ, dbParamters);
                                List<string> list = new List<string>();
                                for (int k = 0; k < ds_Mj.Tables[0].Rows.Count; k++)
                                {
                                    list.Add(ds_Mj.Tables[0].Rows[k]["vchl_id"].ToString());
                                }
                                provider.VehicleDetails = list;
                                if (provider != null && i.SuppMapId == "UB" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                                {
                                    /*Checking for Uber Access token and if token expired, then setting it to new*/
                                    var tkn = await SetUberAccessToken(sessionInfo, i.SuppMapId, input.Poscd, input.SSMId);
                                    provider.end_pnt_tkn = tkn.ToString();
                                }
                                providers.Add(provider);
                            }
                        }
                    }
                    else if (i.SuppMapId == "MJ")
                    {
                        sJourneyTyp = i.JourneyTyp;
                        foreach (var provider in providersAll)
                        {
                            if (provider.supp_map_id == "MJ")
                            {
                                /*calling Build Majenta Availability request method*/
                                string res = await BuildMajentaAvailReq(input);

                                /*Getting majenta Available vehicle details*/
                                string query_MJ = $"SELECT * FROM wkg_trnsfr_mj_vchl_mpng";
                                DataSet ds_Mj = await this.DBUtils(true).GetDataSetAsync(query_MJ, dbParamters);
                                List<string> list = new List<string>();
                                for (int k = 0; k < ds_Mj.Tables[0].Rows.Count; k++)
                                {
                                    list.Add(ds_Mj.Tables[0].Rows[k]["vchl_id"].ToString());
                                }
                                provider.json_txt = res;
                                provider.VehicleDetails = list;
                                providers.Add(provider);
                            }
                        }
                    }
                }
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITransferService>>()(provider);
                    if (service != null)
                    {
                        /*Calling GetAvailabilityAsync method in either UberTransferService of WKG.Uber or MajentaTransferService of WKG.Majenta based on supplier*/
                        tasks.Add(service.GetAvailabilityAsync(input));
                    }
                }
                await Task.WhenAll(tasks);

                tAResult.Ssin = "WKG" + WKG.General.Extensions.GenerateUniqueID();
                foreach (var task in tasks)
                {
                    if (task.Result != null && !task.Result.Status)
                        hasError = true;

                    errors.AddRange(task.Result?.Result.Errors != null ? task.Result?.Result.Errors : new List<TAError>());
                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);

                    List<Vehicles> Vehicles = new List<Vehicles>();
                    if (task.Result != null && task.Result?.Result.TransferAvailabilityRS != null)
                    {
                        if (task.Result?.Result.TransferAvailabilityRS.SupplierVehicles[0].SuppMapId == "MJ")
                        {
                            tAResult.ModifiedPickupTime = task.Result?.Result.TransferAvailabilityRS.ModifiedPickupTime;
                            string query_MJ = $"SELECT * FROM wkg_trnsfr_mj_vchl_mpng";
                            DataSet ds_Mj = await this.DBUtils(true).GetDataSetAsync(query_MJ, dbParamters);
                            bool bridereq = false;
                            bool bothrvchl = false;
                            bool _AllCars = false;

                            if (sJourneyTyp.ToUpper() == "SO" || sJourneyTyp.ToUpper() == "SI"|| sJourneyTyp.ToUpper() == "S")
                            {
                                bridereq = true;
                            }

                            foreach (var l in task.Result?.Result.TransferAvailabilityRS.SupplierVehicles)
                            {
                                if (l.SuppMapId == "MJ")
                                {
                                    List<Vehicles> vehicles = l.Vehicles;
                                    vehicles.Sort((x, y) => WKG.General.Extensions.LfConvertToDouble(x.Price).CompareTo(WKG.General.Extensions.LfConvertToDouble(y.Price)));

                                    foreach (var m in l.Vehicles)
                                    {
                                        if(sJourneyTyp.ToUpper() == "SO"||sJourneyTyp.ToUpper() == "SI"||sJourneyTyp.ToUpper() == "S")
                                        {
                                            /*if Journery type is S / SI / SO then pass vehicle with ID 64 with it if it is available.*/
                                            if (bridereq && m.VehicleId.ToString() == "64")
                                            {
                                                Vehicles.Add(m);
                                            }
                                            else if (!bothrvchl)
                                            {
                                                Vehicles.Add(m);
                                                bothrvchl = true;
                                            }
                                        }
                                        else
                                        {
                                            Vehicles.Add(m);
                                        }
                                    }
                                }
                                l.Vehicles = Vehicles;
                            }
                        }
                        else if (task.Result?.Result.TransferAvailabilityRS.SupplierVehicles[0].SuppMapId == "UB")
                        {
                            var supplierVehiclesUB = task.Result.Result.TransferAvailabilityRS.SupplierVehicles;

                            string apiCurrency = supplierVehiclesUB
                                                .FirstOrDefault()?.Vehicles?
                                                .FirstOrDefault()?.Currency?
                                                .ToString();

                            // For Uber only: If a currency mismatch occurs, convert the amount to the input currency.
                            if (!string.IsNullOrEmpty(apiCurrency) && input?.Currency?.ToUpper() != apiCurrency.ToUpper())
                            {
                                var dbParameters = new DBParameters();
                                dbParameters.Add("@Crncy_frm", apiCurrency);
                                dbParameters.Add("@Crncy_to", input.Currency);
                                string query = $@"SELECT TOP 1 Conv_factor FROM rps_crncy_conv_mast where Crncy_frm=@Crncy_frm AND Crncy_to=@Crncy_to
                                              ORDER BY Conv_dt DESC";

                                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParameters);

                                decimal conversionFactor = 1;

                                if (ds?.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                {
                                    var factorValue = ds.Tables[0].Rows[0]["Conv_factor"]?.ToString();
                                    if (!decimal.TryParse(factorValue, out conversionFactor))
                                        conversionFactor = 1;

                                    foreach (var supplier in supplierVehiclesUB)
                                    {
                                        supplier.LCurrency = apiCurrency;
                                        supplier.ConvRate = conversionFactor.ToString();

                                        foreach (var vehicle in supplier.Vehicles)
                                        {
                                            vehicle.LPrice = vehicle.Price;
                                            vehicle.Currency = input.Currency;

                                            decimal price = Convert.ToDecimal(vehicle.Price) * conversionFactor;
                                            vehicle.Price = price.ToString("#0.00");
                                        }
                                    }
                                }
                            }

                            // Sorting the vehicles by price low to high
                            foreach (var supplier in supplierVehiclesUB)
                            {
                                if (supplier?.Vehicles != null && supplier.Vehicles.Any())
                                {
                                    supplier.Vehicles = supplier.Vehicles
                                                        .OrderBy(v => WKG.General.Extensions.LfConvertToDouble(v.Price))
                                                        .ToList();
                                }
                             }
                        }

                        bool? dd = task.Result?.Status;
                        int? mm = task.Result?.Log.Count;
                        supplierVehicles.AddRange((task.Result?.Result.TransferAvailabilityRS != null ? task.Result?.Result.TransferAvailabilityRS.SupplierVehicles : new List<SupplierVehicles>()));
                        tAResult.SupplierVehicles = supplierVehicles;
                        foreach (var k in task.Result.Log)
                        {
                            string Resl = await InserttoLogTable(task.Result?.Result.TransferAvailabilityRS.SupplierVehicles[0].SuppMapId, input.SSMId, tAResult.Ssin, input.Poscd, k.Request.RequestStr.ToString(), k.Response.ResponseStr.ToString());
                        }
                    }
                }
                output.TransferAvailabilityRS = tAResult;
                output.Errors = errors;

            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.Type = "Response";
                logDets.errordtls = ex.Message;
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    LogDets logDets = new LogDets();
                    logDets.Log_res = JsonConvert.SerializeObject(input);
                    logDets.errordtls = "";
                    logDets.Type = "Request";
                    logDets.Logdt= DateTime.Now;
                    log.Add(logDets);
                    LogDets logDets1 = new LogDets();
                    logDets1.Log_res = JsonConvert.SerializeObject(output);
                    logDets1.errordtls = "";
                    logDets1.Type = "Response";
                    logDets1.Logdt= DateTime.Now;
                    log.Add(logDets1);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTransferService.TransferAvailabilityAsync", log);
                }
            }
            return output;
        }


        /*Method to get Uber Pickup details*/
        public async Task<UberPickupOutput> GetUberPickupAsync(SessionInfo sessionInfo, UberPickupInput input)
        {
            bool hasError = false;
            var output = new UberPickupOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providersAll = await GetConfigDetails(input.Poscd,input.SSMId);
                List<Config> providers = new List<Config>();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "UB")
                    {
                        if (provider != null && input.SuppMapId == "UB" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                        {
                            /*Checking for Uber Access token and if token expired, then setting it to new*/
                            var tkn = await SetUberAccessToken(sessionInfo, input.SuppMapId, input.Poscd, input.SSMId);
                            provider.end_pnt_tkn = tkn.ToString();
                        }
                        providers.Add(provider);
                    }
                }

                var tasks = new TransferOutput<UberPickupOutput>();
                var service = this.GetService<Func<Config, IUberTransferService>>()(providers[0]);

                /*Calling GetUberPickupAsync method in UberTransferService of WKG.Uber*/
                if (service is ITransferService)
                    tasks = await (service as IUberTransferService).GetUberPickupAsync(input);

                if (tasks!= null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Errors = (tasks.Result?.Errors != null ? tasks.Result?.Errors : new List<UberPickupError>());
                output.Result = (tasks.Result?.Result != null ? tasks.Result?.Result : new UberPickupResult());
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.Type = "Response";
                logDets.Logdt = DateTime.Now;   
                logDets.errordtls = ex.Message;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTransferService.GetUberPickupAsync", log);
                }
            }
            return await Task.FromResult<UberPickupOutput>(output);
        }


        /*Method to book Uber or Majenta*/
        public async Task<List<SuppOutput>> TransferBookAsync(SessionInfo sessionInfo, BookingInput input,string Sale_ref,string OthSrvRqstNo, int req_count)
        {
            bool hasError = false;
            var output = new List<SuppOutput>();
            List<LogDets> log = new List<LogDets>();
            List<SuppOutput> suppOutputs = new List<SuppOutput>();
            try
            {
                /*Getting supplier config details*/
                List<Config> providersAll = await GetConfigDetails(input.Poscd,input.SSMId);
                string bkres = "Success";
                List<Config> providers = new List<Config>();
                int k = 1;
                foreach (var i in input.CartDtls)
                {
                    if (req_count == k)
                    {
                        Config lclcnfg = new Config();
                        foreach (var provider in providersAll)
                        {
                            if (provider.supp_map_id == "UB" && i.SuppMapId == "UB")
                            {
                                if (provider != null && i.SuppMapId == "UB" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                                {
                                    /*Checking for Uber Access token and if token expired, then setting it to new*/
                                    var tkn = await SetUberAccessToken(sessionInfo, i.SuppMapId, input.Poscd, input.SSMId);
                                    provider.end_pnt_tkn = tkn.ToString();
                                }
                                var local = provider.ToJsonText().ToJsonObject<Config>();

                                /*calling Build Uber Booking request method*/
                                string ubres = await BuildUberBookingReq(i, input, input.SSMId, Sale_ref);

                                local.req_count = k;
                                local.json_txt = ubres;
                                providers.Add(local);
                            }
                            else if (provider.supp_map_id == "MJ" && i.SuppMapId == "MJ")
                            {
                                /*Calling CheckBooker method to check whether the booker details exists, if booker details does not exists in database then call the AddBookerDetails method to update booker details.*/
                                string bookercheck = await CheckBooker(input, req_count);
                                if (bookercheck != null && bookercheck == "exists")
                                {
                                }
                                else
                                {
                                    var tasks_ = new TransferOutput<string>();
                                    var service = this.GetService<Func<Config, IMajentaTransferService>>()(provider);

                                    /*Calling  AddBookerDetails method of WKG.Majenta*/
                                    if (service is IMajentaTransferService)
                                        tasks_ = await (service as IMajentaTransferService).AddBookerDetails(bookercheck);

                                    string ress = tasks_.Result;

                                    /*To update Booker details to database*/
                                    bkres = await UpdateBookerDetails(ress, bookercheck);
                                }
                                if (bkres == "Success")
                                {
                                    /*calling Build majenta Booking request method*/
                                    string res = await BuildMajentaBookingReq(input, i, input.SSMId, Sale_ref, OthSrvRqstNo);

                                    var local = provider.ToJsonText().ToJsonObject<Config>();
                                    local.json_txt = res;
                                    local.jrn_typ = i.TransferDtls.JourneyTyp;
                                    local.req_count = k;
                                    providers.Add(local);

                                }
                            }
                        }
                    }

                    k = k + 1;
                }
                var tasks = new List<Task<TransferOutput<List<SuppOutput>>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITransferService>>()(provider);
                    if (service != null)
                    {
                        /*Calling TransferBookAsync method in either UberTransferService of WKG.Uber or MajentaTransferService of WKG.Majenta based on supplier*/
                        tasks.Add(service.TransferBookAsync(input, provider.req_count));
                    }
                }
                await Task.WhenAll(tasks);
                List<SuppOutput> items = new List<SuppOutput>();
                foreach (var task in tasks)
                {
                    if (task.Result != null && !task.Result.Status)
                        hasError = true;

                    if (task.Result != null && task.Result?.Result != null)
                    {
                        log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                        List<SuppOutput> suppOutputs1 = new List<SuppOutput>();
                        suppOutputs1 = task.Result.Result;
                        foreach (var t in task.Result.Result)
                        {
                            if (t.Errors != null)
                            {
                                /*If uber booking fails due to INVALID_FARE_ID or FARE_EXPIRED or INVALID_PICKUP_TIME (for SR only) error, then retry uber booking*/
                                if (t.Errors.ToUpper() == "INVALID_FARE_ID" || t.Errors.ToUpper() == "FARE_EXPIRED" || t.Errors.ToUpper() == "INVALID_PICKUP_TIME")
                                {
                                    int h = 1;
                                    foreach (var r in input.CartDtls)
                                    {
                                        if (req_count == h)
                                        {
                                            if (r.SuppMapId == "UB")
                                            {
                                                /*Uber booking retry only if UberRateType is SR or OR*/
                                                if (r.TransferDtls.UberDtls.UberRateType.ToUpper().ToString() == "SR" || r.TransferDtls.UberDtls.UberRateType.ToUpper().ToString() == "OR")
                                                {
                                                    /*If UberRateType is OR then the PickUpDate should be the current date */
                                                    if (r.TransferDtls.PickUpDt == DateTime.Now.ToString("dd-MMM-yyyy") || r.TransferDtls.UberDtls.UberRateType.ToUpper().ToString() == "SR")
                                                    {
                                                        var dbParamters = new DBParameters();
                                                        string query = $"SELECT * FROM wkg_aval_log WHERE ssn_id='" + r.TransferDtls.SsId + "';" +
                                                            "SELECT ub_varitn_amt FROM wkg_cntrl_param_mast";
                                                        DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                                                        if (dsc.Tables.Count > 0)
                                                        {
                                                            var availreq = dsc.Tables[0].Rows[0]["aval_req"].ToString();

                                                            JObject jmsg = JObject.Parse(availreq.ToString());
                                                            Int64 totms_ = 0;

                                                            /*If pickup time is greater than current time adding 5 minutes to pickup time to retry uber booking*/
                                                            if (Convert.ToDateTime(r.TransferDtls.PickUpDt + " " + r.TransferDtls.PickUpTm) > DateTime.Now)
                                                            {
                                                                DateTime dt = DateTime.ParseExact(Convert.ToDateTime(r.TransferDtls.PickUpDt + " " + r.TransferDtls.PickUpTm).AddMinutes(5).ToString("dd-MMM-yyyy HH:mm"), "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
                                                                var time = (dt.ToUniversalTime() - new DateTime(1970, 1, 1));
                                                                var totms = Convert.ToInt64(time.TotalMilliseconds);
                                                                totms_ = totms;
                                                            }
                                                            else
                                                            {
                                                                /*If pickup time is lesser than current time adding 5 minutes to current time to retry uber booking*/
                                                                DateTime dt = DateTime.ParseExact(DateTime.Now.AddMinutes(5).ToString("dd-MMM-yyyy HH:mm"), "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
                                                                var time = (dt.ToUniversalTime() - new DateTime(1970, 1, 1));
                                                                var totms = Convert.ToInt64(time.TotalMilliseconds);
                                                                totms_ = totms;
                                                            }
                                                            if (jmsg.ContainsKey("scheduling"))
                                                            {
                                                                JObject j1 = JObject.Parse(jmsg["scheduling"].ToString());
                                                                j1["pickup_time"] = totms_;
                                                                jmsg["scheduling"] = j1;
                                                            }
                                                            var tasks1 = new List<Task<string>>();
                                                            foreach (var provider in providers)
                                                            {
                                                                if (provider.supp_map_id == "UB")
                                                                {
                                                                    var service = this.GetService<Func<Config, IUberTransferService>>()(provider);
                                                                    if (service != null)
                                                                    {
                                                                        /*Doing Uber Availability retry*/
                                                                        /*Calling GetAvailabilityRetryAsync method in either UberTransferService of WKG.Uber*/
                                                                        tasks1.Add(service.GetAvailabilityRetryAsync(jmsg.ToString(), input.Language, input.Currency));
                                                                    }
                                                                }
                                                            }
                                                            await Task.WhenAll(tasks1);
                                                            foreach (var task2 in tasks1)
                                                            {
                                                                if (task2.Result != null)
                                                                {
                                                                    string availres = task2.Result;
                                                                    if (availres != "" && !availres.Contains("×"))
                                                                    {
                                                                        string Price = null;
                                                                        string FareId = null;
                                                                        UberAvailabilityResponse uberAvailabilityResponse = JsonConvert.DeserializeObject<UberAvailabilityResponse>(availres);
                                                                        if (uberAvailabilityResponse.fares_unavailable == false)
                                                                        {
                                                                            foreach (var i in uberAvailabilityResponse.product_estimates)
                                                                            {
                                                                                /*matching the newly available vehicle with the vehicle tried to book*/
                                                                                if (i.product.display_name.ToString().ToLower().Replace(" ", "") == r.TransferDtls.VhclId.ToLower().Replace(" ", ""))
                                                                                {
                                                                                    /*Getting new FareId*/
                                                                                    FareId = i.estimate_info.fare_id.ToString();


                                                                                    /*Getting new Price*/
                                                                                    if (i.estimate_info.fare != null)
                                                                                    {
                                                                                        Price = i.estimate_info.fare.value.ToString();
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        Price = i.estimate_info.estimate.high_estimate.ToString();
                                                                                    }

                                                                                    // When retrying a booking, retrieve the price from availability. If the currency mismatches, convert it to the input currency and then set the price.
                                                                                    if (!string.IsNullOrEmpty(Price) && !string.IsNullOrEmpty(r.ConvRate) && !string.IsNullOrEmpty(r.LCurrency) && !string.IsNullOrEmpty(r.LPrice))
                                                                                    {
                                                                                        Price = (Convert.ToDecimal(Price) * Convert.ToDecimal(r.ConvRate)).ToString("#0.00");
                                                                                    }
                                                                                }
                                                                            }
                                                                        }

                                                                        string pckuptm = null;
                                                                        if (Price != null)
                                                                        {
                                                                            var tasks_ = new List<Task<TransferOutput<List<SuppOutput>>>>();

                                                                            /*If new price is less than or equal to old price + 3 , then do uber retry booking*/
                                                                            if (Convert.ToDecimal(Price) <= Convert.ToDecimal(r.Amount) + Convert.ToDecimal(dsc.Tables[1].Rows[0]["ub_varitn_amt"].ToString()))
                                                                            {
                                                                                foreach (var provider in providers)
                                                                                {
                                                                                    if (provider.supp_map_id == "UB")
                                                                                    {
                                                                                        CartDtls cartDetails = new CartDtls();
                                                                                        cartDetails = r;
                                                                                        General.Core.Domain.TransferDtls transferDtls = new General.Core.Domain.TransferDtls();
                                                                                        transferDtls = r.TransferDtls;

                                                                                        /*If pickup time is greater than current time adding 5 minutes to pickup time to retry uber booking*/
                                                                                        if (Convert.ToDateTime(r.TransferDtls.PickUpDt + " " + r.TransferDtls.PickUpTm) > DateTime.Now)
                                                                                        {
                                                                                            transferDtls.PickUpTm = Convert.ToDateTime(r.TransferDtls.PickUpDt + " " + r.TransferDtls.PickUpTm).AddMinutes(5).ToString("HH:mm");
                                                                                            pckuptm = transferDtls.PickUpTm;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            /*If pickup time is lesser than current time adding 5 minutes to current time to retry uber booking*/
                                                                                            transferDtls.PickUpTm = DateTime.Now.AddMinutes(5).ToString("HH:mm");
                                                                                            pckuptm = transferDtls.PickUpTm;
                                                                                        }
                                                                                        General.Core.Domain.UberDtls uberDtls = new General.Core.Domain.UberDtls();
                                                                                        uberDtls = r.TransferDtls.UberDtls;
                                                                                        uberDtls.FareId = FareId;
                                                                                        transferDtls.UberDtls = uberDtls;
                                                                                        cartDetails.TransferDtls = transferDtls;

                                                                                        /*calling Build Uber Booking request method*/
                                                                                        string ubres = await BuildUberBookingReq(cartDetails, input, input.SSMId, Sale_ref);
                                                                                        provider.req_count = h;
                                                                                        provider.json_txt = ubres;
                                                                                        var service = this.GetService<Func<Config, ITransferService>>()(provider);
                                                                                        if (service != null)
                                                                                        {
                                                                                            /*Calling TransferBookAsync method in either UberTransferService of WKG.Uber*/
                                                                                            tasks_.Add(service.TransferBookAsync(input, provider.req_count));
                                                                                        }
                                                                                    }
                                                                                }
                                                                                await Task.WhenAll(tasks_);
                                                                                foreach (var task3 in tasks_)
                                                                                {
                                                                                    if (task3.Result != null && task3.Result?.Result != null)
                                                                                    {
                                                                                        log.AddRange(AddLog(task3.Result?.Log, "", "").Result);
                                                                                        foreach (var task4 in task3.Result.Result)
                                                                                        {
                                                                                            task4.PickupTime = r.TransferDtls.PickUpDt + " " + pckuptm;
                                                                                            task4.price = Price;
                                                                                            task4.js_req_stp2 = t.js_req.ToString();
                                                                                            task4.js_res_stp2 = t.js_res.ToString();
                                                                                            items.Add(task4);
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                items.AddRange(suppOutputs1);
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            items.AddRange(suppOutputs1);
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        items.AddRange(suppOutputs1);
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    items.AddRange(suppOutputs1);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            items.AddRange(suppOutputs1);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        items.AddRange(suppOutputs1);
                                                    }
                                                }
                                                else
                                                {
                                                    items.AddRange(suppOutputs1);
                                                }
                                            }
                                        }
                                        h++;
                                    }
                                }
                                else
                                {
                                    items.AddRange(suppOutputs1);
                                }
                            }
                            else
                            {
                                items.AddRange(suppOutputs1);
                            }
                        }
                    }
                }
                output = items;
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.Type = "Response";
                logDets.errordtls = ex.Message;
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.Add(new LogDets()
                    {
                        Log_res = JsonConvert.SerializeObject(output),
                        Type = "Response",
                        errordtls = "",
                        Logdt = DateTime.Now,
                    });
                    log.Add(new LogDets()
                    {
                        Log_res = JsonConvert.SerializeObject(input),
                        Type = "Request",
                        errordtls = "",
                        Logdt = DateTime.Now,
                    });
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTransferService.TransferBookAsync", log);
                }
            }
            return await Task.FromResult<List<SuppOutput>>(output);
        }


        /*Method to cancel Uber or Majenta booking*/
        public async Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id)
        {
            bool hasError = false;
            var output = new SupplierCancelOutput();
            List<LogDets> log = new List<LogDets>();
            List<SupplierCancelOutput> suppOutputs = new List<SupplierCancelOutput>();
            try
            {
                /*Getting supplier config details*/
                List<Config> providersAll = await GetConfigDetails(input.Poscd, input.SSMId);

                //string bkres = "Success";
                List<Config> providers = new List<Config>();
                Config lclcnfg = new Config();

                /*Calling GetTicketNo method to get the ticket details from database*/
                string Ticket = await GetTicketNo(input.OthSrvRqstNo, input.OthSrlNo);
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "UB" && supp_map_id == "UB")
                    {
                        if (provider != null && supp_map_id == "UB" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                        {
                            /*Checking for Uber Access token and if token expired, then setting it to new*/
                            var tkn = await SetUberAccessToken(sessionInfo, supp_map_id, input.Poscd,input.SSMId);
                            provider.end_pnt_tkn = tkn.ToString();
                        }
                        var local = provider.ToJsonText().ToJsonObject<Config>();
                        local.BasketId = Ticket;
                        providers.Add(local);
                    }
                    else if (provider.supp_map_id == "MJ" && supp_map_id == "MJ")
                    {
                        var local = provider.ToJsonText().ToJsonObject<Config>();
                        local.BasketId = Ticket;
                        providers.Add(local);
                    }
                }
                var tasks = new List<Task<TransferOutput<SupplierCancelOutput>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITransferService>>()(provider);
                    if (service != null)
                    {
                        /*Calling CancelCartAsync method in either UberTransferService of WKG.Uber or MajentaTransferService of WKG.Majenta based on supplier*/
                        tasks.Add(service.CancelCartAsync(input));
                    }
                }
                await Task.WhenAll(tasks);
                SupplierCancelOutput suppOutputs1 = new SupplierCancelOutput();
                foreach (var task in tasks)
                {
                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                    if (task.Result != null && task.Result?.Result != null)
                    {
                        suppOutputs1 = task.Result.Result;

                    }
                    if (task.Result != null && !task.Result.Status)
                        hasError = true;
                }
                output = suppOutputs1;
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.Type = "Response";
                logDets.errordtls = ex.Message;
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.Add(new LogDets()
                    {
                        Log_res = JsonConvert.SerializeObject(output),
                        Type = "Response",
                        errordtls = "",
                        Logdt = DateTime.Now,
                    });
                    log.Add(new LogDets()
                    {
                        Log_res = JsonConvert.SerializeObject(input),
                        Type = "Request",
                        errordtls = "",
                        Logdt = DateTime.Now,
                    });
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTransferService.CancelCartAsync", log);
                }
            }
            return await Task.FromResult<SupplierCancelOutput>(output);
        }


        /*Method to Set Uber Access Token*/
        public async Task<string> SetUberAccessToken(SessionInfo sessionInfo, string SuppMapId, string Poscd,string SSMId)
        {
            var output = "";
            try
            {
                /*Getting supplier config details*/
                var providersAll = await GetConfigDetails(Poscd, SSMId);
                List<Config> providers = new List<Config>();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "UB")
                    {
                        providers.Add(provider);
                    }
                }
                var tasks = "";
                var service = this.GetService<Func<Config, IUberTransferService>>()(providers[0]);

                /*Calling SetUberAccessToken method in UberTransferService of WKG.Uber*/
                if (service is ITransferService)
                    tasks = await (service as IUberTransferService).SetUberAccessToken(SuppMapId, Poscd);
                output = tasks;
                if (output != null && output.ToString() != "")
                {
                    var dbParamters = new DBParameters();
                    string query = $"update pnts set end_pnt_tkn='" + output + "',tkn_crtd_dttm=GETDATE() FROM wkg_supp_end_pnts pnts" +
                    $" INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt' FROM wkg_supp_pos_config pos" +
                    $" INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id" +
                    $" WHERE pos.pos_cd='" + Poscd + "' AND pos.supp_map_id='" + SuppMapId + "') a " +
                    $" ON pnts.end_pnt_nam=a.end_pnt";
                    this.DBUtils(true).ExecuteSqlCommand(query, dbParamters);
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {Poscd}");
            }
            return await Task.FromResult<string>(output);
        }


        /*Method to Get Supplier config Details*/
        public async Task<List<Config>> GetConfigDetails(string Poscd ,string SSMId=null)
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@pos_cd", $"{Poscd}");
            dbParamters.Add("@SSMId", $"{SSMId}");

            string query = $"SELECT *,CASE WHEN supp_map_id='UB' THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts" +
                $" INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt',supp.supp_map_id,pos.pos_actv_end_pnt,CASE WHEN ISNULL(ssm.ubr_org_uuid,'') <> '' THEN ssm.ubr_org_uuid ELSE pos.ubr_org_uuid END AS ubr_org_uuid FROM wkg_supp_pos_config pos" +
                $" INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id" +
                $" LEFT OUTER JOIN wkg_pos_ssm_config ssm ON ssm_id=@SSMId " +
                $" WHERE pos.pos_cd=@pos_cd) a " +
                $" ON pnts.end_pnt_nam=a.end_pnt";
            
            var providers = await this.DBUtils(true).GetEntityDataListAsync<Config>(query, dbParamters, r =>
            {
                return new Config
                {
                    supp_map_id = r.GetValue<string>("supp_map_id"),
                    end_pnt_nam = r.GetValue<string>("end_pnt_nam"),
                    end_pnt_url = r.GetValue<string>("end_pnt_url"),
                    end_pnt_key1 = r.GetValue<string>("end_pnt_key1"),
                    end_pnt_key2 = r.GetValue<string>("end_pnt_key2"),
                    end_pnt_key3 = r.GetValue<string>("end_pnt_key3"),
                    end_pnt_key4 = r.GetValue<string>("end_pnt_key4"),
                    time_out = r.GetValue<string>("time_out"),
                    aval_time_out = r.GetValue<string>("aval_time_out"),
                    end_pnt_vrsn = r.GetValue<string>("end_pnt_vrsn"),
                    end_pnt_crncy = r.GetValue<string>("end_pnt_crncy"),
                    end_pnt_lang = r.GetValue<string>("end_pnt_lang"),
                    end_pnt_tkn = r.GetValue<string>("end_pnt_tkn_new"),
                    pos_actv_end_pnt = r.GetValue<string>("pos_actv_end_pnt"),
                    ubr_org_uuid = r.GetValue<string>("ubr_org_uuid"),
                    tkn_url = r.GetValue<string>("tkn_url"),
                };
            });
            return providers;
        }


        /*Method to insert availability log Details*/
        public async Task<string> InserttoLogTable(string supp_map_id, string ssm_id, string ssn_id, string pos_cd, string reqstr, string respstr)
        {
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@ssn_id", $"{ssn_id}");
                dbParamters.Add("@pos_cd", $"{pos_cd}");
                dbParamters.Add("@ssm_id", $"{ssm_id}");
                dbParamters.Add("@supp_map_id", $"{supp_map_id}");
                dbParamters.Add("@reqstr", $"{reqstr}");
                dbParamters.Add("@respstr", $"{respstr}");
                string query = $" Insert into wkg_aval_log values(@ssn_id,@pos_cd,@ssm_id,@supp_map_id,@reqstr,@respstr,GETDATE())";
                this.DBUtils(true).ExecuteSqlCommand(query, dbParamters);
                return await Task.FromResult<string>("Success");

            }
            catch (Exception ex)
            {
                return await Task.FromResult<string>("Fail");
            }
        }
        public async Task<MajentaRefreshOutput> FetchStatusMajenta(SessionInfo sessionInfo, MajentaRefreshInput input)
        {
            bool hasError = false;
            var output = new MajentaRefreshOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                Config provider = (await GetConfigDetails(input.Poscd,input.SSMId)).Find(prd => prd.supp_map_id == General.Common.SupplierMapId.Majenta);
                if (provider != null)
                {
                    var service = this.GetService<Func<Config, IMajentaTransferService>>()(provider);
                    var dbParamters = new DBParameters();
                    dbParamters.Add("@Oth_srv_rqst_num", input.OthSrvRqstNo);
                    dbParamters.Add("@oth_srl_num", input.OthSrlNo);
                    string query = "select trgt_job_id from rps_oth_srv_sales_taxi_dtls where Oth_srv_rqst_num = @Oth_srv_rqst_num and oth_srl_num = @oth_srl_num;";
                    string jobId = await DBUtils(true).GetEntityDataAsync<string>(query, dbParamters, r => r.GetValue<string>("trgt_job_id"));
                    TransferOutput<MajentaApiResponse> apiResult = null;
                    if (service != null)
                    {
                        apiResult = await service.FetchStatusMajenta(jobId);
                    }
                    if (apiResult != null && apiResult.Status)
                    {
                        string apiResponse = apiResult.Result.ApiReponse;
                        var majentaResponse = apiResponse.ToJsonObject<dynamic>();
                        string jobStatus = string.Empty;

                        if (majentaResponse != null && majentaResponse.rows != null && majentaResponse.rows.Count > 0)
                        {
                            jobStatus = majentaResponse.rows[0].status ?? string.Empty;
                        }
                        output.Status = jobStatus;
                        output.Errors = apiResult.Result.Error;
                        output.OthSrvRqstNo = input.OthSrvRqstNo;
                        output.OthSrlNo = input.OthSrlNo;
                        string xmlResponse = string.Empty;
                        try
                        {
                            XmlDocument xmlDoc = JsonConvert.DeserializeXmlNode(apiResponse, "root");
                            xmlResponse = xmlDoc.InnerXml;
                            dbParamters = new DBParameters();
                            dbParamters.Add("@as_our_ref", $"{input.OthSrvRqstNo}-{input.OthSrlNo}");
                            dbParamters.Add("@as_clnt_ref", DBNull.Value);
                            dbParamters.Add("@as_taxi_xml", xmlResponse);
                            dbParamters.Add("@as_snd_typ", DBNull.Value);
                            dbParamters.Add("@as_supp_map_id", General.Common.SupplierMapId.Majenta);
                            dbParamters.Add("@as_gps_xml", DBNull.Value);
                            dbParamters.Add("@as_proc_stat", "Y");
                            query = @"rps_sp_taxi_state_log";
                            await DBUtils(true).ExecuteSqlCommandAsync(query, dbParamters);
                        }
                        catch(Exception ex)
                        {
                            hasError = true;
                            log.Add(new LogDets { Logdt = DateTime.Now, Log_res = "", Type = "Exception", errordtls = ex.ToJsonText() });
                        }
                        //string xmlResponse = string.Empty;
                        //using (var stringWriter = new StringWriter())
                        //using (var xmlTextWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true,
                        //    OmitXmlDeclaration = true,
                        //    Encoding = new UTF8Encoding(false)
                        //}))
                        //{
                        //    xmlDoc.WriteTo(xmlTextWriter);
                        //    xmlTextWriter.Flush();
                        //    xmlResponse =  stringWriter.ToString();
                        //}
                        
                    }
                    else
                    {
                        hasError = true;
                        output.Status = "";
                        output.Errors = apiResult.Result.Error;
                        output.OthSrvRqstNo = input.OthSrvRqstNo;
                        output.OthSrlNo = input.OthSrlNo;
                    }
                    log.Add(new LogDets { Logdt = DateTime.Now, Log_res = input.ToJsonText(), Type = "Request", errordtls = "" });
                    log.Add(new LogDets { Logdt = DateTime.Now, Log_res = output.ToJsonText(), Type = "Response", errordtls = "" });
                    log.AddRange(AddLog(apiResult.Log, "", "").Result);
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets { Logdt = DateTime.Now, Log_res = ex.ToJsonText(), Type = "Exception", errordtls = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTransferService.FetchStatusMajenta", log);
                }
            }
            return output;
        }

        public async Task<UberRefreshOutput> FetchStatusUber( SessionInfo sessionInfo, UberRefreshInput input, int retryCount = 0)
        {
            bool hasError = false;
            string uberPinNo = "";
            var output = new UberRefreshOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                Config provider = (await GetConfigDetails(input.Poscd, input.SSMId)).Find(prd => prd.supp_map_id == General.Common.SupplierMapId.Uber);
                if (provider != null)
                {
                    var service = this.GetService<Func<Config, IUberTransferService>>()(provider);
                    var dbParamters = new DBParameters();
                    dbParamters.Add("@Oth_srv_rqst_num", input.OthSrvRqstNo);
                    dbParamters.Add("@oth_srl_num", input.OthSrlNo);

                    string query = "select trgt_job_id from rps_oth_srv_sales_taxi_dtls where Oth_srv_rqst_num = @Oth_srv_rqst_num and oth_srl_num = @oth_srl_num;";
                    string jobId = await DBUtils(true).GetEntityDataAsync<string>(query, dbParamters, r => r.GetValue<string>("trgt_job_id"));

                    TransferOutput<UberApiRespone> apiResult = null;
                    if (service != null)
                    {
                        apiResult = await service.FetchStatusUber(jobId);
                    }
                    if (apiResult != null && apiResult.Status)
                    {
                        output.Status = apiResult.Result.status;
                        output.Errors = apiResult.Result.Error;
                        output.OthSrvRqstNo = input.OthSrvRqstNo;
                        output.OthSrlNo = input.OthSrlNo;
                       
                        dbParamters = new DBParameters();
                        dbParamters.Add("@as_trgt_job_id", jobId);
                        dbParamters.Add("@as_oth_srv_rqst_num", input.OthSrvRqstNo);
                        dbParamters.Add("@an_oth_srl_num", input.OthSrlNo);
                        dbParamters.Add("@as_trgt_job_status", output.Status);
                        dbParamters.Add("@as_rdr_trckng_url", string.IsNullOrEmpty(apiResult.Result.rider_tracking_url)? DBNull.Value: apiResult.Result.rider_tracking_url);
                        dbParamters.Add("@mod_by_usr_cd", string.IsNullOrEmpty(input.UsrId) ? General.WkgConfig.UsrId : input.UsrId);
                        query = @"
                          INSERT INTO rps_oth_srv_sales_taxi_state_dtls(Oth_srv_rqst_num,oth_srl_num,src_job_id,trgt_job_id,
                          trgt_job_status,mod_dttm,mod_by_usr_cd)  
                          SELECT @as_oth_srv_rqst_num,@an_oth_srl_num,@as_oth_srv_rqst_num+'-'+CONVERT(VARCHAR,
                          @an_oth_srl_num),@as_trgt_job_id,@as_trgt_job_status,GETDATE(),@mod_by_usr_cd;     
                            
                          UPDATE rps_oth_srv_sales_taxi_dtls SET trgt_job_status=@as_trgt_job_status FROM 
                          rps_oth_srv_sales_taxi_dtls   
                          WHERE Oth_srv_rqst_num=@as_oth_srv_rqst_num AND oth_srl_num=@an_oth_srl_num;
  
                          UPDATE tmp SET rdr_trckng_url=@as_rdr_trckng_url FROM rps_oth_srv_sales_taxi_uber_dtls tmp 
                          WHERE Oth_srv_rqst_num=@as_oth_srv_rqst_num AND oth_srl_num=@an_oth_srl_num  
                          AND ISNULL(@as_rdr_trckng_url,'') <> '';
                          ";
                        // Update Uber Pin if input.UberPin is true and the pin is received from the API response.
                        if (input.UberPin)
                        {
                            uberPinNo = apiResult.Result?.directed_dispatch_info?.dispatch_pin;
                            if (!string.IsNullOrEmpty(uberPinNo))
                            {
                                dbParamters.Add("@pin_no", uberPinNo);
                                query += @"UPDATE tmp SET pin_no=@pin_no FROM rps_oth_srv_sales_taxi_uber_dtls tmp 
                                       WHERE Oth_srv_rqst_num=@as_oth_srv_rqst_num AND oth_srl_num=@an_oth_srl_num;";
                            }
                        }

                        await DBUtils(true).ExecuteSqlCommandAsync(query, dbParamters);
                    }
                    else
                    {
                        hasError = true;
                        output.Status = "";
                        output.Errors = apiResult.Result.Error;
                        output.OthSrvRqstNo = input.OthSrvRqstNo;
                        output.OthSrlNo = input.OthSrlNo;
                    }
                    log.Add(new LogDets { Logdt = DateTime.Now, Log_res = input.ToJsonText(), Type = "Request", errordtls = "" });
                    log.Add(new LogDets { Logdt = DateTime.Now, Log_res = output.ToJsonText(), Type = "Response", errordtls = "" });
                    log.AddRange(AddLog(apiResult.Log, "", "").Result);
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets { Logdt = DateTime.Now, Log_res = ex.ToJsonText(), Type = "Exception", errordtls = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTransferService.FetchStatusUber", log);
                }
            }

            // Retry fetching Uber Pin up to 5 times if input.UberPin is true and the pin from the API response is empty.
            if (input.UberPin && string.IsNullOrEmpty(uberPinNo) && retryCount < 5)
            {
                await Task.Delay(5000);
                return await FetchStatusUber(sessionInfo, input, retryCount + 1);
                
            }
            return output;
        }


        #endregion

        #region Private Methods

        /*Method to build Majenta Availability request*/
        private async Task<string> BuildMajentaAvailReq(TransferAvailabilityRequest input)
        {
            string PickupTime = WKG.General.Extensions.FormatDate(WKG.General.Extensions.DateSplit(input.PickupTime, new char[] { ' ' }, 0), "DD-MMM-YYYY", "dd/MM/yyyy").Replace("-", "/") + " " + WKG.General.Extensions.DateSplit(input.PickupTime, new char[] { ' ' }, 1);
            string JourneyTyp = "";
            string ProductId = "";
            string rsallwd = "";
            string rtrn_trip = null;
            //string anc_id = "";
            foreach (var i in input.SuppDtls)
            {
                if (i.SuppMapId == "MJ")
                {
                    ProductId = i.ProductId;
                    JourneyTyp = i.JourneyTyp.ToUpper();
                    if (i.JourneyTyp.ToUpper() == "S")
                    {
                        rtrn_trip = "N";
                    }
                    else if (i.JourneyTyp.ToUpper() == "SO" || i.JourneyTyp.ToUpper() == "SI")
                    {
                        rtrn_trip = "Y";
                    }
                }
            }

            var dbParamters = new DBParameters();
            string query = $"SELECT *,REPLACE(CONVERT(VARCHAR, GETDATE(), 106), ' ', '-') + ' ' + CONVERT(VARCHAR(5), GETDATE(), 108)DateFrom FROM wkg_trnsfr_param_mast ;" +
                "SELECT srv.anc_id,ISNULL(srv.anci_vchl_typ,'A')anci_vchl_typ FROM rps_supp_srv_mast srv INNER JOIN rps_supp_mast supp ON supp.supp_cd=srv.supp_cd " +
                " WHERE supp.supp_map_id = 'MJ' AND srv.anc_id = '" + ProductId + "';" +
                " SELECT * from rps_supp_vchl_dtls where supp_cd in(select maj_supp_cd from rps_cntrl_param_mast) AND act_inact_ind='A';" +
                " SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IS NULL AND act_inact_ind = 'A' AND supp_cd IN (select maj_supp_cd  from rps_cntrl_param_mast);" +
                " SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IN (select cust_cd from wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "') AND act_inact_ind = 'A' AND supp_cd  IN (select maj_supp_cd  from rps_cntrl_param_mast);";
            DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            string DateFrom = dsc.Tables[0].Rows[0]["DateFrom"].ToString();
            string mj_car_vchl_ids = dsc.Tables[0].Rows[0]["mj_car_vchl_ids"].ToString();
            string mj_eshtl_vchl_ids = dsc.Tables[0].Rows[0]["mj_eshtl_vchl_ids"].ToString();
            DataTable ext_dt = dsc.Tables[0];
            string vchl_allw = "";
            string Cust_cd = "";
            string as_anci_vchl_typ = dsc.Tables[1].Rows[0]["anci_vchl_typ"].ToString();
            DataTable vch_dt = dsc.Tables[2];
            string as_fr_accnt_ref = null;
            string phone = "";
            if (dsc.Tables[3].Rows.Count > 0)
            {
                as_fr_accnt_ref = dsc.Tables[3].Rows[0]["fr_accnt_ref"].ToString();
                Cust_cd = dsc.Tables[3].Rows[0]["Cust_cd"].ToString();
            }
            if (dsc.Tables[4].Rows.Count > 0)
            {
                as_fr_accnt_ref = dsc.Tables[4].Rows[0]["fr_accnt_ref"].ToString();
                Cust_cd = dsc.Tables[4].Rows[0]["Cust_cd"].ToString();
            }
            List<_passengerRecordList> lstpassenger = new List<_passengerRecordList>();
            if (dsc.Tables[0].Rows.Count > 0)
            {
                _passengerRecordList objpassenger = new _passengerRecordList();
                objpassenger.fullName = dsc.Tables[0].Rows[0]["mj_def_gst_nam"].ToString();
                lstpassenger.Add(objpassenger);
                phone = dsc.Tables[0].Rows[0]["mj_def_mbl_no"].ToString();
            }
            if (dsc.Tables[1].Rows.Count > 0)
            {
                var exists = false;
                List<string> pids = new List<string>() { "SO", "SI","S" };
                foreach (var j in pids)
                {
                    if (j == JourneyTyp && exists == false)
                    {
                        vchl_allw = mj_eshtl_vchl_ids;
                        exists = true;
                    }
                }
                if (exists == true)
                {
                    rsallwd = "N";
                    if (Convert.ToInt16(input.Pax) <= 4)
                    {
                        rsallwd = "Y";
                    }
                    if (rsallwd == "Y" && (JourneyTyp == "S" || rtrn_trip == null))
                    {
                        if ((input.PickupTime.Substring(0, 11)) == DateTime.Now.ToString("dd-MMM-yyyy"))//(WKG.General.Extensions.FormatDate(DateTime.Now.ToString("dd-MMM-yyyy"), "dd-MMM-yyyy", CultureInfo.InvariantCulture)))
                        {
                            string query1 = $"SELECT week_day_no FROM rps_taxi_shrdvchl_avl_dtls " +
                                $" WHERE week_day_no = DATEPART(dw, '" + input.PickupTime + "') AND act_inact_ind = 'A' AND shrdvchl_avl = 'Y' AND frm_tm IS NULL OR(CONVERT(VARCHAR(8),CAST( '" + input.PickupTime + "' as datetime), 108)" +
                                $" BETWEEN frm_tm AND CONVERT(VARCHAR(8), DATEADD(mi, -30, CONVERT(DATETIME, (REPLACE(CONVERT(VARCHAR, CAST('" + input.PickupTime + "' as datetime), 106), ' ', '-') + ' ' + CONVERT(VARCHAR, to_tm)))), 108))" +
                                $" AND shrdvchl_avl_for = 'H'; ";

                            DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters);
                            if (ds1.Tables[0].Rows.Count > 0)
                            {
                                vchl_allw = mj_eshtl_vchl_ids + ",64";
                            }
                        }
                        else
                        {
                            string query2 = $"SELECT week_day_no FROM rps_taxi_shrdvchl_avl_dtls " +
                                $" WHERE week_day_no = DATEPART(dw, CAST('" + input.PickupTime + "' as datetime)) AND act_inact_ind = 'A' AND shrdvchl_avl = 'Y'" +
                                $" AND frm_tm IS NULL OR(CONVERT(VARCHAR(8), CAST('" + input.PickupTime + "' as datetime), 108)" +
                                $" BETWEEN frm_tm AND to_tm) AND shrdvchl_avl_for = 'H'; ";

                            DataSet ds2 = await this.DBUtils(true).GetDataSetAsync(query2, dbParamters);
                            if (ds2.Tables[0].Rows.Count > 0)
                            {
                                vchl_allw = mj_eshtl_vchl_ids + ",64";
                            }

                        }
                    }
                }
                else
                {
                    vchl_allw = mj_car_vchl_ids;
                }
            }
            ArrayList vch_id = new ArrayList();
            if (as_anci_vchl_typ == "A")
            {
                foreach (DataRow dr in vch_dt.Rows)
                {
                    if (dr["vchl_typ"].ToString().Contains('R') || dr["vchl_typ"].ToString().Contains('O'))
                    {
                        if (vchl_allw.Contains(dr["vchl_id"].ToString()))
                        {
                            vch_id.Add(dr["vchl_id"].ToString());
                        }
                    }
                }

            }
            else if (as_anci_vchl_typ == "O")
            {
                foreach (DataRow dr in vch_dt.Rows)
                {
                    if (dr["vchl_typ"].ToString().Contains('O'))
                    {
                        if (vchl_allw.Contains(dr["vchl_id"].ToString()))
                        {
                            vch_id.Add(dr["vchl_id"].ToString());
                        }
                    }
                }
            }
            else if (as_anci_vchl_typ == "R")
            {
                foreach (DataRow dr in vch_dt.Rows)
                {
                    if (dr["vchl_typ"].ToString().Contains('R'))
                    {
                        if (vchl_allw.Contains(dr["vchl_id"].ToString()))
                        {
                            vch_id.Add(dr["vchl_id"].ToString());
                        }
                    }
                }
            }

            string vchid = "";
            foreach(var j in vch_id)
            {
                vchid= vchid+j.ToString()+",";
            }
            if (vchid != "")
            {
                vchid = vchid.Remove(vchid.Length - 1, 1);
            }

            ArrayList vch_id_new = new ArrayList();
            if ((input.Pax !=null && (WKG.General.Extensions.LfConvertToInt(input.Pax) > 0)) &&(input.Luggage!="" || input.Handlg!="" || input.SmallLuggage!="" || input.XLItems != ""))
            {

                string query3 = $"SELECT DISTINCT vchl_id FROM rps_vchl_pax_dtls WHERE vchl_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit('"+ vchid + "',',')) and pax="+input.Pax+ " and chckn_lugg>=" + input.Luggage+ " and hand_lugg>=ISNULL("+input.SmallLuggage+ ",ISNULL(" + input.Handlg + ",0)) and ISNULL(xl_item,0)>=" + input.XLItems+ " and vchl_id='64'" +
                    " UNION " +
                    " SELECT DISTINCT vchl_id FROM rps_vchl_pax_dtls WHERE vchl_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit('" + vchid + "',',')) and pax>=" + input.Pax + " and chckn_lugg>=" + input.Luggage + " and hand_lugg>=ISNULL(" + input.SmallLuggage + ",ISNULL(" + input.Handlg + ",0)) and ISNULL(xl_item,0)>=" + input.XLItems + " and vchl_id<>'64'; ";
                DataSet dataSet = await this.DBUtils(true).GetDataSetAsync(query3, dbParamters);
                if(dataSet.Tables.Count > 0)
                {
                    if(dataSet.Tables[0].Rows.Count > 0)
                    {
                        for(int g = 0; g < dataSet.Tables[0].Rows.Count; g++)
                        {
                            vch_id_new.Add(dataSet.Tables[0].Rows[g]["vchl_id"].ToString());
                        }
                    }
                }
            }

            List<_stopRecordList> objstop = new List<_stopRecordList>();
            List<_extrasRecordList> extrasRecordLists = new List<_extrasRecordList>();
            foreach (DataRow dr in ext_dt.Rows)
            {
                if (WKG.General.Extensions.LfConvertToInt(input.Pax) > 0)
                {
                    _extrasRecordList _ExtrasRecordListPax = new _extrasRecordList();
                    _ExtrasRecordListPax.id = dr["mj_pax_extra_id"].ToString();
                    _ExtrasRecordListPax.value = input.Pax;
                    extrasRecordLists.Add(_ExtrasRecordListPax);
                }

                if (WKG.General.Extensions.LfConvertToInt(input.Luggage) > 0)
                {
                    _extrasRecordList _ExtrasRecordListlug = new _extrasRecordList();
                    _ExtrasRecordListlug.id = dr["mj_lug_extra_id"].ToString();
                    _ExtrasRecordListlug.value = input.Luggage;
                    extrasRecordLists.Add(_ExtrasRecordListlug);

                }
                if (WKG.General.Extensions.LfConvertToInt(input.Handlg) > 0)
                {
                    _extrasRecordList _ExtrasRecordListhndlug = new _extrasRecordList();
                    _ExtrasRecordListhndlug.id = dr["mj_handlg_extra_id"].ToString();
                    _ExtrasRecordListhndlug.value = input.Handlg;
                    extrasRecordLists.Add(_ExtrasRecordListhndlug);
                }
            }

            foreach (var stplst in input.StopList)
            {
                _stopRecordList stp = new _stopRecordList();
                stp.type = ((stplst.Order == "1") ? "PICKUP" : "DROP");
                stp.address = stplst.Address;
                stp.latitude = stplst.Latitude;
                stp.longitude = stplst.Longitude;
                stp.postcode = stplst.Postcode;
                objstop.Add(stp);
            }
            MajentaAvailabilityRequest majentaAvalRq = new MajentaAvailabilityRequest();
            majentaAvalRq.bookingDateType = (input.PickupTime != "" && WKG.General.Extensions.Validatedate(PickupTime, DateFrom)) ? "PICKUP" : "ASAP";
            majentaAvalRq.bookingDate = WKG.General.Extensions.FormatDate(WKG.General.Extensions.DateSplit(input.PickupTime, new char[] { ' ' }, 0), "DD-MMM-YYYY", "dd/MM/yyyy").Replace("-", "/") + " " + WKG.General.Extensions.DateSplit(input.PickupTime, new char[] { ' ' }, 1);
            majentaAvalRq.secondNumber = WKG.General.Extensions.GenerateUniqueID();
            majentaAvalRq.phone = phone;
            majentaAvalRq.email = "";
            majentaAvalRq.customerAccountNumber = as_fr_accnt_ref;
            majentaAvalRq.services = vch_id_new;
            majentaAvalRq.extrasRecordList = extrasRecordLists;
            majentaAvalRq.passengerRecordList = lstpassenger;
            majentaAvalRq.stopRecordList = objstop;
            string jsontext = JsonConvert.SerializeObject(majentaAvalRq);

            return await Task.FromResult<string>(jsontext);
        }


        /*Method to build Majenta Booking request*/
        private async Task<string> BuildMajentaBookingReq(BookingInput input, CartDtls i, string ssmid,string Sale_ref,string OthSrvRqstNo)
        {

            MajentaBookingRequest majentaBookingRequest = new MajentaBookingRequest();
            majentaBookingRequest.referenceRecordList = new List<_referenceRecordRsvnList>();
            majentaBookingRequest.referenceRecordList.Add(new _referenceRecordRsvnList()
            {
                type = "Basket Reference",
                value = Sale_ref.Trim()
            });

            if (i.SuppMapId == "MJ")
            {
                var dbParamters = new DBParameters();
                string query = $"SELECT *,REPLACE(CONVERT(VARCHAR, GETDATE(), 106), ' ', '-') + ' ' + CONVERT(VARCHAR(5), GETDATE(), 108)DateFrom FROM wkg_trnsfr_param_mast ;" +
                    " SELECT * from rps_supp_vchl_dtls where supp_cd in(select maj_supp_cd from rps_cntrl_param_mast) AND act_inact_ind='A';" +
                    " SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IS NULL AND act_inact_ind = 'A' AND supp_cd IN (select maj_supp_cd  from rps_cntrl_param_mast);" +
                    " SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IN (select cust_cd from wkg_pos_ssm_config WHERE  ssm_id='" + ssmid + "') AND act_inact_ind = 'A' AND supp_cd  IN (select maj_supp_cd  from rps_cntrl_param_mast);" +
                    "SELECT aval_req FROM wkg_aval_log where ssn_id='" + i.TransferDtls.SsId + "' and supp_map_id='MJ'";
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                string as_fr_accnt_ref = null;
                //string phone = "";
                if (dsc.Tables[2].Rows.Count > 0)
                {
                    as_fr_accnt_ref = dsc.Tables[2].Rows[0]["fr_accnt_ref"].ToString();
                }
                if (dsc.Tables[3].Rows.Count > 0)
                {
                    as_fr_accnt_ref = dsc.Tables[3].Rows[0]["fr_accnt_ref"].ToString();
                }

                DataTable ext_dt = dsc.Tables[0];
                List<_stopRecordList> objstop = new List<_stopRecordList>();
                List<_extrasRecordList> extrasRecordLists = new List<_extrasRecordList>();
                majentaBookingRequest.secondNumber = OthSrvRqstNo+"-1";
                majentaBookingRequest.bookingDateType = "PICKUP";// (i.TransferDtls.PickUpTm != "" && WKG.General.Extensions.Validatedate(i.TransferDtls.PickUpTm, DateFrom)) ? "PICKUP" : "ASAP";
                majentaBookingRequest.bookingDate = WKG.General.Extensions.FormatDate(i.TransferDtls.PickUpDt, "DD-MMM-YYYY", "dd/MM/yyyy").Replace("-", "/") + " " + i.TransferDtls.PickUpTm;
                majentaBookingRequest.bookingNotes = i.TransferDtls.SpclIns.ToString();
                majentaBookingRequest.additionalPassengerCount = (WKG.General.Extensions.LfConvertToInt(i.TransferDtls.NoOfPssngr) - 1).ToString();
                foreach (var stplst in i.TransferDtls.Stops)
                {
                    _stopRecordList stp = new _stopRecordList();
                    stp.type = ((stplst.StopNo == "1") ? "PICKUP" : "DROP");
                    stp.address = stplst.StopAddr;
                    stp.latitude = stplst.StopLat;
                    stp.longitude = stplst.StopLong;
                    stp.postcode = stplst.StopPost;
                    objstop.Add(stp);
                }

                string query1 = $"SELECT echo_bkr_id FROM rps_emp_mj_bkr_mpng WHERE  accnt_ref='" + as_fr_accnt_ref + "' and  emp_cd IN (SELECT web_emp_cd FROM wkg_cntrl_param_mast )";
                DataSet dsc1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters);

                string bookerId = "";
                if (dsc1.Tables.Count > 0)
                {
                    bookerId = dsc1.Tables[0].Rows[0]["echo_bkr_id"].ToString();
                }

                List<_passengerRecordList> passengerRecordList = new List<_passengerRecordList>();
                _passengerRecordList _PassengerRecordList=new _passengerRecordList();
                _PassengerRecordList.fullName = input.GstFname.ToString() + " " + input.GstLname.ToString();
                _PassengerRecordList.mobilePhone=input.GstDialcd.ToString()+input.GstMobile.ToString();
                _PassengerRecordList.email=input.GstEmail.ToString();
                passengerRecordList.Add(_PassengerRecordList);
                MajentaAvailabilityRequest majentaAvailabilityRequest = JsonConvert.DeserializeObject<MajentaAvailabilityRequest>(dsc.Tables[4].Rows[0]["aval_req"].ToString());
                majentaBookingRequest.extrasRecordList = majentaAvailabilityRequest.extrasRecordList;
                majentaBookingRequest.passengerRecordList = passengerRecordList;
                majentaBookingRequest.serviceId = i.TransferDtls.VhclId.ToString();
                majentaBookingRequest.customerAccountNumber = as_fr_accnt_ref;
                majentaBookingRequest.phone = dsc.Tables[0].Rows[0]["mj_def_mbl_no"].ToString();
                majentaBookingRequest.email = "";
                majentaBookingRequest.bookerId = bookerId;
                majentaBookingRequest.stopRecordList = objstop;
            }
            string jsontext = JsonConvert.SerializeObject(majentaBookingRequest);
            return await Task.FromResult<string>(jsontext);
        }


        /*Method to check the booker details in database*/
        private async Task<string> CheckBooker(BookingInput input, int cnt)
        {

            MajentaContactRq majentaContactRs = new MajentaContactRq();
            string jsontext = "";

            int j = 1;
            foreach (var i in input.CartDtls)
            {
                if (cnt == j)
                {
                    if (i.SuppMapId == "MJ")
                    {
                        var dbParamters = new DBParameters();
                        string query = $"SELECT web_emp_cd FROM wkg_cntrl_param_mast ;" +
                            " SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IS NULL AND act_inact_ind = 'A' AND supp_cd IN (select maj_supp_cd  from rps_cntrl_param_mast);" +
                            " SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IN (select cust_cd from wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "') AND act_inact_ind = 'A' AND supp_cd  IN (select maj_supp_cd  from rps_cntrl_param_mast);";
                        DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                        string as_fr_accnt_ref = null;
                        string emp_cd = dsc.Tables[0].Rows[0]["web_emp_cd"].ToString();
                        if (dsc.Tables[1].Rows.Count > 0)
                        {
                            as_fr_accnt_ref = dsc.Tables[1].Rows[0]["fr_accnt_ref"].ToString();
                        }
                        if (dsc.Tables[2].Rows.Count > 0)
                        {
                            as_fr_accnt_ref = dsc.Tables[2].Rows[0]["fr_accnt_ref"].ToString();
                        }

                        string query1 = $"SELECT echo_bkr_id FROM rps_emp_mj_bkr_mpng WHERE  accnt_ref='" + as_fr_accnt_ref + "' and  emp_cd='" + emp_cd + "' ;";
                        DataSet dsc1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters);

                        if (dsc1.Tables[0].Rows.Count == 0)
                        {
                            string query2 = $"SELECT Emp_fname, Emp_lname," +
                            " CASE WHEN ISNULL(Emp_phone, '') = '' OR LEN(ISNULL(Emp_phone,'')) < 10 THEN '+442075923055' ELSE '+' + dbo.rps_fn_GetFaxno(REPLACE(Emp_phone, '|', '')) END Emp_phone" +
                            " , CASE WHEN ISNULL(Emp_mbl,'') = '' OR LEN(ISNULL(Emp_mbl,'')) < 10 THEN '+442075923055' ELSE '+' + dbo.rps_fn_GetFaxno(REPLACE(Emp_mbl, '|', ''))  END Emp_mbl" +
                            " , ISNULL(Email_id, '') Email_id FROM rps_emp_mast emp INNER JOIN rps_usr_mast usr ON usr.emp_cd = emp.emp_cd WHERE emp.emp_cd = '" + emp_cd + "'; ";

                            DataSet dsc2 = await this.DBUtils(true).GetDataSetAsync(query2, dbParamters);
                            majentaContactRs.customerAccountNumber = as_fr_accnt_ref.ToString();
                            majentaContactRs.firstName = dsc2.Tables[0].Rows[0]["Emp_fname"].ToString();
                            majentaContactRs.surname = dsc2.Tables[0].Rows[0]["Emp_lname"].ToString();
                            majentaContactRs.email = dsc2.Tables[0].Rows[0]["Email_id"].ToString();
                            majentaContactRs.mobilePhone = dsc2.Tables[0].Rows[0]["Emp_mbl"].ToString();
                            majentaContactRs.landlinePhone = dsc2.Tables[0].Rows[0]["Emp_phone"].ToString();
                            jsontext = JsonConvert.SerializeObject(majentaContactRs);
                        }
                        else
                        {
                            jsontext = "exists";
                        }
                    }
                }
                j = j+1;
            }
            return await Task.FromResult<string>(jsontext);
        }


        /*Method to build Uber Booking request*/
        private async Task<string> BuildUberBookingReq(CartDtls i,BookingInput input, string ssmid, string Sale_ref)
        {
            StringBuilder jd = new StringBuilder();
            jd.Append("{");
            jd.Append("\"guest\": {");
            jd.Append("\"first_name\":\"" + WKG.General.Extensions.FormatApiInput(input.GstFname.ToString()) + "\",");
            jd.Append("\"last_name\":\"" + WKG.General.Extensions.FormatApiInput(input.GstLname.ToString()) + "\",");
            jd.Append("\"phone_number\":\"" + input.GstDialcd.ToString() + input.GstMobile.ToString() + "\"");
            if (input.GstEmail.ToString() != "")
            {
                jd.Append(",\"email\":\"" + WKG.General.Extensions.FormatApiInput(input.GstEmail.ToString()) + "\"");
            }
            jd.Append("},");
            jd.Append("\"product_id\":\"" + i.TransferDtls.UberDtls.ProductId.ToString() + "\",");
            if (i.TransferDtls.UberDtls.FareId.ToString() != "")
            {
                jd.Append("\"fare_id\":\"" + i.TransferDtls.UberDtls.FareId.ToString() + "\",");
            }
            jd.Append("\"sender_display_name\":\"weknow\",");
            jd.Append("\"expense_memo\":\"" + Sale_ref+ "\"");
            if (i.TransferDtls.UberDtls.UberRateType.ToUpper() == "FR")
            {
                jd.Append(",\"deferred_ride_options\": {");
                jd.Append("\"pickup_day\":\"" + WKG.General.Extensions.FormatDate(WKG.General.Extensions.DateSplit(i.TransferDtls.PickUpDt+ " "+i.TransferDtls.PickUpTm, new char[] { ' ' }, 0), "DD-MMM-YYYY", "yyyy-MM-dd") + "\"");
                jd.Append("}");

            }
            else if (i.TransferDtls.UberDtls.UberRateType.ToUpper() == "SR")
            {
                try
                {
                    DateTime dt = DateTime.ParseExact(i.TransferDtls.PickUpDt.ToString() + " " + i.TransferDtls.PickUpTm.ToString(), "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
                    var time = (dt.ToUniversalTime() - new DateTime(1970, 1, 1));
                    var totms = Convert.ToInt64(time.TotalMilliseconds);
                    jd.Append(",\"scheduling\": {");
                    jd.Append("\"pickup_time\":" + totms + "");
                    jd.Append("}");
                }
                catch (Exception ex)
                {
                }
            }
            if (i.TransferDtls.UberDtls.ApntId.ToString() != "")
            {
                jd.Append(",\"start_place\": {");
                jd.Append("\"place_id\":\"" + i.TransferDtls.UberDtls.ApntId.ToString() + "\",");

                // If UberPin is true, set the 'provider' value from a static class;
                // otherwise, use the 'PrvdrId' value from the request.
                if (i.TransferDtls.UberDtls.UberPin)
                {
                    jd.Append("\"provider\":\"" + APIConfig.UberConfig.UberProviders["G"] + "\"");
                }
                else
                {
                    jd.Append("\"provider\":\"" + i.TransferDtls.PrvdrId.ToString() + "\"");
                }
                if (i.TransferDtls.UberDtls.SubZoneId.ToString() != "")
                {
                    jd.Append(",\"zone_id\":\"" + i.TransferDtls.UberDtls.SubZoneId.ToString() + "\"");
                }
                jd.Append("}");
            }

            foreach (var k in i.TransferDtls.Stops)
            {
                if (k.StopNo.ToString() == "1")
                {
                    jd.Append(",\"start_latitude\": " + float.Parse(k.StopLat.ToString()) + ",");
                    jd.Append("\"start_longitude\": " + float.Parse(k.StopLong.ToString()) + ",");
                    jd.Append("\"start_address\": \"" + WKG.General.Extensions.FormatApiInput((k.StopAddr.ToString() + " " + k.StopPost.ToString()).Trim()) + "\",");
                }
                else
                {
                    jd.Append("\"end_latitude\": " + float.Parse(k.StopLat.ToString()) + ",");
                    jd.Append("\"end_longitude\": " + float.Parse(k.StopLong.ToString()) + ",");
                    jd.Append("\"end_address\": \"" + WKG.General.Extensions.FormatApiInput((k.StopAddr.ToString() + " " + k.StopPost.ToString()).Trim()) + "\"");
                }
            }
            jd.Append("}");
            return jd.ToString();
        }


        /*Method to Get Ticket Details from database*/
        private async Task<string> GetTicketNo(string OthSrvRqstNo,string OthSrlNo)
        {
            try
            {
                string TicketNo = "";
                var dbParamters = new DBParameters();
                dbParamters.Add("@Oth_srv_rqst_num", $"{OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{OthSrlNo}");
                string query = $"SELECT trgt_job_id FROM [rps_oth_srv_sales_taxi_dtls] where Oth_srv_rqst_num=@Oth_srv_rqst_num and oth_srl_num=@oth_srl_num;";
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    TicketNo=dsc.Tables[0].Rows[0]["trgt_job_id"].ToString();
                }
                return TicketNo;
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        private async Task<List<LogDets>> AddLog(List<ApiLogItem> apiLogItems, string input, string output)
        {
            List<LogDets> logDets2 = new List<LogDets>();
            foreach (var item in apiLogItems)
            {
                if (item.Request != null)
                {
                    LogDets logDets = new LogDets();
                    logDets.Log_res = item.Request.RequestStr != null ? item.Request.RequestStr : "";
                    logDets.Type = "APIRequest";
                    logDets.errordtls = "";
                    logDets.Logdt = item.Request.Logdt != null ? item.Request.Logdt : null;
                    logDets2.Add(logDets);
                }
                if (item.Response != null)
                {
                    LogDets logDets = new LogDets();
                    logDets.Log_res = item.Response.ResponseStr != null ? item.Response.ResponseStr : "";
                    logDets.Type = "APIResponse";
                    logDets.errordtls = "";
                    logDets.Logdt = item.Response.Logdt != null ? item.Response.Logdt : null;
                    logDets2.Add(logDets);
                }
            }
            if (input != "")
            {
                LogDets logDets3 = new LogDets();
                logDets3.Log_res = input;
                logDets3.errordtls = "";
                logDets3.Type = "Request";
                logDets3.Logdt = DateTime.Now;
                logDets2.Add(logDets3);
            }
            if (output != "")
            {
                LogDets logDets1 = new LogDets();
                logDets1.Log_res = output;
                logDets1.errordtls = "";
                logDets1.Type = "Response";
                logDets1.Logdt = DateTime.Now;
                logDets2.Add(logDets1);
            }
            return logDets2;
        }

        #region Insert Update details to database


        /*Updating booker details to the database*/
        private async Task<string> UpdateBookerDetails(string req, string txt)
        {
            try
            {
                MajentaContactRs majentaContactRs = JsonConvert.DeserializeObject<MajentaContactRs>(req);
                MajentaContactRq majentaContactRq = JsonConvert.DeserializeObject<MajentaContactRq>(txt);
                string query = "";
                var dbParamters = new DBParameters();
                foreach (var items in majentaContactRs.rows)
                {
                    query = "INSERT INTO rps_emp_mj_bkr_mpng(Emp_cd,accnt_ref,echo_bkr_id)" +
                        " values((SELECT web_emp_cd FROM wkg_cntrl_param_mast)," + "'" + majentaContactRq.customerAccountNumber.ToString() + "'," + "'" + items.id.ToString() + "' ) ";

                }
                await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                return "Success";

            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        #endregion

        #endregion
    }
}