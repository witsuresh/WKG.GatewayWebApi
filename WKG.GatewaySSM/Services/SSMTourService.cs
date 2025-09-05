using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.Tour.Core.Domain;
using WKL.Data;
using WKG.General.Core.Domain;
using WKG.Tour.Core;
using System.Data;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using static WKG.BigBus.BigBusTourService;
using WKG.TUI.Interfaces;
using WKG.TUI;
using WKG.TourPass.Core.Domain;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using static WKG.General.Common;
using Microsoft.Extensions.Options;

namespace WKG.GatewaySSM.Services
{
    public class SSMTourService : WKLServiceManger, ISSMTourService
    {
        #region elements
        private readonly string enableDbLog;
        #endregion

        #region Constructor

        public SSMTourService(IServiceProvider serviceProvider, ILogger<SSMTourService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }

        #endregion

        #region Classes
        public class TUIBook
        {
            public string cart_uuid { get; set; }
            public string email_notification { get; set; }
        }

        #endregion

        #region Public Methods


        /*Method to get Big Bus availability details*/
        public async Task<BigBusAvailabilityOutput> GetBigBusAvailabilityAsync(SessionInfo sessionInfo, BigBusAvailabilityInput input)
        {
            bool hasError = false;
            TourAvailabilityInput tourAvailabilityInput=new TourAvailabilityInput();
            tourAvailabilityInput.BigBusAvailabilityInput = input;
            var output = new BigBusAvailabilityOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                var tasks = new TourOutput<TourAvailabilityOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling GetAvailabilityAsync method in BigBusTourService of WKG.BigBus*/
                if (service is ITourService)
                    tasks = await (service as ITourService).GetAvailabilityAsync(tourAvailabilityInput);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output = tasks.Result?.BigBusAvailabilityOutput;

                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetBigBusAvailabilityAsync", log);
                }
            }
            return await Task.FromResult<BigBusAvailabilityOutput>(output);
        }


        /*Method to get TUI availability details*/
        public async Task<AvailabilityOutput> GetAvailabilityAsync(SessionInfo sessionInfo, AvailabilityInput input)
        {
            bool hasError = false;
            TourAvailabilityInput tourAvailabilityInput = new TourAvailabilityInput();
            tourAvailabilityInput.TUIAvailabilityInput = input;
            var output = new AvailabilityOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                if (providers != null && input.SuppMapId == "TUI" && (providers[0].end_pnt_tkn == "" || providers[0].end_pnt_tkn == null))
                {
                    /*Checking for TUI Access token and if token expired, then setting it new*/
                    var tkn = await SetTUIAccessToken(sessionInfo, input.SuppMapId, input.Poscd);
                    providers[0].end_pnt_tkn = tkn.ToString();
                }

                var tasks = new TourOutput<TourAvailabilityOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling GetAvailabilityAsync method in TUITourService of WKG.TUI*/
                if (service is ITourService)
                    tasks = await (service as ITourService).GetAvailabilityAsync(tourAvailabilityInput);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Errors = (tasks.Result?.TUIAvailabilityOutput.Errors != null ? tasks.Result?.TUIAvailabilityOutput.Errors : new List<Error>());
                output.Result = (tasks.Result?.TUIAvailabilityOutput.Result != null ? tasks.Result?.TUIAvailabilityOutput.Result : new List<Output_Result>());                
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetAvailabilityAsync", log);
                }
            }
            return await Task.FromResult<AvailabilityOutput>(output);
        }


        /*Method to get Big Bus ticket confirm details*/
        public async Task<BigBusConfirmAvailabilityOutput> GetConfirmAvailabilityAsync(SessionInfo sessionInfo, BigBusConfirmAvailabilityInput input)
        {
            bool hasError = false;
            var output = new BigBusConfirmAvailabilityOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);

                var tasks = new TourOutput<BigBusConfirmAvailabilityOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling GetConfirmAvailabilityAsync method in BigBusTourService of WKG.BigBus*/
                if (service is IBigBusServiceOthers)
                    tasks = await (service as IBigBusServiceOthers).GetConfirmAvailabilityAsync(input);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Result = tasks.Result?.Result;
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetConfirmAvailabilityAsync", log);
                }
            }
            return await Task.FromResult<BigBusConfirmAvailabilityOutput>(output);
        }


        /*Method to get TUI Pickup details*/
        public async Task<TUIOtherServiceOutput> GetTuiPickupAsync(SessionInfo sessionInfo, TUIOtherServiceInput input)
        {
            bool hasError = false;
            var output = new TUIOtherServiceOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                if (providers != null && input.SuppMapId == "TUI" && (providers[0].end_pnt_tkn == "" || providers[0].end_pnt_tkn == null))
                {
                    /*Checking for TUI Access token and if token expired, then setting it new*/
                    var tkn = await SetTUIAccessToken(sessionInfo, input.SuppMapId, input.Poscd);
                    providers[0].end_pnt_tkn = tkn.ToString();
                }

                var tasks = new TourOutput<TUIOtherServiceOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling GetTuiPickupAsync method in TUITourService of WKG.TUI*/
                if (service is ITUIServiceOthers)
                    tasks = await (service as ITUIServiceOthers).GetTuiPickupAsync(input);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output = tasks?.Result;
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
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
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetTuiPickupAsync", log);
                }
            }
            return await Task.FromResult<TUIOtherServiceOutput>(output);
        }


        /*Method to get TUI availability dates*/
        public async Task<TUIAvailabilityDatesOutput> TUIAvailabilityDates(SessionInfo sessionInfo, TUIAvailabilityDatesInput input)
        {
            bool hasError = false;
            var output = new TUIAvailabilityDatesOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                if (providers != null && input.SuppMapId == "TUI" && (providers[0].end_pnt_tkn == "" || providers[0].end_pnt_tkn == null))
                {
                    /*Checking for TUI Access token and if token expired, then setting it new*/
                    var tkn = await SetTUIAccessToken(sessionInfo, input.SuppMapId, input.Poscd);
                    providers[0].end_pnt_tkn = tkn.ToString();
                }
                /*Calling Getcutofftime method to get TUI Cutoff time*/
                var ctftime = await Getcutofftime(input.ProductId);
                providers[0].json_txt= ctftime;

                var tasks = new TourOutput<TUIAvailabilityDatesOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling TUIAvailabilityDates method in TUITourService of WKG.TUI*/
                if (service is ITUIServiceOthers)
                    tasks = await (service as ITUIServiceOthers).TUIAvailabilityDates(input);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output = tasks?.Result;
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.TUIAvailabilityDates", log);
                }
            }
            return await Task.FromResult<TUIAvailabilityDatesOutput>(output);
        }


        /*Method to reserve TUI tickets*/
        public async Task<ReserveOutput> TourReserveAsync(SessionInfo sessionInfo, ReserveInput input)
        {
            bool hasError = false;
            TourReserveInput tourReserveInput = new TourReserveInput();
            tourReserveInput.TUIReserveInput = input;
            var output = new ReserveOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                if (providers != null && input.SuppMapId == "TUI" && (providers[0].end_pnt_tkn == "" || providers[0].end_pnt_tkn == null))
                {
                    /*Checking for TUI Access token and if token expired, then setting it new*/
                    var tkn = await SetTUIAccessToken(sessionInfo, input.SuppMapId, input.Poscd);
                    providers[0].end_pnt_tkn = tkn.ToString();
                }

                var tasks = new TourOutput<TourReserveOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling TourReserveAsync method in TUITourService of WKG.TUI*/
                if (service is ITourService)
                    tasks = await (service as ITourService).TourReserveAsync(tourReserveInput);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Errors = (tasks.Result?.TUIReserveOutput.Errors != null ? tasks.Result?.TUIReserveOutput.Errors : new List<ReserveError>());
                output.Result = (tasks.Result?.TUIReserveOutput.Result != null ? tasks.Result?.TUIReserveOutput.Result : new ReserveResult());

                ReserveOutput reserveOutput = output;
                var dbParamters = new DBParameters();

                /*Inserting TUI Reserved Ticket details to Database*/
                if (reserveOutput.Result != null)
                {
                    if (reserveOutput.Result.BasketItem != null)
                    {
                        dbParamters.Add("@PickupId", WKG.General.Extensions.IsReqNull(input.PickupId));
                        dbParamters.Add("@PickupLocNam", WKG.General.Extensions.IsReqNull(input.PickupLocNam));
                        dbParamters.Add("@PickupLat", WKG.General.Extensions.IsReqNull(input.PickupLat));
                        dbParamters.Add("@PickupLon", WKG.General.Extensions.IsReqNull(input.PickupLon));
                        dbParamters.Add("@tckt_typ_cd", WKG.General.Extensions.IsReqNull(input.tckt_typ_cd));
                        dbParamters.Add("@tckt_typ_nam", WKG.General.Extensions.IsReqNull(input.tckt_typ_nam));
                        dbParamters.Add("@slot_tm", WKG.General.Extensions.IsReqNull(input.slot_tm));
                        string sSQL_LTD_Mast_a = "";
                        string sSQL_LTD_Chld_a = "";
                        sSQL_LTD_Mast_a += "INSERT INTO wkg_tui_bskt_dtls (bskt_id, bskt_crtd_dttm,prod_id,bskt_amt,pckp_id,pckp_loc_nam,pckp_lat,pckp_lon,tckt_typ_cd,tckt_typ_nam,slot_tm) VALUES ";
                        sSQL_LTD_Mast_a += "('" + reserveOutput.Result.BasketId + "'," + "GETDATE()," + "'" + reserveOutput.Result.ProductId.ToString() + "'," + "'" + WKG.General.Extensions.LfRoundAmount(reserveOutput.Result.TotalPrice) + "',@PickupId,@PickupLocNam,@PickupLat,@PickupLon,@tckt_typ_cd,@tckt_typ_nam,@slot_tm)";


                        this.DBUtils(true).ExecuteSqlCommand(sSQL_LTD_Mast_a, dbParamters);

                        dbParamters = new DBParameters();
                        sSQL_LTD_Chld_a += "INSERT INTO wkg_tui_bskt_tckt_dtls (bskt_id, bskt_itm_id,bskt_itm_sts,tckt_qty,tckt_sell_rate,tckt_typ,max_cnfrm_day,max_cnfrm_hour,max_cnfrm_min,tckt_date,tckt_time,diff_code,diff_id,tckt_sale_amt) VALUES ";
                        foreach (var l in reserveOutput.Result.BasketItem)
                        {
                            sSQL_LTD_Chld_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + l.BasketItemId + "'," + "'" + l.Status + "'," + "'" + l.Quantity + "'," + "'" + WKG.General.Extensions.LfRoundAmount(l.PricePerQty) + "'," + "'" + l.Type.ToString() + "'," + "'" + l.MaxConfirm_Days.ToString() + "'," + "'" + l.MaxConfirm_Hours.ToString() + "'," + "'" + l.MaxConfirm_Minutes.ToString() + "'," + "'" + l.Date + "'," + "'" + l.Time + "'," + "'" + l.SuppDiffCode + "'," + "'" + l.SuppDiffId + "'," + "'" + WKG.General.Extensions.LfRoundAmount(l.ItemPrice) + "'),";
                        }
                        sSQL_LTD_Chld_a = sSQL_LTD_Chld_a.Remove(sSQL_LTD_Chld_a.Length - 1, 1);
                        this.DBUtils(true).ExecuteSqlCommand(sSQL_LTD_Chld_a, dbParamters);
                    }
                }
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.TourReserveAsync", log);
                }
            }
            return await Task.FromResult<ReserveOutput>(output);
        }


        /*Method to reserve Big Bus tickets*/
        public async Task<BigBusReserveOutput> BigBusTourReserveAsync(SessionInfo sessionInfo, BigBusReserveInput input)
        {
            bool hasError = false;
            TourReserveInput tourReserveInput = new TourReserveInput();
            tourReserveInput.BigBusReserveInput = input;
            var output = new BigBusReserveOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);


                var tasks = new TourOutput<TourReserveOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling TourReserveAsync method in BigBusTourService of WKG.BigBus*/
                if (service is ITourService)
                    tasks = await (service as ITourService).TourReserveAsync(tourReserveInput);

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Errors = (tasks.Result?.BigBusReserveOutput.Errors != null ? tasks.Result?.BigBusReserveOutput.Errors : new List<BigBusReserveError>());
                output.Result = new BigBusReserveResult();
                BigBusReserveResult bigBusReserveResult = new BigBusReserveResult();
                var apiResponse = new BigBusReserveResponse();
                if (tasks.Status)
                {
                    string pullQuery = $"SELECT ISNULL(rsrv_expry_min,0) AS vntrt_rsrv_expry_min FROM wkg_supp_config WHERE supp_map_id = '{input.SuppMapId}';";
                    short minExpiry = await DBUtils(true).GetEntityDataAsync(pullQuery, null, r => r.GetValue<short>("vntrt_rsrv_expry_min"));
                    DateTime createdAt = DateTime.Parse(tasks.Result.BigBusReserveOutput.utcCreatedAt);
                    DateTime expiresAt = DateTime.Parse(tasks.Result.BigBusReserveOutput.utcExpiresAt);
                    TimeSpan difference = expiresAt.Subtract(createdAt);
                    int expiry = (int)difference.TotalMinutes;
                    double TotalPrice = 0;
                    bigBusReserveResult.ProductId = input.ProductId;
                    bigBusReserveResult.BasketId = tasks.Result.BigBusReserveOutput.uuid.ToString();
                    bigBusReserveResult.BasketSuppRef = tasks.Result.BigBusReserveOutput.supplierReference.ToString();
                    bigBusReserveResult.BasketStatus = tasks.Result.BigBusReserveOutput.status.ToString();
                    bigBusReserveResult.ExpiryMinutes = $"{expiry + minExpiry}";
                    List<BigBusReserveResultBasket> bigBusReserveResultBaskets = new List<BigBusReserveResultBasket>();
                    foreach (var k in tasks.Result.BigBusReserveOutput.unitItems)
                    {
                        BigBusReserveResultBasket bigBusReserveResultBasket = new BigBusReserveResultBasket();
                        bigBusReserveResultBasket.BasketItemId = k.uuid.ToString();
                        bigBusReserveResultBasket.BasketItemSuppRef = k.supplierReference.ToString();
                        bigBusReserveResultBasket.Status = k.status.ToString();
                        bigBusReserveResultBasket.ItemPrice = (k.pricing.retail / Math.Pow(10, k.pricing.currencyPrecision)).ToString();
                        bigBusReserveResultBasket.SuppDiffName = $"{k.unit.internalName.ToString()} ({k.unit?.restrictions?.minAge.ToString()}-{k.unit?.restrictions?.maxAge?.ToString()})";
                        bigBusReserveResultBasket.SuppDiffCode = k.unit.internalName.ToString();
                        bigBusReserveResultBasket.SuppDiffId = k.unitId.ToString();
                        bigBusReserveResultBaskets.Add(bigBusReserveResultBasket);
                        /*Calculating Total Price*/
                        TotalPrice = TotalPrice + (k.pricing.retail / Math.Pow(10, k.pricing.currencyPrecision));
                    }
                    bigBusReserveResult.BasketItem = bigBusReserveResultBaskets;
                    bigBusReserveResult.TotalPrice = WKG.General.Extensions.LfRoundAmount(TotalPrice.ToString());
                    apiResponse = tasks.Result.BigBusReserveOutput;
                    output.Result = bigBusReserveResult;
                }
                else
                {
                    hasError = true;
                }
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
                BigBusReserveOutput reserveOutput = output;
                var dbParamters = new DBParameters();
                /*Inserting BigBus Reserved Ticket details to Database*/
                if (reserveOutput.Result != null)
                {
                    if (reserveOutput.Result.BasketItem != null)
                    {
                        dbParamters.Add("@PickupId", WKG.General.Extensions.IsReqNull(input.PickupId));
                        dbParamters.Add("@PickupLocNam", WKG.General.Extensions.IsReqNull(input.PickupLocNam));
                        dbParamters.Add("@PickupLocAddr", WKG.General.Extensions.IsReqNull(input.PickupLocAddr));
                        dbParamters.Add("@PickupLat", WKG.General.Extensions.IsReqNull(input.PickupLat));
                        dbParamters.Add("@PickupLon", WKG.General.Extensions.IsReqNull(input.PickupLon));
                        dbParamters.Add("@supp_map_id", WKG.General.Extensions.IsReqNull(input.SuppMapId));
                        dbParamters.Add("@vntrt_optn_id", WKG.General.Extensions.IsReqNull(input.OptnId));
                        dbParamters.Add("@tckt_dt", WKG.General.Extensions.IsReqNull(input.TicketDt));
                        dbParamters.Add("@tckt_tm", WKG.General.Extensions.IsReqNull(input.TicketTm));

                        dbParamters.Add("@onln_cncl_ind", apiResponse.cancellable ? 1 : 0);
                        dbParamters.Add("@onln_cncl_hr_day", WKG.General.Extensions.IsReqNull(apiResponse.option.cancellationCutoffUnit));
                        dbParamters.Add("@onln_cncl_tm", WKG.General.Extensions.IsReqNull($"{(apiResponse.option.cancellationCutoffAmount == null ? "" : apiResponse.option.cancellationCutoffAmount)}"));
                        dbParamters.Add("@mtng_pnt", WKG.General.Extensions.IsReqNull(apiResponse.meetingPoint));
                        dbParamters.Add("@bskt_exp_dttm", WKG.General.Extensions.IsReqNull(apiResponse.utcExpiresAt));
                        string sSQL_BG_Mast_a = "";
                        string sSQL_BG_Chld_a = "";
                        sSQL_BG_Mast_a += "INSERT INTO wkg_bg_bskt_dtls (bskt_id, bskt_aval_id,bskt_supp_ref,bskt_sts,bskt_crtd_dttm,prod_id,bskt_amt,pckp_id,pckp_loc_nam,pckp_loc_addr,pckp_lat,pckp_lon,supp_map_id,vntrt_optn_id,tckt_dt,tckt_tm,onln_cncl_ind,onln_cncl_hr_day,onln_cncl_tm,mtng_pnt,bskt_exp_dttm) values ";
                        sSQL_BG_Mast_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + input.AvalablityId.ToString() + "'," + "'" + reserveOutput.Result.BasketSuppRef.ToString() + "'," + "'" + reserveOutput.Result.BasketStatus.ToString() + "'," + "GETDATE()," + "'" + input.ProductId.ToString() + "'," + "'" + WKG.General.Extensions.LfRoundAmount(reserveOutput.Result.TotalPrice) + "',@PickupId,@PickupLocNam,@PickupLocAddr,@PickupLat,@PickupLon,@supp_map_id,@vntrt_optn_id,@tckt_dt,@tckt_tm,@onln_cncl_ind,@onln_cncl_hr_day,@onln_cncl_tm,@mtng_pnt,@bskt_exp_dttm)";

                        this.DBUtils(true).ExecuteSqlCommand(sSQL_BG_Mast_a, dbParamters);
                        dbParamters = new DBParameters();

                        sSQL_BG_Chld_a += "INSERT INTO wkg_bg_bskt_tckt_dtls (bskt_id, bskt_itm_id,bskt_itm_supp_ref,bskt_itm_sts,diff_cd,diff_id,tckt_sell_rate) VALUES ";
                        foreach (var l in reserveOutput.Result.BasketItem)
                        {
                            sSQL_BG_Chld_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + l.BasketItemId + "'," + "'" + l.BasketItemSuppRef + "'," + "'" + l.Status + "'," + "'" + l.SuppDiffCode + "'," + "'" + l.SuppDiffId + "'," + "'" + WKG.General.Extensions.LfRoundAmount(l.ItemPrice) + "'),";
                        }
                        sSQL_BG_Chld_a = sSQL_BG_Chld_a.Remove(sSQL_BG_Chld_a.Length - 1, 1);
                        this.DBUtils(true).ExecuteSqlCommand(sSQL_BG_Chld_a, dbParamters);
                    }
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.errordtls = ex.Message;
                logDets.Type = "Response";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.BigBusTourReserveAsync", log);
                }
            }
            return output;
        }


        /*Method to reserve Golden Tours tickets*/
        public async Task<GTReserveOutput> GTTourReserveAsync( SessionInfo sessionInfo, GTReserveInput input )
        {
            bool hasError = false;
            TourReserveInput tourReserveInput = new TourReserveInput();
            tourReserveInput.GTReserveInput = input;
            var output = new GTReserveOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);


                var tasks = new TourOutput<TourReserveOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling TourReserveAsync method in GTTourService of WKG.GT*/
                if (service is ITourService)
                    tasks = await (service as ITourService).TourReserveAsync(tourReserveInput);

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Errors = (tasks.Result?.GTReserveOutput.Errors != null ? tasks.Result?.GTReserveOutput.Errors : new List<GTReserveError>());
                output.Result = new GTReserveResult();
                GTReserveResult gtReserveResult = new GTReserveResult();
                var apiResponse = new GTReserveResponse();
                if (tasks.Status)
                {
                    string pullQuery = $"SELECT ISNULL(rsrv_expry_min,0) AS vntrt_rsrv_expry_min FROM wkg_supp_config WHERE supp_map_id = '{input.SuppMapId}';";
                    short minExpiry = await DBUtils(true).GetEntityDataAsync(pullQuery, null, r => r.GetValue<short>("vntrt_rsrv_expry_min"));
                    DateTime createdAt = DateTime.Parse(tasks.Result.GTReserveOutput.utcCreatedAt);
                    DateTime expiresAt = DateTime.Parse(tasks.Result.GTReserveOutput.utcExpiresAt);
                    TimeSpan difference = expiresAt.Subtract(createdAt);
                    int expiry = (int)difference.TotalMinutes;
                    double TotalPrice = 0;
                    gtReserveResult.ProductId = input.ProductId;
                    gtReserveResult.BasketId = tasks.Result.GTReserveOutput.uuid.ToString();
                    gtReserveResult.BasketSuppRef = tasks.Result.GTReserveOutput.supplierReference.ToString();
                    gtReserveResult.BasketStatus = tasks.Result.GTReserveOutput.status.ToString();
                    gtReserveResult.ExpiryMinutes = $"{expiry + minExpiry}";
                    List<GTReserveResultBasket> gtReserveResultBaskets = new List<GTReserveResultBasket>();
                    foreach (var k in tasks.Result.GTReserveOutput.unitItems)
                    {
                        GTReserveResultBasket gtReserveResultBasket = new GTReserveResultBasket();
                        gtReserveResultBasket.BasketItemId = k.uuid.ToString();
                        gtReserveResultBasket.BasketItemSuppRef = k.supplierReference.ToString();
                        gtReserveResultBasket.Status = k.status.ToString();
                        gtReserveResultBasket.ItemPrice = (k.pricing.retail / Math.Pow(10, k.pricing.currencyPrecision)).ToString();
                        gtReserveResultBasket.SuppDiffName = $"{k.unit.internalName.ToString()} ({k.unit?.restrictions?.minAge.ToString()}-{k.unit?.restrictions?.maxAge?.ToString()})";
                        gtReserveResultBasket.SuppDiffCode = k.unit.internalName.ToString();
                        gtReserveResultBasket.SuppDiffId = k.unitId.ToString();
                        gtReserveResultBaskets.Add(gtReserveResultBasket);
                        /*Calculating Total Price*/
                        TotalPrice = TotalPrice + (k.pricing.retail / Math.Pow(10, k.pricing.currencyPrecision));
                    }
                    gtReserveResult.BasketItem = gtReserveResultBaskets;
                    gtReserveResult.TotalPrice = WKG.General.Extensions.LfRoundAmount(TotalPrice.ToString());
                    apiResponse = tasks.Result.GTReserveOutput;
                    output.Result = gtReserveResult;
                }
                else
                {
                    hasError = true;
                }
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
                GTReserveOutput reserveOutput = output;
                var dbParamters = new DBParameters();
                /*Inserting GT Reserved Ticket details to Database*/
                if (reserveOutput.Result != null)
                {
                    if (reserveOutput.Result.BasketItem != null)
                    {
                        dbParamters.Add("@PickupId", WKG.General.Extensions.IsReqNull(input.PickupId));
                        dbParamters.Add("@PickupLocNam", WKG.General.Extensions.IsReqNull(input.PickupLocNam));
                        dbParamters.Add("@PickupLocAddr", WKG.General.Extensions.IsReqNull(input.PickupLocAddr));
                        dbParamters.Add("@PickupLat", WKG.General.Extensions.IsReqNull(input.PickupLat));
                        dbParamters.Add("@PickupLon", WKG.General.Extensions.IsReqNull(input.PickupLon));
                        dbParamters.Add("@supp_map_id", WKG.General.Extensions.IsReqNull(input.SuppMapId));
                        dbParamters.Add("@vntrt_optn_id", WKG.General.Extensions.IsReqNull(input.OptnId));
                        dbParamters.Add("@tckt_dt", WKG.General.Extensions.IsReqNull(input.TicketDt));
                        dbParamters.Add("@tckt_tm", WKG.General.Extensions.IsReqNull(input.TicketTm));

                        dbParamters.Add("@onln_cncl_ind", apiResponse.cancellable ? 1 : 0);
                        dbParamters.Add("@onln_cncl_hr_day", WKG.General.Extensions.IsReqNull(apiResponse.option.cancellationCutoffUnit));
                        dbParamters.Add("@onln_cncl_tm", WKG.General.Extensions.IsReqNull($"{(apiResponse.option.cancellationCutoffAmount == null ? "" : apiResponse.option.cancellationCutoffAmount)}"));
                        dbParamters.Add("@mtng_pnt", WKG.General.Extensions.IsReqNull(apiResponse.meetingPoint));
                        dbParamters.Add("@bskt_exp_dttm", WKG.General.Extensions.IsReqNull(apiResponse.utcExpiresAt));
                        string sSQL_BG_Mast_a = "";
                        string sSQL_BG_Chld_a = "";
                        sSQL_BG_Mast_a += "INSERT INTO wkg_bg_bskt_dtls (bskt_id, bskt_aval_id,bskt_supp_ref,bskt_sts,bskt_crtd_dttm,prod_id,bskt_amt,pckp_id,pckp_loc_nam,pckp_loc_addr,pckp_lat,pckp_lon,supp_map_id,vntrt_optn_id,tckt_dt,tckt_tm,onln_cncl_ind,onln_cncl_hr_day,onln_cncl_tm,mtng_pnt,bskt_exp_dttm) values ";
                        sSQL_BG_Mast_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + input.AvalablityId.ToString() + "'," + "'" + reserveOutput.Result.BasketSuppRef.ToString() + "'," + "'" + reserveOutput.Result.BasketStatus.ToString() + "'," + "GETDATE()," + "'" + input.ProductId.ToString() + "'," + "'" + WKG.General.Extensions.LfRoundAmount(reserveOutput.Result.TotalPrice) + "',@PickupId,@PickupLocNam,@PickupLocAddr,@PickupLat,@PickupLon,@supp_map_id,@vntrt_optn_id,@tckt_dt,@tckt_tm,@onln_cncl_ind,@onln_cncl_hr_day,@onln_cncl_tm,@mtng_pnt,@bskt_exp_dttm)";

                        this.DBUtils(true).ExecuteSqlCommand(sSQL_BG_Mast_a, dbParamters);
                        dbParamters = new DBParameters();

                        sSQL_BG_Chld_a += "INSERT INTO wkg_bg_bskt_tckt_dtls (bskt_id, bskt_itm_id,bskt_itm_supp_ref,bskt_itm_sts,diff_cd,diff_id,tckt_sell_rate) VALUES ";
                        foreach (var l in reserveOutput.Result.BasketItem)
                        {
                            sSQL_BG_Chld_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + l.BasketItemId + "'," + "'" + l.BasketItemSuppRef + "'," + "'" + l.Status + "'," + "'" + l.SuppDiffCode + "'," + "'" + l.SuppDiffId + "'," + "'" + WKG.General.Extensions.LfRoundAmount(l.ItemPrice) + "'),";
                        }
                        sSQL_BG_Chld_a = sSQL_BG_Chld_a.Remove(sSQL_BG_Chld_a.Length - 1, 1);
                        this.DBUtils(true).ExecuteSqlCommand(sSQL_BG_Chld_a, dbParamters);
                    }
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.errordtls = ex.Message;
                logDets.Type = "Response";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GTTourReserveAsync", log);
                }
            }
            return output;
        }


        /*Method to reserve Tooth Bus tickets*/
        public async Task<TBReserveOutput> TBTourReserveAsync( SessionInfo sessionInfo, TBReserveInput input )
        {
            bool hasError = false;
            TourReserveInput tourReserveInput = new TourReserveInput();
            tourReserveInput.TBReserveInput = input;
            var output = new TBReserveOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);


                var tasks = new TourOutput<TourReserveOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling TourReserveAsync method in TBsTourService of WKG.TB*/
                if (service is ITourService)
                    tasks = await (service as ITourService).TourReserveAsync(tourReserveInput);

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output.Errors = (tasks.Result?.TBReserveOutput.Errors != null ? tasks.Result?.TBReserveOutput.Errors : new List<TBReserveError>());
                output.Result = new TBReserveResult();
                TBReserveResult tbReserveResult = new TBReserveResult();
                var apiResponse = new TBReserveResponse();
                if (tasks.Status)
                {
                    string pullQuery = $"SELECT ISNULL(rsrv_expry_min,0) AS vntrt_rsrv_expry_min FROM wkg_supp_config WHERE supp_map_id = '{input.SuppMapId}';";
                    short minExpiry = await DBUtils(true).GetEntityDataAsync(pullQuery, null, r => r.GetValue<short>("vntrt_rsrv_expry_min"));
                    DateTime createdAt = DateTime.Parse(tasks.Result.TBReserveOutput.utcCreatedAt);
                    DateTime expiresAt = DateTime.Parse(tasks.Result.TBReserveOutput.utcExpiresAt);
                    TimeSpan difference = expiresAt.Subtract(createdAt);
                    int expiry = (int)difference.TotalMinutes;
                    double TotalPrice = 0;
                    tbReserveResult.ProductId = input.ProductId;
                    tbReserveResult.BasketId = tasks.Result.TBReserveOutput.uuid.ToString();
                    tbReserveResult.BasketSuppRef = tasks.Result.TBReserveOutput.supplierReference.ToString();
                    tbReserveResult.BasketStatus = tasks.Result.TBReserveOutput.status.ToString();
                    tbReserveResult.ExpiryMinutes = $"{expiry + minExpiry}";
                    List<TBReserveResultBasket> tbReserveResultBaskets = new List<TBReserveResultBasket>();
                    foreach (var k in tasks.Result.TBReserveOutput.unitItems)
                    {
                        TBReserveResultBasket tbReserveResultBasket = new TBReserveResultBasket();
                        tbReserveResultBasket.BasketItemId = k.uuid.ToString();
                        tbReserveResultBasket.BasketItemSuppRef = k.supplierReference.ToString();
                        tbReserveResultBasket.Status = k.status.ToString();
                        tbReserveResultBasket.ItemPrice = (k.pricing.retail / Math.Pow(10, k.pricing.currencyPrecision)).ToString();
                        tbReserveResultBasket.SuppDiffName = $"{k.unit.internalName.ToString()} ({k.unit?.restrictions?.minAge.ToString()}-{k.unit?.restrictions?.maxAge?.ToString()})";
                        tbReserveResultBasket.SuppDiffCode = k.unit.internalName.ToString();
                        tbReserveResultBasket.SuppDiffId = k.unitId.ToString();
                        tbReserveResultBaskets.Add(tbReserveResultBasket);
                        /*Calculating Total Price*/
                        TotalPrice = TotalPrice + (k.pricing.retail / Math.Pow(10, k.pricing.currencyPrecision));
                    }
                    tbReserveResult.BasketItem = tbReserveResultBaskets;
                    tbReserveResult.TotalPrice = WKG.General.Extensions.LfRoundAmount(TotalPrice.ToString());
                    apiResponse = tasks.Result.TBReserveOutput;
                    output.Result = tbReserveResult;
                }
                else
                {
                    hasError = true;
                }
                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);
                TBReserveOutput reserveOutput = output;
                var dbParamters = new DBParameters();
                /*Inserting TB Reserved Ticket details to Database*/
                if (reserveOutput.Result != null)
                {
                    if (reserveOutput.Result.BasketItem != null)
                    {
                        dbParamters.Add("@PickupId", WKG.General.Extensions.IsReqNull(input.PickupId));
                        dbParamters.Add("@PickupLocNam", WKG.General.Extensions.IsReqNull(input.PickupLocNam));
                        dbParamters.Add("@PickupLocAddr", WKG.General.Extensions.IsReqNull(input.PickupLocAddr));
                        dbParamters.Add("@PickupLat", WKG.General.Extensions.IsReqNull(input.PickupLat));
                        dbParamters.Add("@PickupLon", WKG.General.Extensions.IsReqNull(input.PickupLon));
                        dbParamters.Add("@supp_map_id", WKG.General.Extensions.IsReqNull(input.SuppMapId));
                        dbParamters.Add("@vntrt_optn_id", WKG.General.Extensions.IsReqNull(input.OptnId));
                        dbParamters.Add("@tckt_dt", WKG.General.Extensions.IsReqNull(input.TicketDt));
                        dbParamters.Add("@tckt_tm", WKG.General.Extensions.IsReqNull(input.TicketTm));

                        dbParamters.Add("@onln_cncl_ind", apiResponse.cancellable ? 1 : 0);
                        dbParamters.Add("@onln_cncl_hr_day", WKG.General.Extensions.IsReqNull(apiResponse.option.cancellationCutoffUnit));
                        dbParamters.Add("@onln_cncl_tm", WKG.General.Extensions.IsReqNull($"{(apiResponse.option.cancellationCutoffAmount == null ? "" : apiResponse.option.cancellationCutoffAmount)}"));
                        dbParamters.Add("@mtng_pnt", WKG.General.Extensions.IsReqNull(apiResponse.meetingPoint));
                        dbParamters.Add("@bskt_exp_dttm", WKG.General.Extensions.IsReqNull(apiResponse.utcExpiresAt));
                        string sSQL_BG_Mast_a = "";
                        string sSQL_BG_Chld_a = "";
                        sSQL_BG_Mast_a += "INSERT INTO wkg_bg_bskt_dtls (bskt_id, bskt_aval_id,bskt_supp_ref,bskt_sts,bskt_crtd_dttm,prod_id,bskt_amt,pckp_id,pckp_loc_nam,pckp_loc_addr,pckp_lat,pckp_lon,supp_map_id,vntrt_optn_id,tckt_dt,tckt_tm,onln_cncl_ind,onln_cncl_hr_day,onln_cncl_tm,mtng_pnt,bskt_exp_dttm) values ";
                        sSQL_BG_Mast_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + input.AvalablityId.ToString() + "'," + "'" + reserveOutput.Result.BasketSuppRef.ToString() + "'," + "'" + reserveOutput.Result.BasketStatus.ToString() + "'," + "GETDATE()," + "'" + input.ProductId.ToString() + "'," + "'" + WKG.General.Extensions.LfRoundAmount(reserveOutput.Result.TotalPrice) + "',@PickupId,@PickupLocNam,@PickupLocAddr,@PickupLat,@PickupLon,@supp_map_id,@vntrt_optn_id,@tckt_dt,@tckt_tm,@onln_cncl_ind,@onln_cncl_hr_day,@onln_cncl_tm,@mtng_pnt,@bskt_exp_dttm)";

                        this.DBUtils(true).ExecuteSqlCommand(sSQL_BG_Mast_a, dbParamters);
                        dbParamters = new DBParameters();

                        sSQL_BG_Chld_a += "INSERT INTO wkg_bg_bskt_tckt_dtls (bskt_id, bskt_itm_id,bskt_itm_supp_ref,bskt_itm_sts,diff_cd,diff_id,tckt_sell_rate) VALUES ";
                        foreach (var l in reserveOutput.Result.BasketItem)
                        {
                            sSQL_BG_Chld_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + l.BasketItemId + "'," + "'" + l.BasketItemSuppRef + "'," + "'" + l.Status + "'," + "'" + l.SuppDiffCode + "'," + "'" + l.SuppDiffId + "'," + "'" + WKG.General.Extensions.LfRoundAmount(l.ItemPrice) + "'),";
                        }
                        sSQL_BG_Chld_a = sSQL_BG_Chld_a.Remove(sSQL_BG_Chld_a.Length - 1, 1);
                        this.DBUtils(true).ExecuteSqlCommand(sSQL_BG_Chld_a, dbParamters);
                    }
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.errordtls = ex.Message;
                logDets.Type = "Response";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.TBTourReserveAsync", log);
                }
            }
            return output;
        }


        /*Method to book TUI or Big Bus tickets*/
        public async Task<List<SuppOutput>> TourBookAsync(SessionInfo sessionInfo, BookingInput input,string Sale_ref)
        {
            bool hasError = false;
            var output = new List<SuppOutput>();
            List<LogDets> log = new List<LogDets>();
            //string bkres = "Success";
            try
            {
                /*Getting supplier config details*/
                List<Config> providersAll = await GetConfigDetails(input.Poscd);
                List<Config> providers = new List<Config>();
                int k = 1;
                //var TUIDone = false;
                foreach (var i in input.CartDtls)
                {
                    Config lclcnfg = new Config();
                    foreach (var provider in providersAll)
                    {
                        if (provider.supp_map_id == SupplierMapId.TUI && i.SuppMapId == SupplierMapId.TUI)
                        {
                            if (provider != null && i.SuppMapId == SupplierMapId.TUI && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                            {
                                /*Checking for TUI Access token and if token expired, then setting it new*/
                                var tkn = await SetTUIAccessToken(sessionInfo, i.SuppMapId, input.Poscd);
                                provider.end_pnt_tkn = tkn.ToString();
                            }
                            /*calling Build TUI Booking request method*/
                            string res = await BuildTUIBookingReq(input, i, input.SSMId);
                            string res1 = await GetExtraInfoDetails(i.TourDtls.BasketId);

                            string res2 = await GetTUIExtrafieldexcldlstforBooking();
                            var local = provider.ToJsonText().ToJsonObject<Config>();
                            local.req_count = k;
                            local.json_txt = res;
                            if (res1 != "" && !res1.Contains("×"))
                            {
                                local.tui_extra_fld = res1;
                            }
                            if (res2 != "" && !res2.Contains("×"))
                            {
                                local.tui_extra_fld_excld = res2;
                            }
                            local.BasketId = i.TourDtls.BasketId;
                            local.OfflnCnclPlcy = i.TourDtls.OfflnCnclPlcy;
                            local.OfflnCnclRfnd = i.TourDtls.OfflnCnclRfnd;
                            local.OnlnCnclPlcy = i.TourDtls.OnlnCnclPlcy;
                            providers.Add(local);
                        }
                        else if (provider.supp_map_id == i.SuppMapId && SupplierMapId.ventrataTours.Contains(i.SuppMapId))
                        {
                            /*calling Build ventrata Booking request method since all bg,gt and tb share same structure*/
                            string res = BuildVentrataBookingReq(input, i, input.SSMId, Sale_ref);
                            var local = provider.DeepClone();
                            local.req_count = k;
                            local.json_txt = res;
                            local.BasketId = i.TourDtls.BasketId;
                            local.OfflnCnclPlcy = i.TourDtls.OfflnCnclPlcy;
                            local.OfflnCnclRfnd = i.TourDtls.OfflnCnclRfnd;
                            local.OnlnCnclPlcy = i.TourDtls.OnlnCnclPlcy;
                            providers.Add(local);
                        }
                    }
                    k = k + 1;
                }
                var tasks = new List<Task<TourOutput<List<SuppOutput>>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITourService>>()(provider);
                    if (service != null)
                    {
                        /*Calling TourBookAsync method in either TUITourService of WKG.TUI or BigBusTourService of WKG.BigBus based on supplier*/
                        tasks.Add(service.TourBookAsync(input, provider.req_count));
                    }
                }
                await Task.WhenAll(tasks);
                List<SuppOutput> items = new List<SuppOutput>();
                foreach (var task in tasks)
                {
                    if (task.Result != null && task.Result?.Result != null)
                    {
                        if (!task.Result.Status)
                            hasError = true;

                        log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                        List<SuppOutput> suppOutputs1 = new List<SuppOutput>();
                        suppOutputs1 = task.Result.Result;
                        items.AddRange(suppOutputs1);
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
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.TourBookAsync", log);
                }
            }
            return await Task.FromResult<List<SuppOutput>>(output);
        }


        /*Method to Get Voucher Details*/
        public async Task<CommonApiResult<List<VoucherDetails>>> GetVoucherDetailsAsync(SessionInfo sessionInfo, VoucherInput input)
        {
            bool hasError = false;
            var output = new CommonApiResult<List<VoucherDetails>>();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                var tasks = new TourOutput<List<VoucherDetails>>();
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                if (input.SuppMapId == "TUI")
                {
                    List<VoucherDetails> voucherDetailsList = new List<VoucherDetails>();
                    if (service is ITUIServiceOthers)
                    {
                        /*Calling GetVoucherDetailsAsync method in either TUITourService of WKG.TUI*/
                        tasks = await (service as ITUIServiceOthers).GetVoucherDetailsAsync(input);
                        log.AddRange(AddLog(tasks.Log, "", "").Result);

                        output.Status = tasks.Status;
                        if (tasks != null && !tasks.Status)
                            hasError = true;

                    }
                    foreach (var task in tasks.Result)
                    {
                        voucherDetailsList.Add(task);
                    }
                    if (tasks != null && !string.IsNullOrEmpty(tasks.OriginalApiResponse) && tasks.Result != null && tasks.Result.All(res=>res.bskt_Status != ""))
                    {
                        await UpdateTuiChanelDetails(input.OthSrvRqstNo,input.OthSrlNo, tasks.OriginalApiResponse, tasks.ApiRequest);
                    }
                    output.Result = voucherDetailsList;
                    /*Calling UpdateVoucherDetails method to update voucher details in database*/
                    var sucres = UpdateVoucherDetails(voucherDetailsList);
                }
                else
                {
                    /*Calling GetVoucherDetailsAsync method in either BigBusTourService, GTTourService ,TBTourService*/
                    if (service is IBigBusServiceOthers)
                        tasks = await (service as IBigBusServiceOthers).GetVoucherDetailsAsync(input);
                    else if (service is IGTServiceOthers)
                        tasks = await (service as IGTServiceOthers).GetVoucherDetailsAsync(input);
                    else if (service is ITBServiceOthers)
                        tasks = await (service as ITBServiceOthers).GetVoucherDetailsAsync(input);

                    output.Status = tasks.Status;
                    if (tasks != null && !tasks.Status)
                        hasError = true;

                    output.Result = tasks.Result;
                    log.AddRange(AddLog(tasks.Log, "", "").Result);

                    if (tasks != null && !string.IsNullOrEmpty(tasks.OriginalApiResponse))
                    {
                        await UpdateTuiChanelDetails(input.OthSrvRqstNo, input.OthSrlNo, tasks.OriginalApiResponse, tasks.ApiRequest);
                    }
                    if (output != null && output.Result?.Count > 0)
                    {
                        /*Calling UpdateVoucherDetails method to update voucher details in database*/
                        var sucres = UpdateVoucherDetails(output.Result, tasks.OriginalApiResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.errordtls = ex.Message;
                logDets.Type = "Response";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.OrderId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetVoucherDetailsAsync", log);
                }
            }
            return await Task.FromResult<CommonApiResult<List<VoucherDetails>>>(output);
        }


        /*Method to Get RefundPolicy Details*/
        public async Task<CommonApiResult<RefundOutput>> GetRefundPolicy(SessionInfo sessionInfo, CancelInput input, string supp_map_id)
        {
            bool hasError = false;
            var output = new CommonApiResult<RefundOutput>();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                List<Config> providersAll = await GetConfigDetails(input.Poscd);
                /*Calling GetTicketNo method to get the ticket details from database*/
                string Ticket = await GetTicketNo(input.OthSrvRqstNo, input.OthSrlNo, supp_map_id, "Refund");
                List<Config> providers = new List<Config>();
                Config lclcnfg = new Config();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "TUI" && supp_map_id == "TUI")
                    {
                        if (provider != null && supp_map_id == "TUI" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                        {
                            /*Checking for TUI Access token and if token expired, then setting it new*/
                            var tkn = await SetTUIAccessToken(sessionInfo, supp_map_id, input.Poscd);
                            provider.end_pnt_tkn = tkn.ToString();
                        }
                        /*calling Build cancel request method*/
                        string creq = await BuildcancelReg();
                        provider.BasketId = Ticket;
                        provider.json_txt = creq;
                        providers.Add(provider);
                    }
                    else if (provider.supp_map_id == "BG" && supp_map_id == "BG")
                    {
                        provider.BasketId = Ticket;
                        providers.Add(provider);
                    }
                }
                var tasks = new List<Task<TourOutput<RefundOutput>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITourService>>()(provider);
                    if (service != null)
                    {
                        tasks.Add(service.GetRefundPolicy(input));
                    }
                }
                await Task.WhenAll(tasks);
                RefundOutput suppOutputs1 = new RefundOutput();
                foreach (var task in tasks)
                {
                    if (task.Result != null && !task.Result.Status)
                        hasError = true;

                    output.Status = task.Result.Status;
                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                    if (task.Result != null && task.Result?.Result != null)
                    {
                        suppOutputs1 = task.Result.Result;
                    }
                }
                output.Result = suppOutputs1;
            }
            catch(Exception ex)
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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetRefundPolicy", log);
                }
            }
            return await Task.FromResult<CommonApiResult<RefundOutput>>(output);
        }


        /*Method to Get TUI Cancellation Policy Details*/
        public async Task<TUICancellationPolicyOutput> TUICancellationPolicy(SessionInfo sessionInfo, TUICancellationPolicyInput input)
        {
            bool hasError = false;
            var output = new TUICancellationPolicyOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                List<Config> providersAll = await GetConfigDetails(input.SuppMapId, input.Poscd);
                LogDets logDets = new LogDets();
                LogDets logDets1 = new LogDets();
                logDets.errordtls = "";
                logDets1.errordtls = ""; List<Config> providers = new List<Config>();
                Config lclcnfg = new Config();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "TUI" && input.SuppMapId == "TUI")
                    {
                        if (provider != null && input.SuppMapId == "TUI" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                        {
                            /*Checking for TUI Access token and if token expired, then setting it new*/
                            var tkn = await SetTUIAccessToken(sessionInfo, input.SuppMapId, input.Poscd);
                            provider.end_pnt_tkn = tkn.ToString();
                        }
                        providers.Add(provider);
                    }
                }
                var tasks = new List<Task<TourOutput<TUICancellationPolicyOutput>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITUIServiceOthers>>()(provider);
                    if (service != null)
                    {
                        /*Calling TUICancellationPolicy method in either TUITourService of WKG.TUI*/
                        tasks.Add(service.TUICancellationPolicy(input));
                    }
                }
                await Task.WhenAll(tasks);
                TUICancellationPolicyOutput cancellationPolicy = new TUICancellationPolicyOutput();
                foreach (var task in tasks)
                {
                    if (task.Result != null && !task.Result.Status)
                        hasError = true;

                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                    if (task.Result != null && task.Result?.Result != null)
                    {
                        cancellationPolicy = task.Result.Result;
                    }
                }
                output = cancellationPolicy;

                logDets1.Log_res = JsonConvert.SerializeObject(output);
                logDets1.errordtls = "";
                logDets1.Type = "Response";
                logDets1.Logdt = DateTime.Now;
                log.Add(logDets1);
                logDets.Log_res = JsonConvert.SerializeObject(input);
                logDets.Type = "Request";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);

            }
            catch(Exception ex)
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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMCartService.TUICancellationPolicy", log);
                }
            }
            return await Task.FromResult<TUICancellationPolicyOutput>(output);
        }


        /*Method to Get TUI Customer and Participant info schema Details*/
        public async Task<ExtraParticipantInfoOutput> TUIExtraParticipantInfo(SessionInfo sessionInfo, ExtraParticipantInfoInput input)
        {
            bool hasError = false;
            var output = new ExtraParticipantInfoOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                List<Config> providersAll = await GetConfigDetails(input.SuppMapId, input.Poscd);
                string Ticket = await GetBasketDetails(input.BasketId);
                string tui_extra_fld_excld_lst= await GetTUIExtrafieldexcldlst();
                LogDets logDets = new LogDets();
                LogDets logDets1 = new LogDets();
                logDets.errordtls = "";
                logDets1.errordtls = ""; List<Config> providers = new List<Config>();
                Config lclcnfg = new Config();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "TUI" && input.SuppMapId == "TUI")
                    {
                        if (provider != null && input.SuppMapId == "TUI" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                        {
                            /*Checking for TUI Access token and if token expired, then setting it new*/
                            var tkn = await SetTUIAccessToken(sessionInfo, input.SuppMapId, input.Poscd);
                            provider.end_pnt_tkn = tkn.ToString();
                        }
                        if (tui_extra_fld_excld_lst != null)
                        {
                            provider.tui_extra_fld_excld_lst = JsonConvert.DeserializeObject<List<string>>(tui_extra_fld_excld_lst);
                        }
                        provider.BasketId = Ticket;
                        providers.Add(provider);
                    }
                }
                var tasks = new List<Task<TourOutput<ExtraParticipantInfo>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITUIServiceOthers>>()(provider);
                    if (service != null)
                    {
                        /*Calling TUICancellationPolicy method in either TUITourService of WKG.TUI*/
                        tasks.Add(service.TUIExtraParticipantInfo(input));
                    }
                }
                await Task.WhenAll(tasks);
                List<BsktInfo> bsktInfos=new List<BsktInfo>();
                ExtraParticipantInfoOutput extraParticipantInfoOutput = new ExtraParticipantInfoOutput();
                foreach (var task in tasks)
                {
                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                    if (task.Result != null && task.Result?.Result != null)
                    {
                        extraParticipantInfoOutput = task.Result.Result.ExtraParticipantInfoOutput;
                        if (task.Result.Result.BsktInfo != null)
                        {
                            bsktInfos=task.Result.Result.BsktInfo.ToList();

                        }
                    }

                    if (task.Result != null && !task.Result.Status)
                        hasError = true;
                }
                output = extraParticipantInfoOutput;
                string Res = await InsertExtraInfoDetails(bsktInfos);

                logDets1.Log_res = JsonConvert.SerializeObject(output);
                logDets1.errordtls = "";
                logDets1.Type = "Response";
                logDets1.Logdt = DateTime.Now;
                log.Add(logDets1);
                logDets.Log_res = JsonConvert.SerializeObject(input);
                logDets.Type = "Request";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);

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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.TUIExtraParticipantInfo", log);
                }
            }
            return await Task.FromResult<ExtraParticipantInfoOutput>(output);

        }


        /*Method to Cancel Tour tickets*/
        public async Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id)
        {
            bool hasError = false;
            var output = new SupplierCancelOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                List<Config> providersAll = await GetConfigDetails(input.Poscd);
                /*Calling GetTicketNo method to get the ticket details from database*/
                string Ticket = await GetTicketNo(input.OthSrvRqstNo, input.OthSrlNo, supp_map_id, "Cancel");
                List<Config> providers = new List<Config>();
                Config lclcnfg = new Config();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "TUI" && supp_map_id == "TUI")
                    {
                        if (provider != null && supp_map_id == "TUI" && (provider.end_pnt_tkn == "" || provider.end_pnt_tkn == null))
                        {
                            /*Checking for TUI Access token and if token expired, then setting it new*/
                            var tkn = await SetTUIAccessToken(sessionInfo, supp_map_id, input.Poscd);
                            provider.end_pnt_tkn = tkn.ToString();
                        }
                        /*calling Build Cancel Booking request method*/
                        string creq = await BuildcancelReg();
                        provider.BasketId = Ticket;
                        provider.json_txt = creq;
                        providers.Add(provider);
                    }
                    else if (provider.supp_map_id == supp_map_id && SupplierMapId.ventrataTours.Contains(supp_map_id))
                    {
                        provider.BasketId = Ticket;
                        providers.Add(provider);
                    }
                }
                var tasks = new List<Task<TourOutput<SupplierCancelOutput>>>();
                foreach (var provider in providers)
                {
                    var service = this.GetService<Func<Config, ITourService>>()(provider);
                    if (service != null)
                    {
                        /*Calling CancelCartAsync method in either TUITourService of WKG.TUI or BigBusTourService of WKG.BigBus based on supplier*/
                        tasks.Add(service.CancelCartAsync(input));
                    }
                }
                await Task.WhenAll(tasks);
                SupplierCancelOutput suppOutputs1 = new SupplierCancelOutput();
                foreach (var task in tasks)
                {
                    if (task.Result != null && !task.Result.Status)
                        hasError = true;

                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                    if (task.Result != null && task.Result?.Result != null)
                    {
                        suppOutputs1 = task.Result.Result;
                    }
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
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.CancelCartAsync", log);
                }
            }
            return await Task.FromResult<SupplierCancelOutput>(output);
        }
        /*Method to get Golden Tour availability details*/
        public async Task<GTAvailabilityOutput> GetGTAvailabilityAsync(SessionInfo sessionInfo, GTAvailabilityInput input)
        {
            bool hasError = false;
            TourAvailabilityInput tourAvailabilityInput = new TourAvailabilityInput();
            tourAvailabilityInput.GTAvailabilityInput = input;
            var output = new GTAvailabilityOutput();
            List<LogDets> logList = new List<LogDets>();
            {
                try
                {
                    /*Getting supplier config details*/
                    var supplier = await GetConfigDetails(input.SuppMapId, input.Poscd);
                    var task = new TourOutput<TourAvailabilityOutput>();
                    var service = this.GetService<Func<Config, ITourService>>()(supplier[0]);
                    if (service is ITourService)
                        task = await (service as ITourService).GetAvailabilityAsync(tourAvailabilityInput);
                    
                    if(task !=null && !task.Status)
                        hasError = true;

                    bool? dd = task?.Status;
                    int? mm = task?.Log.Count;
                    output = task.Result?.GTAvailabilityOutput;

                    logList.AddRange(AddLog(task?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

                }
                catch (Exception ex)
                {
                    hasError = true;
                    LogDets logDets = new LogDets();
                    logDets.Log_res = "";
                    logDets.Type = "Response";
                    logDets.errordtls = ex.Message;
                    logDets.Logdt = DateTime.Now;
                    logList.Add(logDets);
                    this.Logger.LogError(ex, $"session Info: {sessionInfo.ToJsonText()},Input : {input.ToJsonText()}");
                }
                finally
                {
                    if (enableDbLog == "Y" || hasError)
                    {
                        var tourser = this.GetService<ISSMLogService>();
                        await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetGTAvailabilityAsync", logList);
                    }
                }
                return await Task.FromResult<GTAvailabilityOutput>(output);
            }
        }

        /* Method to Get Golden Tours Availability Dates */
        public async Task<GTAvailabilityDatesOutput> GTAvailabilityDatesAsync(SessionInfo sessionInfo, GTAvailabilityDatesInput input)
        {
            bool hasError = false;
            var output = new GTAvailabilityDatesOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var provider = await GetConfigDetails(input.SuppMapId, input.Poscd);
                var task = new TourOutput<GTAvailabilityDatesOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(provider[0]);

                /* Calling  GTTourAvailabilityDates method in GTTourService*/
                if (service is IGTServiceOthers)
                    task = await (service as IGTServiceOthers).GTTourAvailabilityDates(input);

                if (task != null && !task.Status)
                    hasError = true;

                bool? dd = task?.Status;
                int? mm = task?.Log.Count;
                output = task?.Result;

                log.AddRange(AddLog(task?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourService = this.GetService<ISSMLogService>();
                    await tourService.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetGTAvailabilityDatesAsync", log);
                }
            }
            return await Task.FromResult<GTAvailabilityDatesOutput>(output);


        }

        /*Method to get Tooth bus availability details*/
        public async Task<TBAvailabilityOutput> GetTBAvailabilityAsync(SessionInfo sessionInfo, TBAvailabilityInput input)
        {
            bool hasError = false;
            TourAvailabilityInput tourAvailabilityInput = new TourAvailabilityInput();
            tourAvailabilityInput.TBAvailabilityInput = input;
            var output = new TBAvailabilityOutput();
            List<LogDets> logList = new List<LogDets>();
            {
                try
                {
                    /*Getting supplier config details*/
                    var supplier = await GetConfigDetails(input.SuppMapId, input.Poscd);
                    var task = new TourOutput<TourAvailabilityOutput>();
                    var service = this.GetService<Func<Config, ITourService>>()(supplier[0]);
                    if (service is ITourService)
                        task = await (service as ITourService).GetAvailabilityAsync(tourAvailabilityInput);

                    if (task != null && !task.Status)
                        hasError = true;

                    bool? dd = task?.Status;
                    int? mm = task?.Log.Count;
                    output = task.Result?.TBAvailabilityOutput;

                    logList.AddRange(AddLog(task?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

                }
                catch (Exception ex)
                {
                    hasError = true;
                    LogDets logDets = new LogDets();
                    logDets.Log_res = "";
                    logDets.Type = "Response";
                    logDets.errordtls = ex.Message;
                    logDets.Logdt = DateTime.Now;
                    logList.Add(logDets);
                    this.Logger.LogError(ex, $"session Info: {sessionInfo.ToJsonText()},Input : {input.ToJsonText()}");
                }
                finally
                {
                    if (enableDbLog == "Y" || hasError)
                    {
                        var tourser = this.GetService<ISSMLogService>();
                        await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetTBAvailabilityAsync", logList);
                    }
                }
                return await Task.FromResult<TBAvailabilityOutput>(output);
            }
        }
        public async Task<TBAvailabilityDatesOutput> TBAvailabilityDatesAsync(SessionInfo sessionInfo, TBAvailabilityDatesInput input)
        {
            bool hasError = false;
            var output = new TBAvailabilityDatesOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var provider = await GetConfigDetails(input.SuppMapId, input.Poscd);
                var task = new TourOutput<TBAvailabilityDatesOutput>();
                var service = this.GetService<Func<Config, ITourService>>()(provider[0]);

                /* Calling  TBTourAvailabilityDates method in TBTourService*/
                if (service is ITBServiceOthers)
                    task = await(service as ITBServiceOthers).TBTourAvailabilityDates(input);

                if (task != null && !task.Status)
                    hasError = true;

                bool? dd = task?.Status;
                int? mm = task?.Log.Count;
                output = task?.Result;

                log.AddRange(AddLog(task?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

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
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourService = this.GetService<ISSMLogService>();
                    await tourService.AddLogDetails(input.SSMId, input.Poscd, "SSMTourService.GetTBAvailabilityDatesAsync", log);
                }
            }
            return await Task.FromResult<TBAvailabilityDatesOutput>(output);

        }


        /*Method to Set TUI Access Token*/
        public async Task<string> SetTUIAccessToken(SessionInfo sessionInfo, string SuppMapId, string Poscd)
        {
            var output = "";
            try
            {
                var providers = await GetConfigDetails(SuppMapId, Poscd);

                var tasks = "";
                var service = this.GetService<Func<Config, ITourService>>()(providers[0]);

                /*Calling SetTUIAccessToken method in TUITourService of WKG.TUI*/
                if (service is ITUIServiceOthers)
                    tasks = await (service as ITUIServiceOthers).SetTUIAccessToken(SuppMapId, Poscd);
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
        public async Task<List<Config>> GetConfigDetails(string SuppMapId, string Poscd)
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@supp_map_id", $"{SuppMapId}");
            dbParamters.Add("@pos_cd", $"{Poscd}");

            string query = $"SELECT *,CASE WHEN @supp_map_id='TUI' THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts" +
                $" INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt' FROM wkg_supp_pos_config pos" +
                $" INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id" +
                $" WHERE pos.pos_cd=@pos_cd AND pos.supp_map_id=@supp_map_id) a " +
                $" ON pnts.end_pnt_nam=a.end_pnt";
            var providers = await this.DBUtils(true).GetEntityDataListAsync<Config>(query, dbParamters, r =>
            {
                return new Config
                {
                    supp_map_id = SuppMapId,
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
                };
            });
            return providers;
        }


        /*Method to Get Supplier config Details*/
        public async Task<List<Config>> GetConfigDetails(string Poscd)
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@pos_cd", $"{Poscd}");

            string query = $"SELECT *,CASE WHEN supp_map_id IN ('UB','TUI') THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts" +
                $" INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt',supp.supp_map_id FROM wkg_supp_pos_config pos" +
                $" INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id" +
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
                    tkn_url = r.GetValue<string>("tkn_url"),
                };
            });
            return providers;
        }

        #region Insert Update details to database

        /*Method to update voucher details in database*/
        public string UpdateVoucherDetails(List<VoucherDetails> voucherDetailsList, string respone = null)
        {
            try
            {
                var dbParamters = new DBParameters();
                string query = "";
                int j = 0;

                bool cmn_tckt_url = false;
                if (!string.IsNullOrEmpty(respone))
                {
                    BigBusReserveResponse apiReserveResponse = JsonConvert.DeserializeObject<BigBusReserveResponse>(respone);
                    var pdfOption = apiReserveResponse?.unitItems?
                                    .FirstOrDefault()?.ticket?.deliveryOptions?
                                    .FirstOrDefault(i => i.deliveryFormat == "PDF_URL");

                    if (string.IsNullOrEmpty(pdfOption?.deliveryValue))
                        cmn_tckt_url = true;
                }

                foreach (var item in voucherDetailsList)
                {
                    if (item.SuppMapId == "TUI")
                    {
                        while (j < 1)
                        {
                            query += "Update rps_oth_srv_sales_tui_dtls set cnfm_bskt_status='" + item.bskt_Status + "' where cnfm_bskt_uuid='" + item.order_id + "'";
                            j++;
                        }
                        if (item.SuppMapId == "TUI")
                        {
                            query += "Update rps_oth_srv_sales_tui_tckt_dtls set tckt_url='" + item.voucher + "',cnfm_status='" + item.Status + "' where cnfm_itm_uuid='" + item.uuid + "';";
                        }

                    }
                    if (SupplierMapId.ventrataTours.Contains(item.SuppMapId))
                    {
                        while (j < 1)
                        {
                            query += "Update rps_oth_srv_sales_bg_dtls set cmn_tckt_url = " + (cmn_tckt_url ? 1 : 0) + ",bskt_sts='" + item.bskt_Status + "' where bskt_id='" + item.order_id + "'";
                            j++;
                        }
                        if (SupplierMapId.ventrataTours.Contains(item.SuppMapId))
                        {
                            query += "Update rps_oth_srv_sales_bg_tckt_dtls set tckt_url='" + item.voucher + "',bskt_itm_sts='" + item.Status + "' where bskt_itm_supp_ref='" + item.ticket + "';";
                        }

                    }
                }
                this.DBUtils(true).ExecuteSqlCommand(query, dbParamters);
                return "Success";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /*Method to Insert Extra info details in database*/
        public async Task<string> InsertExtraInfoDetails(List<BsktInfo> bsktInfos)
        {
            try
            {
                if (bsktInfos.Count > 0)
                {
                    var dbParamters = new DBParameters();
                    string query = $" Insert into wkg_tui_bskt_extra_info(bskt_id,bskt_itm_id,extra_info) values";
                    foreach (var item in bsktInfos)
                    {

                        query += "('" + item.BasketId.ToString() + "'," + "dbo.rps_fn_Req_Null('" + item.BasketItemId.ToString() + "')," + "'" + WKG.General.Extensions.FormatUserInput(item.Response.ToString()) + "'),";
                    }
                    query = query.Remove(query.Length - 1, 1);
                    this.DBUtils(true).ExecuteSqlCommand(query, dbParamters);

                }
                return await Task.FromResult<string>("Success");

            }
            catch (Exception ex)
            {
                return await Task.FromResult<string>("Fail");
            }
        }

        #endregion

        #endregion

        #region Private Methods

        /*Method to build TUI Booking request*/
        private async Task<string> BuildTUIBookingReq(BookingInput input, CartDtls i, string ssmid)
        {
            TUIBook tUI = new TUIBook();
            tUI.cart_uuid = i.TourDtls.BasketId;
            tUI.email_notification = "NONE";
            string jsontext = JsonConvert.SerializeObject(tUI);
            return await Task.FromResult<string>(jsontext);
        }


        /*Method to build Ventrata Booking request*/
        private string BuildVentrataBookingReq(BookingInput input, CartDtls i, string ssmid,string Sale_ref)
        {
            VentrataBookingRequest bGBookingRequest = new VentrataBookingRequest
            {
                resellerReference = Sale_ref,
                contact = new VentrataBookingRequestContact
                {
                    fullName = $"{input.GstFname} {input.GstLname}",
                    firstName = input.GstFname,
                    lastName = input.GstLname,
                    emailAddress = input.GstEmail,
                    phoneNumber = string.IsNullOrEmpty(input.GstMobile) ? string.Empty : $"{input.GstDialcd} {input.GstMobile}",
                    locales = new List<string>(),
                    country = input.GstCntrycd,
                    postalCode = string.Empty,
                    notes = string.Empty,
                }
            };
            //bGBookingRequest.fullName = input.GstFname + " " + input.GstLname;
            //bGBookingRequest.resellerReference = Sale_ref;
            //bGBookingRequest.contact = (input.GstMobile==null || input.GstMobile=="" )?"": input.GstDialcd + "||" + input.GstMobile;
            //bGBookingRequest.emailAddress = input.GstEmail;
            //bGBookingRequest.phoneNumber = (input.GstMobile == null || input.GstMobile == "") ? "" : input.GstDialcd + "||" + input.GstMobile;
            //bGBookingRequest.locales = "";
            //bGBookingRequest.country = input.GstCntrycd;
            return JsonConvert.SerializeObject(bGBookingRequest);
        }


        /*Method to Get Basket Details from database*/
        private async Task<string> GetBasketDetails(string BasketId)
        {
            try
            {
                string jsontext = "";
                var dbParamters = new DBParameters();
                List<BasketDetails> basketDetails = new List<BasketDetails>();
                dbParamters.Add("@BasketId", $"{BasketId}");
                string query = "";
                query = $"SELECT bskt_id,bskt_itm_id FROM wkg_tui_bskt_tckt_dtls WHERE " +
                $"bskt_id=@BasketId;";
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    for (int k = 0; k < dsc.Tables[0].Rows.Count; k++)
                    {
                        BasketDetails basket = new BasketDetails();
                        basket.BasketId = dsc.Tables[0].Rows[k]["bskt_id"].ToString();
                        basket.BasketItemId = dsc.Tables[0].Rows[k]["bskt_itm_id"].ToString();
                        basketDetails.Add(basket);
                    }

                    jsontext = JsonConvert.SerializeObject(basketDetails);
                }
                return await Task.FromResult<string>(jsontext);
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


        /*Method to Get extra info Details from database*/
        private async Task<string> GetExtraInfoDetails(string BasketId)
        {
            try
            {
                string jsontext = "";
                var dbParamters = new DBParameters();
                List<BasketDetails> basketDetails = new List<BasketDetails>();
                dbParamters.Add("@BasketId", $"{BasketId}");
                string query = "";
                query = $"SELECT extra_info FROM wkg_tui_bskt_extra_info WHERE " +
                $"bskt_id=@BasketId and bskt_itm_id is null;";
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    for (int k = 0; k < dsc.Tables[0].Rows.Count; k++)
                    {
                        jsontext = dsc.Tables[0].Rows[k]["extra_info"].ToString();
                    }
                }
                return await Task.FromResult<string>(jsontext);
            }
            catch (Exception ex)
            {
                return "×" + ex.Message.ToString();
            }
        }


        /*Method to Get excluded field Details from database*/
        private async Task<string> GetTUIExtrafieldexcldlst()
        {
            try
            {
                string jsontext = "";
                var dbParamters = new DBParameters();
                List<string> details = new List<string>();
                string query = "";
                query = $"select excld_id from wkg_tui_extra_fld_excld_lst";
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    for (int k = 0; k < dsc.Tables[0].Rows.Count; k++)
                    {
                        details.Add(dsc.Tables[0].Rows[k]["excld_id"].ToString());
                    }

                    jsontext = JsonConvert.SerializeObject(details);
                }
                return await Task.FromResult<string>(jsontext);
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        private async Task<string> GetTUIExtrafieldexcldlstforBooking()
        {
            try
            {
                string jsontext = "";
                var dbParamters = new DBParameters();
                List<ExtraFieldExcldLst> details = new List<ExtraFieldExcldLst>();
                string query = "";
                query = $"select excld_id,excld_dflt_cd from wkg_tui_extra_fld_excld_lst";
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    for (int k = 0; k < dsc.Tables[0].Rows.Count; k++)
                    {
                        ExtraFieldExcldLst fieldExcldLst=new ExtraFieldExcldLst();
                        fieldExcldLst.excld_id = dsc.Tables[0].Rows[k]["excld_id"].ToString();
                        fieldExcldLst.excld_dflt_cd = dsc.Tables[0].Rows[k]["excld_dflt_cd"].ToString();
                        details.Add(fieldExcldLst);
                    }

                    jsontext = JsonConvert.SerializeObject(details);
                }
                return await Task.FromResult<string>(jsontext);
            }
            catch (Exception ex)
            {
                return "×" + ex.Message.ToString();
            }
        }

        /*Method to Get Ticket Details from database*/
        private async Task<string> GetTicketNo(string OthSrvRqstNo, string OthSrlNo, string supp_map_id,string Type)
        {
            try
            {
                string TicketNo = "";
                var dbParamters = new DBParameters();
                List<TUITicketDetails> tUITicketDetails1 = new List<TUITicketDetails>();
                List<RefundTicketDetails> RefundTicketDetailslst = new List<RefundTicketDetails>();
                dbParamters.Add("@Oth_srv_rqst_num", $"{OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{OthSrlNo}");
                string query = "";
                if (SupplierMapId.ventrataTours.Contains(supp_map_id))
                {
                    query = $"SELECT bskt_id FROM rps_oth_srv_sales_bg_dtls where Oth_srv_rqst_num=@Oth_srv_rqst_num and oth_srl_num=@oth_srl_num;";
                }
                else if (supp_map_id == "TUI")
                {
                    query = $"SELECT TUI.cnfm_bskt_uuid,tck.cnfm_itm_uuid,tckt_qty,diff_code,tck.tckt_sale_amt FROM rps_oth_srv_sales_tui_dtls TUI INNER JOIN rps_oth_srv_sales_tui_tckt_dtls tck " +
                        $"on TUI.Oth_srv_rqst_num = tck.Oth_srv_rqst_num where TUI.Oth_srv_rqst_num=@Oth_srv_rqst_num and TUI.oth_srl_num=@oth_srl_num and ISNULL(tui_cncl_status,'')<>'C';";

                }
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    if (SupplierMapId.ventrataTours.Contains(supp_map_id))
                    {
                        if (Type == "Cancel")
                        {
                            TicketNo = dsc.Tables[0].Rows[0]["bskt_id"].ToString();
                        }
                    }
                    else if (supp_map_id == "TUI")
                    {
                        for (int k = 0; k < dsc.Tables[0].Rows.Count; k++)
                        {
                            if (Type == "Cancel")
                            {
                                TUITicketDetails tUITicketDetails = new TUITicketDetails();
                                tUITicketDetails.cnfm_bskt_uuid = dsc.Tables[0].Rows[k]["cnfm_bskt_uuid"].ToString();
                                tUITicketDetails.cnfm_itm_uuid = dsc.Tables[0].Rows[k]["cnfm_itm_uuid"].ToString();
                                tUITicketDetails.tckt_qty = dsc.Tables[0].Rows[k]["tckt_qty"].ToString();
                                tUITicketDetails.diff_code = dsc.Tables[0].Rows[k]["diff_code"].ToString();
                                tUITicketDetails1.Add(tUITicketDetails);
                            }
                            else
                            {
                                RefundTicketDetails tUITicketDetails = new RefundTicketDetails();
                                tUITicketDetails.cnfm_bskt_uuid = dsc.Tables[0].Rows[k]["cnfm_bskt_uuid"].ToString();
                                tUITicketDetails.cnfm_itm_uuid = dsc.Tables[0].Rows[k]["cnfm_itm_uuid"].ToString();
                                tUITicketDetails.tckt_qty = dsc.Tables[0].Rows[k]["tckt_qty"].ToString();
                                tUITicketDetails.diff_code = dsc.Tables[0].Rows[k]["diff_code"].ToString();
                                tUITicketDetails.Amount = dsc.Tables[0].Rows[k]["tckt_sale_amt"].ToString();
                                RefundTicketDetailslst.Add(tUITicketDetails);

                            }
                        }
                        string jsontext = "";
                        if (Type == "Cancel")
                        {
                            jsontext = JsonConvert.SerializeObject(tUITicketDetails1);
                        }
                        else
                        {
                            jsontext = JsonConvert.SerializeObject(RefundTicketDetailslst);
                        }
                        return await Task.FromResult<string>(jsontext);

                    }
                }
                return TicketNo;
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


        /*Method to build Cancel request*/
        private async Task<string> BuildcancelReg()
        {
            try
            {
                //string TicketNo = "";
                var dbParamters = new DBParameters();
                List<TUITicketDetails> tUITicketDetails1 = new List<TUITicketDetails>();
                string query = "SELECT cncl_rsn FROM wkg_tui_cncl_rsn_mast where dflt_cncl_rsn=1";

                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                TUIcancellation cancellation = new TUIcancellation();
                if (dsc.Tables.Count > 0)
                {
                    cancellation.cancellation_reason = dsc.Tables[0].Rows[0]["cncl_rsn"].ToString();
                }

                string jsontext = JsonConvert.SerializeObject(cancellation);
                return await Task.FromResult<string>(jsontext);
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


        private async Task<List<LogDets>> AddLog(List<ApiLogItem> apiLogItems,string input , string output)
        {
            List<LogDets> logDets2 = new List<LogDets>();
            foreach (var item in apiLogItems)
            {
                if(item.Request !=null)
                {
                    LogDets logDets = new LogDets();
                    logDets.Log_res = item.Request.RequestStr != null ? item.Request.RequestStr :"";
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

                //if (item.Request != null && item.Response != null)
                //{
                //    LogDets logDets = new LogDets();
                //    logDets.Log_res = item.Request == null ? item.Response.ResponseStr : item.Request.RequestStr;
                //    logDets.Type = item.Request == null ? "APIResponse" : "APIRequest";
                //    logDets.errordtls = "";
                //    logDets.Logdt = item.Request == null ? item.Response.Logdt : item.Request.Logdt;
                //    logDets2.Add(logDets);

                //    LogDets logDets1 = new LogDets();
                //    logDets1.Log_res = item.Response == null ? item.Request.RequestStr : item.Response.ResponseStr;
                //    logDets1.Type = item.Response == null ? "APIRequest" : "APIResponse";
                //    logDets1.errordtls = "";
                //    logDets1.Logdt = item.Response == null ? item.Request.Logdt : item.Response.Logdt;
                //    logDets2.Add(logDets1);
                //}
                //else
                //{
                //    LogDets logDets = new LogDets();
                //    logDets.Log_res = item.Request == null ? item.Response.ResponseStr : item.Request.RequestStr;
                //    logDets.errordtls = "";
                //    logDets.Type = item.Request == null ? "APIResponse" : "APIRequest";
                //    logDets.Logdt = item.Request == null ? item.Response.Logdt : item.Request.Logdt;
                //    logDets2.Add(logDets);
                //}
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
                logDets1 .Logdt = DateTime.Now;
                logDets2.Add(logDets1);
            }
            return logDets2;
        }


        /*Method to Get cutoff time from database*/
        private async Task<string> Getcutofftime(string ProductId)
        {
            string Days = "0";
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@ProductId", $"{ProductId}");
                string query = $"SELECT cutoff_time FROM wkg_tui_prod_dtl WHERE tui_prod_id=@ProductId;";

                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    if(dsc.Tables[0].Rows.Count > 0)
                    {
                        Days = WKG.General.Extensions.GetDays(dsc.Tables[0].Rows[0]["cutoff_time"].ToString()) == "" ? "0" : WKG.General.Extensions.GetDays(dsc.Tables[0].Rows[0]["cutoff_time"].ToString());
                    }
                }
                return Days;
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        private async Task UpdateTuiChanelDetails(string OthSrvReq, string OthSrl, string response, string apiRequest )
        {
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@apiRequest", apiRequest);
                dbParamters.Add("@response", response);
                dbParamters.Add("@OthSrvRqstNo", OthSrvReq);
                dbParamters.Add("@OthSrl", OthSrl);
                string query = "update rps_oth_srv_sales_chnl_dtls set tckt_rtry_req=@apiRequest,mdfy_xml=@response where Oth_srv_rqst_num=@OthSrvRqstNo And oth_srl_num=@OthSrl;";
                using (var dbService = GetDBService(true))
                {
                    using (var dbTran = dbService.BeginTransaction())
                    {
                        try
                        {
                            await dbService.ExecuteSqlCommandAsync(query, dbParamters);

                            dbTran.Commit();
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                dbTran.Rollback();
                            }
                            catch (Exception ex1)
                            {
                                Logger.LogError(ex1, $"Method: {nameof(UpdateTuiChanelDetails)}");
                            }
                            Logger.LogError(ex, $"Method: {nameof(UpdateTuiChanelDetails)}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message, $"Method: {nameof(this.UpdateTuiChanelDetails)}");
            }
        }



    #endregion
    }
}