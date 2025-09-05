using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKG.PDQ.Core;
using WKG.PDQ.Core.Domain;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using static WKG.General.Common;

namespace WKG.GatewaySSM.Services
{
    public class SSMPDQService : WKLServiceManger, ISSMPDQService
    {
        #region elements
            private readonly string enableDbLog;
        #endregion

        #region Constructor
        public SSMPDQService( IServiceProvider serviceProvider, ILogger<SSMPDQService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }
        #endregion

        #region Services
        public async Task<PDQStatusOutput> GetResult( SessionInfo sessionInfo, PDQStatusInput input )
        {
            bool hasError = false;
            var output = new PDQStatusOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                var provider = await GetConfigDetails(SupplierMapId.HandPoint, input.Poscd, input.SSMId);
                if (provider != null)
                {
                    var task = new PDQApiCls<ApiPDQStatusOutput>();
                    var service = GetService<Func<Config, IPDQService>>()(provider);
                    if (service is IPDQService)
                    {
                        task = await service.ApiGetResult(input);
                    }

                    if (task.Result != null && task.Status)
                    {
                        output = new PDQStatusOutput
                        {
                            Dcc = "",
                            PdqInternalErrorStr = task.Result.Errors.Count > 0 ? task.Result.Errors.ToJsonText() : "",
                            PdqInternalError = task.Result.Errors.Count > 0 ? "true" : "false",
                            PdqResponseStatus = task.Result.issuerResponseCode == "00" ? "true" : "false",
                            RESPONSECODE = task.Result.issuerResponseCode ?? "",
                            LCustomerMileage = "",
                            LTransactionRefNo = task.Result.efttransactionID ?? "",
                            LCashbackAmount = "0",
                            StrCustomerRegNo = "",
                            StrSchemeName = task.Result.cardSchemeName ?? "",
                            StrCustomerReceipt = task.Result.customerReceipt ?? "",
                            StrPanLast4Digits = task.Result.maskedCardNumber != null ? task.Result.maskedCardNumber.Replace("*", "") : "",
                            StrPanFirst6Digits = "",
                            StrTerminalId_ = task.Result.tid ?? "",
                            StrMerchantNo = task.Result.mid ?? "",
                            StrEmvAppicationLabel = task.Result.tenderType ?? "",
                            StrEmvAppicationId = "",
                            StrCurrencyCode = task.Result.currency ?? "",
                            StrAuthorisationCode = task.Result.authorisationCode ?? "",
                            CUSTOMERVERIFICATION = task.Result.verificationMethod ?? "",
                            DATAENTRYMETHOD = "",
                            BPrintFuelBunkerTotal = "",
                            CARDCLASS = "",
                            TransactionAmount = task.Result.totalAmount,
                            OrginalResponse = task.Result.ToJsonText(),
                            PaymentProvider = SupplierMapId.HandPoint,
                            PriorRef = ""
                        };
                        if (!string.IsNullOrEmpty(task.Result.authorisationCode) &&
                           (task.Result.type ?? "") == "VOID_SALE" &&
                           (task.Result.finStatus ?? "") == "AUTHORISED" && (input.SaleRef ?? "") != "")
                        {
                            var dbParamters = new DBParameters();
                            dbParamters.Add("@sale_ref", input.SaleRef);
                            string query = @"
                                   IF EXISTS (SELECT 1 FROM rps_pay_dtls WHERE sale_ref = @sale_ref)
                                   BEGIN
                                   UPDATE rps_pay_dtls SET vchr_stat = 'VOD' WHERE sale_ref=@sale_ref;

                                   DECLARE @as_vchr_num NUMERIC(9);
                                   EXEC @as_vchr_num = rps_sp_gen_vchr_num;
                                   
                                   INSERT INTO rps_pay_dtls (sale_ref,vchr_num,pay_mod_cd,Crdt_crd_typ_cd,Crdt_crd_num,Crd_hldr_Name,
                                   Crd_exp_date,Amount,trn_dt,emp_cd,outlt_cd,rmrks,vchr_stat,rsn_Cd,pay_in_slip,dcc_ind,crncy_cd,conv_val,
                                   eft_auth_ref,Bill_addr1,Bill_addr2,Bill_city,Bill_conty,Bill_cntry,Bill_post,discnt_per,discnt_amt,
                                   pdq_trn,pdq_trn_refno,pdq_auth_cd,pdq_mrchnt_no,pdq_trmnl_id,pdq_rsp_cd,pdq_cust_verfy,pdq_data_entry,
                                   pdq_crdt_cd_typ,pdq_cshbck_amt,pdq_crncy_cd,cash_hndlng_fee,cash_hndlng_emp_cd,pos_pay_res,cnp_trnid,
                                   cnp_trnid_mtchd,prior_ref,pay_prvdr_cd) 
                                   SELECT sale_ref, @as_vchr_num,pay_mod_cd,Crdt_crd_typ_cd,
                                   Crdt_crd_num,Crd_hldr_Name,Crd_exp_date,-Amount,GETDATE(),emp_cd,outlt_cd,rmrks,vchr_stat,rsn_Cd,
                                   pay_in_slip,dcc_ind,crncy_cd,conv_val,eft_auth_ref,Bill_addr1,Bill_addr2,Bill_city,Bill_conty,
                                   Bill_cntry,Bill_post,discnt_per,discnt_amt,pdq_trn,pdq_trn_refno,pdq_auth_cd,pdq_mrchnt_no,pdq_trmnl_id,
                                   pdq_rsp_cd,pdq_cust_verfy,pdq_data_entry,pdq_crdt_cd_typ,pdq_cshbck_amt,pdq_crncy_cd,cash_hndlng_fee,
                                   cash_hndlng_emp_cd,pos_pay_res,cnp_trnid,cnp_trnid_mtchd,prior_ref,pay_prvdr_cd FROM rps_pay_dtls 
                                   WHERE sale_ref=@sale_ref;
                                   END;";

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
                                            Logger.LogError(ex1, $"Method: {nameof(SaleReversal)}. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                                        }
                                        hasError = true;
                                        Logger.LogError(ex, $"Method: {nameof(SaleReversal)}. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        hasError = true;
                        output = new PDQStatusOutput();
                        output.PdqInternalErrorStr = task.Result.Errors.Count > 0 ? task.Result.Errors.ToJsonText() : "";
                        output.PdqInternalError = task.Result.Errors.Count > 0 ? "true" : "false";
                        output.PdqResponseStatus = task.Result.issuerResponseCode == "00" ? "true" : "false";
                        output.PdqInternalError = "false";
                        output.PdqResponseStatus = "false";
                        output.OrginalResponse = task.Result.ToJsonText();
                    }
                    log.AddRange(AddLog(task?.Log, string.Empty, string.Empty).Result);
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                };
                log.Add(logDets);
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    LogDets logDets = new LogDets
                    {
                        Log_res = input.ToJsonText(),
                        errordtls = "",
                        Type = "Request",
                        Logdt = DateTime.Now
                    };
                    log.Add(logDets);
                    LogDets logDets1 = new LogDets
                    {
                        Log_res = output.ToJsonText(),
                        errordtls = "",
                        Type = "Response",
                        Logdt = DateTime.Now
                    };
                    log.Add(logDets1);

                    var tourser = GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMPDQService.GetResult", log);
                }
            }

            return output;
        }

        public async Task<PDQOutput> Sale( SessionInfo sessionInfo, PDQInput input )
        {
            bool hasError = false;
            var output = new PDQOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                var provider = await GetConfigDetails(SupplierMapId.HandPoint, input.Poscd, input.SSMId);
                if (provider != null)
                {
                    var task = new PDQApiCls<ApiPDQOutput>();
                    var service = GetService<Func<Config, IPDQService>>()(provider);
                    if (service is IPDQService)
                    {
                        task = await service.ApiSale(input);
                    }
                    if (task.Result != null && task.Status)
                    {
                        output = new PDQOutput
                        {
                            StatusMessage = task.Result.statusMessage ?? "",
                            TransactionResultId = task.Result.transactionResultId ?? "",
                            TransactionReference = task.Result.transactionReference ?? "",
                            Errors = task.Result.Errors,
                        };
                    }
                    else if (task.Result != null)
                    {
                        hasError = true;
                        output.Errors = task.Result.Errors;
                    }
                    log.AddRange(AddLog(task?.Log, string.Empty, string.Empty).Result);
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                };
                log.Add(logDets);
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    LogDets logDets = new LogDets
                    {
                        Log_res = input.ToJsonText(),
                        errordtls = "",
                        Type = "Request",
                        Logdt = DateTime.Now
                    };
                    log.Add(logDets);
                    LogDets logDets1 = new LogDets
                    {
                        Log_res = output.ToJsonText(),
                        errordtls = "",
                        Type = "Response",
                        Logdt = DateTime.Now
                    };
                    log.Add(logDets1);
                    var tourser = GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMPDQService.Sale", log);
                }
            }

            return output;
        }

        public async Task<PDQReversalOutput> SaleReversal( SessionInfo sessionInfo, PDQReversalInput input )
        {
            bool hasError = false;
            var output = new PDQReversalOutput();
            List<LogDets> log = new List<LogDets>();
            try
            {
                var provider = await GetConfigDetails(SupplierMapId.HandPoint, input.Poscd, input.SSMId);
                if (provider != null)
                {
                    var task = new PDQApiCls<ApiPDQReversalOutput>();
                    var service = GetService<Func<Config, IPDQService>>()(provider);
                    if (service is IPDQService)
                    {
                        task = await service.ApiSaleReversal(input);
                    }
                    if (task.Result != null && task.Status)
                    {
                        output = new PDQReversalOutput
                        {
                            StatusMessage = task.Result.statusMessage ?? "",
                            TransactionResultId = task.Result.transactionResultId ?? "",
                            TransactionReference = task.Result.transactionReference ?? "",
                            Errors = task.Result.Errors
                        };
                    }
                    else if (task.Result != null)
                    {
                        hasError = true;
                        output.Errors = task.Result.Errors;
                    }
                    log.AddRange(AddLog(task?.Log, string.Empty, string.Empty).Result);
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets = new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                };
                log.Add(logDets);
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    LogDets logDets = new LogDets
                    {
                        Log_res = input.ToJsonText(),
                        errordtls = "",
                        Type = "Request",
                        Logdt = DateTime.Now
                    };
                    log.Add(logDets);
                    LogDets logDets1 = new LogDets
                    {
                        Log_res = output.ToJsonText(),
                        errordtls = "",
                        Type = "Response",
                        Logdt = DateTime.Now
                    };
                    log.Add(logDets1);
                    var tourser = GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMPDQService.SaleReversal", log);
                }
            }

            return output;
        }
        #endregion

        #region Private Methods
        private async Task<Config> GetConfigDetails( string supp_map_id, string Poscd,string Ssmid)
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@supp_map_id", $"{supp_map_id}");
            dbParamters.Add("@pos_cd", $"{Poscd}");
            dbParamters.Add("@ssmid", $"{Ssmid}");

            //string query = @"SELECT *,CASE WHEN @supp_map_id='TUI' THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts
            //    INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt' FROM wkg_supp_pos_config pos
            //    INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id
            //    WHERE pos.pos_cd=@pos_cd AND pos.supp_map_id=@supp_map_id) a 
            //    ON pnts.end_pnt_nam=a.end_pnt;";

            string query = @"SELECT end_pnt_nam,
                    end_pnt_url,
                    CASE WHEN @supp_map_id='HP' THEN ISNULL(ssm.hndpnt_key,end_pnt_key1) ELSE end_pnt_key1 END AS end_pnt_key1,
                    end_pnt_key2,
                    end_pnt_key3,
                    end_pnt_key4,
                    time_out,
                    aval_time_out,
                    end_pnt_vrsn,
                    end_pnt_crncy,
                    end_pnt_lang
                    ,CASE WHEN @supp_map_id='TUI' THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn 
                    END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts
                    INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@ssmid
                    INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt' FROM wkg_supp_pos_config pos
                    INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id
                    WHERE pos.pos_cd=@pos_cd AND pos.supp_map_id=@supp_map_id) a 
                    ON pnts.end_pnt_nam=a.end_pnt";

            var provider = await DBUtils(true).GetEntityDataAsync<Config>(query, dbParamters, r =>
            {
                return new Config
                {
                    supp_map_id = supp_map_id,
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
            return provider;
        }

        private async Task<List<LogDets>> AddLog( List<ApiLogItem> apiLogItems, string input, string output )
        {
            List<LogDets> logDets2 = new List<LogDets>();
            foreach (var item in apiLogItems ?? new List<ApiLogItem>())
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
                LogDets logDets3 = new LogDets
                {
                    Log_res = input,
                    errordtls = "",
                    Type = "Request",
                    Logdt = DateTime.Now,
                };
                logDets2.Add(logDets3);
            }
            if (output != "")
            {
                LogDets logDets1 = new LogDets
                {
                    Log_res = output,
                    errordtls = "",
                    Type = "Response",
                    Logdt = DateTime.Now,
                };
                logDets2.Add(logDets1);
            }
            return logDets2;
        }
        #endregion
    }
}
