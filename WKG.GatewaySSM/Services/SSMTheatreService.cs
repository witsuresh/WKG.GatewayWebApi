using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKG.Theatre.Core;
using WKG.Theatre.Core.Domain;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using static WKG.LTD.LTDTheatreService;

namespace WKG.GatewaySSM.Services
{
    public class SSMTheatreService : WKLServiceManger, ISSMTheatreService 
    {
        #region elements
            private readonly string enableDbLog;
        #endregion

        #region Constructor

        public SSMTheatreService(IServiceProvider serviceProvider, ILogger<SSMTheatreService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }

        #endregion

        #region Public methods

        /*Method to get theatre availability details*/
        public async Task<AvailabilityOutput> GetAvailabilityAsync(SessionInfo sessionInfo, AvailabilityInput input)
        {
            bool hasError = false;
            var output = new AvailabilityOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                var dbParamters = new DBParameters();
                /*Getting start date of the product to get availability details from todays date, if start date is less than todays date*/
                string query = $"SELECT start_dt FROM wkg_ltd_prod_dtl WHERE ltd_prod_id='" + input.ProductId + "' ;";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable strt_dt = ds.Tables[0];
                DateTime start_dt = DateTime.Now;
                if (strt_dt.Rows.Count > 0)
                {
                    start_dt = Convert.ToDateTime(strt_dt.Rows[0]["start_dt"]);
                }

                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                var tasks = new TheatreOutput<AvailabilityOutput>();
                var service = this.GetService<Func<Config, ITheatreService>>()(providers[0]);

                /*Calling GetAvailabilityAsync method in LTDTheatreServices of WKG.LTD*/
                if (service is ITheatreService)
                    tasks = await (service as ITheatreService).GetAvailabilityAsync(input, start_dt);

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
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTheatreService.GetAvailabilityAsync", log);
                }
            }
            return await Task.FromResult<AvailabilityOutput>(output);
        }


        /*Method to Reserve theatre tickets*/
        public async Task<ReserveOutput> TheatreReserveAsync(SessionInfo sessionInfo, ReserveInput input)
        {
            bool hasError = false; 
            var output = new ReserveOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                /*Getting supplier config details*/
                var providers = await GetConfigDetails(input.SuppMapId, input.Poscd);
                var tasks = new TheatreOutput<ReserveOutput>();
                var service = this.GetService<Func<Config, ITheatreService>>()(providers[0]);

                /*Calling TheatreReserveAsync method in LTDTheatreServices of WKG.LTD*/
                if (service is ITheatreService)
                    tasks = await (service as ITheatreService).TheatreReserveAsync(input);

                if (tasks != null && !tasks.Status)
                    hasError = true;

                bool? dd = tasks?.Status;
                int? mm = tasks?.Log.Count;
                output = tasks?.Result;
                ReserveOutput reserveOutput = output;


                log.AddRange(AddLog(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)).Result);

                var dbParamters = new DBParameters();

                int ReservationValidity = 0;
                Decimal TotalPrice = 0;
                if (reserveOutput.Result != null)
                {
                    if (reserveOutput.Result.BasketItem != null)
                    {
                        foreach (var r in reserveOutput.Result.BasketItem)
                        {
                            ReservationValidity = r.ReservationValidity;
                            /*Calculating total price of all the tickets*/
                            TotalPrice = TotalPrice + Convert.ToDecimal(r.PriceSubTotal);
                        }


                        /*Inserting reserved tickets details*/
                        string sSQL_TUI_Mast_a = "";
                        string sSQL_TUI_Chld_a = "";
                        sSQL_TUI_Mast_a += "INSERT INTO wkg_ltd_bskt_dtls (bskt_id, bskt_crtd_dttm,bskt_vldty,prod_id,bskt_amt) VALUES ";
                        sSQL_TUI_Mast_a += "('" + reserveOutput.Result.BasketId + "'," + "GETDATE()," + "'" + ReservationValidity.ToString() + "'," + "'" + reserveOutput.Result.ProductId.ToString() + "'," + "'" + WKG.General.Extensions.LfRoundAmount(reserveOutput.Result.TotalPrice) + "');";

                        sSQL_TUI_Chld_a += "INSERT INTO wkg_ltd_bskt_tckt_dtls (bskt_id, bskt_itm_id,area_nam,tckt_id,tckt_part1,tckt_part2,rstrctd_view,rstrctd_desc,sell_price,face_value) VALUES ";
                        foreach (var l in reserveOutput.Result.BasketItem)
                        {
                            foreach (var h in l.TicketItem)
                            {
                                string rstview = h.IsRestrictedView == true ? "1" : "0";
                                sSQL_TUI_Chld_a += "('" + reserveOutput.Result.BasketId + "'," + "'" + l.BasketItemId + "'," + "'" + l.AreaName + "'," + "'" + h.TicketId + "'," + "'" + h.TicketName1 + "'," + "'" + h.TicketName2 + "'," + "'" + rstview + "'," + "'" + h.RestrictionDescription + "'," + "'" + WKG.General.Extensions.LfRoundAmount(h.SellingPrice) + "'," + "'" + WKG.General.Extensions.LfRoundAmount(h.FaceValue) + "'),";

                            }
                        }
                        sSQL_TUI_Chld_a = sSQL_TUI_Chld_a.Remove(sSQL_TUI_Chld_a.Length - 1, 1);
                        sSQL_TUI_Mast_a += sSQL_TUI_Chld_a;
                        this.DBUtils(true).ExecuteSqlCommand(sSQL_TUI_Mast_a, dbParamters);
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets();
                logDets.Log_res = "";
                logDets.Type = "Response";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                logDets.errordtls = ex.Message;
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTheatreService.TheatreReserveAsync", log);
                }
            }
            return await Task.FromResult<ReserveOutput>(output);
        }


        /*Method to book theatre tickets*/
        public async Task<List<SuppOutput>> TheatreBookAsync(SessionInfo sessionInfo, BookingInput input)
        {
            bool hasError = false;
            var output = new List<SuppOutput>();
            List<LogDets> log = new List<LogDets>();
            try
            {
                var providers = new List<Config>();

                int k = 1;
                /*Getting supplier config details*/
                var providersAll = await GetConfigDetails("LTD", input.Poscd);
                foreach (var i in input.CartDtls)
                {
                    Config lclcnfg = new Config();
                    foreach (var provider in providersAll)
                    {
                        if (provider.supp_map_id == "LTD" && i.SuppMapId == "LTD")
                        {
                            
                            var deliveryTypes = await GetDeliveryType(i.TheatreDtls.BasketId, input.Poscd, input.SSMId);

                            if (deliveryTypes != null && deliveryTypes.Count > 0) {

                                string deliveryTypeId = deliveryTypes.FirstOrDefault()?.DeliveryCode ?? "";
                                /*calling Build LTD Booking request method*/
                                string res = await BuildLTDBookingReq(input, i, input.SSMId, deliveryTypeId);
                                var local = provider.ToJsonText().ToJsonObject<Config>();
                                local.req_count = k;
                                local.OfflnCnclPlcy = i.TheatreDtls.OfflnCnclPlcy;
                                local.OfflnCnclRfnd = i.TheatreDtls.OfflnCnclRfnd;

                                /*Getting API gateway mode(if mode is "T"(Test) then the services are called twice to avoid internal server error from the supplier)*/
                                string gtmode = await GetGatewayMode();
                                local.json_txt = res;
                                local.api_gtwy_mode = gtmode;
                                local.DeliveryTypeId = deliveryTypeId;

                                providers.Add(local);
                            }
                            else
                            {
                                hasError = true;
                                output.Add(new SuppOutput
                                {
                                    req_cnt = k,
                                    Errors = WKG.General.Common.MessageCollection["1"],
                                    js_req = "",
                                    js_res = "",

                                });
                            }
                        }
                    }
                    k = k + 1;
                }

                if (!hasError) {
                    var tasks = new List<Task<TheatreOutput<List<SuppOutput>>>>();
                    foreach (var provider in providers)
                    {
                        /*Calling TheatreBookAsync method in LTDTheatreServices of WKG.LTD*/
                        var service = this.GetService<Func<Config, ITheatreService>>()(provider);
                        if (service != null)
                        {
                            tasks.Add(service.TheatreBookAsync(input, provider.req_count));
                        }
                    }
                    await Task.WhenAll(tasks);
                    List<SuppOutput> items = new List<SuppOutput>();
                    foreach (var task in tasks)
                    {
                        if (task.Result != null && !task.Result.Status)
                            hasError = true;

                        log.AddRange(AddLog(task.Result.Log, "", "").Result);

                        if (task.Result != null && task.Result?.Result != null)
                        {
                            List<SuppOutput> suppOutputs1 = new List<SuppOutput>();
                            suppOutputs1 = task.Result.Result;
                            items.AddRange(suppOutputs1);

                        }
                    }
                    output = items;
                }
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
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTheatreService.TheatreBookAsync", log);
                }
            }
            return await Task.FromResult<List<SuppOutput>>(output);
        }
        /*Method to update the Delivery Type*/
        //public async Task<string> UpdateDeliveryType(string BasketId, string SSMId, string Poscd, string OthSrvRqstNo)
        //{
        //    List<LogDets> log = new List<LogDets>();
        //    string deliveryId = string.Empty;
        //    try
        //    {
        //        var provider = (await GetConfigDetails("LTD", Poscd)).FirstOrDefault();
        //        var service = this.GetService<Func<Config, ITheatreService>>()(provider);
        //        DeliverTypeResponse result = await service.GetDeliveryType(BasketId);
        //        var ApiResponse = result.ApiResponse;
        //        var logs = result.Errors;
        //        deliveryId = ApiResponse.DeliveryTypes.FirstOrDefault()?.DeliveryTypeId;
        //        if (ApiResponse != null && ApiResponse.DeliveryTypes.Count > 0 && !string.IsNullOrEmpty(deliveryId))
        //        {
        //            var dbParamters = new DBParameters();
        //            dbParamters.Add("@delivery_type_id", deliveryId);
        //            dbParamters.Add("@OthSrvRqstNo", OthSrvRqstNo);
        //            string query = "update rps_oth_srv_sales_ltd_dtls set dlvry_id=@delivery_type_id where Oth_srv_rqst_num=@OthSrvRqstNo;";
        //            using (var dbService = GetDBService(true))
        //            {
        //                using (var dbTran = dbService.BeginTransaction())
        //                {
        //                    try
        //                    {
        //                        await dbService.ExecuteSqlCommandAsync(query, dbParamters);

        //                        dbTran.Commit();
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        try
        //                        {
        //                            dbTran.Rollback();
        //                        }
        //                        catch (Exception ex1)
        //                        {
        //                            Logger.LogError(ex1, $"Method: {nameof(UpdateDeliveryType)}");
        //                        }
        //                        Logger.LogError(ex, $"Method: {nameof(UpdateDeliveryType)}");
        //                    }
        //                }
        //            }
        //        }
        //        logs.ForEach(lg=>log.Add(new LogDets {
        //            Log_res = lg.ErrorText,
        //            errordtls = "",
        //            Type = "Error",
        //            Logdt = DateTime.Now,
        //        }));
                
        //        log.Add(new LogDets {
        //            Log_res = ApiResponse.ToJsonText(),
        //            errordtls = "",
        //            Type = "ApiRespone",
        //            Logdt = DateTime.Now,
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Add(new LogDets
        //        {
        //            Log_res = "",
        //            errordtls = ex.Message,
        //            Type = "Error",
        //            Logdt = DateTime.Now,
        //        });
        //    }
        //    finally
        //    {
        //        /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
        //        var tourser = this.GetService<ISSMLogService>();
        //        await tourser.AddLogDetails(SSMId, Poscd, "SSMTheatreService.UpdateDeliveryType", log);
        //    }
        //    return deliveryId;
        //}


        /*Method to Cancel theatre tickets*/
        public async Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id)
        {
            throw new NotImplementedException();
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
                var tasks = new TheatreOutput<List<VoucherDetails>>();
                var service = this.GetService<Func<Config, ITheatreService>>()(providers[0]);

                /*Getting API gateway mode(if mode is "T"(Test) then the respective serices are called to get barcode and barcodetype)*/
                string gtmode = await GetGatewayMode();
                providers[0].api_gtwy_mode = gtmode;

                /*Calling TheatreReserveAsync method in GetVoucherDetailsAsync of WKG.LTD*/
                if (service is ITheatreService)
                    tasks = await (service as ITheatreService).GetVoucherDetailsAsync(input);

                output.Status = tasks.Status;
                if (tasks != null && !tasks.Status)
                    hasError = true;

                output.Result = tasks.Result;
                log.AddRange(AddLog(tasks.Log, "", "").Result);

                /*Calling UpdateVoucherDetails method to update voucher details*/
                var sucres = UpdateVoucherDetails(tasks.Result, tasks.ApiRequest, tasks.ApiResponse, input);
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


        /*Method to Get Supplier config Details*/
        public async Task<List<Config>> GetConfigDetails(string SuppMapId, string Poscd)
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@supp_map_id", $"{SuppMapId}");
            dbParamters.Add("@pos_cd", $"{Poscd}");

            string query = $"SELECT *,CASE WHEN @supp_map_id='TUI' THEN CASE WHEN DATEADD(mi, tkn_expry_min,  tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts" +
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

        #endregion

        #region Private Methods

        /*Method to build LTD Booking request*/
        private async Task<string> BuildLTDBookingReq(BookingInput input,CartDtls i, string ssmid, string deliveryId)
        {
            //var dbParamters = new DBParameters();
            //string query = $"SELECT ltd_dflt_dlvry_typ FROM wkg_cntrl_param_mast;";
            int DeliveryType = int.Parse(deliveryId);
            //DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            //if(ds.Tables[0].Rows.Count > 0)
            //{
            //    DeliveryType= Convert.ToInt32(ds.Tables[0].Rows[0]["ltd_dflt_dlvry_typ"].ToString());
            //}
            LTDBookingReq lTDBookingReq = new LTDBookingReq();
            lTDBookingReq.BasketId = i.TheatreDtls.BasketId;
            lTDBookingReq.SendConfirmationEmail = DeliveryType == 6;
            lTDBookingReq.Name = input.GstFname;
            lTDBookingReq.Email = input.GstEmail;
            lTDBookingReq.LastName = input.GstLname;
            lTDBookingReq.DeliveryType = DeliveryType;
            lTDBookingReq.SuccessReturnUrl = "https://www.londontheatredirect.com";
            lTDBookingReq.FailureReturnUrl = "https://www.londontheatredirect.com";
            string jsontext = JsonConvert.SerializeObject(lTDBookingReq);
            return await Task.FromResult<string>(jsontext);

        }


        /*Method to get API Gateway Mode*/
        private async Task<string> GetGatewayMode()
        {
            var dbParamters = new DBParameters();
            string query_tui = $"SELECT api_gtwy_mode FROM wkg_cntrl_param_mast;";
            DataSet ds_ub1 = await this.DBUtils(true).GetDataSetAsync(query_tui, dbParamters);
            return ds_ub1.Tables[0].Rows[0]["api_gtwy_mode"].ToString();
        }


        /*Method to Add Log*/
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

        /*Method to update voucher details*/
        private async Task<string> UpdateVoucherDetails(List<VoucherDetails> voucherDetailsList, string Apirequest, string Apiresponse, VoucherInput input)
        {
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@apiRequest", Apirequest);
                dbParamters.Add("@apiResponse", Apiresponse);
                dbParamters.Add("@OthSrvRqstNo", input.OthSrvRqstNo);
                dbParamters.Add("@OthSrlNo", input.OthSrlNo);
                
                string query = "";
                if(voucherDetailsList == null)
                {
                    return "Success";
                }
                foreach (var item in voucherDetailsList)
                {
                    if (item.SuppMapId == "LTD")
                    {
                        query += "Update rps_oth_srv_sales_ltd_tckt_dtls set bar_cd_typ='" + item.BarcodeType + "',bar_cd=ISNULL('" + item.Barcode + "',''),tckt_url='" + item.voucher + "' where seat_id='" + item.ticket + "';";
                    }
                }
                
                //Update Ticket retry resquest and response of the 
                query += "Update rps_oth_srv_sales_chnl_dtls set tckt_rtry_req=@apiRequest, tckt_rtry_res=@apiResponse WHERE Oth_srv_rqst_num=@OthSrvRqstNo AND oth_srl_num = @OthSrlNo;";

                if (query != "")
                {
                    this.DBUtils(true).ExecuteSqlCommand(query, dbParamters);
                }
                return "Success";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public Task<CommonApiResult<RefundOutput>> GetRefundPolicy(SessionInfo sessionInfo, CancelInput input, string supp_map_id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<DeliveryDetails>> GetDeliveryType(string BasketId, string Poscd , string SSMId )
        {
            bool hasError = false;
            var output = new List<DeliveryDetails>();
            List<LogDets> log = new List<LogDets>();
            string deliveryId = string.Empty;
            try
            {
                var provider = (await GetConfigDetails(WKG.General.Common.SupplierMapId.LondonTheatreDirect, Poscd)).FirstOrDefault();
                var service = this.GetService<Func<Config, ITheatreService>>()(provider);
                TheatreOutput<DeliverTypeResponse> result = await service.GetDeliveryType(BasketId);

                if(result != null && !result.Status)
                    hasError = true;

                var ApiResponse = result?.Result?.ApiResponse;
                var logs = result?.Result?.Errors;
                deliveryId = ApiResponse.DeliveryTypes.FirstOrDefault()?.DeliveryTypeId;
                if (ApiResponse != null && logs.Count == 0)
                {
                    foreach (var type in ApiResponse.DeliveryTypes)
                        output.Add(new DeliveryDetails { DeliveryCode = type.DeliveryTypeId, DeliveryDescription = type.DeliveryTypeName });
                }
                else
                {
                    logs.ForEach(lg => log.Add(new LogDets
                    {
                        Log_res = lg.ErrorText,
                        errordtls = "",
                        Type = "Error",
                        Logdt = DateTime.Now,
                    }));
                }
                log.Add(new LogDets
                {
                    Log_res = ApiResponse.ToJsonText(),
                    errordtls = "",
                    Type = "ApiRespone",
                    Logdt = DateTime.Now,
                });
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    errordtls = ex.Message,
                    Type = "Error",
                    Logdt = DateTime.Now,
                });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(SSMId, Poscd, "SSMTheatreService.GetDeliveryType", log);
                }
            }
            return output;
        }

        #endregion

        #endregion
    }
}