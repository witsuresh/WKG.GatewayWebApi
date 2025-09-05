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
using WKG.LondonPass;
using WKG.TourPass;
using WKG.TourPass.Core.Domain;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;

namespace WKG.GatewaySSM.Services
{
    public class SSMTourPassService : WKLServiceManger, ISSMTourPassService
    {
        #region elements
            private readonly string enableDbLog;
        #endregion

        #region Constructor
        public SSMTourPassService(IServiceProvider serviceProvider, ILogger<SSMTourPassService> logger, IOptions<AppSettings> applicationSettings)
             : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }

        #endregion

        #region public Methods

        /*Method to book London pass tickets*/
        public async Task<List<SuppOutput>> TourPassBookAsync(SessionInfo sessionInfo, BookingInput input, string othsno)
        {
            bool hasError = false;
            var output = new List<SuppOutput>();
            List<LogDets> log = new List<LogDets>();

            /*Getting supplier config details*/
            List<Config> providersAll = await GetConfigDetails(input.Poscd);

            List<Config> providers = new List<Config>();
            int k = 1;
            foreach (var i in input.CartDtls)
            {
                Config lclcnfg = new Config();
                foreach (var provider in providersAll)
                {
                    if (provider.supp_map_id == "LP" && i.SuppMapId == "LP")
                    {

                        var local = provider.ToJsonText().ToJsonObject<Config>();

                        /*calling Build London Pass Booking request method*/
                        string res = await BuildLPBookingReq(input, i, input.SSMId, othsno);

                        local.json_txt = res;
                        local.req_count = k;
                        local.OfflnCnclPlcy = i.TourPassDtls.OfflnCnclPlcy;
                        local.OfflnCnclRfnd = i.TourPassDtls.OfflnCnclRfnd;
                        providers.Add(local);
                     
                    }
                }
                k = k + 1;
            }
            var tasks = new List<Task<TourPassOutput<List<SuppOutput>>>>();
            foreach (var provider in providers)
            {
                var service = this.GetService<Func<Config, ITourPassService>>()(provider);
                if (service != null)
                {
                    /*Calling TourPassBookAsync method in LPTourPassService of WKG.LondonPass*/
                    tasks.Add(service.TourPassBookAsync(input, provider.req_count));
                }
            }
            await Task.WhenAll(tasks);
            List<SuppOutput> items = new List<SuppOutput>();
            foreach (var task in tasks)
            {
                if (task.Result != null && task.Result?.Result != null)
                {
                    log.AddRange(AddLog(task.Result?.Log, "", "").Result);
                    List<SuppOutput> suppOutputs1 = new List<SuppOutput>();
                    suppOutputs1 = task.Result.Result;
                    items.AddRange(suppOutputs1);
                }
                
                if (task.Result != null && !task.Result.Status)
                    hasError = true;
            }
            output = items;

            if (enableDbLog == "Y"|| hasError)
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
                await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourPassService.TourPassBookAsync", log);
            }
            return await Task.FromResult<List<SuppOutput>>(output);
        }


        /*Method to Cancel LondonPass tickets*/
        public async Task<SupplierCancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input, string supp_map_id)
        {
            bool hasError = false;
            var output = new SupplierCancelOutput();
            List<LogDets> log = new List<LogDets>();

            /*Getting supplier config details*/
            List<Config> providersAll = await GetConfigDetails(input.Poscd);

            /*Calling GetTicketNo method to get the ticket details from database*/
            string Ticket = await GetTicketNo(input.OthSrvRqstNo, input.OthSrlNo, supp_map_id);
            
            /*Calling GetEmail method to get the Email Address from database*/
            string Email = await GetEmail(input.OthSrvRqstNo, input.OthSrlNo, supp_map_id);

            List<Config> providers = new List<Config>();
            Config lclcnfg = new Config();
            foreach (var provider in providersAll)
            {
                if (provider.supp_map_id == "LP" && supp_map_id == "LP")
                {
                    /*calling Build Cancel request method*/
                    string creq = await BuildcancelReg(input, Ticket, Email);
                    provider.BasketId = Ticket;
                    provider.email = Email;
                    provider.json_txt = creq;
                    providers.Add(provider);
                }
            }
            var tasks = new List<Task<TourPassOutput<SupplierCancelOutput>>>();
            foreach (var provider in providers)
            {
                var service = this.GetService<Func<Config, ITourPassService>>()(provider);
                if (service != null)
                {
                    /*Calling CancelCartAsync method in LPTourPassService of WKG.LondonPass*/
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

            if (enableDbLog == "Y" || hasError)
            {
                /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                var tourser = this.GetService<ISSMLogService>();
                await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMTourPassService.CancelCartAsync", log);
            }
            return await Task.FromResult<SupplierCancelOutput>(output);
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

        #endregion

        #region Private Methods

        /*Method to build LondonPass Booking request*/
        private async Task<string> BuildLPBookingReq(BookingInput input, CartDtls i, string ssmid,string othsno)
        {
            var dbParamters = new DBParameters();
            string query = $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req FROM wkg_supp_config where supp_map_id='LP';";
            DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            LondonPassBookingReq londonPassBookingReq = new LondonPassBookingReq();
            customer customer=new customer();
            customer.firstName = input.GstFname;
            customer.lastName = input.GstLname;
            customer.phone =  Convert.ToBoolean(dsc.Tables[0].Rows[0]["mobile_req"].ToString())==true? input.GstMobile:"";
            customer.email = Convert.ToBoolean(dsc.Tables[0].Rows[0]["email_req"].ToString()) == true ? input.GstEmail:"";
            londonPassBookingReq.customer = customer;
            cartItems cartItems = new cartItems();
            List<cartItems> cartItemslst = new List<cartItems>();
            cartItems.itemCode = i.TourPassDtls.ProductId;
            skuOptions skuOptions=new skuOptions();
            foreach(var item in i.TourPassDtls.DiffDtls)
            {
                if (item.id == "ART")
                {
                    skuOptions.adult = item.qty;
                }
                if (item.id == "CRT")
                {
                    skuOptions.child = item.qty;
                }
                skuOptions.child=skuOptions.child == null ? "0" : skuOptions.child;
                skuOptions.adult = skuOptions.adult == null ? "0" : skuOptions.adult;
            }
            cartItemslst.Add(cartItems);
            cartItems.skuOptions = skuOptions;
            details details = new details();
            details.externalOrderNumber= othsno;
            londonPassBookingReq.details= details;
            londonPassBookingReq.cartItems= cartItemslst;
            cartItems.itemCode = i.TourPassDtls.ProductId;
            string jsontext = JsonConvert.SerializeObject(londonPassBookingReq);
            return await Task.FromResult<string>(jsontext);

        }


        /*Method to build LondonPass Cancel request*/
        private async Task<string> BuildcancelReg(CancelInput input,string Ticket,string email)
        {
            StringBuilder JsonData = new StringBuilder();
            JsonData.Append("{\n\"orderCancelRequests\":[\n{\"orderNumber\":\"" + Ticket.ToString() + " \" }\n],\n\"reason\":\"Order Cancelled\",\n\"internalUserEmail\":\"" + email + "\"\n}");
            return await Task.FromResult<string>(JsonData.ToString());

        }


        /*Method to Get Ticket Details from database*/
        private async Task<string> GetTicketNo(string OthSrvRqstNo, string OthSrlNo, string supp_map_id)
        {
            try
            {
                string TicketNo = "";
                var dbParamters = new DBParameters();
                List<TUITicketDetails> tUITicketDetails1 = new List<TUITicketDetails>();
                dbParamters.Add("@Oth_srv_rqst_num", $"{OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{OthSrlNo}");
                string query = "";
                if (supp_map_id == "LP")
                {
                    query = $"SELECT supp_ref_num FROM rps_oth_srv_sales_dtls where Oth_srv_rqst_num=@Oth_srv_rqst_num and oth_srl_num=@oth_srl_num;";
                }
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    if (supp_map_id == "LP")
                    {
                        TicketNo = dsc.Tables[0].Rows[0]["supp_ref_num"].ToString();
                    }
                }
                return TicketNo;
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


        /*Method to Get Email Address from database*/
        private async Task<string> GetEmail(string OthSrvRqstNo, string OthSrlNo, string supp_map_id)
        {
            try
            {
                string TicketNo = "";
                var dbParamters = new DBParameters();
                List<TUITicketDetails> tUITicketDetails1 = new List<TUITicketDetails>();
                dbParamters.Add("@Oth_srv_rqst_num", $"{OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{OthSrlNo}");
                string query = "";
                if (supp_map_id == "LP")
                {
                    query = $"SELECT gst_email FROM rps_oth_srv_sales_dtls where Oth_srv_rqst_num=@Oth_srv_rqst_num and oth_srl_num=@oth_srl_num;";
                }
                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (dsc.Tables.Count > 0)
                {
                    if (supp_map_id == "LP")
                    {
                        TicketNo = dsc.Tables[0].Rows[0]["gst_email"].ToString();
                    }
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

        #endregion
    }
}