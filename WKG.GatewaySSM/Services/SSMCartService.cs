using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKG.Tour.Core;
using WKG.Tour.Core.Domain;
using WKG.TourPass.Core.Domain;
using WKG.Transfer.Core.Domain;
using WKG.TUI;
using WKG.TUI.Interfaces;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using static WKG.GatewaySSM.Services.SSMTourService;
using static WKG.General.Common;

namespace WKG.GatewaySSM.Services
{
    public class SSMCartService : WKLServiceManger, ISSMCartService
    {
        #region elements
        private readonly string enableDbLog;
        #endregion

        #region Constructor
        public SSMCartService(IServiceProvider serviceProvider, ILogger<SSMCartService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }
        #endregion

        #region classes
        public class suppdbdetails
        {
            public string suppmapid { get; set; }
            public int req_count { get; set; }
            public string Sale_ref { get; set; }
            public string OthSrvRqstNo { get; set; }
            public string PickUpDt { get; set; }
            public string WkgId { get; set; }
            public string ProductId { get; set; }
            public string Error { get; set; }
        }

        public class BookLogDets
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string book_req { get; set; }
            public string book_res { get; set; }
        }

        #endregion

        #region Public Methods

        /*Method to book Cart*/
        public async Task<BookingOutput> BookAsync(SessionInfo sessionInfo, BookingInput input)
        {
            bool hasError = false;
            var output = new BookingOutput();
            var supout = new List<SuppOutput>();
            List<LogDets> log = new List<LogDets>();
            bool exists = false;
            LogDets logDets = new LogDets();
            LogDets logDets1 = new LogDets();
            logDets.errordtls = "";
            logDets.Logdt = DateTime.Now;
            logDets1.errordtls = "";
            logDets1.Type = "Response";
            logDets1.Logdt = DateTime.Now;
            bool Errorexists = false;
            try
            {
                List<Item> items = new List<Item>();
                /*Calling AddBasketDetails to add cart details to the database*/
                string basketres = await AddBasketDetails(sessionInfo, input);
                List<suppdbdetails> suppdbdetails = new List<suppdbdetails>();

                if (basketres != "" && !basketres.Contains("×"))
                {
                    suppdbdetails = JsonConvert.DeserializeObject<List<suppdbdetails>>(basketres);
                    foreach (var item in suppdbdetails)
                    {
                        if (item.Error != "" && item.Error != null)
                        {
                            Errorexists = true;
                        }
                    }
                    /*Offline booking*/
                    if (((input.AuthRef == "" || input.AuthRef == null) && input.Poscd == "SSM") || Errorexists == true)
                    {
                        List<Item> items1 = new List<Item>();
                        foreach (var k2 in suppdbdetails)
                        {
                            Item item1 = new Item();
                            item1.ProductId = k2.ProductId;
                            item1.WkgId = k2.WkgId;
                            item1.OthSrlNo = "1";
                            item1.OthSrvRqstNo = k2.OthSrvRqstNo;
                            item1.SuppMapId = k2.suppmapid;
                            item1.Errors = k2.Error == null ? "" : k2.Error;
                            items1.Add(item1);
                        }
                        BookingResult bookingResult = new BookingResult();
                        bookingResult.SaleRef = suppdbdetails[0].Sale_ref.ToString();
                        bookingResult.Item = items1;
                        output.CartDtls = bookingResult;
                    }
                    else
                    {
                        int rcnt = 1;
                        foreach (var i in input.CartDtls)
                        {
                            string othsno = "";
                            if (i.SuppMapId == General.Common.SupplierMapId.TUI || i.SuppMapId == General.Common.SupplierMapId.Bigbus || i.SuppMapId == General.Common.SupplierMapId.GoldenTours || i.SuppMapId == General.Common.SupplierMapId.ToothBus)
                            {
                                var tourser = this.GetService<ISSMTourService>();
                                /*Calling TourBookAsync method of SSMTourServices*/
                                List<SuppOutput> output1 = await tourser.TourBookAsync(sessionInfo, input, suppdbdetails[0].Sale_ref.ToString());
                                supout.AddRange(output1);
                            }
                            else if (i.SuppMapId == "LTD")
                            {
                                /*Calling TheatreBookAsync method of SSMTheatreServices*/
                                var tourser = this.GetService<ISSMTheatreService>();
                                //string requestNum = string.Empty;
                                //foreach (var k2 in suppdbdetails)
                                //{
                                //    requestNum = k2.OthSrvRqstNo;
                                //}
                                //string deliveryId = await tourser.UpdateDeliveryType(i.TheatreDtls.BasketId, input.SSMId, input.Poscd, requestNum);
                                List<SuppOutput> output2 = await tourser.TheatreBookAsync(sessionInfo, input);
                                supout.AddRange(output2);
                            }
                            else if (i.SuppMapId == "UB" || i.SuppMapId == "MJ")
                            {
                                //if (exists == false)
                                //{
                                foreach (var rr in suppdbdetails)
                                {
                                    if (rcnt == rr.req_count)
                                    {
                                        othsno = rr.OthSrvRqstNo;
                                    }
                                }
                                /*Calling TransferBookAsync method of SSMTransferServices*/
                                var tourser = this.GetService<ISSMTransferService>();
                                List<SuppOutput> supout3 = await tourser.TransferBookAsync(sessionInfo, input, suppdbdetails[0].Sale_ref.ToString(), othsno, rcnt);
                                supout.AddRange(supout3);
                                //exists = true;

                                // Call fetch uber service to update dispatch pin only if UberPin is true
                                if (i.SuppMapId == SupplierMapId.Uber && i.TransferDtls.UberDtls.UberPin && supout3.Any(i => !string.IsNullOrEmpty(i.TicketNo)))
                                {
                                    var uberInput = new UberRefreshInput
                                    {
                                        Poscd = input.Poscd,
                                        SSMId = input.SSMId,
                                        OthSrvRqstNo = othsno,
                                        OthSrlNo = "1",
                                        UberPin = i.TransferDtls.UberDtls.UberPin,
                                    };
                                    UberPinUpdateAsync(sessionInfo, uberInput);
                                }
                                //}
                            }
                            else if (i.SuppMapId == SupplierMapId.Distribusion)
                            {
                                foreach (var rr in suppdbdetails)
                                {
                                    if (rcnt == rr.req_count)
                                    {
                                        othsno = rr.OthSrvRqstNo;
                                        break;
                                    }
                                }
                                var tourser = GetService<ISSMCoachService>();
                                var supout4 = await tourser.DBBooking(sessionInfo, i.DBDtls, input.Poscd, input.SSMId, i.DBDtls.LangCd, i.DBDtls.Crncy);
                                supout4.req_cnt = rcnt;
                                if (!string.IsNullOrEmpty(supout4.bkng_stat) && supout4.bkng_stat == "PROCESSING")
                                {
                                    supout4.TicketNo = i.DBDtls.RsvnId;
                                }
                                //if (string.IsNullOrEmpty(supout4.Errors))
                                //{

                                //   var suppout5 = await DbBookingStatusAwait(sessionInfo, i.DBDtls.RsvnId, input.Poscd, input.SSMId, othsno, supout4.dprtDttm);

                                //    if(!string.IsNullOrEmpty(suppout5) && suppout5.ToUpper() != "FAILED")
                                //        supout4.TicketNo = i.DBDtls.RsvnId;
                                //    if (!string.IsNullOrEmpty(supout4.bkng_stat) && suppout5.ToUpper() != "FAILED" && suppout5.ToUpper() != "CONFIRMED")
                                //        DbBookingStatus(sessionInfo, i.DBDtls.RsvnId, input.Poscd, input.SSMId, othsno, supout4.dprtDttm);
                                //}
                                supout.Add(supout4);
                            }
                            else if (i.SuppMapId == SupplierMapId.NationalExpress)
                            {
                                foreach (var rr in suppdbdetails)
                                {
                                    if (rcnt == rr.req_count)
                                    {
                                        othsno = rr.OthSrvRqstNo;
                                        break;
                                    }
                                }
                                // Calling CoachBookingAsync method of SSMAllCoachServices
                                var tourser = GetService<ISSMAllCoachServices>();
                                var supout5 = await tourser.BookCoachTicketAsync(sessionInfo, input, i.CoachDtls, othsno);
                                supout5.req_cnt = rcnt;
                                supout.Add(supout5);
                            }
                            else
                            {
                                foreach (var rr in suppdbdetails)
                                {
                                    if (rcnt == rr.req_count)
                                    {
                                        othsno = rr.OthSrvRqstNo;
                                    }
                                }
                                /*Calling TourPassBookAsync method of SSMTourPassServices*/
                                var tourser = this.GetService<ISSMTourPassService>();
                                List<SuppOutput> output2 = await tourser.TourPassBookAsync(sessionInfo, input, othsno);
                                supout.AddRange(output2);
                            }
                            rcnt++;
                        }
                        if (supout.Any(i => !string.IsNullOrEmpty(i.Errors)))
                        {
                            hasError = true;
                        }

                        List<BookLogDets> bookLogDets1 = new List<BookLogDets>();
                        List<BookLogDets> bookLogDets2lst = new List<BookLogDets>();
                        List<CartDetails.rps_oth_srv_sales_notes> rps_Oth_Srv_Sales_Notes = new List<CartDetails.rps_oth_srv_sales_notes>();

                        List<Item> items1 = new List<Item>();
                        foreach (var k in supout)
                        {
                            Item item1 = new Item();
                            foreach (var k2 in suppdbdetails)
                            {
                                if (k2.req_count == k.req_cnt)
                                {
                                    item1.ProductId = k2.ProductId;
                                    k.ProductId = k2.ProductId;
                                    k.OthSrlNo = "1";
                                    k.OthSrvRqstNo = k2.OthSrvRqstNo;
                                    item1.OthSrlNo = "1";
                                    item1.OthSrvRqstNo = k2.OthSrvRqstNo;
                                    item1.SuppMapId = k.SuppMapId;
                                    item1.WkgId = k2.WkgId;
                                    item1.TicketNo = k.TicketNo;
                                    item1.PickupTime = k.SuppMapId == "MJ" ? ((string.IsNullOrEmpty(k.js_req_stp2) == false ? k.PickupTime : k2.PickUpDt)) : k2.PickUpDt;
                                    //item1.PickupTime = k.PickupTime;
                                    item1.JourneyTyp = k.JourneyTyp;
                                    item1.Errors = k.Errors;
                                    item1.OrderId = k.OrderId;
                                    items1.Add(item1);
                                    BookLogDets bookLogDets = new BookLogDets();
                                    bookLogDets.book_req = k.js_req;
                                    bookLogDets.book_res = k.js_res;
                                    bookLogDets.Oth_srv_rqst_num = k2.OthSrvRqstNo;
                                    bookLogDets.oth_srl_num = "1";
                                    bookLogDets1.Add(bookLogDets);
                                    BookLogDets bookLogDets_2 = new BookLogDets();
                                    bookLogDets_2.book_req = (string.IsNullOrEmpty(k.js_req_stp2) == false ? k.js_req_stp2 : "");
                                    bookLogDets_2.book_res = (string.IsNullOrEmpty(k.js_res_stp2) == false ? k.js_res_stp2 : "");
                                    bookLogDets_2.Oth_srv_rqst_num = k2.OthSrvRqstNo;
                                    bookLogDets_2.oth_srl_num = "1";
                                    if (bookLogDets_2.book_res != string.Empty)
                                    {
                                        bookLogDets2lst.Add(bookLogDets_2);
                                    }
                                    if (k.SuppMapId == "TUI" && (k.Errors == "" || k.Errors == null))
                                    {
                                        TUIBookingResponse tUIBookingResponse = JsonConvert.DeserializeObject<TUIBookingResponse>(k.js_res);
                                        foreach (var j in tUIBookingResponse.items)
                                        {
                                            if (j.product.pickup != null)
                                            {
                                                if (j.product.pickup.uuid != null)
                                                {
                                                    CartDetails.rps_oth_srv_sales_notes _Oth_Srv_Sales_Notes = new CartDetails.rps_oth_srv_sales_notes();
                                                    _Oth_Srv_Sales_Notes.Oth_srv_rqst_num = k2.OthSrvRqstNo;
                                                    _Oth_Srv_Sales_Notes.oth_srl_num = "1";
                                                    _Oth_Srv_Sales_Notes.Notes = j.product.pickup.uuid.ToString();
                                                    _Oth_Srv_Sales_Notes.Notes_typ = "PCKID";
                                                    rps_Oth_Srv_Sales_Notes.Add(_Oth_Srv_Sales_Notes);
                                                }
                                                if (j.product.pickup.name != null)
                                                {
                                                    CartDetails.rps_oth_srv_sales_notes _Oth_Srv_Sales_Notes = new CartDetails.rps_oth_srv_sales_notes();
                                                    _Oth_Srv_Sales_Notes.Oth_srv_rqst_num = k2.OthSrvRqstNo;
                                                    _Oth_Srv_Sales_Notes.oth_srl_num = "1";
                                                    _Oth_Srv_Sales_Notes.Notes = j.product.pickup.name.ToString();
                                                    _Oth_Srv_Sales_Notes.Notes_typ = "PCKTTL";
                                                    rps_Oth_Srv_Sales_Notes.Add(_Oth_Srv_Sales_Notes);
                                                }
                                            }
                                        }
                                    }
                                    if (k.SuppMapId == "LTD" && !string.IsNullOrEmpty(k.DeliveryTypeId))
                                    {
                                        await UpdateDeliveryTypeId(k.DeliveryTypeId, k2.OthSrvRqstNo);
                                    }
                                }
                            }
                        }

                        if (rps_Oth_Srv_Sales_Notes.Count > 0)
                        {
                            string notes_res = await InserttoNotesTable(rps_Oth_Srv_Sales_Notes);
                        }
                        //insert into channel details
                        string bkres = await InserttoBookingLogTable(bookLogDets1);
                        if (bookLogDets2lst.Count > 0)
                        {
                            string bkres1 = await UpdateUberRetryBookingLogTable(bookLogDets2lst);
                        }
                        //updating confirmation details
                        string addres = await UpdateBasketDetails(sessionInfo, supout, input.Empcd);

                        //DB status check
                        if (addres == "Success")
                        {
                            foreach (var k in supout)
                            {
                                if (k.SuppMapId == SupplierMapId.Distribusion && !string.IsNullOrEmpty(k.bkng_stat) && k.bkng_stat == "PROCESSING") //string.IsNullOrEmpty(k.Errors)
                                {
                                    var suppout5 = await DbBookingStatusAwait(sessionInfo, k.TicketNo, input.Poscd, input.SSMId, k.OthSrvRqstNo, k.dprtDttm);
                                    if (!string.IsNullOrEmpty(suppout5) && suppout5.ToUpper() == "FAILED")
                                    {
                                        foreach (var item in items1.Where(j => j.OthSrvRqstNo == k.OthSrvRqstNo))
                                        {
                                            item.TicketNo = "";
                                        }
                                    }

                                    if (suppout5.ToUpper() != "FAILED" && suppout5.ToUpper() != "CONFIRMED")
                                    {
                                        DbBookingStatus(sessionInfo, k.TicketNo, input.Poscd, input.SSMId, k.OthSrvRqstNo, k.dprtDttm);
                                    }
                                }
                            }
                        }

                        BookingResult bookingResult = new BookingResult();
                        bookingResult.SaleRef = suppdbdetails[0].Sale_ref.ToString();
                        bookingResult.Item = items1;
                        output.CartDtls = bookingResult;
                        if (addres == "Success")
                        {
                            //Ticket or Barcode download
                            List<VoucherDetails> voucherDetailsList = new List<VoucherDetails>();
                            foreach (var k in supout)
                            {
                                Item item1 = new Item();
                                foreach (var k2 in suppdbdetails)
                                {
                                    if (k2.req_count == k.req_cnt)
                                    {
                                        if (k.OrderId != null)
                                        {
                                            VoucherInput input1 = new VoucherInput();
                                            input1.SuppMapId = k.SuppMapId;
                                            input1.Poscd = input.Poscd;
                                            input1.SSMId = input.SSMId;
                                            input1.Type = "Booking";
                                            input1.OrderId = k.OrderId;
                                            input1.OthSrvRqstNo = k.OthSrvRqstNo;
                                            input1.OthSrlNo = k.OthSrlNo;
                                            if (!(k.DeliveryTypeId == "6" && k.SuppMapId == General.Common.SupplierMapId.LondonTheatreDirect))
                                            {
                                                voucherDetailsList.AddRange(this.GetVoucherDetailsAsync(sessionInfo, input1).Result);
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            hasError = true;
                            output.CartDtls = new BookingResult() { Errors = new List<BookingError> { new BookingError { ErrorText = basketres } } };
                            logDets1.errordtls = addres;
                        }

                    }
                    logDets1.Logdt = DateTime.Now;
                    logDets1.Log_res = JsonConvert.SerializeObject(output);
                    log.Add(logDets1);
                }
                else
                {
                    hasError = true;
                    output.CartDtls = new BookingResult() { Errors = new List<BookingError> { new BookingError { ErrorText = basketres } } };
                    logDets1.Log_res = JsonConvert.SerializeObject(output);
                    logDets1.errordtls = basketres;
                    logDets1.Logdt = DateTime.Now;
                    log.Add(logDets1);
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                output.CartDtls = new BookingResult() { Errors = new List<BookingError> { new BookingError { ErrorText = ex.Message } } };
                LogDets logDets3 = new LogDets();
                logDets3.Log_res = "";
                logDets3.Type = "";
                logDets3.errordtls = ex.Message;
                logDets3.Logdt = DateTime.Now;
                log.Add(logDets3);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Log_res = JsonConvert.SerializeObject(input);
                    logDets.Type = "Request";
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMCartService.BookAsync", log);
                }
            }
            return output;
        }


        /*Method to cancel booking*/
        public async Task<CancelOutput> CancelCartAsync(SessionInfo sessionInfo, CancelInput input)
        {
            //this.Logger.LogError($"1.Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()},Datetime:{DateTime.Now}");
            bool hasError = false;
            var output = new CancelOutput();
            List<CancelOutput> outputList = new List<CancelOutput>();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            logDets.Logdt = DateTime.Now;
            LogDets logDets1 = new LogDets();
            logDets.errordtls = "";
            logDets1.errordtls = "";
            //bool exists = false;
            try
            {
                string sale_ref = "";
                string supp_map_id = "";
                var dbParamters = new DBParameters();
                dbParamters.Add("@Oth_srv_rqst_num", $"{input.OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{input.OthSrlNo}");

                string pay_query = "SELECT * FROM rps_oth_srv_sales_dtls sale  INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 " +
                    "LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref WHERE sale.Oth_srv_rqst_num = @Oth_srv_rqst_num and sale.oth_srl_num=@oth_srl_num AND Status = 'E' and pay.sale_ref is not null";
                DataSet dsp = await this.DBUtils(true).GetDataSetAsync(pay_query, dbParamters);
                if (dsp.Tables[0].Rows.Count > 0)
                {
                    string up_qry = "Update rps_oth_srv_sales_dtls set Status='D' WHERE Oth_srv_rqst_num= @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num ";
                    string query4 = "INSERT INTO rps_api_bkr_email_log(Oth_srv_rqst_num,oth_srl_num,tmpl_id,email_id,sndr_email,mail_bcc,mail_cc,crtd_by_usr_cd,ctrd_dttm,email_typ,error_dtls)";

                    query4 += "SELECT lg.Oth_srv_rqst_num,lg.oth_srl_num,NULL,email_id,sndr_email,mail_bcc,mail_cc,'13036',GETDATE()," +
                        "CASE WHEN supp.supp_map_id='UB' THEN 'UBRCNCL'  WHEN supp.supp_map_id='MJ' THEN 'WKLCNCL' WHEN supp.supp_map_id='BG' THEN 'BGCNCL' WHEN supp.supp_map_id='LTD' THEN 'LTDCNCL' WHEN supp.supp_map_id='TUI' THEN 'TUICNCL' WHEN supp.supp_map_id='LP' THEN 'LPCNCL' WHEN supp.supp_map_id='DB' THEN 'DBCNCL' ELSE '' END,error_dtls " +
                    " FROM rps_api_bkr_email_log lg INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = lg.Oth_srv_rqst_num AND sale.oth_srl_num = lg.oth_srl_num" +
                    " INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                    " INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                    " WHERE lg.Oth_srv_rqst_num = @Oth_srv_rqst_num AND lg.oth_srl_num = @oth_srl_num" +
                    " AND email_typ = CASE WHEN supp.supp_map_id = 'UB' THEN 'UBRBKNG' WHEN  supp.supp_map_id = 'MJ' THEN 'WKLBKNG' WHEN  supp.supp_map_id = 'LTD' THEN 'LTDBKNG' WHEN  supp.supp_map_id = 'TUI' THEN 'TUIBKNG' WHEN  supp.supp_map_id = 'BG' THEN 'BGBKNG' WHEN  supp.supp_map_id = 'LP' THEN 'LPBKNG' WHEN  supp.supp_map_id = 'DB' THEN 'DBBKNG' ELSE '' END;";
                    up_qry = up_qry + query4;

                    await this.DBUtils(true).ExecuteSqlCommandAsync(up_qry, dbParamters);

                    CancelOutput cancelOutput = new CancelOutput();
                    cancelOutput.Status = "D";
                    cancelOutput.SaleRef = sale_ref;
                    cancelOutput.OthSrvRqstNo = input.OthSrvRqstNo;
                    cancelOutput.OthSrlNo = input.OthSrlNo;
                    cancelOutput.Error = "";
                    output = cancelOutput;

                    //string ress = await UpdatecancelDetails(sessionInfo, output, input, sale_ref);
                    //if (ress != "Success")
                    //{
                    //    logDets.errordtls = ress;
                    //    logDets1.errordtls = ress;
                    //}
                }
                else
                {
                    string query = @"SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_ltd_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                                     where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A';
                                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_tui_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                                     where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A';
                                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref,jrny_typ FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_taxi_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                                     INNER JOIN wkg_trnsfr_prod_dtls TP ON TP.prod_id=Ancillary_id
                                     where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A'; 
                                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref,BG.supp_map_id FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_bg_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                                     where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A'; 
                                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_lp_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                                     where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A';

                                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_db_dtls DB ON DB.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND DB.oth_srl_num = 1
                                     WHERE DB.Oth_srv_rqst_num = @Oth_srv_rqst_num and DB.oth_srl_num=@oth_srl_num AND ref_typ = 'A';

                                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                     INNER JOIN rps_oth_srv_sales_coach_dtls C ON C.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND C.oth_srl_num = 1
                                     WHERE C.Oth_srv_rqst_num = @Oth_srv_rqst_num and C.oth_srl_num=@oth_srl_num AND ref_typ = 'A';";
                    DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        supp_map_id = "LTD";
                        sale_ref = ds.Tables[0].Rows[0]["sale_ref"].ToString();
                    }
                    else if (ds.Tables[1].Rows.Count > 0)
                    {
                        supp_map_id = "TUI";
                        sale_ref = ds.Tables[1].Rows[0]["sale_ref"].ToString();
                    }
                    else if (ds.Tables[2].Rows.Count > 0)
                    {
                        sale_ref = ds.Tables[2].Rows[0]["sale_ref"].ToString();
                        if (ds.Tables[2].Rows[0]["jrny_typ"].ToString() == "U")
                        {
                            supp_map_id = "UB";
                        }
                        else
                        {
                            supp_map_id = "MJ";
                        }
                    }
                    else if (ds.Tables[3].Rows.Count > 0)
                    {
                        sale_ref = ds.Tables[3].Rows[0]["sale_ref"].ToString();
                        supp_map_id = ds.Tables[3].Rows[0]["supp_map_id"].ToString();
                    }
                    else if (ds.Tables[4].Rows.Count > 0)
                    {
                        sale_ref = ds.Tables[4].Rows[0]["sale_ref"].ToString();
                        supp_map_id = "LP";
                    }
                    else if (ds.Tables[5].Rows.Count > 0)
                    {
                        sale_ref = ds.Tables[5].Rows[0]["sale_ref"].ToString();
                        supp_map_id = SupplierMapId.Distribusion;
                    }
                    else if (ds.Tables[6].Rows.Count > 0)
                    {
                        sale_ref = ds.Tables[6].Rows[0]["sale_ref"].ToString();
                        supp_map_id = SupplierMapId.NationalExpress;
                    }
                    SupplierCancelOutput outputList1 = new SupplierCancelOutput();
                    if (supp_map_id == "TUI" || SupplierMapId.ventrataTours.Contains(supp_map_id))
                    {
                        /*Calling CancelCartAsync method of SSMTourServices*/
                        outputList1 = new SupplierCancelOutput();
                        var tourser = this.GetService<ISSMTourService>();
                        outputList1 = await tourser.CancelCartAsync(sessionInfo, input, supp_map_id);
                    }
                    else if (supp_map_id == "LTD")
                    {
                        /*Calling CancelCartAsync method of SSMTheatreServices*/
                        outputList1 = new SupplierCancelOutput();
                        var tourser = this.GetService<ISSMTheatreService>();
                        outputList1 = await tourser.CancelCartAsync(sessionInfo, input, supp_map_id);

                    }
                    else if (supp_map_id == SupplierMapId.Distribusion)
                    {
                        var tourser = GetService<ISSMCoachService>();
                        outputList1 = await tourser.CancelCartAsync(sessionInfo, input);
                    }
                    else if (supp_map_id == SupplierMapId.NationalExpress)
                    {
                        var tourser = GetService<ISSMAllCoachServices>();
                        outputList1 = await tourser.CancelAndRefundAsync(sessionInfo, input);
                    }
                    else if (supp_map_id == "UB" || supp_map_id == "MJ")
                    {
                        /*Calling CancelCartAsync method of SSMTransferServices*/
                        outputList1 = new SupplierCancelOutput();
                        var tourser = this.GetService<ISSMTransferService>();
                        outputList1 = await tourser.CancelCartAsync(sessionInfo, input, supp_map_id);

                        //this.Logger.LogError($"2.Session Info: {sessionInfo.ToJsonText()}, outputList1 : {outputList1.ToJsonText()},Datetime:{DateTime.Now}");
                    }
                    else
                    {
                        /*Calling CancelCartAsync method of SSMTourPassServices*/
                        outputList1 = new SupplierCancelOutput();
                        var tourser = this.GetService<ISSMTourPassService>();
                        outputList1 = await tourser.CancelCartAsync(sessionInfo, input, supp_map_id);
                    }

                    if (!string.IsNullOrEmpty(outputList1.Error))
                        hasError = true;

                    outputList1.SaleRef = sale_ref;
                    CancelOutput cancelOutput = new CancelOutput();
                    cancelOutput.Status = outputList1.Status;
                    cancelOutput.SaleRef = sale_ref;
                    cancelOutput.OthSrvRqstNo = outputList1.OthSrvRqstNo;
                    cancelOutput.OthSrlNo = outputList1.OthSrlNo;
                    cancelOutput.Error = outputList1.Error;
                    cancelOutput.NonCancelledItems = outputList1.NonCancelledItems;
                    output = cancelOutput;

                    if (supp_map_id != "TUI")
                    {
                        if (output.Error == null || output.Error == "")
                        {
                            string ress = await UpdatecancelDetails(sessionInfo, outputList1, input, sale_ref, supp_map_id);
                            if (ress != "Success")
                            {
                                hasError = true;
                                logDets.errordtls = ress;
                                logDets1.errordtls = ress;
                            }
                        }
                    }
                    else
                    {
                        string ress = await UpdatecancelDetails(sessionInfo, outputList1, input, sale_ref, supp_map_id);
                        if (ress != "Success")
                        {
                            hasError = true;
                            logDets.errordtls = ress;
                            logDets1.errordtls = ress;
                        }
                    }

                    string CancelLogRes = await AddCancelLogDetails(outputList1);

                    if (CancelLogRes != "Success")
                    {
                        hasError = true;
                        logDets1.errordtls = $"Error Updating Channel Details, Method Name: {nameof(AddCancelLogDetails)}, exception: {CancelLogRes}";
                    }

                    if (output.NonCancelledItems != null && output.NonCancelledItems.Count > 0)
                    {
                        hasError = true;
                        output.Error = output.Error + " Partially Cancelled";
                    }
                    logDets.Logdt = DateTime.Now;
                    logDets1.Log_res = JsonConvert.SerializeObject(output);
                    logDets1.Type = "Response";
                    log.Add(logDets1);

                }
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets3 = new LogDets();
                logDets3.Log_res = "";
                logDets3.Type = "";
                logDets3.errordtls = ex.Message;
                logDets3.Logdt = DateTime.Now;
                log.Add(logDets3);
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Log_res = JsonConvert.SerializeObject(input);
                    logDets.Type = "Request";
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMCartService.CancelCartAsync", log);
                }
            }
            return output;
        }


        /*Method to get voucher details*/
        public async Task<List<VoucherDetails>> GetVoucherDetailsAsync(SessionInfo sessionInfo, VoucherInput input)
        {
            bool hasError = false;
            List<VoucherDetails> voucherDetails = new List<VoucherDetails>();
            List<LogDets> log = new List<LogDets>();
            if (input.SuppMapId == "TUI" || SupplierMapId.ventrataTours.Contains(input.SuppMapId))
            {

                if (input.SuppMapId == "TUI" && input.Type == "Booking")
                {
                    var t = Task.Run(async () =>
                    {
                        using var scope = this.CreateScope();
                        ISSMTourService service = scope.ServiceProvider.GetService(typeof(ISSMTourService)) as ISSMTourService;
                        /*Calling GetVoucherDetailsAsync method of SSMTourServices*/
                        CommonApiResult<List<VoucherDetails>> output1 = await service.GetVoucherDetailsAsync(sessionInfo, input);
                        if (!output1.Status) hasError = true;
                        voucherDetails.AddRange(output1?.Result);
                    });

                }
                else
                {
                    /*Calling GetVoucherDetailsAsync method of SSMTourServices*/
                    var tourser = this.GetService<ISSMTourService>();
                    CommonApiResult<List<VoucherDetails>> output2 = await tourser.GetVoucherDetailsAsync(sessionInfo, input);
                    if (!output2.Status) hasError = true;
                    voucherDetails.AddRange(output2?.Result);
                }
            }
            else if (input.SuppMapId == "LTD")
            {
                if (input.Type == "Booking")
                {
                    var t = Task.Run(async () =>
                    {
                        using var scope = this.CreateScope();
                        ISSMTheatreService service = scope.ServiceProvider.GetService(typeof(ISSMTheatreService)) as ISSMTheatreService;
                        /*Calling GetVoucherDetailsAsync method of SSMTheatreServices*/
                        CommonApiResult<List<VoucherDetails>> output1 = await service.GetVoucherDetailsAsync(sessionInfo, input);
                        if (!output1.Status) hasError = true;
                        voucherDetails.AddRange(output1?.Result);
                    });
                }
                else
                {
                    /*Calling GetVoucherDetailsAsync method of SSMTheatreServices*/
                    var tourser = this.GetService<ISSMTheatreService>();
                    CommonApiResult<List<VoucherDetails>> output2 = await tourser.GetVoucherDetailsAsync(sessionInfo, input);
                    if (!output2.Status) hasError = true;
                    voucherDetails.AddRange(output2?.Result);
                }
            }
            if (enableDbLog == "Y" || hasError)
            {
                LogDets logDets = new LogDets();
                logDets.Log_res = JsonConvert.SerializeObject(input);
                logDets.Type = "Request";
                logDets.errordtls = "";
                logDets.Logdt = DateTime.Now;
                log.Add(logDets);
                LogDets logDets1 = new LogDets();
                logDets1.Log_res = JsonConvert.SerializeObject(voucherDetails);
                logDets1.errordtls = "";
                logDets1.Type = "Response";
                logDets1.Logdt = DateTime.Now;
                log.Add(logDets1);

                /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                var tourser1 = this.GetService<ISSMLogService>();
                await tourser1.AddLogDetails(input.SSMId, input.Poscd, "SSMCartService.GetVoucherDetailsAsync", log);
            }
            return voucherDetails;
        }


        /*Method to get refund details*/
        public async Task<RefundOutput> GetRefundPolicy(SessionInfo sessionInfo, CancelInput input)
        {
            bool hasError = false;
            CommonApiResult<RefundOutput> output = new CommonApiResult<RefundOutput>();
            RefundOutput RefundOutput = new RefundOutput();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            logDets.Logdt = DateTime.Now;
            LogDets logDets1 = new LogDets();
            logDets.errordtls = "";
            logDets1.errordtls = "";
            try
            {
                string sale_ref = "";
                string supp_map_id = "";
                var dbParamters = new DBParameters();
                dbParamters.Add("@Oth_srv_rqst_num", $"{input.OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{input.OthSrlNo}");
                string query = "SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale" +
                    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                    $" INNER JOIN rps_oth_srv_sales_ltd_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                    $" where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A';" +
                    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale" +
                    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                    $" INNER JOIN rps_oth_srv_sales_tui_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                    $" where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A';" +
                    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref,jrny_typ FROM rps_oth_srv_sales_dtls sale" +
                    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                    $" INNER JOIN rps_oth_srv_sales_taxi_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                    $" INNER JOIN wkg_trnsfr_prod_dtls TP ON TP.prod_id=Ancillary_id" +
                    $" where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A'; " +
                    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale" +
                    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                    $" INNER JOIN rps_oth_srv_sales_bg_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                    $" where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A'; " +
                    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale" +
                    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                    $" INNER JOIN rps_oth_srv_sales_lp_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                    $" where BG.Oth_srv_rqst_num = @Oth_srv_rqst_num and BG.oth_srl_num=@oth_srl_num AND ref_typ = 'A'; ";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    supp_map_id = "LTD";
                    sale_ref = ds.Tables[0].Rows[0]["sale_ref"].ToString();
                }
                else if (ds.Tables[1].Rows.Count > 0)
                {
                    supp_map_id = "TUI";
                    sale_ref = ds.Tables[1].Rows[0]["sale_ref"].ToString();
                }
                else if (ds.Tables[2].Rows.Count > 0)
                {
                    sale_ref = ds.Tables[2].Rows[0]["sale_ref"].ToString();
                    if (ds.Tables[2].Rows[0]["jrny_typ"].ToString() == "U")
                    {
                        supp_map_id = "UB";
                    }
                    else
                    {
                        supp_map_id = "MJ";
                    }
                }
                else if (ds.Tables[3].Rows.Count > 0)
                {
                    sale_ref = ds.Tables[3].Rows[0]["sale_ref"].ToString();
                    supp_map_id = "BG";
                }
                else if (ds.Tables[4].Rows.Count > 0)
                {
                    sale_ref = ds.Tables[4].Rows[0]["sale_ref"].ToString();
                    supp_map_id = "LP";
                }

                if (supp_map_id == "TUI" || supp_map_id == "BG")
                {
                    /*Calling GetRefundPolicy method of SSMTourServices*/
                    using var scope = this.CreateScope();
                    ISSMTourService service = scope.ServiceProvider.GetService(typeof(ISSMTourService)) as ISSMTourService;
                    output = await service.GetRefundPolicy(sessionInfo, input, supp_map_id);
                    RefundOutput = output.Result;
                }
                else if (supp_map_id == "LTD")
                {
                    /*Calling GetRefundPolicy method of SSMTheatreServices*/
                    var tourser = this.GetService<ISSMTheatreService>();
                    output = await tourser.GetRefundPolicy(sessionInfo, input, supp_map_id);
                    RefundOutput = output.Result;
                }

                if (output != null && !output.Status)
                    hasError = true;

                string upRes = await UpdateRefundPolicy(RefundOutput);
                logDets.Logdt = DateTime.Now;
                logDets1.Log_res = JsonConvert.SerializeObject(RefundOutput);
                logDets1.errordtls = "";
                logDets1.Type = "Response";
                log.Add(logDets1);
                var tourser1 = this.GetService<ISSMLogService>();
                return RefundOutput;
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets3 = new LogDets();
                logDets3.Log_res = "";
                logDets3.Type = "";
                logDets.Logdt = DateTime.Now;
                logDets3.errordtls = ex.Message;
                log.Add(logDets3);
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Log_res = JsonConvert.SerializeObject(input);
                    logDets.Type = "Request";
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "SSMCartService.GetRefundPolicy", log);
                }
            }
            return RefundOutput;
        }

        /*Method to get refund details for All*/
        public async Task<RefundOutputAll> GetAllRefundPolicy(SessionInfo sessionInfo, CancelInput input)
        {
            bool hasError = false;
            CommonApiResult<RefundOutputAll> output = new CommonApiResult<RefundOutputAll>();
            RefundOutputAll RefundOutput = new RefundOutputAll();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            logDets.Logdt = DateTime.Now;
            LogDets logDets1 = new LogDets();
            logDets.errordtls = "";
            logDets1.errordtls = "";
            try
            {
                string sale_ref = "";
                string supp_map_id = "";
                var dbParamters = new DBParameters();
                dbParamters.Add("@Oth_srv_rqst_num", $"{input.OthSrvRqstNo}");
                dbParamters.Add("@oth_srl_num", $"{input.OthSrlNo}");
                string query = $@"SELECT sale.Oth_srv_rqst_num,Ancillary_id,tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                                  INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                  INNER JOIN rps_oth_srv_sales_coach_dtls C ON C.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND C.oth_srl_num = 1
                                  where C.Oth_srv_rqst_num = @Oth_srv_rqst_num and C.oth_srl_num = @oth_srl_num AND ref_typ = 'A'";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    supp_map_id = SupplierMapId.NationalExpress;
                    sale_ref = ds.Tables[0].Rows[0]["sale_ref"].ToString();
                }

                if (supp_map_id == SupplierMapId.NationalExpress)
                {
                    /*Calling GetRefundPolicy method of SSMAllCoachServices*/

                    var tourser = this.GetService<ISSMAllCoachServices>();
                    output = await tourser.GetRefundPolicyAsync(sessionInfo, input);
                    RefundOutput = output?.Result;
                }

                if (output != null && !output.Status)
                    hasError = true;

                logDets.Logdt = DateTime.Now;
                logDets1.Log_res = JsonConvert.SerializeObject(RefundOutput);
                logDets1.errordtls = "";
                logDets1.Type = "Response";
                log.Add(logDets1);
                return RefundOutput;
            }
            catch (Exception ex)
            {
                hasError = true;
                LogDets logDets3 = new LogDets();
                logDets3.Log_res = "";
                logDets3.Type = "";
                logDets.Logdt = DateTime.Now;
                logDets3.errordtls = ex.Message;
                log.Add(logDets3);
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Log_res = JsonConvert.SerializeObject(input);
                    logDets.Type = "Request";
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, $"SSMCartService.{nameof(GetAllRefundPolicy)}", log);
                }
            }
            return RefundOutput;
        }


        #region Ticket Retry

        /*Method to retry ticket details*/
        public async Task<TicketRetryOutput> TicketRetry(SessionInfo sessionInfo, TicketRetryInput input)
        {
            bool hasError = false;
            TicketRetryOutput Output = new TicketRetryOutput();
            List<LogDets> log = new List<LogDets>();

            try
            {
                string sale_ref = "";
                string supp_map_id = "";
                var dbParamters = new DBParameters();
                dbParamters.Add("@Oth_srv_rqst_num", $"{input.OthSrvReqNo}");
                dbParamters.Add("@oth_srl_num", $"{input.OthSrlNo}");
                string query = $@"SELECT sale.Oth_srv_rqst_num, tmp.sale_ref FROM rps_oth_srv_sales_dtls sale
                          INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                          INNER JOIN rps_oth_srv_sales_coach_dtls C ON C.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND C.oth_srl_num = 1
                          where C.Oth_srv_rqst_num = @Oth_srv_rqst_num and C.oth_srl_num = @oth_srl_num;";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    supp_map_id = SupplierMapId.NationalExpress;
                    sale_ref = ds.Tables[0].Rows[0]["sale_ref"].ToString();
                }

                if (supp_map_id == SupplierMapId.NationalExpress)
                {
                    /*Calling TicketRetry method of SSMAllCoachServices*/

                    var tourser = this.GetService<ISSMAllCoachServices>();
                    Output = await tourser.CoachTicketRetry(sessionInfo, input, supp_map_id);
                }

                if (!Output.Status)
                    hasError = true;

                log.Add(new LogDets
                {
                    Log_res = JsonConvert.SerializeObject(Output),
                    Type = "Response",
                    Logdt = DateTime.Now,
                    errordtls = ""
                });
                return Output;
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    Logdt = DateTime.Now,
                    errordtls = ex.Message
                });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.Add(new LogDets
                    {
                        Log_res = JsonConvert.SerializeObject(input),
                        Type = "Request",
                        Logdt = DateTime.Now,
                        errordtls = ""
                    });

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, $"SSMCartService.{nameof(TicketRetry)}", log);
                }
            }
            return Output;
        }

        #endregion

        #region Void Payment

        /*Method to Void Payment details*/
        public async Task<VoidPaymentOutput> AutoVoidPayment(SessionInfo sessionInfo, VoidPaymentInput input)
        {
            bool hasError = false;
            VoidPaymentOutput Output = new VoidPaymentOutput { Status = true };
            List<LogDets> log = new List<LogDets>();

            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SaleRef", $"{input.SaleRef}");
                dbParamters.Add("@PdqTransRef", $"{input.PdqTransRef}");

                string query = @" IF EXISTS (SELECT 1 FROM rps_pay_dtls WHERE sale_ref = @SaleRef)
                                   BEGIN
                                   UPDATE rps_pay_dtls SET vchr_stat = 'VOD' WHERE sale_ref=@SaleRef;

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
                                   pay_in_slip,dcc_ind,crncy_cd,conv_val,'',Bill_addr1,Bill_addr2,Bill_city,Bill_conty,
                                   Bill_cntry,Bill_post,discnt_per,discnt_amt,pdq_trn,@PdqTransRef,'',pdq_mrchnt_no,pdq_trmnl_id,
                                   pdq_rsp_cd,pdq_cust_verfy,pdq_data_entry,pdq_crdt_cd_typ,pdq_cshbck_amt,pdq_crncy_cd,cash_hndlng_fee,
                                   cash_hndlng_emp_cd,pos_pay_res,cnp_trnid,cnp_trnid_mtchd,prior_ref,pay_prvdr_cd FROM rps_pay_dtls 
                                   WHERE sale_ref=@SaleRef;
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
                                this.Logger.LogError(ex1, $"Method: {nameof(this.AutoVoidPayment)}. Level: 1. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                            }
                            this.Logger.LogError(ex, $"Method: {nameof(this.AutoVoidPayment)}. Level: 2. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}, sql:{query}, Parameters : {string.Join(',', dbParamters.Select(param => $"{param.Key}:{param.Value}"))}");
                            Output.Status = false;
                            Output.Error = "×" + $"Something went wrong";
                            hasError = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    Logdt = DateTime.Now,
                    errordtls = ex.Message
                });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.Add(new LogDets
                    {
                        Log_res = input.ToJsonText(),
                        Type = "Request",
                        Logdt = DateTime.Now,
                        errordtls = ""
                    });
                    log.Add(new LogDets
                    {
                        Log_res = Output.ToJsonText(),
                        Type = "Response",
                        Logdt = DateTime.Now,
                        errordtls = ""
                    });

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, $"SSMCartService.{nameof(AutoVoidPayment)}", log);
                }
            }
            return Output;
        }

        #endregion


        /*Method to get refund details for distribustion (this service is handled separate just to accept multiple mul)*/
        public async Task<DbRefundOutput> DbCancellationCondition(SessionInfo sessionInfo, DbRefundInput input)
        {
            bool hasError = false;
            var output = new DbRefundOutput();
            var log = new List<LogDets>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            var logDetails = GetService<ILogDetailsService>();
            try
            {
                string whereClause = string.Join(" OR ", input.WkgRefs.Select(r => $"(Oth_srv_rqst_num = '{r.OthSrvRqstNo}' AND oth_srl_num = {r.OthSrlNo})"));
                string query = $@"SELECT bkng_id,Oth_srv_rqst_num,oth_srl_num FROM rps_oth_srv_sales_db_dtls 
                                  WHERE {whereClause} AND bkng_id IS NOT NULL;";

                var ds = await DBUtils(true).GetDataSetAsync(query, null);
                var bookingIds = ds.Tables[0].AsEnumerable().ToDictionary
                    (
                        r => r.Field<string>("bkng_id"),
                        r => (r.Field<string>("Oth_srv_rqst_num"), r.Field<decimal>("oth_srl_num"))
                    );
                if (bookingIds.Any())
                {
                    var service = GetService<ISSMCoachService>();
                    var apiInput = new DbCancellationConditionInput
                    {
                        Poscd = input.Poscd,
                        SSMId = input.SSMId,
                        BookingIds = bookingIds.Select(r => r.Key).ToList(),
                        WkgRefs = bookingIds
                    };
                    var apiResult = await service.DbCancelationCondition(sessionInfo, apiInput);

                    if (apiResult != null && !apiResult.Status) hasError = true;
                    var result = apiResult?.Result;

                    var temp = result.Find(r => !string.IsNullOrEmpty(r.Error));
                    if (temp != null)
                    {
                        output.Error = temp.Error;
                    }
                    else
                    {
                        output.Rfnds = new List<DbRefundOpt>();
                        foreach (var rfnd in result)
                        {
                            output.Rfnds.Add(new DbRefundOpt
                            {
                                OthSrvRqstNo = bookingIds[rfnd.BookingId].Item1,
                                OthSrlNo = $"{bookingIds[rfnd.BookingId].Item2}",
                                CnclChrgs = rfnd.CancellationCharge,
                                MontryRfnds = rfnd.MonetaryRefund
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
                output.Error = ex.Message;
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCartService.{nameof(DbCancellationCondition)}", log);
                }
            }
            return output;
        }

        #endregion

        #region Insert update to database
        /*Method to insert booking log details to the database*/
        public async Task<string> InserttoBookingLogTable(List<BookLogDets> bookLogDets)
        {
            try
            {
                if (bookLogDets.Count > 0)
                {
                    var dbParamters = new DBParameters();
                    string query = $" Insert into rps_oth_srv_sales_chnl_dtls(Oth_srv_rqst_num,oth_srl_num,bkng_xml_req,bkng_xml) values";
                    foreach (var item in bookLogDets)
                    {
                        string book_res = item.book_res.ToString();
                        if (item.book_res.Contains("×"))
                        {
                            book_res = item.book_res.Substring(1).ToString();
                        }
                        query += "('" + item.Oth_srv_rqst_num.ToString() + "'," + "'" + item.oth_srl_num.ToString() + "'," + "'" + item.book_req.ToString().Replace("'", "''") + "'," + "'" + book_res.ToString().Replace("'", "''") + "'),";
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


        /*Method to insert uber booking retry log details to the database*/
        public async Task<string> UpdateUberRetryBookingLogTable(List<BookLogDets> bookLogDets)
        {
            try
            {
                if (bookLogDets.Count > 0)
                {
                    var dbParamters = new DBParameters();
                    string query = "";
                    foreach (var k in bookLogDets)
                    {
                        string book_res = k.book_res.ToString();
                        if (k.book_res.Contains("×"))
                        {
                            book_res = k.book_res.Substring(1).ToString();
                        }
                        query += "('" + k.Oth_srv_rqst_num.ToString() + "'," + "'" + k.oth_srl_num.ToString() + "'," + "'" + k.book_req.ToString() + "'," + "'" + book_res.ToString() + "'),";

                    }
                    query = query.Remove(query.Length - 1, 1);
                    string sSQL_U_1 = "UPDATE wkg SET bkng_stp2_xml_req = SRC_book_req,bkng_stp2_xml_res = SRC_book_res" +
                               " FROM rps_oth_srv_sales_chnl_dtls wkg INNER JOIN(VALUES " + query + ") " +
                                  "  AS SRC(SRC_OthSrvRqstNo,SRC_OthSrlNo,SRC_book_req,SRC_book_res) " +
                                  "ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num and SRC.SRC_OthSrlNo = wkg.oth_srl_num";
                    this.DBUtils(true).ExecuteSqlCommand(sSQL_U_1, dbParamters);

                }
                return await Task.FromResult<string>("Success");

            }
            catch (Exception ex)
            {
                return await Task.FromResult<string>("Fail");
            }
        }


        /*Method to insert cancel log details to the database*/
        public async Task<string> AddCancelLogDetails(SupplierCancelOutput bookLogDets)
        {
            try
            {
                if (bookLogDets != null)
                {
                    if (bookLogDets.LogDetails.Count > 0)
                    {
                        var dbParamters = new DBParameters();
                        var query = new StringBuilder();
                        List<string> vs = new List<string>();
                        List<string> vs1 = new List<string>();
                        foreach (var k in bookLogDets.LogDetails)
                        {
                            vs.Add(k.Request);
                            vs1.Add(k.Response);
                        }
                        dbParamters.Add("@OthSrvRqstNo", bookLogDets.OthSrvRqstNo);
                        dbParamters.Add("@OthSrlNo", bookLogDets.OthSrlNo);
                        dbParamters.Add("@Request", vs.ToJsonText());
                        dbParamters.Add("@Response", vs1.ToJsonText());
                        query.Append($"(@OthSrvRqstNo,@OthSrlNo,@Request,@Response),");
                        query.Remove(query.Length - 1, 1);

                        string sSQL_U_1 = $@"UPDATE wkg SET cncl_xml_req = SRC_Req,cncl_xml = SRC_Res
                                            FROM rps_oth_srv_sales_chnl_dtls wkg INNER JOIN(VALUES {query})
                                            AS SRC(SRC_OthSrvRqstNo,SRC_OthSrlNo,SRC_Req, SRC_Res)
                                            ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num and SRC.SRC_OthSrlNo = wkg.oth_srl_num";

                        await this.DBUtils(true).ExecuteSqlCommandAsync(sSQL_U_1, dbParamters);
                    }
                }
                return "Success";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /*Method to insert RefundPolicy details to the database*/
        public async Task<string> UpdateRefundPolicy(RefundOutput refundOutput)
        {
            try
            {
                if (refundOutput != null)
                {
                    if (refundOutput.TicketDtls != null)
                    {
                        if (refundOutput.TicketDtls.Count > 0)
                        {
                            var dbParamters = new DBParameters();
                            string query = "";
                            List<string> vs = new List<string>();
                            List<string> vs1 = new List<string>();
                            foreach (var k in refundOutput.TicketDtls)
                            {
                                string typ = k.CnclType.ToUpper() == "PERCENTAGE" ? "P" : "F";

                                query += "('" + refundOutput.OthSrvRqstNo.ToString() + "'," + "'" + refundOutput.OthSrlNo.ToString() + "'," + "'" + typ + "'," + "'" + Convert.ToDecimal(k.CnclRuleChrgAmt) + "'," + "'" + k.CnclUntil + "'," + "'" + k.CnclPeriod + "'," + "'" + k.DiffCode + "'),";

                            }
                            query = query.Remove(query.Length - 1, 1);

                            string sSQL_U_1 = "UPDATE wkg SET tui_cncl_chrg_typ = SRC_typ,tui_cncl_chrg = SRC_CnclChrgAmt,tui_cncl_until=SRC_CnclUntil,tui_cncl_period=SRC_CnclPeriod" +
                               " FROM rps_oth_srv_sales_tui_tckt_dtls wkg INNER JOIN(VALUES " + query + ") " +
                                  "  AS SRC(SRC_OthSrvRqstNo,SRC_OthSrlNo,SRC_typ,SRC_CnclChrgAmt, SRC_CnclUntil, SRC_CnclPeriod,SRC_DiffCode) " +
                                  "ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num and SRC.SRC_OthSrlNo = wkg.oth_srl_num and wkg.diff_code=SRC.SRC_DiffCode";


                            this.DBUtils(true).ExecuteSqlCommand(sSQL_U_1, dbParamters);
                        }

                    }
                }
                return await Task.FromResult<string>("Success");
            }
            catch (Exception ex)
            {
                return await Task.FromResult<string>("Fail");
            }
        }


        /*Method to insert Basket details to the database*/
        public async Task<string> AddBasketDetails(SessionInfo sessionInfo, BookingInput input)
        {
            List<suppdbdetails> suppdbdetails = new List<suppdbdetails>();
            try
            {
                var dbParamters = new DBParameters();
                string query = $@"select * from wkg_trnsfr_prod_dtls;

                                  SELECT ISNULL(LTD.prod_id, '') AS ltd_prod_id,ISNULL(TUI.prod_id, '') AS tui_prod_id,
                                  ISNULL(BG.prod_id, '') AS bg_prod_id,ISNULL(LP.prod_id, '') AS lp_prod_id,
                                  ISNULL(GT.prod_id, '') AS gt_prod_id,ISNULL(TB.prod_id, '') AS tb_prod_id,
                                  ISNULL(DB.prod_id, '') AS db_prod_id,ISNULL(NX.prod_id, '') AS nx_prod_id
                                  FROM (SELECT 1 AS dummy) AS base 
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.LondonTheatreDirect}') AS LTD ON 1=1
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.TUI}') AS TUI ON 1=1 
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.Bigbus}') AS BG ON 1=1
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.LondonPass}') AS LP ON 1=1
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.GoldenTours}') AS GT ON 1=1
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.ToothBus}') AS TB ON 1=1
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.Distribusion}') AS DB ON 1=1
                                  LEFT OUTER JOIN (SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.NationalExpress}') AS NX ON 1=1;

                                  SELECT Outlt_cd FROM wkg_pos_ssm_config WHERE ssm_id='{input.SSMId}';

                                  SELECT Crdt_cd_typ_cd,pdq_crdt_cd_typ FROM rps_crdt_crd_typ_mast WHERE pdq_crdt_cd_typ IS NOT NULL;

                                  SELECT diffrt_cd, gt_unit, tui_unit, bg_unit FROM rps_diffrt_mast;";

                DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                string Ancillary_id = "0";
                //string PickUpDt = "";
                //string PickUpTm = "";
                //string Oth_srv_rqst_num = "";
                string Outlt_cd = !string.IsNullOrEmpty(input.Outlet) ? input.Outlet : dsc.Tables[2].Rows[0]["Outlt_cd"].ToString();

                Dictionary<string, string> creditCardTypeList = dsc.Tables[3]?.AsEnumerable()
                                                            .Select(r => new { Crdt_cd_typ_cd = r["Crdt_cd_typ_cd"].ToString(), pdq_crdt_cd_typ = r["pdq_crdt_cd_typ"].ToString() })
                                                            .ToDictionary(g => g.pdq_crdt_cd_typ.ToString().ToUpper(), g => g.Crdt_cd_typ_cd.ToString().ToUpper());


                List<RpsDiffrtMast> rpsDiffrtMast = dsc.Tables[4].AsEnumerable()
                                 .Select(r => new RpsDiffrtMast
                                 {
                                     diffrt_cd = r["diffrt_cd"].ToString().ToUpper(),
                                     gt_unit = r["gt_unit"].ToString().ToUpper(),
                                     tui_unit = r["tui_unit"].ToString().ToUpper(),
                                     bg_unit = r["bg_unit"].ToString().ToUpper()
                                 }).ToList();

                List<CartDetails.rps_oth_srv_sales_dtls> srv_Sales_Dtls = new List<CartDetails.rps_oth_srv_sales_dtls>();
                List<CartDetails.rps_oth_srv_sales_taxi_dtls> _Oth_Srv_Sales_Taxi_Dtls = new List<CartDetails.rps_oth_srv_sales_taxi_dtls>();
                List<CartDetails.rps_oth_srv_sales_taxi_uber_dtls> srv_Sales_Taxi_Uber_Dtls = new List<CartDetails.rps_oth_srv_sales_taxi_uber_dtls>();
                List<CartDetails.rps_oth_srv_sales_taxi_stop_dtls> stop_Dtls_lst = new List<CartDetails.rps_oth_srv_sales_taxi_stop_dtls>();
                List<CartDetails.rps_api_bkr_email_log> email_Logs = new List<CartDetails.rps_api_bkr_email_log>();

                List<CartDetails.rps_room_anc_lnk> _Room_Anc_Lnks = new List<CartDetails.rps_room_anc_lnk>();
                List<CartDetails.rps_oth_srv_sales_ltd_dtls> rps_Oth_Srv_Sales_Ltd_Dtls1 = new List<CartDetails.rps_oth_srv_sales_ltd_dtls>();
                List<CartDetails.rps_oth_srv_sales_ltd_tckt_dtls> _Oth_Srv_Sales_Ltd_Tckt_Dtls = new List<CartDetails.rps_oth_srv_sales_ltd_tckt_dtls>();
                List<CartDetails.rps_oth_srv_sales_bg_dtls> rps_Oth_Srv_Sales_bg_Dtls1 = new List<CartDetails.rps_oth_srv_sales_bg_dtls>();
                List<CartDetails.rps_oth_srv_sales_bg_tckt_dtls> _Oth_Srv_Sales_bg_Tckt_Dtls = new List<CartDetails.rps_oth_srv_sales_bg_tckt_dtls>();
                List<CartDetails.rps_oth_srv_sales_lp_dtls> rps_Oth_Srv_Sales_lp_Dtls1 = new List<CartDetails.rps_oth_srv_sales_lp_dtls>();
                List<CartDetails.rps_oth_srv_sales_tui_dtls> rps_Oth_Srv_Sales_tui_Dtls1 = new List<CartDetails.rps_oth_srv_sales_tui_dtls>();
                List<CartDetails.rps_oth_srv_sales_tui_tckt_dtls> _Oth_Srv_Sales_tui_Tckt_Dtls = new List<CartDetails.rps_oth_srv_sales_tui_tckt_dtls>();
                List<CartDetails.rps_oth_srv_diffrt_dtls> _Oth_Srv_Diffrt_Dtls = new List<CartDetails.rps_oth_srv_diffrt_dtls>();
                List<CartDetails.rps_oth_srv_diffrt_dtls> _Oth_Srv_Diffrt_Dtls_lst = new List<CartDetails.rps_oth_srv_diffrt_dtls>();
                List<CartDetails.rps_oth_srv_sales_tui_extra_info> oth_Srv_Sales_Tui_Extra_Infos = new List<CartDetails.rps_oth_srv_sales_tui_extra_info>();
                List<CartDetails.rps_oth_srv_sales_tui_prtcpnt_info> oth_Srv_Sales_Tui_Prtcpnt_Infos = new List<CartDetails.rps_oth_srv_sales_tui_prtcpnt_info>();


                var dbParamtersn = new DBParameters();
                dbParamtersn.Add("@as_ssm_id", input.SSMId);
                dbParamtersn.Add("@an_tot_srvrqst", input.CartDtls.Count);
                //Sends 'outlet' and 'custcd' from the RPS to create the 'Oth_srv_rqst_num'.
                if (!string.IsNullOrEmpty(input.Outlet) && !string.IsNullOrEmpty(input.Custcd))
                {
                    dbParamtersn.Add("@as_Outlt_cd", input.Outlet);
                    dbParamtersn.Add("@as_Cust_cd", input.Custcd);
                }
                if (!string.IsNullOrEmpty(input.SaleRef))
                    dbParamtersn.Add("@as_sale_ref", input.SaleRef);

                string queryn = $"wkg_sp_gen_srvrqst";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(queryn, dbParamtersn);
                string sale_ref = "";
                string vchr_num = "";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    sale_ref = ds.Tables[0].Rows[0]["sale_ref"].ToString();
                    vchr_num = ds.Tables[0].Rows[0]["vchr_num"].ToString();
                }

                string crdtCardType = WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrSchemeName)?.ToString().ToUpper();

                CartDetails.rps_pay_dtls pay_Dtls = new CartDetails.rps_pay_dtls();
                pay_Dtls.sale_ref = sale_ref;
                pay_Dtls.pay_mod_cd = "CARD";
                if (input.PdqDtls.PaymentProvider != SupplierMapId.FreedomPay)
                {
                    pay_Dtls.Amount = input.PdqDtls.TransactionAmount != "" ? ((Convert.ToDecimal(input.PdqDtls.TransactionAmount) / 100) * -1).ToString() : "";
                }
                else
                {
                    pay_Dtls.Amount = (Convert.ToDecimal(input.PdqDtls.TransactionAmount) * -1).ToString();
                }
                pay_Dtls.outlt_cd = Outlt_cd;
                if (input.PdqDtls.PaymentProvider != SupplierMapId.FreedomPay)
                {
                    pay_Dtls.crncy_cd = string.IsNullOrEmpty(input.PdqDtls.StrCurrencyCode) ? input.AuthCrncy : WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrCurrencyCode);
                }
                else
                {
                    pay_Dtls.crncy_cd = WKG.General.Extensions.FormatUserInput(input.AuthCrncy);
                }
                pay_Dtls.vchr_num = vchr_num;
                pay_Dtls.eft_auth_ref = WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrAuthorisationCode);
                if (input.PdqDtls.PaymentProvider != SupplierMapId.FreedomPay)
                {
                    pay_Dtls.Crdt_crd_num = (input.PdqDtls.StrPanFirst6Digits + "******" + input.PdqDtls.StrPanLast4Digits);
                }
                else
                {
                    pay_Dtls.Crdt_crd_num = input.PdqDtls.StrPanFirst6Digits;
                }
                pay_Dtls.pdq_trn = "Y";
                pay_Dtls.pdq_trn_refno = WKG.General.Extensions.FormatUserInput(input.PdqDtls.LTransactionRefNo);
                pay_Dtls.pdq_auth_cd = WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrAuthorisationCode);
                pay_Dtls.pdq_mrchnt_no = WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrMerchantNo);
                pay_Dtls.pdq_trmnl_id = WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrTerminalId_);
                pay_Dtls.pdq_crdt_cd_typ = crdtCardType;       //WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrEmvAppicationLabel);
                pay_Dtls.pdq_cshbck_amt = input.PdqDtls.LCashbackAmount;
                if (input.PdqDtls.PaymentProvider != SupplierMapId.FreedomPay)
                {
                    pay_Dtls.pdq_crncy_cd = string.IsNullOrEmpty(input.PdqDtls.StrCurrencyCode) ? input.AuthCrncy : WKG.General.Extensions.FormatUserInput(input.PdqDtls.StrCurrencyCode);
                }
                else
                {
                    pay_Dtls.pdq_crncy_cd = WKG.General.Extensions.FormatUserInput(input.AuthCrncy);
                }
                pay_Dtls.Crdt_crd_typ_cd = creditCardTypeList.TryGetValue(crdtCardType, out string mappedVal) ? mappedVal : crdtCardType;
                pay_Dtls.pdq_data_entry = "";
                pay_Dtls.pos_pay_res = "";
                pay_Dtls.rmrks = "";
                pay_Dtls.PriorRef = string.IsNullOrEmpty(input.PdqDtls.PriorRef) ? "" : input.PdqDtls.PriorRef;
                pay_Dtls.PaymentProvider = string.IsNullOrEmpty(input.PdqDtls.PaymentProvider) ? "" : input.PdqDtls.PaymentProvider;

                string query_ = "";
                string emp_cd = !string.IsNullOrEmpty(input.Empcd) ? input.Empcd : "13036";
                string cust_cd = "";
                string venue_id = "";
                string dlvry_typ_id = "";
                string Expired = "";
                decimal ltd_tckt_pln_prc = 0;
                decimal dlvry_price = 0;
                decimal sale_Amount = 0;
                int rn = 0;
                int cnt = 1;
                string dbInsertQuery = string.Empty;
                StringBuilder nxQuery = new StringBuilder();
                var nxDBParamters = new DBParameters(); ;
                foreach (var i in input.CartDtls)
                {
                    int sale_qty = 0;
                    if (i.SuppMapId == "MJ" && (Outlt_cd == "" || Outlt_cd == null))
                    {
                        Outlt_cd = dsc.Tables[0].Rows[0]["mj_Outlt_cd"] == null ? "" : dsc.Tables[0].Rows[0]["mj_Outlt_cd"].ToString();
                    }
                    suppdbdetails suppdbdetails1 = new suppdbdetails();
                    suppdbdetails1.suppmapid = i.SuppMapId;
                    suppdbdetails1.Error = "";
                    //string ltd_qry = "";

                    if (i.SuppMapId == "UB" || i.SuppMapId == "MJ")
                    {
                        for (int h = 0; h < dsc.Tables[0].Rows.Count; h++)
                        {
                            if (i.TransferDtls.JourneyTyp == dsc.Tables[0].Rows[h]["jrny_typ"].ToString())
                            {
                                Ancillary_id = dsc.Tables[0].Rows[h]["prod_id"].ToString();
                            }
                        }
                    }
                    if (i.SuppMapId == "LTD")
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["ltd_prod_id"].ToString();
                    }
                    if (i.SuppMapId == "TUI")
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["tui_prod_id"].ToString();
                    }
                    if (i.SuppMapId == "BG")
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["bg_prod_id"].ToString();
                    }
                    if (i.SuppMapId == "LP")
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["lp_prod_id"].ToString();
                    }
                    if (i.SuppMapId == "GT2")
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["gt_prod_id"].ToString();
                    }
                    if (i.SuppMapId == "TB")
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["tb_prod_id"].ToString();
                    }
                    if (i.SuppMapId == SupplierMapId.Distribusion)
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["db_prod_id"].ToString();
                    }
                    if (i.SuppMapId == SupplierMapId.NationalExpress)
                    {
                        Ancillary_id = dsc.Tables[1].Rows[0]["nx_prod_id"].ToString();
                    }
                    DataSet ds_ub = new DataSet();
                    DataTable sup_dt = new DataTable();
                    DataTable gn_cnt_dt = new DataTable();
                    DataTable tckt_dts = new DataTable();
                    if (i.SuppMapId == "UB" || i.SuppMapId == "MJ")
                    {

                        string query_ub = $"SELECT * FROM wkg_aval_log where ssn_id='" + i.TransferDtls.SsId + "' and supp_map_id='" + i.SuppMapId + "';" +
                            "SELECT * FROM rps_supp_srv_mast srv " +
                            "INNER JOIN rps_bcv_tmpl_dtls bcv ON bcv.cust_cd = 'IN' WHERE srv.anc_id='" + Ancillary_id + "'" +
                            "SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 FROM rps_supp_cntnt_dtls where anc_id='" + Ancillary_id + "';" +
                            "SELECT web_emp_cd FROM wkg_cntrl_param_mast;" +
                            "select cust_cd from wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "'";
                        ds_ub = await this.DBUtils(true).GetDataSetAsync(query_ub, dbParamters);
                        emp_cd = ds_ub.Tables[3].Rows[0]["web_emp_cd"].ToString();
                        gn_cnt_dt = ds_ub.Tables[2];
                        cust_cd = ds_ub.Tables[4].Rows[0]["cust_cd"] == null ? "" : ds_ub.Tables[4].Rows[0]["cust_cd"].ToString();
                        if (i.SuppMapId == "MJ" && (cust_cd == "" || cust_cd == null))
                        {
                            cust_cd = dsc.Tables[0].Rows[0]["mj_Cust_cd"] == null ? "" : dsc.Tables[0].Rows[0]["mj_Cust_cd"].ToString();
                        }
                        sup_dt = ds_ub.Tables[1];

                    }
                    else if (i.SuppMapId == "LTD")
                    {
                        string query_ub = $"SELECT * FROM rps_supp_srv_mast srv " +
                            "INNER JOIN rps_bcv_tmpl_dtls bcv ON bcv.cust_cd = 'IN' WHERE srv.anc_id='" + Ancillary_id + "'" +
                            $"SELECT web_emp_cd,ISNULL(ltd_tckt_pln_prc,0)ltd_tckt_pln_prc,ltd_dflt_dlvry_typ FROM wkg_cntrl_param_mast;" +
                            "select cust_cd FROM wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "'" +
                            "SELECT *,CASE WHEN DATEADD(mi, bskt_vldty,  bskt_crtd_dttm)>GETDATE() THEN 'N' ELSE 'Y' END 'Expired' FROM wkg_ltd_bskt_dtls where bskt_id='" + i.TheatreDtls.BasketId + "';" +
                            "SELECT dlvry_price,dlvry_typ_id FROM wkg_ltd_dlvry_typ_mast where dlvry_typ_id in (SELECT ISNULL(ltd_dflt_dlvry_typ,'') FROM wkg_cntrl_param_mast);" +
                            "SELECT venue_dtls FROM wkg_ltd_prod_dtl where ltd_prod_id='" + i.TheatreDtls.ProductId + "';" +
                            "SELECT * FROM wkg_ltd_bskt_tckt_dtls where bskt_id='" + i.TheatreDtls.BasketId + "';" +
                            "SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 FROM rps_supp_cntnt_dtls where anc_id='" + Ancillary_id + "';";
                        DataSet ds_ub1 = await this.DBUtils(true).GetDataSetAsync(query_ub, dbParamters);
                        emp_cd = ds_ub1.Tables[1].Rows[0]["web_emp_cd"].ToString();
                        cust_cd = ds_ub1.Tables[2].Rows[0]["cust_cd"].ToString();
                        sup_dt = ds_ub1.Tables[0];
                        ltd_tckt_pln_prc = i.TheatreDtls.TicketPlanPrice == true ? Convert.ToDecimal(ds_ub1.Tables[1].Rows[0]["ltd_tckt_pln_prc"]) : 0;
                        dlvry_price = Convert.ToDecimal(ds_ub1.Tables[4].Rows[0]["dlvry_price"]);
                        dlvry_typ_id = ds_ub1.Tables[1].Rows[0]["ltd_dflt_dlvry_typ"].ToString();
                        //sale_Amount = ltd_tckt_pln_prc + dlvry_price +Convert.ToDecimal(ds_ub1.Tables[3].Rows[0]["bskt_amt"]);
                        sale_Amount = Convert.ToDecimal(ds_ub1.Tables[3].Rows[0]["bskt_amt"]);
                        Expired = ds_ub1.Tables[3].Rows[0]["Expired"].ToString();
                        gn_cnt_dt = ds_ub1.Tables[7];
                        if (Expired == "Y")
                        {
                            suppdbdetails1.Error = "Reserved Seat is expired";
                        }

                        DataTable tckt_dt = new DataTable();
                        tckt_dt = ds_ub1.Tables[6];
                        if (tckt_dt.Rows.Count > 0)
                        {
                            for (int r = 0; r < tckt_dt.Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_sales_ltd_tckt_dtls rps_Oth_Srv_Sales_Ltd_Tckt_Dtls = new CartDetails.rps_oth_srv_sales_ltd_tckt_dtls();
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.oth_srl_num = "1";
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.tckt_srl = r + 1;
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.bskt_itm_id = tckt_dt.Rows[r]["bskt_itm_id"].ToString();
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.seat_area_nam = WKG.General.Extensions.FormatUserInput(tckt_dt.Rows[r]["area_nam"].ToString());
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.seat_id = tckt_dt.Rows[r]["tckt_id"].ToString();
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.seat_part1 = WKG.General.Extensions.FormatUserInput(tckt_dt.Rows[r]["tckt_part1"].ToString());
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.seat_part2 = WKG.General.Extensions.FormatUserInput(tckt_dt.Rows[r]["tckt_part2"].ToString());
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.seat_restrct_vw = Convert.ToBoolean(tckt_dt.Rows[r]["rstrctd_view"]) == false ? "N" : "Y";
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.seat_restrct_desc = WKG.General.Extensions.FormatUserInput(tckt_dt.Rows[r]["rstrctd_desc"].ToString());
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.tckt_price = tckt_dt.Rows[r]["sell_price"].ToString();
                                rps_Oth_Srv_Sales_Ltd_Tckt_Dtls.face_value = tckt_dt.Rows[r]["face_value"].ToString();
                                _Oth_Srv_Sales_Ltd_Tckt_Dtls.Add(rps_Oth_Srv_Sales_Ltd_Tckt_Dtls);
                                sale_qty = sale_qty + 1;
                            }
                        }
                    }
                    else if (i.SuppMapId == "TUI")
                    {
                        string query_tui = $"SELECT * FROM rps_supp_srv_mast srv " +
                            "INNER JOIN rps_bcv_tmpl_dtls bcv ON bcv.cust_cd = 'IN' WHERE srv.anc_id='" + Ancillary_id + "'" +
                            $"SELECT web_emp_cd FROM wkg_cntrl_param_mast;" +
                            "select cust_cd FROM wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "'" +
                            "SELECT * FROM wkg_tui_bskt_dtls where bskt_id='" + i.TourDtls.BasketId + "';" +
                            "SELECT * FROM wkg_tui_bskt_tckt_dtls  where bskt_id='" + i.TourDtls.BasketId + "';" +
                            "SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 FROM rps_supp_cntnt_dtls where anc_id='" + Ancillary_id + "';";
                        DataSet ds_ub1 = await this.DBUtils(true).GetDataSetAsync(query_tui, dbParamters);
                        emp_cd = ds_ub1.Tables[1].Rows[0]["web_emp_cd"].ToString();
                        cust_cd = ds_ub1.Tables[2].Rows[0]["cust_cd"].ToString();
                        sup_dt = ds_ub1.Tables[0];
                        tckt_dts = ds_ub1.Tables[4];
                        gn_cnt_dt = ds_ub1.Tables[5];
                        sale_Amount = Convert.ToDecimal(ds_ub1.Tables[3].Rows[0]["bskt_amt"].ToString());
                        if (ds_ub1.Tables[4].Rows.Count > 0)
                        {
                            for (int r = 0; r < ds_ub1.Tables[4].Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_diffrt_dtls oth_Srv_Diffrt_Dtls = new CartDetails.rps_oth_srv_diffrt_dtls();
                                oth_Srv_Diffrt_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                oth_Srv_Diffrt_Dtls.oth_srl_num = "1";
                                oth_Srv_Diffrt_Dtls.diffrt_cd = ds_ub1.Tables[4].Rows[r]["diff_code"].ToString();
                                oth_Srv_Diffrt_Dtls.prod_qty = ds_ub1.Tables[4].Rows[r]["tckt_qty"].ToString();
                                oth_Srv_Diffrt_Dtls.prod_rt = ds_ub1.Tables[4].Rows[r]["tckt_sell_rate"].ToString();
                                oth_Srv_Diffrt_Dtls.SuppMapId = i.SuppMapId;
                                _Oth_Srv_Diffrt_Dtls.Add(oth_Srv_Diffrt_Dtls);
                                sale_qty = sale_qty + Convert.ToInt32(ds_ub1.Tables[4].Rows[r]["tckt_qty"]);
                                //sale_Amount = sale_Amount + Convert.ToDecimal(ds_ub1.Tables[4].Rows[r]["tckt_sell_rate"].ToString());
                            }
                        }
                        if (ds_ub1.Tables[3].Rows.Count > 0)
                        {
                            for (int r = 0; r < ds_ub1.Tables[3].Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_sales_tui_dtls rps_oth_srv_sales_tui_dtls = new CartDetails.rps_oth_srv_sales_tui_dtls();
                                rps_oth_srv_sales_tui_dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                rps_oth_srv_sales_tui_dtls.oth_srl_num = "1";
                                rps_oth_srv_sales_tui_dtls.tot_tckt_price = ds_ub1.Tables[3].Rows[r]["bskt_amt"].ToString();
                                rps_oth_srv_sales_tui_dtls.rsrv_bskt_id = ds_ub1.Tables[3].Rows[r]["bskt_id"].ToString();
                                rps_oth_srv_sales_tui_dtls.prod_id = ds_ub1.Tables[3].Rows[r]["prod_id"].ToString();
                                rps_oth_srv_sales_tui_dtls.pckp_id = ds_ub1.Tables[3].Rows[r]["pckp_id"].ToString();
                                rps_oth_srv_sales_tui_dtls.pckp_loc_nam = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_loc_nam"].ToString());
                                rps_oth_srv_sales_tui_dtls.pckp_lat = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_lat"].ToString());
                                rps_oth_srv_sales_tui_dtls.pckp_lon = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_lon"].ToString());
                                rps_oth_srv_sales_tui_dtls.tckt_typ_cd = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["tckt_typ_cd"].ToString());
                                rps_oth_srv_sales_tui_dtls.tckt_typ_nam = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["tckt_typ_nam"].ToString());
                                rps_oth_srv_sales_tui_dtls.slot_tm = ds_ub1.Tables[3].Rows[r]["slot_tm"].ToString();
                                if (ds_ub1.Tables[4].Rows.Count > 0)
                                {
                                    rps_oth_srv_sales_tui_dtls.tour_dt = ds_ub1.Tables[4].Rows[r]["tckt_date"].ToString();
                                    rps_oth_srv_sales_tui_dtls.tour_tm = ds_ub1.Tables[4].Rows[r]["tckt_time"].ToString();
                                }
                                rps_Oth_Srv_Sales_tui_Dtls1.Add(rps_oth_srv_sales_tui_dtls);
                            }
                        }
                        if (ds_ub1.Tables[4].Rows.Count > 0)
                        {
                            for (int r = 0; r < ds_ub1.Tables[4].Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_sales_tui_tckt_dtls rps_oth_srv_sales_tui_tckt_dtls = new CartDetails.rps_oth_srv_sales_tui_tckt_dtls();
                                rps_oth_srv_sales_tui_tckt_dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.oth_srl_num = "1";
                                rps_oth_srv_sales_tui_tckt_dtls.tckt_srl = (r + 1).ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.tckt_typ = ds_ub1.Tables[4].Rows[r]["tckt_typ"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.diff_code = ds_ub1.Tables[4].Rows[r]["diff_code"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.diff_id = ds_ub1.Tables[4].Rows[r]["diff_id"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.tckt_qty = ds_ub1.Tables[4].Rows[r]["tckt_qty"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.tckt_sell_rate = ds_ub1.Tables[4].Rows[r]["tckt_sell_rate"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.tckt_sale_amt = ds_ub1.Tables[4].Rows[r]["tckt_sale_amt"].ToString();
                                rps_oth_srv_sales_tui_tckt_dtls.OfflnCnclPlcy = i.TourDtls.OfflnCnclPlcy == null ? "" : WKG.General.Extensions.FormatUserInput(i.TourDtls.OfflnCnclPlcy.ToString());
                                rps_oth_srv_sales_tui_tckt_dtls.OfflnCnclRfnd = i.TourDtls.OfflnCnclRfnd == null ? "" : WKG.General.Extensions.FormatUserInput(i.TourDtls.OfflnCnclRfnd.ToString());
                                rps_oth_srv_sales_tui_tckt_dtls.OnlnCnclPlcy = i.TourDtls.OnlnCnclPlcy == null ? "" : WKG.General.Extensions.FormatUserInput(i.TourDtls.OnlnCnclPlcy.ToString());
                                rps_oth_srv_sales_tui_tckt_dtls.rsrv_itm_id = ds_ub1.Tables[4].Rows[r]["bskt_itm_id"].ToString();
                                _Oth_Srv_Sales_tui_Tckt_Dtls.Add(rps_oth_srv_sales_tui_tckt_dtls);
                            }
                        }
                        if (i.TourDtls.GuestInfo != null)
                        {
                            if (i.TourDtls.GuestInfo.Count > 0)
                            {
                                foreach (var gsinf in i.TourDtls.GuestInfo)
                                {
                                    CartDetails.rps_oth_srv_sales_tui_extra_info rps_Oth_Srv_Sales_Tui_Extra_Info = new CartDetails.rps_oth_srv_sales_tui_extra_info();
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.oth_srl_num = "1";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld = "0";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_id = WKG.General.Extensions.FormatUserInput(gsinf.ExtraId);
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_val = WKG.General.Extensions.FormatUserInput(gsinf.ExtraValue);
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_title = WKG.General.Extensions.FormatUserInput(gsinf.ExtraTitle) ?? "";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_nam = WKG.General.Extensions.FormatUserInput(gsinf.ExtraName) ?? "";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_ptrn = WKG.General.Extensions.FormatUserInput(gsinf.Pattern) ?? "";
                                    oth_Srv_Sales_Tui_Extra_Infos.Add(rps_Oth_Srv_Sales_Tui_Extra_Info);

                                }
                            }
                        }
                        if (i.TourDtls.ExtraInfo != null)
                        {
                            if (i.TourDtls.ExtraInfo.Count > 0)
                            {
                                foreach (var gsinf in i.TourDtls.ExtraInfo)
                                {
                                    CartDetails.rps_oth_srv_sales_tui_extra_info rps_Oth_Srv_Sales_Tui_Extra_Info = new CartDetails.rps_oth_srv_sales_tui_extra_info();
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.oth_srl_num = "1";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld = "1";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_id = WKG.General.Extensions.FormatUserInput(gsinf.ExtraId);
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_val = WKG.General.Extensions.FormatUserInput(gsinf.ExtraValue);
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_title = WKG.General.Extensions.FormatUserInput(gsinf.ExtraTitle) ?? "";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_nam = WKG.General.Extensions.FormatUserInput(gsinf.ExtraName) ?? "";
                                    rps_Oth_Srv_Sales_Tui_Extra_Info.extra_fld_ptrn = WKG.General.Extensions.FormatUserInput(gsinf.Pattern) ?? "";
                                    oth_Srv_Sales_Tui_Extra_Infos.Add(rps_Oth_Srv_Sales_Tui_Extra_Info);
                                }
                            }
                        }
                        if (i.TourDtls.PrtcpntInfo != null)
                        {
                            if (i.TourDtls.PrtcpntInfo.Count > 0)
                            {
                                foreach (var gsinf in i.TourDtls.PrtcpntInfo)
                                {
                                    int pt = 1;
                                    foreach (var prtcp in gsinf.PrtcpntItemInfo)
                                    {
                                        foreach (var item2 in prtcp.TicketPrtcpntDtls)
                                        {
                                            CartDetails.rps_oth_srv_sales_tui_prtcpnt_info rps_Oth_Srv_Sales_Tui_Prtcpnt_Info = new CartDetails.rps_oth_srv_sales_tui_prtcpnt_info();
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.oth_srl_num = "1";
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.cnfm_itm_uuid = WKG.General.Extensions.FormatUserInput(gsinf.BasketItemId);
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.tckt_srl = WKG.General.Extensions.FormatUserInput(prtcp.TicketSrl);
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.prtcpnt_fld_id = WKG.General.Extensions.FormatUserInput(item2.PrtcpntId);
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.prtcpnt_fld_val = WKG.General.Extensions.FormatUserInput(item2.PrtcpntValue);
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.prtcpnt_title = WKG.General.Extensions.FormatUserInput(item2.PrtcpntTitle) ?? "";
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.prtcpnt_fld_nam = WKG.General.Extensions.FormatUserInput(item2.PrtcpntName) ?? "";
                                            rps_Oth_Srv_Sales_Tui_Prtcpnt_Info.prtcpnt_fld_ptrn = WKG.General.Extensions.FormatUserInput(item2.Pattern) ?? "";
                                            oth_Srv_Sales_Tui_Prtcpnt_Infos.Add(rps_Oth_Srv_Sales_Tui_Prtcpnt_Info);
                                            pt++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (i.SuppMapId == General.Common.SupplierMapId.Bigbus || i.SuppMapId == General.Common.SupplierMapId.GoldenTours || i.SuppMapId == General.Common.SupplierMapId.ToothBus)
                    {
                        string query_tui = $"SELECT * FROM rps_supp_srv_mast srv " +
                            "INNER JOIN rps_bcv_tmpl_dtls bcv ON bcv.cust_cd = 'IN' WHERE srv.anc_id='" + Ancillary_id + "'" +
                            $"SELECT web_emp_cd FROM wkg_cntrl_param_mast;" +
                            "select cust_cd FROM wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "'" +
                            "SELECT * FROM wkg_bg_bskt_dtls where bskt_id='" + i.TourDtls.BasketId + "';" +
                            "SELECT diff_cd,count(*)prod_qty,tckt_sell_rate FROM wkg_bg_bskt_tckt_dtls  where bskt_id='" + i.TourDtls.BasketId + "'  GROUP BY diff_cd,tckt_sell_rate;" +
                            "SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 FROM rps_supp_cntnt_dtls where anc_id='" + Ancillary_id + "';" +
                            "SELECT * FROM wkg_bg_bskt_tckt_dtls WHERE bskt_id='" + i.TourDtls.BasketId + "';";
                        DataSet ds_ub1 = await this.DBUtils(true).GetDataSetAsync(query_tui, dbParamters);
                        emp_cd = ds_ub1.Tables[1].Rows[0]["web_emp_cd"].ToString();
                        cust_cd = ds_ub1.Tables[2].Rows[0]["cust_cd"].ToString();
                        sup_dt = ds_ub1.Tables[0];
                        gn_cnt_dt = ds_ub1.Tables[5];
                        sale_Amount = Convert.ToDecimal(ds_ub1.Tables[3].Rows[0]["bskt_amt"].ToString());
                        if (ds_ub1.Tables[4].Rows.Count > 0)
                        {
                            for (int r = 0; r < ds_ub1.Tables[4].Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_diffrt_dtls oth_Srv_Diffrt_Dtls = new CartDetails.rps_oth_srv_diffrt_dtls();
                                oth_Srv_Diffrt_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                oth_Srv_Diffrt_Dtls.oth_srl_num = "1";
                                oth_Srv_Diffrt_Dtls.diffrt_cd = ds_ub1.Tables[4].Rows[r]["diff_cd"].ToString();
                                oth_Srv_Diffrt_Dtls.prod_qty = ds_ub1.Tables[4].Rows[r]["prod_qty"].ToString();
                                oth_Srv_Diffrt_Dtls.prod_rt = ds_ub1.Tables[4].Rows[r]["tckt_sell_rate"].ToString();
                                oth_Srv_Diffrt_Dtls.SuppMapId = i.SuppMapId;
                                _Oth_Srv_Diffrt_Dtls.Add(oth_Srv_Diffrt_Dtls);
                                sale_qty = sale_qty + Convert.ToInt32(ds_ub1.Tables[4].Rows[r]["prod_qty"].ToString());
                                //sale_Amount= sale_Amount+ Convert.ToDecimal(ds_ub1.Tables[4].Rows[r]["tckt_sell_rate"].ToString());
                            }
                        }
                        if (ds_ub1.Tables[3].Rows.Count > 0)
                        {
                            for (int r = 0; r < ds_ub1.Tables[3].Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_sales_bg_dtls _Oth_Srv_Sales_Bg_Dtls = new CartDetails.rps_oth_srv_sales_bg_dtls();
                                _Oth_Srv_Sales_Bg_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                _Oth_Srv_Sales_Bg_Dtls.oth_srl_num = "1";
                                _Oth_Srv_Sales_Bg_Dtls.bskt_amt = sale_Amount.ToString();
                                _Oth_Srv_Sales_Bg_Dtls.prod_id = i.TourDtls.ProductId.ToString();
                                _Oth_Srv_Sales_Bg_Dtls.bskt_id = i.TourDtls.BasketId.ToString();
                                _Oth_Srv_Sales_Bg_Dtls.pckp_id = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_id"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.bskt_aval_id = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["bskt_aval_id"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.pckp_loc_nam = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_loc_nam"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.pckp_loc_addr = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_loc_addr"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.pckp_lat = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_lat"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.pckp_lon = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["pckp_lon"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.offln_cncl_plcy = i.TourDtls.OfflnCnclPlcy == null ? "" : i.TourDtls.OfflnCnclPlcy;
                                _Oth_Srv_Sales_Bg_Dtls.offln_cncl_rfnd = i.TourDtls.OfflnCnclRfnd == null ? "" : i.TourDtls.OfflnCnclRfnd;
                                _Oth_Srv_Sales_Bg_Dtls.onln_cncl_plcy = i.TourDtls.OnlnCnclPlcy == null ? "" : i.TourDtls.OnlnCnclPlcy;

                                _Oth_Srv_Sales_Bg_Dtls.supp_map_id = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["supp_map_id"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.vntrt_optn_id = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["vntrt_optn_id"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.tckt_dt = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["tckt_dt"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.tckt_tm = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["tckt_tm"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.onln_cncl_ind = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["onln_cncl_ind"].ToString() == "True" ? "1" : "0");
                                _Oth_Srv_Sales_Bg_Dtls.onln_cncl_hr_day = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["onln_cncl_hr_day"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.onln_cncl_tm = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["onln_cncl_tm"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.mtng_pnt = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["mtng_pnt"].ToString());
                                _Oth_Srv_Sales_Bg_Dtls.bskt_exp_dttm = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[3].Rows[r]["bskt_exp_dttm"].ToString());
                                rps_Oth_Srv_Sales_bg_Dtls1.Add(_Oth_Srv_Sales_Bg_Dtls);
                            }
                        }
                        if (ds_ub1.Tables[6].Rows.Count > 0)
                        {
                            for (int r = 0; r < ds_ub1.Tables[6].Rows.Count; r++)
                            {
                                CartDetails.rps_oth_srv_sales_bg_tckt_dtls _Oth_Srv_Sales_Bg_tckt_Dtls = new CartDetails.rps_oth_srv_sales_bg_tckt_dtls();
                                _Oth_Srv_Sales_Bg_tckt_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                                _Oth_Srv_Sales_Bg_tckt_Dtls.oth_srl_num = "1";
                                _Oth_Srv_Sales_Bg_tckt_Dtls.tckt_srl = (r + 1).ToString();
                                _Oth_Srv_Sales_Bg_tckt_Dtls.bskt_itm_id = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[6].Rows[r]["bskt_itm_id"].ToString());
                                _Oth_Srv_Sales_Bg_tckt_Dtls.bskt_itm_supp_ref = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[6].Rows[r]["bskt_itm_supp_ref"].ToString());
                                _Oth_Srv_Sales_Bg_tckt_Dtls.diff_cd = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[6].Rows[r]["diff_cd"].ToString());
                                _Oth_Srv_Sales_Bg_tckt_Dtls.diff_id = WKG.General.Extensions.FormatUserInput(ds_ub1.Tables[6].Rows[r]["diff_id"].ToString());
                                _Oth_Srv_Sales_Bg_tckt_Dtls.tckt_sell_rate = ds_ub1.Tables[6].Rows[r]["tckt_sell_rate"].ToString();
                                _Oth_Srv_Sales_bg_Tckt_Dtls.Add(_Oth_Srv_Sales_Bg_tckt_Dtls);
                            }
                        }
                    }
                    else if (i.SuppMapId == "LP")
                    {
                        string query_tui = $"SELECT * FROM rps_supp_srv_mast srv " +
                              "INNER JOIN rps_bcv_tmpl_dtls bcv ON bcv.cust_cd = 'IN' WHERE srv.anc_id='" + Ancillary_id + "'" +
                              $"SELECT web_emp_cd FROM wkg_cntrl_param_mast;" +
                              "select cust_cd FROM wkg_pos_ssm_config WHERE  ssm_id='" + input.SSMId + "'" +
                              "SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 FROM rps_supp_cntnt_dtls where anc_id='" + Ancillary_id + "';";
                        DataSet ds_ub1 = await this.DBUtils(true).GetDataSetAsync(query_tui, dbParamters);
                        emp_cd = ds_ub1.Tables[1].Rows[0]["web_emp_cd"].ToString();
                        cust_cd = ds_ub1.Tables[2].Rows[0]["cust_cd"].ToString();
                        sup_dt = ds_ub1.Tables[0];
                        gn_cnt_dt = ds_ub1.Tables[3];
                        foreach (var lpitem in i.TourPassDtls.DiffDtls)
                        {
                            CartDetails.rps_oth_srv_diffrt_dtls oth_Srv_Diffrt_Dtls = new CartDetails.rps_oth_srv_diffrt_dtls();
                            oth_Srv_Diffrt_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                            oth_Srv_Diffrt_Dtls.oth_srl_num = "1";
                            oth_Srv_Diffrt_Dtls.diffrt_cd = lpitem.id;
                            oth_Srv_Diffrt_Dtls.prod_qty = lpitem.qty;
                            oth_Srv_Diffrt_Dtls.prod_rt = lpitem.price;
                            _Oth_Srv_Diffrt_Dtls.Add(oth_Srv_Diffrt_Dtls);
                            sale_qty = sale_qty + Convert.ToInt32(lpitem.qty);
                            sale_Amount = sale_Amount + Convert.ToDecimal(Convert.ToDecimal(lpitem.qty) * Convert.ToDecimal(lpitem.price));
                        }

                        CartDetails.rps_oth_srv_sales_lp_dtls rps_Oth_Srv_Sales_Lp_Dtls = new CartDetails.rps_oth_srv_sales_lp_dtls();
                        rps_Oth_Srv_Sales_Lp_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        rps_Oth_Srv_Sales_Lp_Dtls.oth_srl_num = "1";
                        rps_Oth_Srv_Sales_Lp_Dtls.prod_id = i.TourPassDtls.ProductId;
                        rps_Oth_Srv_Sales_Lp_Dtls.offln_cncl_plcy = i.TourPassDtls.OfflnCnclPlcy == null ? "" : i.TourPassDtls.OfflnCnclPlcy;
                        rps_Oth_Srv_Sales_Lp_Dtls.offln_cncl_rfnd = i.TourPassDtls.OfflnCnclRfnd == null ? "" : i.TourPassDtls.OfflnCnclRfnd;
                        rps_Oth_Srv_Sales_lp_Dtls1.Add(rps_Oth_Srv_Sales_Lp_Dtls);
                    }
                    else if (i.SuppMapId == SupplierMapId.Distribusion)
                    {
                        string reservationId = i.DBDtls.RsvnId.Replace("'", "''");
                        string dbQuery = $@"SELECT * FROM rps_supp_srv_mast srv
                                         INNER JOIN rps_bcv_tmpl_dtls bcv ON bcv.cust_cd = 'IN' WHERE srv.anc_id='{Ancillary_id}';
                                         SELECT web_emp_cd FROM wkg_cntrl_param_mast;
                                         select cust_cd FROM wkg_pos_ssm_config WHERE  ssm_id='{input.SSMId}';
                                         SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 
                                         FROM rps_supp_cntnt_dtls where anc_id='{Ancillary_id}';
                                         SELECT rsvn_psngr_pax FROM wkg_dstrbsn_rsvn_dtls WHERE rsvn_id = '{reservationId}';";
                        var db_ds = await DBUtils(true).GetDataSetAsync(dbQuery, null);
                        sup_dt = db_ds.Tables[0];
                        emp_cd = db_ds.Tables[1].Rows[0]["web_emp_cd"].ToString();
                        cust_cd = db_ds.Tables[2].Rows[0]["cust_cd"].ToString();
                        gn_cnt_dt = db_ds.Tables[3];
                        sale_qty = int.Parse(db_ds.Tables[4].Rows[0]["rsvn_psngr_pax"].ToString());
                        sale_Amount = decimal.Parse(i.Amount);
                        string othSrvReqNo = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        dbInsertQuery += $@"
                                            INSERT INTO rps_oth_srv_sales_db_dtls (Oth_srv_rqst_num,oth_srl_num,rsvn_id,bkng_id,crrg_id,crrg_vhcl_typ,dprt_stn,arvl_stn,dprt_dttm,arvl_dttm,
                                            rtrn_dprt_dttm,rtrn_arvl_dttm,fare_cd,fare_nam,bkng_tot,bkng_psngr_tot,bkng_psngr_pax,bkng_extra_tot,tckt_avlbl,bkng_amndbl,crrg_bkng_no,bkng_stat,stat_mod_dttm,
                                            mod_dttm,mod_by_usr_cd)
                                            SELECT '{othSrvReqNo}',1,rsvn_id,NULL,crrg_id,crrg_vhcl_typ,dprt_stn,arvl_stn,dprt_dttm,arvl_dttm,rtrn_dprt_dttm,rtrn_arvl_dttm,fare_cd,fare_nam,rsvn_tot,
                                            rsvn_psngr_tot,rsvn_psngr_pax,rsvn_extra_tot,tckt_avlbl,bkng_amndbl,NULL,NULL,NULL,GETDATE(),'{emp_cd}'
                                            FROM wkg_dstrbsn_rsvn_dtls WHERE rsvn_id = '{reservationId}';

                                            INSERT INTO rps_oth_srv_sales_db_psngr_dtls (Oth_srv_rqst_num, oth_srl_num, psngr_no, fld_id, fld_val, fld_txt)
                                            SELECT '{othSrvReqNo}', 1, psngr_no, fld_id, fld_val, fld_txt FROM wkg_dstrbsn_rsvn_psngr_dtls 
                                            WHERE rsvn_id = '{reservationId}';

                                            INSERT INTO rps_oth_srv_sales_db_bkng_dtls (Oth_srv_rqst_num,oth_srl_num,fld_id,fld_val,fld_txt)
                                            SELECT '{othSrvReqNo}',1,fld_id,fld_val,fld_txt FROM wkg_dstrbsn_rsvn_bkng_dtls WHERE rsvn_id = '{reservationId}';

                                            INSERT INTO rps_oth_srv_sales_db_extra_dtls (Oth_srv_rqst_num,oth_srl_num,fld_id,fld_qty,fld_txt,fld_prc_per_qty)
                                            SELECT '{othSrvReqNo}',1,fld_id,fld_qty,fld_txt,fld_prc_per_qty FROM wkg_dstrbsn_rsvn_extra_dtls WHERE rsvn_id = '{reservationId}';

                                            INSERT INTO rps_oth_srv_sales_db_sgmnt_dtls (Oth_srv_rqst_num,oth_srl_num,sgmnt_srl,crrg_id,
                                            crrg_vhcl_typ,dprt_stn,arvl_stn,dprt_dttm,arvl_dttm,wait_tm_hr,wait_tm_min)
                                            SELECT '{othSrvReqNo}',1,sgmnt_srl,crrg_id,crrg_vhcl_typ,dprt_stn,arvl_stn,dprt_dttm,arvl_dttm,wait_tm_hr,wait_tm_min 
                                            FROM wkg_dstrbsn_rsvn_sgmnt_dtls WHERE rsvn_id = '{reservationId}';

                                            INSERT INTO rps_oth_srv_sales_db_ftrs (Oth_srv_rqst_num,oth_srl_num,ftrs_srl,ftrs_id,ftrs_cd,ftrs_nam,ftrs_desc)
                                            SELECT '{othSrvReqNo}',1,ftrs_srl,ftrs_id,ftrs_cd,ftrs_nam,ftrs_desc FROM wkg_dstrbsn_rsvn_ftrs WHERE rsvn_id = '{reservationId}';
                                           ";
                    }
                    else if (i.SuppMapId == SupplierMapId.NationalExpress)
                    {

                        CoachBookingDtls CoachBookingDtls = new CoachBookingDtls();
                        CoachBookingDtls = i.CoachDtls;

                        // In the NX API, passenger counts for both outbound and inbound journeys
                        // are fixed and not subject to modification. Consequently, the sale quantity
                        // is utilized directly as the outbound passenger count.
                        var TotalQty = CoachBookingDtls.Diff
                            .GroupBy(i => i.JrnyTyp)
                            .First()
                            .Select(r => r.DiffQty).Sum(qty => int.TryParse(qty, out var parsedQty) ? parsedQty : 0);

                        string nxSelectQry = $@"SELECT CASE WHEN ISNULL(anc_onln_stat,'N')='N' AND ISNULL(anc_grnte_typ,'P')='P' THEN 'S'ELSE 'E' END status,map_id1,map_id2 
                                            FROM rps_supp_cntnt_dtls where anc_id='{Ancillary_id}';";

                        var db_ds = await DBUtils(true).GetDataSetAsync(nxSelectQry, null);
                        gn_cnt_dt = db_ds.Tables[0];
                        sale_qty = TotalQty;
                        sale_Amount = decimal.Parse(i.Amount);
                        cust_cd = input.Custcd;
                        string othSrvReqNo = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        nxQuery = new StringBuilder();
                        if (CoachBookingDtls != null)
                        {
                            string jrnyType = CoachBookingDtls.JrnyTyp.ToUpper();
                            string jDtlsJson = JsonConvert.SerializeObject(CoachBookingDtls.Jdtls);

                            nxDBParamters.Add("@Oth_srv_rqst_num", othSrvReqNo);
                            nxDBParamters.Add("@oth_srl_num", "1");
                            nxDBParamters.Add("@jrny_typ", jrnyType);
                            nxDBParamters.Add("@fare_offr_id", CoachBookingDtls.FareOfferID);
                            nxDBParamters.Add("@fare_cd", CoachBookingDtls.FareCode);
                            nxDBParamters.Add("@tot_amt", i.Amount);
                            nxDBParamters.Add("@jdtls", jDtlsJson);
                            nxDBParamters.Add("@mod_by_usr_cd", emp_cd);

                            nxQuery.Append($@"INSERT INTO rps_oth_srv_sales_coach_dtls(Oth_srv_rqst_num,oth_srl_num,jrny_typ,
                                               fare_offr_id,fare_cd,tckt_no,tot_amt,qr_cd,jdtls,mod_dttm,mod_by_usr_cd)
                                               VALUES(@Oth_srv_rqst_num,@oth_srl_num,@jrny_typ,@fare_offr_id,@fare_cd,null,
                                               @tot_amt,null,@jdtls,GETDATE(),@mod_by_usr_cd);");

                            if (CoachBookingDtls.Stop != null)
                            {
                                int nxCnt = 1;
                                foreach (var item in CoachBookingDtls.Stop)
                                {
                                    string stopJrnyType = item.JrnyTyp.ToUpper();
                                    string stopJdtlsJson = JsonConvert.SerializeObject(item.Jdtls);

                                    nxDBParamters.Add($"@stp_jrny_typ{nxCnt}", stopJrnyType);
                                    nxDBParamters.Add($"@stop_srl{nxCnt}", item.StopSrl);
                                    nxDBParamters.Add($"@dprt_loc_cd{nxCnt}", item.DprtLocCd);
                                    nxDBParamters.Add($"@arvl_loc_cd{nxCnt}", item.ArvlLocCd);
                                    nxDBParamters.Add($"@dprt_dttm{nxCnt}", item.DprtDttm);
                                    nxDBParamters.Add($"@stp_jdtls{nxCnt}", stopJdtlsJson);

                                    nxQuery.Append($@"INSERT INTO rps_oth_srv_sales_coach_stop_dtls(Oth_srv_rqst_num,oth_srl_num,jrny_typ,stop_srl,
                                                        dprt_loc_cd,arvl_loc_cd,dprt_dttm,jdtls,mod_dttm,mod_by_usr_cd)
                                                        VALUES(@Oth_srv_rqst_num,@oth_srl_num,@stp_jrny_typ{nxCnt},@stop_srl{nxCnt},@dprt_loc_cd{nxCnt},
                                                        @arvl_loc_cd{nxCnt},@dprt_dttm{nxCnt},@stp_jdtls{nxCnt},GETDATE(),@mod_by_usr_cd);");

                                    nxCnt++;
                                }

                                if (CoachBookingDtls.JrnyTyp.ToUpper() == "O")
                                {
                                    string DprtCodeOP = CoachBookingDtls?.Stop?.OrderBy(stp => stp.StopSrl)?.FirstOrDefault()?.DprtLocCd;
                                    string ArrCodeOP = CoachBookingDtls?.Stop?.OrderBy(stp => stp.StopSrl)?.LastOrDefault()?.ArvlLocCd;

                                    nxDBParamters.Add($"@DprtCodeOP", DprtCodeOP);
                                    nxDBParamters.Add($"@ArrCodeOP", ArrCodeOP);
                                    nxDBParamters.Add($"@stp_jdtls_OP", DBNull.Value);

                                    nxQuery.Append($@"INSERT INTO rps_oth_srv_sales_coach_stop_dtls(Oth_srv_rqst_num,oth_srl_num,jrny_typ,stop_srl,
                                                      dprt_loc_cd,arvl_loc_cd,dprt_dttm,jdtls,mod_dttm,mod_by_usr_cd)
                                                      VALUES (@Oth_srv_rqst_num,@oth_srl_num,'I','1',@ArrCodeOP,@DprtCodeOP,NULL,
                                                      @stp_jdtls_OP,GETDATE(), @mod_by_usr_cd);");
                                }

                            }
                            if (CoachBookingDtls.Diff != null)
                            {
                                int outCnt = 1;
                                int inCnt = 1;
                                foreach (var item in CoachBookingDtls.Diff)
                                {
                                    string diffJrnyType = item.JrnyTyp.ToUpper();
                                    int serial = (diffJrnyType == "O") ? outCnt++ : inCnt++;

                                    nxDBParamters.Add($"@diff_jrny_typ{diffJrnyType}{serial}", diffJrnyType);
                                    nxDBParamters.Add($"@diff_srl{diffJrnyType}{serial}", serial);
                                    nxDBParamters.Add($"@diff_cd{diffJrnyType}{serial}", item.DiffCd);
                                    nxDBParamters.Add($"@diff_qty{diffJrnyType}{serial}", item.DiffQty);

                                    nxQuery.Append($@"INSERT INTO rps_oth_srv_sales_coach_diff_dtls(Oth_srv_rqst_num,oth_srl_num,jrny_typ,
                                                        diff_srl,diff_cd,diff_qty,mod_dttm,mod_by_usr_cd)
                                                        VALUES(@Oth_srv_rqst_num,@oth_srl_num,@diff_jrny_typ{diffJrnyType}{serial},@diff_srl{diffJrnyType}{serial},@diff_cd{diffJrnyType}{serial},
                                                        @diff_qty{diffJrnyType}{serial},GETDATE(),@mod_by_usr_cd);");
                                }

                                if (CoachBookingDtls.JrnyTyp.ToUpper() == "O")
                                {
                                    foreach (var item in CoachBookingDtls.Diff)
                                    {
                                        string diffJrnyType = "I";
                                        int serial = inCnt++;

                                        nxDBParamters.Add($"@diff_srl{diffJrnyType}{serial}", serial);
                                        nxDBParamters.Add($"@diff_cd{diffJrnyType}{serial}", item.DiffCd);
                                        nxDBParamters.Add($"@diff_qty{diffJrnyType}{serial}", item.DiffQty);

                                        nxQuery.Append($@"INSERT INTO rps_oth_srv_sales_coach_diff_dtls(Oth_srv_rqst_num,oth_srl_num,jrny_typ,
                                                        diff_srl,diff_cd,diff_qty,mod_dttm,mod_by_usr_cd)
                                                        VALUES(@Oth_srv_rqst_num,@oth_srl_num,'I',@diff_srl{diffJrnyType}{serial},@diff_cd{diffJrnyType}{serial},
                                                        @diff_qty{diffJrnyType}{serial},GETDATE(),@mod_by_usr_cd);");
                                    }
                                }
                            }
                            if (CoachBookingDtls.Extra != null)
                            {
                                int outCnt = 1;
                                int inCnt = 1;
                                foreach (var item in CoachBookingDtls.Extra)
                                {
                                    string extraJrnyType = item.JrnyTyp.ToUpper();
                                    int serial = (extraJrnyType == "O") ? outCnt++ : inCnt++;
                                    string extraJdtlsJson = JsonConvert.SerializeObject(item.Jdtls);

                                    nxDBParamters.Add($"@extra_jrny_typ{extraJrnyType}{serial}", extraJrnyType);
                                    nxDBParamters.Add($"@extra_srl{extraJrnyType}{serial}", serial);
                                    nxDBParamters.Add($"@extra_cd{extraJrnyType}{serial}", item.ExtraCd);
                                    nxDBParamters.Add($"@extra_qty{extraJrnyType}{serial}", item.ExtraQty);
                                    nxDBParamters.Add($"@extra_amt{extraJrnyType}{serial}", item.ExtraAmt);
                                    nxDBParamters.Add($"@extrajdtls{extraJrnyType}{serial}", extraJdtlsJson);

                                    nxQuery.Append($@"INSERT INTO rps_oth_srv_sales_coach_extra_dtls(Oth_srv_rqst_num,oth_srl_num,jrny_typ,extra_srl,
                                                        extra_cd,extra_qty,extra_amt,jdtls,mod_dttm,mod_by_usr_cd)
                                                        VALUES(@Oth_srv_rqst_num,@oth_srl_num,@extra_jrny_typ{extraJrnyType}{serial},@extra_srl{extraJrnyType}{serial},@extra_cd{extraJrnyType}{serial},
                                                        @extra_qty{extraJrnyType}{serial},@extra_amt{extraJrnyType}{serial},@extrajdtls{extraJrnyType}{serial},GETDATE(),@mod_by_usr_cd);");
                                }
                            }
                        }
                    }

                    pay_Dtls.emp_cd = emp_cd;
                    if (i.SuppMapId == "UB" || i.SuppMapId == "MJ")
                    {
                        if (ds_ub.Tables[0].Rows.Count == 0)
                        {
                            throw new Exception("Invalid Session Id.");
                        }
                    }

                    CartDetails.rps_oth_srv_sales_dtls rps_Oth_Srv_Sales_Dtls = new CartDetails.rps_oth_srv_sales_dtls();
                    suppdbdetails1.OthSrvRqstNo = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                    suppdbdetails1.Sale_ref = sale_ref;
                    suppdbdetails1.req_count = cnt;
                    rps_Oth_Srv_Sales_Dtls.bkng_fee = i.BkngFee;
                    suppdbdetails1.PickUpDt = "";
                    rps_Oth_Srv_Sales_Dtls.proj_cd = "";
                    rps_Oth_Srv_Sales_Dtls.trvl_dt = "";
                    if (i.SuppMapId == "BG" || i.SuppMapId == "TUI" || i.SuppMapId == "GT2" || i.SuppMapId == "TB")
                    {
                        suppdbdetails1.ProductId = i.TourDtls.ProductId;
                    }
                    if (i.SuppMapId == "LP")
                    {
                        suppdbdetails1.ProductId = i.TourPassDtls.ProductId;
                    }
                    if (i.SuppMapId == "MJ" || i.SuppMapId == "UB")
                    {
                        suppdbdetails1.ProductId = i.TransferDtls.VhclId;
                        suppdbdetails1.PickUpDt = (i.TransferDtls.PickUpDt == null ? "" : i.TransferDtls.PickUpDt) + " " + (i.TransferDtls.PickUpTm == null ? "" : i.TransferDtls.PickUpTm); ;
                        rps_Oth_Srv_Sales_Dtls.proj_cd = i.TransferDtls.PrvdrId == null ? "" : i.TransferDtls.PrvdrId;
                        rps_Oth_Srv_Sales_Dtls.trvl_dt = i.TransferDtls.PickUpDt == null ? "" : i.TransferDtls.PickUpDt;
                    }
                    if (i.SuppMapId == "LTD")
                    {
                        suppdbdetails1.ProductId = i.TheatreDtls.ProductId;
                    }
                    suppdbdetails1.WkgId = i.WkgId;
                    suppdbdetails.Add(suppdbdetails1);
                    rps_Oth_Srv_Sales_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                    rps_Oth_Srv_Sales_Dtls.oth_srl_num = "1";
                    rps_Oth_Srv_Sales_Dtls.Ancillary_id = Ancillary_id;
                    rps_Oth_Srv_Sales_Dtls.sell_rate = (i.SuppMapId == "LTD" || i.SuppMapId == "TUI" || i.SuppMapId == "BG" || i.SuppMapId == "GT2" || i.SuppMapId == "TB" || i.SuppMapId == "LP" || i.SuppMapId == SupplierMapId.Distribusion || i.SuppMapId == SupplierMapId.NationalExpress) ? (sale_Amount / sale_qty).ToString() : i.Amount.ToString();
                    rps_Oth_Srv_Sales_Dtls.Emp_Cmmsn = "dbo.rps_fn_calculate_anc_cmmsn('','" + i.Amount + "',1,'E','" + emp_cd + "')";
                    rps_Oth_Srv_Sales_Dtls.sale_qty = "1";
                    if (i.SuppMapId == "TUI" || i.SuppMapId == "BG" || i.SuppMapId == "GT2" || i.SuppMapId == "TB" || i.SuppMapId == "LP" || i.SuppMapId == SupplierMapId.Distribusion || i.SuppMapId == SupplierMapId.NationalExpress)
                    {
                        rps_Oth_Srv_Sales_Dtls.sale_qty = sale_qty.ToString();
                    }
                    rps_Oth_Srv_Sales_Dtls.Gst_lname = WKG.General.Extensions.FormatUserInput(input.GstLname);
                    rps_Oth_Srv_Sales_Dtls.Gst_fname = WKG.General.Extensions.FormatUserInput(input.GstFname);

                    rps_Oth_Srv_Sales_Dtls.sale_cmmsn = "dbo.rps_fn_calculate_anc_cmmsn('','" + i.Amount + "', 1,'B','" + emp_cd + "')";

                    rps_Oth_Srv_Sales_Dtls.gst_email = WKG.General.Extensions.FormatUserInput(input.GstEmail);
                    rps_Oth_Srv_Sales_Dtls.gst_title = WKG.General.Extensions.FormatUserInput(input.GstTitle);
                    rps_Oth_Srv_Sales_Dtls.gst_mobile = (input.GstMobile != null && input.GstMobile != "" && input.GstDialcd != null && input.GstCntrycd != null) ? (input.GstCntrycd + ' ' + input.GstDialcd.Replace('+', ' ') + "||" + input.GstMobile) : ((input.GstMobile != null && input.GstMobile != "") ? "||" + input.GstMobile : input.GstMobile);
                    rps_Oth_Srv_Sales_Dtls.gst_cntry = WKG.General.Extensions.FormatUserInput(input.GstCntrycd);
                    rps_Oth_Srv_Sales_Dtls.supp_prod_ref = i.WkgId;
                    rps_Oth_Srv_Sales_Dtls.prnt_srl_num = "1";
                    rps_Oth_Srv_Sales_Dtls.Outlt_cd = Outlt_cd;
                    rps_Oth_Srv_Sales_Dtls.cust_cd = cust_cd;
                    rps_Oth_Srv_Sales_Dtls.Crtd_by_usr_cd = emp_cd;
                    rps_Oth_Srv_Sales_Dtls.tot_Amount = (i.SuppMapId == "LTD" || i.SuppMapId == "TUI" || i.SuppMapId == "BG" || i.SuppMapId == "GT2" || i.SuppMapId == "TB" || i.SuppMapId == "LP") ? sale_Amount.ToString() : i.Amount.ToString();

                    rps_Oth_Srv_Sales_Dtls.map_id1 = gn_cnt_dt.Rows[0]["map_id1"] == null ? "" : WKG.General.Extensions.FormatUserInput(gn_cnt_dt.Rows[0]["map_id1"].ToString());
                    rps_Oth_Srv_Sales_Dtls.map_id2 = gn_cnt_dt.Rows[0]["map_id2"] == null ? "" : WKG.General.Extensions.FormatUserInput(gn_cnt_dt.Rows[0]["map_id2"].ToString());
                    rps_Oth_Srv_Sales_Dtls.Status = gn_cnt_dt.Rows[0]["status"].ToString();
                    if (i.SuppMapId == "LTD")
                    {
                        if (Expired == "Y")
                        {
                            rps_Oth_Srv_Sales_Dtls.bkng_fee = "0";
                        }
                    }
                    rps_Oth_Srv_Sales_Dtls.gst_year_brth = "";
                    rps_Oth_Srv_Sales_Dtls.bhrc_nwsltr = "";
                    rps_Oth_Srv_Sales_Dtls.discnt_cd = i.DiscntCd ?? "";
                    rps_Oth_Srv_Sales_Dtls.gst_id = "";
                    rps_Oth_Srv_Sales_Dtls.gst_gndr = "";
                    rps_Oth_Srv_Sales_Dtls.gst_day_brth = "";
                    rps_Oth_Srv_Sales_Dtls.gst_mnth_brth = "";
                    rps_Oth_Srv_Sales_Dtls.supp_pckup_id = "";
                    rps_Oth_Srv_Sales_Dtls.supp_rate_id = "";
                    rps_Oth_Srv_Sales_Dtls.batch_id = "";
                    rps_Oth_Srv_Sales_Dtls.mobile_bkng = "";
                    rps_Oth_Srv_Sales_Dtls.sale_Amount = (i.SuppMapId == "LTD" || i.SuppMapId == "TUI" || i.SuppMapId == "BG" || i.SuppMapId == "GT2" || i.SuppMapId == "TB" || i.SuppMapId == "LP") ? sale_Amount.ToString() : i.Amount.ToString();
                    rps_Oth_Srv_Sales_Dtls.src_id = "";
                    rps_Oth_Srv_Sales_Dtls.Emp_cd = emp_cd;
                    rps_Oth_Srv_Sales_Dtls.discnt_for_amt = "";
                    rps_Oth_Srv_Sales_Dtls.discnt_for_qty = "";
                    rps_Oth_Srv_Sales_Dtls.discnt_val = "";
                    rps_Oth_Srv_Sales_Dtls.discnt_ind = "";
                    rps_Oth_Srv_Sales_Dtls.lc_Amount = i.LPrice ?? "";
                    rps_Oth_Srv_Sales_Dtls.lc_Crncy_cd = i.LCurrency ?? "";
                    rps_Oth_Srv_Sales_Dtls.lc_Conv_factor = i.ConvRate ?? "";

                    // If discount is applied by the user
                    if (!string.IsNullOrEmpty(rps_Oth_Srv_Sales_Dtls.discnt_cd))
                    {
                        rps_Oth_Srv_Sales_Dtls.tot_Amount = rps_Oth_Srv_Sales_Dtls.sale_Amount;
                        rps_Oth_Srv_Sales_Dtls.discnt_for_amt = rps_Oth_Srv_Sales_Dtls.sale_Amount;
                        rps_Oth_Srv_Sales_Dtls.discnt_for_qty = rps_Oth_Srv_Sales_Dtls.sale_qty;
                        rps_Oth_Srv_Sales_Dtls.sale_Amount = General.Extensions.LfRoundAmount($"{WKG.General.Extensions.LfConvertToDouble(rps_Oth_Srv_Sales_Dtls.sale_Amount) - WKG.General.Extensions.LfConvertToDouble(i.TotDiscnt ?? "0")}");
                        rps_Oth_Srv_Sales_Dtls.discnt_val = i.DiscntVal;
                        rps_Oth_Srv_Sales_Dtls.discnt_ind = i.DiscntInd;

                    }
                    srv_Sales_Dtls.Add(rps_Oth_Srv_Sales_Dtls);

                    if (i.SuppMapId == "UB" || i.SuppMapId == "MJ")
                    {
                        CartDetails.rps_oth_srv_sales_taxi_dtls taxi_Dtls = new CartDetails.rps_oth_srv_sales_taxi_dtls();
                        taxi_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        taxi_Dtls.oth_srl_num = "1";
                        taxi_Dtls.pick_up_dt = i.TransferDtls.PickUpDt;
                        taxi_Dtls.pick_up_tm = i.TransferDtls.PickUpTm;
                        taxi_Dtls.vhcl_id = i.TransferDtls.VhclId;
                        taxi_Dtls.mod_by_usr_cd = emp_cd;
                        taxi_Dtls.spcl_ins = WKG.General.Extensions.FormatUserInput(i.TransferDtls.SpclIns);
                        taxi_Dtls.prvdr_id = i.TransferDtls.PrvdrId;
                        taxi_Dtls.cntct_accpt = "";
                        taxi_Dtls.cntct_arrv = "";
                        taxi_Dtls.mod_by_usr_cd = emp_cd;
                        taxi_Dtls.sale_price = i.Amount;
                        taxi_Dtls.wait_rtrn = "";
                        taxi_Dtls.despatch_ins = "";
                        taxi_Dtls.job_notes = "";
                        taxi_Dtls.cntct_ALLO = "";
                        taxi_Dtls.job_markup = "";
                        taxi_Dtls.extras = "";
                        taxi_Dtls.offln_rt = "";
                        _Oth_Srv_Sales_Taxi_Dtls.Add(taxi_Dtls);


                        foreach (var j in i.TransferDtls.Stops)
                        {
                            CartDetails.rps_oth_srv_sales_taxi_stop_dtls stop_Dtls = new CartDetails.rps_oth_srv_sales_taxi_stop_dtls();
                            stop_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                            stop_Dtls.oth_srl_num = "1";
                            stop_Dtls.stop_no = j.StopNo;
                            stop_Dtls.stop_Addr = WKG.General.Extensions.FormatUserInput(j.StopAddr);
                            stop_Dtls.stop_lat = WKG.General.Extensions.FormatUserInput(j.StopLat);
                            stop_Dtls.stop_long = WKG.General.Extensions.FormatUserInput(j.StopLong);
                            stop_Dtls.stop_post = WKG.General.Extensions.FormatUserInput(j.StopPost);
                            stop_Dtls.gst_title = WKG.General.Extensions.FormatUserInput(input.GstTitle);
                            stop_Dtls.Gst_fname = WKG.General.Extensions.FormatUserInput(input.GstFname);
                            stop_Dtls.Gst_lname = WKG.General.Extensions.FormatUserInput(input.GstLname);
                            stop_Dtls.gst_email = WKG.General.Extensions.FormatUserInput(input.GstEmail);
                            stop_Dtls.gst_mobile = (input.GstMobile != null && input.GstMobile != "" && input.GstDialcd != null && input.GstCntrycd != null) ? (input.GstCntrycd + ' ' + input.GstDialcd.Replace('+', ' ') + "||" + input.GstMobile) : ((input.GstMobile != null && input.GstMobile != "") ? "||" + input.GstMobile : input.GstMobile);
                            stop_Dtls.flight_no = WKG.General.Extensions.FormatUserInput(j.FlightNo);
                            stop_Dtls.mod_by_usr_cd = emp_cd;
                            stop_Dtls.stop_note = "";
                            stop_Dtls_lst.Add(stop_Dtls);
                        }
                    }

                    if (i.SuppMapId == "MJ")
                    {
                        if (i.TransferDtls.NoOfPssngr != "")
                        {
                            /*Inserting number of passengers into additional fiels sale table*/
                            query_ += "INSERT INTO rps_oth_srv_addnl_fld_sale(Oth_srv_rqst_num,oth_srl_num,fld_pk,fld_lbl,fld_val,fld_desc)" +
                                "SELECT '" + ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString() + "',1,addn.fld_pk,fld_name," + i.TransferDtls.NoOfPssngr + ",fld_name" +
                                " FROM  rps_oth_srv_addnl_fld_mast addn where addn.anc_id = " + Ancillary_id + " AND addn.fld_ctgry_id = 'NP';";
                        }

                        if (i.TransferDtls.NoOfLugg != "")
                        {
                            /*Inserting number of luggage into additional fiels sale table*/
                            query_ += "INSERT INTO rps_oth_srv_addnl_fld_sale(Oth_srv_rqst_num,oth_srl_num,fld_pk,fld_lbl,fld_val,fld_desc)" +
                                "SELECT '" + ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString() + "',1,addn.fld_pk,fld_name," + i.TransferDtls.NoOfLugg + ",fld_name" +
                                " FROM  rps_oth_srv_addnl_fld_mast addn where addn.anc_id = " + Ancillary_id + " AND addn.fld_ctgry_id = 'LU';";
                        }

                        if (i.TransferDtls.NoOfHandLugg != "")
                        {
                            /*Inserting number of hand luggage into additional fiels sale table*/
                            query_ += "INSERT INTO rps_oth_srv_addnl_fld_sale(Oth_srv_rqst_num,oth_srl_num,fld_pk,fld_lbl,fld_val,fld_desc)" +
                                "SELECT '" + ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString() + "',1,addn.fld_pk,fld_name," + i.TransferDtls.NoOfHandLugg + ",fld_name" +
                                " FROM  rps_oth_srv_addnl_fld_mast addn where addn.anc_id = " + Ancillary_id + " AND addn.fld_ctgry_id = '''HL''';";
                        }
                    }

                    if (i.SuppMapId == "LTD")
                    {
                        CartDetails.rps_oth_srv_sales_ltd_dtls rps_Oth_Srv_Sales_Ltd_Dtls = new CartDetails.rps_oth_srv_sales_ltd_dtls();
                        rps_Oth_Srv_Sales_Ltd_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.oth_srl_num = "1";
                        rps_Oth_Srv_Sales_Ltd_Dtls.tot_tckt_price = sale_Amount.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.tot_cncl_chrg = ltd_tckt_pln_prc.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.dlvry_chrg = dlvry_price.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.dlvry_id = dlvry_typ_id.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.bskt_id = i.TheatreDtls.BasketId.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_evnt_id = i.TheatreDtls.ProductId.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_vnue_id = WKG.General.Extensions.FormatUserInput(venue_id.ToString());
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_evnt_dt = "";
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_evnt_tm = "";
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_Prfrm_id = i.TheatreDtls.PerformanceId.ToString();
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_dscnt_tckt = "";
                        rps_Oth_Srv_Sales_Ltd_Dtls.ltd_nofee_tckt = "";
                        rps_Oth_Srv_Sales_Ltd_Dtls1.Add(rps_Oth_Srv_Sales_Ltd_Dtls);
                    }
                    //if (i.SuppMapId == "BG")
                    //{
                    //    CartDetails.rps_oth_srv_sales_bg_dtls _Oth_Srv_Sales_Bg_Dtls = new CartDetails.rps_oth_srv_sales_bg_dtls();
                    //    _Oth_Srv_Sales_Bg_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                    //    _Oth_Srv_Sales_Bg_Dtls.oth_srl_num = "1";
                    //    _Oth_Srv_Sales_Bg_Dtls.bskt_amt = sale_Amount.ToString();
                    //    _Oth_Srv_Sales_Bg_Dtls.prod_id = i.TourDtls.ProductId.ToString();
                    //    _Oth_Srv_Sales_Bg_Dtls.bskt_id = i.TourDtls.BasketId.ToString();
                    //    rps_Oth_Srv_Sales_bg_Dtls1.Add(_Oth_Srv_Sales_Bg_Dtls);
                    //}

                    if (i.SuppMapId == "UB")
                    {

                        UberAvailabilityResponse uberAvailabilityResponse = JsonConvert.DeserializeObject<UberAvailabilityResponse>(ds_ub.Tables[0].Rows[0]["aval_res"].ToString());
                        CartDetails.rps_oth_srv_sales_taxi_uber_dtls uber_Dtls = new CartDetails.rps_oth_srv_sales_taxi_uber_dtls();
                        uber_Dtls.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        uber_Dtls.oth_srl_num = "1";
                        uber_Dtls.prod_id = i.TransferDtls.UberDtls.ProductId;
                        uber_Dtls.bkng_typ = i.TransferDtls.UberDtls.UberRateType;
                        uber_Dtls.rsrv_enbld = "N";
                        uber_Dtls.price_typ = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.JobPriceType);
                        uber_Dtls.fare_id = i.TransferDtls.UberDtls.FareId;
                        uber_Dtls.pickup_sub_zone_id = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.SubZoneId.ToString());
                        uber_Dtls.pickup_mast_id = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.MastId.ToString());
                        uber_Dtls.pickup_accs_pnt_id = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.ApntId.ToString());
                        uber_Dtls.pickup_accs_pnt_nam = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.ApntLabel.ToString());
                        uber_Dtls.pickup_accs_pnt_lat = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.ApntLatitude.ToString());
                        uber_Dtls.pickup_accs_pnt_long = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.ApntLongitude.ToString());
                        uber_Dtls.pickup_accs_pnt_note = WKG.General.Extensions.FormatUserInput(i.TransferDtls.UberDtls.ApntNote.ToString());
                        uber_Dtls.UberPin = i.TransferDtls.UberDtls.UberPin;
                        uber_Dtls.rsrv_bkng = "";
                        foreach (var k in uberAvailabilityResponse.product_estimates)
                        {
                            if (i.TransferDtls.UberDtls.ProductId == k.product.product_id)
                            {
                                uber_Dtls.rsrv_cnfm_thrshld_min = k.product.reserve_info.scheduled_threshold_minutes.ToString();
                                uber_Dtls.free_cncl_thrshld_min = k.product.reserve_info.free_cancellation_threshold_minutes.ToString();
                                uber_Dtls.dist_unit = k.estimate_info.trip.distance_unit.ToString();
                                uber_Dtls.dist_estmt = k.estimate_info.trip.distance_estimate.ToString();
                                uber_Dtls.durtn_estmt_sec = k.estimate_info.trip.duration_estimate.ToString();
                                if (k.estimate_info.fare != null)
                                {
                                    uber_Dtls.fare_expr_tm = k.estimate_info.fare.expires_at.ToString() == null ? "" : k.estimate_info.fare.expires_at.ToString();
                                }
                                else
                                {
                                    uber_Dtls.fare_expr_tm = "0";
                                }
                            }
                        }
                        srv_Sales_Taxi_Uber_Dtls.Add(uber_Dtls);
                    }

                    if (input.Poscd == "SSM")
                    {
                        CartDetails.rps_api_bkr_email_log email_Log = new CartDetails.rps_api_bkr_email_log();
                        email_Log.Oth_srv_rqst_num = ds.Tables[0].Rows[rn]["Oth_srv_rqst_num"].ToString();
                        email_Log.oth_srl_num = "1";
                        if (sup_dt.Rows.Count > 0)
                        {
                            email_Log.tmpl_id = (sup_dt.Rows[0]["req_vchr_print"].ToString() == "Y" && (sup_dt.Rows[0]["thrml_tmpl_id"].ToString() != null || sup_dt.Rows[0]["tmpl_id"].ToString() != null)) ? (sup_dt.Rows[0]["thrml_tmpl_id"].ToString() == null ? sup_dt.Rows[0]["tmpl_id"].ToString() : sup_dt.Rows[0]["thrml_tmpl_id"].ToString()) : "";
                            email_Log.sndr_email = WKG.General.Extensions.FormatUserInput(sup_dt.Rows[0]["email_frm"].ToString());
                            email_Log.mail_bcc = WKG.General.Extensions.FormatUserInput(sup_dt.Rows[0]["email_bcc"].ToString());
                            email_Log.mail_cc = WKG.General.Extensions.FormatUserInput(sup_dt.Rows[0]["email_cc"].ToString());
                        }
                        email_Log.email_id = WKG.General.Extensions.FormatUserInput(input.GstEmail.ToString());
                        email_Log.sale_ref = sale_ref;
                        email_Log.crtd_by_usr_cd = emp_cd;
                        if (i.SuppMapId == "UB")
                        {
                            email_Log.email_typ = "UBRBKNG";
                        }
                        else if (i.SuppMapId == "MJ")
                        {
                            email_Log.email_typ = "WKLBKNG";
                        }
                        else if (i.SuppMapId == "LTD")
                        {
                            email_Log.email_typ = "LTDBKNG";
                        }
                        else if (i.SuppMapId == "TUI")
                        {
                            email_Log.email_typ = "TUIBKNG";
                        }
                        else if (i.SuppMapId == "LP")
                        {
                            email_Log.email_typ = "LPBKNG";
                        }
                        else if (i.SuppMapId == "BG")
                        {
                            email_Log.email_typ = "BGBKNG";
                        }
                        else if (i.SuppMapId == "GT2")
                        {
                            email_Log.email_typ = "GTBKNG";
                        }
                        else if (i.SuppMapId == "TB")
                        {
                            email_Log.email_typ = "TBBKNG";
                        }
                        else if (i.SuppMapId == SupplierMapId.Distribusion)
                        {
                            email_Log.email_typ = "DBBKNG";
                        }

                        email_Log.jrny_typ = "";
                        if (i.SuppMapId == "UB" || i.SuppMapId == "MJ")
                        {
                            email_Log.jrny_typ = i.TransferDtls.JourneyTyp == null ? "" : i.TransferDtls.JourneyTyp.ToString();
                        }
                        email_Logs.Add(email_Log);
                    }
                    rn++;
                    cnt++;
                }

                foreach (var k in srv_Sales_Dtls)
                {
                    CartDetails.rps_room_anc_lnk rps_Room_Anc_Lnk = new CartDetails.rps_room_anc_lnk();
                    rps_Room_Anc_Lnk.sale_ref = sale_ref;
                    rps_Room_Anc_Lnk.ref_num = k.Oth_srv_rqst_num;
                    rps_Room_Anc_Lnk.ref_typ = "A";
                    _Room_Anc_Lnks.Add(rps_Room_Anc_Lnk);
                }

                string insertquery = "";
                if (srv_Sales_Dtls.Count > 0)
                {
                    /*Inserting booking details as enquired*/
                    insertquery = "INSERT INTO rps_oth_srv_sales_dtls(Oth_srv_rqst_num,oth_srl_num,Ancillary_id,sell_rate,Emp_Cmmsn,sale_qty," +
                       "sale_Amount,Gst_lname,Gst_fname,[Status],sale_cmmsn,gst_email,gst_title,gst_id,gst_mobile,gst_gndr," +
                       "gst_day_brth,gst_mnth_brth,gst_cntry,map_id1,map_id2,supp_pckup_id,supp_prod_ref,Mod_dttm,bkd_date" +
                       ",batch_id,prnt_srl_num,Outlt_cd,Emp_cd,cust_cd,proj_cd,trvl_dt,Crtd_by_usr_cd,gst_year_brth,bhrc_nwsltr" +
                       ",lc_Crncy_cd,lc_Amount,lc_Conv_factor,tot_Amount,discnt_cd" +
                       ",src_id,mobile_bkng,bkng_fee,discnt_val,discnt_ind,discnt_for_amt,discnt_for_qty) VALUES ";
                    foreach (var items in srv_Sales_Dtls)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.Ancillary_id.ToString() + "'," + "'" + items.sell_rate.ToString() + "'," + "dbo.rps_fn_calculate_anc_cmmsn(" + items.Ancillary_id + "," + items.sale_Amount + ",1,'E','" + emp_cd + "'),"
                            + "" + items.sale_qty.ToString() + "," + "" + items.sale_Amount.ToString() + "," + "'" + items.Gst_lname.ToString() + "'," + "'" + items.Gst_fname.ToString() + "'," + "'" + items.Status.ToString() + "',"
                            + "dbo.rps_fn_calculate_anc_cmmsn(" + items.Ancillary_id + "," + items.sale_Amount + ", 1,'B','" + emp_cd + "')," + "'" + items.gst_email.ToString() + "'," + "dbo.rps_fn_Req_Null('" + items.gst_title.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.gst_id.ToString() + "'),"
                            + "dbo.rps_fn_Req_Null('" + items.gst_mobile.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.gst_gndr.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.gst_day_brth.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.gst_mnth_brth.ToString() + "'),"
                            + "dbo.rps_fn_Req_Null('" + items.gst_cntry.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.map_id1.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.map_id2.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.supp_pckup_id.ToString() + "'),"
                            + "dbo.rps_fn_Req_Null('" + items.supp_prod_ref.ToString() + "')," + "GETDATE()," + "GETDATE(),"
                            + "'" + items.batch_id.ToString() + "'," + "'" + items.prnt_srl_num.ToString() + "'," + "'" + items.Outlt_cd.ToString() + "'," + "'" + items.Emp_cd.ToString() + "',"
                            + "'" + items.cust_cd.ToString() + "'," + "'" + input.Poscd.ToString() + "'," + "dbo.rps_fn_Req_Null('" + items.trvl_dt.ToString() + "')," + "'" + items.Crtd_by_usr_cd.ToString() + "',"
                            + "dbo.rps_fn_Req_Null('" + items.gst_year_brth.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.bhrc_nwsltr.ToString() + "'),"
                            + "dbo.rps_fn_Req_Null('" + items.lc_Crncy_cd.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.lc_Amount.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.lc_Conv_factor.ToString() + "'),"
                            + "" + items.tot_Amount.ToString() + "," + "dbo.rps_fn_Req_Null('" + items.discnt_cd.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.src_id.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.mobile_bkng.ToString() + "')," + "" + "dbo.rps_fn_Req_Null('" + items.bkng_fee.ToString() + "')" + $",dbo.rps_fn_Req_Null('{items.discnt_val}'),dbo.rps_fn_Req_Null('{items.discnt_ind}'),dbo.rps_fn_Req_Null('{items.discnt_for_amt}'),dbo.rps_fn_Req_Null('{items.discnt_for_qty}')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (_Room_Anc_Lnks.Count > 0)
                {
                    /*Inserting booking details with sale ref*/
                    insertquery += "INSERT INTO rps_room_anc_lnk (sale_ref, ref_num, ref_typ,dttm) VALUES ";
                    foreach (var items in _Room_Anc_Lnks)
                    {
                        insertquery += "('" + sale_ref.ToString() + "'," + "'" + items.ref_num.ToString() + "'," + "'" + items.ref_typ.ToString() + "',GETDATE()),";

                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (_Oth_Srv_Sales_Taxi_Dtls.Count > 0)
                {
                    /*Inserting taxi details for uber and majenta suppliers*/
                    insertquery += "INSERT INTO rps_oth_srv_sales_taxi_dtls(Oth_srv_rqst_num,oth_srl_num,pick_up_dt,pick_up_tm,vhcl_id" +
                        ",cntct_accpt,cntct_arrv,crtd_dttm,mod_dttm,mod_by_usr_cd,sale_price" +
                        ",wait_rtrn,spcl_ins,despatch_ins,job_notes,cntct_ALLO" +
                        "" +
                        ",extras,offln_rt,prvdr_id) VALUES ";
                    foreach (var items in _Oth_Srv_Sales_Taxi_Dtls)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.pick_up_dt.ToString() + "'," + "'" + items.pick_up_tm.ToString() + "'," +
                            "'" + items.vhcl_id.ToString() + "'," + "'" + items.cntct_accpt.ToString() + "'," + "'" + items.cntct_arrv.ToString() + "',GETDATE(),GETDATE()," + "'" + items.mod_by_usr_cd.ToString() + "',"
                                               + "" + items.sale_price.ToString() + "," + "'" + items.wait_rtrn.ToString() + "'," + "'" + items.spcl_ins.ToString() + "'," + "'" + items.despatch_ins.ToString() + "',"
                                               + "'" + items.job_notes.ToString() + "'," + "'" + items.cntct_ALLO.ToString() + "',"
                                               + "'" + items.extras.ToString() + "'," + "'" + items.offln_rt.ToString() + "'," + "'" + items.prvdr_id.ToString() + "'),";

                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }


                if (srv_Sales_Taxi_Uber_Dtls.Count > 0)
                {
                    /*Inserting uber taxi details for uber supplier*/
                    insertquery += "INSERT INTO rps_oth_srv_sales_taxi_uber_dtls(Oth_srv_rqst_num,oth_srl_num,prod_id,bkng_typ,rsrv_enbld," +
                        "rsrv_cnfm_thrshld_min,free_cncl_thrshld_min,dist_unit,dist_estmt,durtn_estmt_sec,price_typ,fare_id,fare_expr_tm," +
                        "pickup_mast_id,pickup_sub_zone_id,pickup_accs_pnt_id,pickup_accs_pnt_nam,pickup_accs_pnt_lat,pickup_accs_pnt_long," +
                        "pickup_accs_pnt_note,crtd_dttm,pin_bkng,rsrv_bkng) VALUES ";
                    foreach (var items in srv_Sales_Taxi_Uber_Dtls)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.prod_id.ToString() + "'," + "'" + items.bkng_typ.ToString() + "'," +
                            "'" + items.rsrv_enbld.ToString() + "'," + "'" + items.rsrv_cnfm_thrshld_min.ToString() + "'," + "'" + items.free_cncl_thrshld_min.ToString() + "'," + "'" + items.dist_unit.ToString() + "',"
                                               + "'" + items.dist_estmt.ToString() + "'," + "'" + items.durtn_estmt_sec.ToString() + "'," + "'" + items.price_typ.ToString() + "'," + "'" + items.fare_id.ToString() + "',"
                                               + "'" + items.fare_expr_tm.ToString() + "'," + "'" + items.pickup_mast_id.ToString() + "'," + "'" + items.pickup_sub_zone_id.ToString() + "'," + "'" + items.pickup_accs_pnt_id.ToString() + "',"
                                               + "N'" + items.pickup_accs_pnt_nam.ToString() + "'," + "'" + items.pickup_accs_pnt_lat.ToString() + "'," + "'" + items.pickup_accs_pnt_long.ToString() + "'," + "N'"
                                               + items.pickup_accs_pnt_note.ToString() + "',GETDATE()," + "'" + items.UberPin + "'," + "'" + items.rsrv_bkng.ToString() + "'),";

                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (stop_Dtls_lst.Count > 0)
                {
                    /*Inserting stop details for uber and majenta supplier*/
                    insertquery += "INSERT INTO rps_oth_srv_sales_taxi_stop_dtls(Oth_srv_rqst_num,oth_srl_num,stop_no,stop_Addr,stop_lat,stop_long,stop_post" +
                        ",gst_title,Gst_fname,Gst_lname,gst_email,gst_mobile,flight_no,mod_dttm,mod_by_usr_cd,stop_note)  VALUES ";
                    foreach (var items in stop_Dtls_lst)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.stop_no.ToString() + "'," + "N'" + items.stop_Addr.ToString() + "'," +
                            "'" + items.stop_lat.ToString() + "'," + "'" + items.stop_long.ToString() + "'," + "'" + items.stop_post.ToString() + "'," + "dbo.rps_fn_Req_Null('" + items.gst_title.ToString() + "'),"
                                               + "'" + items.Gst_fname.ToString() + "'," + "'" + items.Gst_lname.ToString() + "'," + "dbo.rps_fn_Req_Null('" + items.gst_email.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.gst_mobile.ToString() + "'),"
                                               + "'" + items.flight_no.ToString() + "',GETDATE()," + "'" + items.mod_by_usr_cd.ToString() + "'," + "'" + items.stop_note.ToString() + "'),";

                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (email_Logs.Count > 0)
                {
                    /*Inserting booking log details*/
                    insertquery += "INSERT INTO rps_api_bkr_email_log(Oth_srv_rqst_num,oth_srl_num,tmpl_id,email_id,sndr_email,mail_bcc,mail_cc,crtd_by_usr_cd,ctrd_dttm,email_typ,sale_ref,jrny_typ)  VALUES ";
                    foreach (var items in email_Logs)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.tmpl_id.ToString() + "'," + "'" + items.email_id.ToString() + "'," +
                            "'" + items.sndr_email.ToString() + "'," + "'" + items.mail_bcc.ToString() + "'," + "'" + items.mail_cc.ToString() + "'," + "'" + items.crtd_by_usr_cd.ToString() + "'," + "GETDATE(),"
                                               + "'" + items.email_typ.ToString() + "'," + "'" + items.sale_ref.ToString() + "'," + "'" + items.jrny_typ.ToString() + "'),";

                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (rps_Oth_Srv_Sales_Ltd_Dtls1.Count > 0)
                {
                    /*Inserting ltd booking details*/
                    insertquery += "INSERT INTO rps_oth_srv_sales_ltd_dtls(Oth_srv_rqst_num,oth_srl_num,tot_tckt_price,tot_cncl_chrg,dlvry_chrg,dlvry_id" +
                        ",bskt_id,ltd_evnt_id,ltd_vnue_id,ltd_evnt_dt,ltd_evnt_tm,ltd_dscnt_tckt,ltd_nofee_tckt,mod_dttm,mod_by_usr_cd,ltd_Prfrm_id) Values";

                    foreach (var items in rps_Oth_Srv_Sales_Ltd_Dtls1)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.tot_tckt_price + "'," + "'" + items.tot_cncl_chrg + "'," +
                            "'" + items.dlvry_chrg + "'," + "'" + items.dlvry_id + "'," + "'" + items.bskt_id.ToString() + "'," + "'" + items.ltd_evnt_id + "'," +
                            "'" + items.ltd_vnue_id + "'," + "'" + items.ltd_evnt_dt + "'," + "'" + items.ltd_evnt_tm.ToString() + "'," +
                            "'" + items.ltd_dscnt_tckt + "'," + "'" + items.ltd_nofee_tckt + "',GETDATE(),'" + emp_cd + "','" + items.ltd_Prfrm_id + "'),";

                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (_Oth_Srv_Sales_Ltd_Tckt_Dtls.Count > 0)
                {
                    /*Inserting ltd booking ticket details*/
                    insertquery += "INSERT INTO rps_oth_srv_sales_ltd_tckt_dtls(Oth_srv_rqst_num,oth_srl_num,tckt_srl,bskt_itm_id,seat_area_nam,seat_id,seat_part1," +
                        "seat_part2,seat_restrct_vw,seat_restrct_desc,tckt_price,face_value,mod_dttm,mod_by_usr_cd) Values";

                    foreach (var items in _Oth_Srv_Sales_Ltd_Tckt_Dtls)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.tckt_srl + "'," + "'" + items.bskt_itm_id + "'," +
                            "'" + items.seat_area_nam + "'," + "'" + items.seat_id + "'," + "'" + items.seat_part1.ToString() + "'," + "'" + items.seat_part2 + "'," +
                            "'" + items.seat_restrct_vw + "'," + "'" + items.seat_restrct_desc + "'," + "'" + items.tckt_price.ToString() + "'," + "'" + items.face_value + "',GETDATE(),'" + emp_cd + "'),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (rps_Oth_Srv_Sales_bg_Dtls1.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_bg_dtls(Oth_srv_rqst_num,oth_srl_num,bskt_id,bskt_supp_ref," +
                        "prod_id,bskt_amt,mod_dttm,mod_by_usr_cd,pckp_id,pckp_loc_nam,pckp_loc_addr,pckp_lat,pckp_lon,bskt_aval_id,offln_cncl_plcy,offln_cncl_rfnd,onln_cncl_plcy,supp_map_id,vntrt_optn_id,tckt_dt,tckt_tm,onln_cncl_ind,onln_cncl_hr_day,onln_cncl_tm,mtng_pnt,bskt_exp_dttm) Values";
                    foreach (var items in rps_Oth_Srv_Sales_bg_Dtls1)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.bskt_id + "'," + "'" + items.bskt_supp_ref + "'," +
                            "'" + items.prod_id + "'," + "'" + items.bskt_amt + "'," + "GETDATE(),'" + emp_cd + "'," +
                            "dbo.rps_fn_Req_Null('" + items.pckp_id + "')," + "dbo.rps_fn_Req_Null('" + items.pckp_loc_nam + "')," + "dbo.rps_fn_Req_Null('" + items.pckp_loc_addr.ToString() + "')," + "dbo.rps_fn_Req_Null('" + items.pckp_lat + "'),dbo.rps_fn_Req_Null('" + items.pckp_lon + "'),'" + items.bskt_aval_id + "',dbo.rps_fn_Req_Null('" + items.offln_cncl_plcy + "'),dbo.rps_fn_Req_Null('" + items.offln_cncl_rfnd + "'),dbo.rps_fn_Req_Null('" + items.onln_cncl_plcy + "'),dbo.rps_fn_Req_Null('" + items.supp_map_id + "'),dbo.rps_fn_Req_Null('" + items.vntrt_optn_id + "'),dbo.rps_fn_Req_Null('" + items.tckt_dt + "'),dbo.rps_fn_Req_Null('" + items.tckt_tm + "'),dbo.rps_fn_Req_Null('" + items.onln_cncl_ind + "'),dbo.rps_fn_Req_Null('" + items.onln_cncl_hr_day + "'),dbo.rps_fn_Req_Null('" + items.onln_cncl_tm + "'),dbo.rps_fn_Req_Null('" + items.mtng_pnt + "'),dbo.rps_fn_Req_Null('" + items.bskt_exp_dttm + "')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (_Oth_Srv_Sales_bg_Tckt_Dtls.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_bg_tckt_dtls(Oth_srv_rqst_num,oth_srl_num,tckt_srl,bskt_itm_supp_ref,diff_cd,diff_id,tckt_sell_rate,mod_dttm,mod_by_usr_cd,bskt_itm_id) Values";
                    foreach (var items in _Oth_Srv_Sales_bg_Tckt_Dtls)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.tckt_srl + "'," + "'" + items.bskt_itm_supp_ref + "'," +
                            "'" + items.diff_cd + "'," + "'" + items.diff_id + "'," + "'" + items.tckt_sell_rate.ToString() + "',GETDATE(),'" + emp_cd + "','" + items.bskt_itm_id + "'),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }



                if (rps_Oth_Srv_Sales_tui_Dtls1.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_tui_dtls(Oth_srv_rqst_num,oth_srl_num,tot_tckt_price,rsrv_bskt_id," +
                        "prod_id,mod_dttm,mod_by_usr_cd,pckp_id,pckp_loc_nam,pckp_lat,pckp_lon,tckt_typ_cd,tckt_typ_nam,slot_tm,tour_dt,tour_tm) Values";
                    foreach (var items in rps_Oth_Srv_Sales_tui_Dtls1)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.tot_tckt_price + "'," + "'" + items.rsrv_bskt_id + "'," +
                            "'" + items.prod_id + "'," + "GETDATE(),'" + emp_cd + "'," +
                            "dbo.rps_fn_Req_Null('" + items.pckp_id + "')," + "dbo.rps_fn_Req_Null('" + items.pckp_loc_nam + "')," + "dbo.rps_fn_Req_Null('" + items.pckp_lat + "'),dbo.rps_fn_Req_Null('" + items.pckp_lon + "'),dbo.rps_fn_Req_Null('" + items.tckt_typ_cd + "'),dbo.rps_fn_Req_Null('" + items.tckt_typ_nam + "'),dbo.rps_fn_Req_Null('" + items.slot_tm + "'),dbo.rps_fn_Req_Null('" + items.tour_dt + "'),dbo.rps_fn_Req_Null('" + items.tour_tm + "')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (_Oth_Srv_Sales_tui_Tckt_Dtls.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_tui_tckt_dtls(Oth_srv_rqst_num,oth_srl_num,tckt_srl,tckt_typ,diff_code,diff_id,mod_dttm,mod_by_usr_cd,tckt_qty,tckt_sell_rate,tckt_sale_amt,offln_cncl_plcy,offln_cncl_rfnd,onln_cncl_plcy,rsrv_itm_id) Values";
                    foreach (var items in _Oth_Srv_Sales_tui_Tckt_Dtls)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.tckt_srl + "'," + "'" + items.tckt_typ + "'," +
                            "'" + items.diff_code + "'," + "'" + items.diff_id + "',GETDATE(),'" + emp_cd + "','" + items.tckt_qty + "','" + items.tckt_sell_rate + "','" + items.tckt_sale_amt + "',dbo.rps_fn_Req_Null('" + items.OfflnCnclPlcy + "'),dbo.rps_fn_Req_Null('" + items.OfflnCnclRfnd + "'),dbo.rps_fn_Req_Null('" + items.OnlnCnclPlcy + "'),dbo.rps_fn_Req_Null('" + items.rsrv_itm_id + "')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (rps_Oth_Srv_Sales_lp_Dtls1.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_lp_dtls(Oth_srv_rqst_num,oth_srl_num,prod_id,offln_cncl_plcy,offln_cncl_rfnd) Values";
                    foreach (var items in rps_Oth_Srv_Sales_lp_Dtls1)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.prod_id + "',"
                            + "dbo.rps_fn_Req_Null('" + items.offln_cncl_plcy + "')," + "dbo.rps_fn_Req_Null('" + items.offln_cncl_rfnd + "')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (oth_Srv_Sales_Tui_Extra_Infos.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_tui_extra_info(Oth_srv_rqst_num,oth_srl_num,extra_fld,extra_fld_id,extra_fld_val,extra_title,extra_fld_nam,extra_fld_ptrn) Values";
                    foreach (var items in oth_Srv_Sales_Tui_Extra_Infos)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.extra_fld + "',"
                            + "dbo.rps_fn_Req_Null('" + items.extra_fld_id + "')," + "dbo.rps_fn_Req_Null('" + items.extra_fld_val + "'),dbo.rps_fn_Req_Null('" + items.extra_title + "'),dbo.rps_fn_Req_Null('" + items.extra_fld_nam + "'),dbo.rps_fn_Req_Null('" + items.extra_fld_ptrn + "')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (oth_Srv_Sales_Tui_Prtcpnt_Infos.Count > 0)
                {

                    insertquery += "INSERT INTO rps_oth_srv_sales_tui_prtcpnt_info(Oth_srv_rqst_num,oth_srl_num,cnfm_itm_uuid,tckt_srl,prtcpnt_fld_id,prtcpnt_fld_val,prtcpnt_title,prtcpnt_fld_nam,prtcpnt_fld_ptrn) Values";
                    foreach (var items in oth_Srv_Sales_Tui_Prtcpnt_Infos)
                    {
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + "'" + items.cnfm_itm_uuid + "',"
                            + "dbo.rps_fn_Req_Null('" + items.tckt_srl + "')," + "dbo.rps_fn_Req_Null('" + items.prtcpnt_fld_id + "')," + "dbo.rps_fn_Req_Null('" + items.prtcpnt_fld_val + "'),dbo.rps_fn_Req_Null('" + items.prtcpnt_title + "'),dbo.rps_fn_Req_Null('" + items.prtcpnt_fld_nam + "'),dbo.rps_fn_Req_Null('" + items.prtcpnt_fld_ptrn + "')),";
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (_Oth_Srv_Diffrt_Dtls.Count > 0)
                {
                    /*Inserting differential details*/
                    insertquery += "INSERT INTO rps_oth_srv_diffrt_dtls(Oth_srv_rqst_num,oth_srl_num,diffrt_cd,prod_qty,prod_rt) Values";
                    List<string> diflst = new List<string>();
                    int cntdfr = 1;
                    foreach (var items in _Oth_Srv_Diffrt_Dtls)
                    {
                        string difcd = "";
                        if (diflst?.Count > 0 && diflst.Contains(items.diffrt_cd))
                        {
                            items.diffrt_cd = "CUSTOM" + cntdfr.ToString();
                            cntdfr++;
                        }
                        else if (items.diffrt_cd.Length > 3)
                        {
                            // Attempt to match the diffrt_cd based on SuppMapId
                            var match = rpsDiffrtMast.FirstOrDefault(r =>
                                               (items.SuppMapId == "TUI" && r.tui_unit == items.diffrt_cd.ToString().ToUpper()) ||
                                               (items.SuppMapId == "BG" && r.bg_unit == items.diffrt_cd.ToString().ToUpper()) ||
                                               (items.SuppMapId == "GT2" && r.gt_unit == items.diffrt_cd.ToString().ToUpper()));

                            if (string.IsNullOrEmpty(match?.diffrt_cd))
                            {
                                items.diffrt_cd = "CUSTOM" + cntdfr.ToString();
                                cntdfr++;
                            }
                            difcd = "ISNULL((SELECT TOP 1 diffrt_cd FROM rps_diffrt_mast WHERE (tui_unit='" + items.diffrt_cd + "') or (bg_unit='" + items.diffrt_cd + "')),''),";
                        }
                        else
                        {
                            difcd = "'" + items.diffrt_cd + "',";
                        }
                        insertquery += "('" + items.Oth_srv_rqst_num.ToString() + "'," + "" + items.oth_srl_num.ToString() + "," + difcd + "" + items.prod_qty + "," +
                            "" + items.prod_rt + "),";
                        diflst.Add(items.diffrt_cd);
                    }
                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }

                if (input.AuthRef != null && input.AuthRef != "")
                {
                    /*Inserting payment details*/
                    insertquery += "INSERT INTO rps_pay_dtls(sale_ref,pay_mod_cd,Amount,emp_cd,outlt_cd,crncy_cd,vchr_num," +
                        "rmrks,eft_auth_ref,Crdt_crd_num,pdq_trn," +
                        "pdq_trn_refno,pdq_auth_cd,pdq_mrchnt_no,pdq_trmnl_id,pdq_crdt_cd_typ,pdq_cshbck_amt,pdq_crncy_cd,Crdt_crd_typ_cd,pdq_data_entry,pos_pay_res,prior_ref,pay_prvdr_cd)  VALUES ";
                    insertquery += "(" + pay_Dtls.sale_ref.ToString() + "," + "'" + pay_Dtls.pay_mod_cd.ToString() + "'," + "'" + pay_Dtls.Amount.ToString() + "'," + "'" + pay_Dtls.emp_cd.ToString() + "'," +
                        "'" + Outlt_cd.ToString() + "'," + "'" + pay_Dtls.crncy_cd.ToString() + "'," + "'" + pay_Dtls.vchr_num + "'," + "'" + pay_Dtls.rmrks + "',"
                        + "'" + pay_Dtls.eft_auth_ref.ToString() + "'," + "dbo.sme_fn_maskval('E','" + pay_Dtls.Crdt_crd_num.ToString() + "')" + ",'" + pay_Dtls.pdq_trn.ToString() + "',"
                                           //+ "'" + pay_Dtls.eft_auth_ref.ToString() + "'," + "'" + pay_Dtls.Crdt_crd_num.ToString() + "'," + "'" + pay_Dtls.pdq_trn.ToString() + "',"
                                           + "'" + pay_Dtls.pdq_trn_refno.ToString() + "'," + "'" + pay_Dtls.pdq_auth_cd.ToString() + "'," + "'" + pay_Dtls.pdq_mrchnt_no.ToString() + "',"
                                           + "'" + pay_Dtls.pdq_trmnl_id.ToString() + "'," + "'" + pay_Dtls.pdq_crdt_cd_typ.ToString() + "'," + "'" + pay_Dtls.pdq_cshbck_amt.ToString() + "',"
                                           + "'" + pay_Dtls.pdq_crncy_cd.ToString() + "'," + "'" + pay_Dtls.Crdt_crd_typ_cd.ToString() + "',"
                                           + "'" + pay_Dtls.pdq_data_entry.ToString() + "'," + "'" + pay_Dtls.pos_pay_res.ToString() + "',"
                                           + "'" + pay_Dtls.PriorRef.ToString() + "'," + "'" + pay_Dtls.PaymentProvider.ToString() + "'" + "),";

                    insertquery = insertquery.Remove(insertquery.Length - 1, 1);
                    insertquery += ";";
                }
                insertquery += query_;

                bool errexts = false;
                foreach (var items in suppdbdetails)
                {
                    if (items.Error != "" && items.Error != null)
                    {
                        errexts = true;
                    }
                }
                if (errexts)
                {
                    /*Inserting Internal notes details*/
                    insertquery += "INSERT INTO rps_srv_rqst_intrnl_notes (sale_ref,ref_typ,rmrks,mod_by_usr_cd,mod_dttm,ref_num,notes_typ) Values";
                    foreach (var items in suppdbdetails)
                    {
                        insertquery += "('" + items.Sale_ref + "','A','" + items.Error + "','" + emp_cd + "',GETDATE(),'" + items.OthSrvRqstNo + "','Error')";
                    }
                }

                if (!string.IsNullOrEmpty(dbInsertQuery)) insertquery += dbInsertQuery;
                var output = new OperationStatus();
                var dbParamters_IU = new List<DBParameter>();
                string sql = string.Empty;
                using (var dbService = this.GetDBService(true))
                {
                    using (var dbTran = dbService.BeginTransaction())
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(insertquery))
                            {
                                sql = insertquery;
                                dbParamters_IU = null;
                                await dbService.ExecuteSqlCommandAsync(insertquery, dbParamters_IU);
                            }
                            if (nxQuery.Length > 0)
                            {
                                sql = nxQuery.ToString();
                                dbParamters_IU = nxDBParamters;
                                await dbService.ExecuteSqlCommandAsync(nxQuery.ToString(), dbParamters_IU);
                            }

                            dbTran.Commit();
                            output.IsSuccess = true;
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                dbTran.Rollback();
                            }
                            catch (Exception ex1)
                            {
                                this.Logger.LogError(ex1, $"Method: {nameof(this.AddBasketDetails)}. Level: 1. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                            }
                            this.Logger.LogError(ex, $"Method: {nameof(this.AddBasketDetails)}. Level: 2. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}. sql:{sql}.Parameters:\n{string.Join(',', dbParamters_IU.Select(param => $"{param.Key}:{param.Value}\n"))}");
                            //this.Logger.LogError("×" + $"Something went wrong, {ex.ToJsonText()},sql:{insertquery}";
                            output.Message = "×" + "Something went wrong";
                            return output.Message;
                        }
                    }
                }
                return suppdbdetails.ToJsonText();
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }


        /*Method to update Basket details to the database*/
        public async Task<string> UpdateBasketDetails(SessionInfo sessionInfo, List<SuppOutput> items, string? Empcd)
        {
            try
            {
                string emp_cd = !string.IsNullOrEmpty(Empcd) ? Empcd : "13036";
                string updt_qry_sales = "";
                string updt_qry_taxi = "";
                string updt_qry_LTD = "";
                string ins_qry_taxi = "";
                string ins_LP_dltd = "";
                string updt_qry_taxi_MJ = "";
                foreach (var k in items)
                {
                    if (k.Errors == null && string.IsNullOrEmpty(k.bkng_stat))
                    {
                        updt_qry_sales += "('" + k.TicketNo + "','S','" + k.TicketNo + "','" + k.OthSrvRqstNo + "'),";

                    }
                    if (k.Errors == null && SupplierMapId.ventrataTours.Contains(k.SuppMapId) && k.bkng_stat == "CONFIRMED")
                    {
                        updt_qry_sales += "('" + k.TicketNo + "','S','" + k.TicketNo + "','" + k.OthSrvRqstNo + "'),";
                    }
                    if (k.Errors == null && k.SuppMapId == SupplierMapId.Distribusion && k.bkng_stat != "PROCESSING")
                    {
                        updt_qry_sales += "('" + k.TicketNo + "','S','" + k.TicketNo + "','" + k.OthSrvRqstNo + "'),";
                    }
                }
                if (updt_qry_sales != "")
                {
                    updt_qry_sales = updt_qry_sales.Remove(updt_qry_sales.Length - 1, 1);
                }

                foreach (var k in items)
                {
                    if (!string.IsNullOrEmpty(k.PickupTime))
                    {
                        string[] dtarr = Regex.Split(k.PickupTime.Trim(), " ");
                        string pckuptm = "";
                        string pckupdt = "";
                        if (dtarr.Length > 0)
                        {
                            if (dtarr.Length > 1)
                            {
                                pckuptm = dtarr[1];
                                pckupdt = dtarr[0];
                            }
                        }
                        if (k.Errors == null)
                        {
                            updt_qry_taxi += "('" + k.TicketNo + "','" + k.ProductId + "','" + k.OthSrvRqstNo + "','" + k.OthSrlNo + "','S','" + pckupdt + "','" + pckuptm + "'),";
                        }
                    }
                }
                if (updt_qry_taxi != "")
                {
                    updt_qry_taxi = updt_qry_taxi.Remove(updt_qry_taxi.Length - 1, 1);
                }

                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        if (k.SuppMapId == "UB")
                        {
                            ins_qry_taxi += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + k.ProductId + "','" + k.TicketNo + "',GETDATE(),'" + emp_cd + "'),";
                        }
                        if (k.SuppMapId == "MJ" && (k.optLock == "1" || k.optLock == "") && k.TicketNo != "")
                        {
                            ins_qry_taxi += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + k.ProductId + "','" + k.TicketNo + "',GETDATE(),'" + emp_cd + "'),";
                        }
                    }
                }
                if (ins_qry_taxi != "")
                {
                    ins_qry_taxi = ins_qry_taxi.Remove(ins_qry_taxi.Length - 1, 1);
                }


                foreach (var k in items)
                {
                    if (!string.IsNullOrEmpty(k.PickupTime))
                    {
                        if (k.Errors == null)
                        {
                            string[] dtarr = Regex.Split(k.PickupTime.Trim(), " ");
                            string pckuptm = "";
                            string pckupdt = "";
                            if (dtarr.Length > 0)
                            {
                                if (dtarr.Length > 1)
                                {
                                    pckuptm = dtarr[1];
                                    pckupdt = dtarr[0];
                                }
                            }
                            k.job_price = (k.job_price == null ? "0" : k.job_price);
                            k.VAT = (k.VAT == null ? "0" : k.VAT);
                            updt_qry_taxi_MJ += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + k.TicketNo + "','" + k.ProductId + "','" + k.optLock + "','S'," + k.job_price + "," + k.VAT + ",GETDATE(),'" + pckupdt + "','" + pckuptm + "'),";
                        }
                    }
                }
                if (updt_qry_taxi_MJ != "")
                {
                    updt_qry_taxi_MJ = updt_qry_taxi_MJ.Remove(updt_qry_taxi_MJ.Length - 1, 1);
                }


                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        k.job_price = (k.job_price == null ? "0" : k.job_price);
                        k.VAT = (k.VAT == null ? "0" : k.VAT);
                        updt_qry_LTD += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + k.TicketNo + "','" + k.secondNumber + "'," + k.venueId + ",'" + k.prfm_dt + "','" + k.prfm_tm + "','" + k.OfflnCnclPlcy + "','" + k.OfflnCnclRfnd + "'),";
                    }
                }
                if (updt_qry_LTD != "")
                {
                    updt_qry_LTD = updt_qry_LTD.Remove(updt_qry_LTD.Length - 1, 1);
                }

                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        if (k.SuppMapId == "LP")
                        {
                            LondonPassBkgRes londonPassBkgRes = JsonConvert.DeserializeObject<LondonPassBkgRes>(k.js_res);
                            //ins_LP_dltd += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + londonPassBkgRes.passDetails.getPassUrl + "','" + londonPassBkgRes.passDetails.printPassesUrl + "','" + londonPassBkgRes.passDetails.mobilePassesUrl + "','" + k.ProductId + "','" + londonPassBkgRes.orderDetails.orderNumber + "','"+k.OfflnCnclPlcy+"','"+k.OfflnCnclRfnd+"'),";
                            ins_LP_dltd += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + londonPassBkgRes.passDetails.getPassUrl + "','" + londonPassBkgRes.passDetails.printPassesUrl + "','" + londonPassBkgRes.passDetails.mobilePassesUrl + "','" + k.ProductId + "','" + londonPassBkgRes.orderDetails.orderNumber + "'),";
                        }
                    }
                }
                if (ins_LP_dltd != "")
                {
                    ins_LP_dltd = ins_LP_dltd.Remove(ins_LP_dltd.Length - 1, 1);
                }

                string sSQL_U_1 = "";
                string sSQL_U_2 = "";
                if (updt_qry_sales != "")
                {
                    /*Updating supplier ticket number to sales details table*/
                    sSQL_U_1 = "UPDATE wkg SET supp_tckt_num = SRC.SRC_supp_tckt_num,Status = SRC.SRC_Status,supp_ref_num = SRC.SRC_supp_ref_num" +
                       " FROM rps_oth_srv_sales_dtls wkg INNER JOIN(VALUES " + updt_qry_sales + ") " +
                          "  AS SRC(SRC_supp_tckt_num,SRC_Status,SRC_supp_ref_num, SRC_OthSrvRqstNo) " +
                          "ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num  WHERE ISNULL(SRC_supp_tckt_num,'') <> '' AND LEN(SRC_supp_tckt_num) < 50;";

                    sSQL_U_2 = "UPDATE wkg SET supp_tckt_num = SRC.SRC_supp_tckt_num,Status = SRC.SRC_Status" +
                        " FROM rps_oth_srv_sales_dtls wkg INNER JOIN(VALUES " + updt_qry_sales + ") " +
                           "  AS SRC(SRC_supp_tckt_num,SRC_Status,SRC_supp_ref_num, SRC_OthSrvRqstNo) " +
                           "ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num  WHERE ISNULL(SRC_supp_tckt_num,'') <> '' AND LEN(SRC_supp_tckt_num) > 50;";
                }


                string sSQL_U_3 = "";
                string sSQL_U_4 = "";
                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        if (k.SuppMapId == "UB")
                        {
                            if (updt_qry_taxi != "")
                            {
                                /*Updating taxi details for uber supplier*/
                                sSQL_U_3 = "UPDATE wkg SET trgt_job_id = SRC.SRC_trgt_job_id,src_job_id=job_id,trgt_mod_dttm=GETDATE(),pick_up_dt=SRC_pick_up_dt,pick_up_tm=SRC_pick_up_tm" +
                                  " FROM rps_oth_srv_sales_taxi_dtls wkg INNER JOIN(VALUES " + updt_qry_taxi + ") " +
                                     "  AS SRC(SRC_trgt_job_id,job_id, SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_Status,SRC_pick_up_dt,SRC_pick_up_tm) " +
                                     "ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num;";
                            }
                        }
                    }
                }

                if (ins_qry_taxi != "")
                {
                    /*Inserting taxi state details for uber supplier*/
                    sSQL_U_4 = "INSERT INTO rps_oth_srv_sales_taxi_state_dtls(Oth_srv_rqst_num,oth_srl_num,src_job_id,trgt_job_id,mod_dttm,mod_by_usr_cd) Values";
                    sSQL_U_4 += ins_qry_taxi;
                }


                string sSQL_U_5 = "";
                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        if (k.SuppMapId == "MJ")
                        {
                            if (updt_qry_taxi_MJ != "")
                            {
                                /*Updating taxi details for Majenta supplier*/
                                sSQL_U_5 = "UPDATE wkg SET trgt_job_id = SRC.SRC_trgt_job_id,job_flags=optLock,job_price=netPrice,job_vat=vat,src_job_id=job_id,trgt_mod_dttm=GETDATE(),pick_up_dt=SRC_pick_up_dt,pick_up_tm=SRC_pick_up_tm" +
                                  " FROM rps_oth_srv_sales_taxi_dtls wkg INNER JOIN(VALUES " + updt_qry_taxi_MJ + ") " +
                                     "  AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_trgt_job_id,job_id,optLock,SRC_Status,netPrice,vat,mod_dttm,SRC_pick_up_dt,SRC_pick_up_tm) " +
                                     "ON SRC.SRC_OthSrvRqstNo = wkg.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num;";

                            }
                        }
                    }
                }

                string sSQL_U_6 = "";
                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        if (k.SuppMapId == "LTD")
                        {
                            if (updt_qry_LTD != "")
                            {
                                /*Updating booking reference to LTD sales details table*/
                                sSQL_U_6 = "UPDATE srv SET srv.bkng_ref=SRC.SRC_tckt_num,srv.trans_ref=SRC.Note,ltd_vnue_id=SRC_venue_id," +
                                    "ltd_evnt_dt=SRC_prfm_dt,ltd_evnt_tm=SRC_prfm_tm,offln_cncl_plcy=SRC_offln_cncl_plcy,offln_cncl_rfnd=SRC_offln_cncl_rfnd FROM rps_oth_srv_sales_ltd_dtls srv" +
                                    " INNER JOIN(VALUES " + updt_qry_LTD + ") " +
                                     "  AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_tckt_num,Note,SRC_venue_id,SRC_prfm_dt,SRC_prfm_tm,SRC_offln_cncl_plcy,SRC_offln_cncl_rfnd) " +
                                     "ON SRC.SRC_OthSrvRqstNo = srv.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num;";
                            }
                        }
                    }
                }

                string sSQL_U_7 = "";
                string sSQL_U_9 = "";
                string sSQL_U_8 = "";
                string sSQL_U_10 = "";
                var dbParamters = new DBParameters();
                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        if (k.SuppMapId == "BG" || k.SuppMapId == "GT2" || k.SuppMapId == "TB")
                        {

                            BigBusReserveResponse bigBusBookingResponse = JsonConvert.DeserializeObject<BigBusReserveResponse>(k.js_res);



                            //string query_tui = $"SELECT pckp_id,pckp_loc_addr,pckp_loc_nam,pckp_lat,pckp_lon FROM wkg_bg_bskt_dtls WHERE bskt_id='" + bigBusBookingResponse.uuid + "'";
                            //DataSet ds_ub = await this.DBUtils(true).GetDataSetAsync(query_tui, dbParamters);

                            //dbParamters = new DBParameters();
                            //dbParamters.Add("@pckp_lat", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_lat"].ToString()));
                            //dbParamters.Add("@pckp_lon", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_lon"].ToString()));
                            //dbParamters.Add("@pckp_id", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_id"].ToString()));
                            //dbParamters.Add("@pckp_loc_nam", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_loc_nam"].ToString()));
                            //dbParamters.Add("@pckp_loc_addr", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_loc_addr"].ToString()));

                            //sSQL_U_7 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + bigBusBookingResponse.uuid + "','" + bigBusBookingResponse.availabilityId + "','" + bigBusBookingResponse.supplierReference + "','" + bigBusBookingResponse.status + "','" + k.ProductId + "','" + WKG.General.Extensions.LfRoundAmount(((bigBusBookingResponse.pricing.retail / Math.Pow(10, bigBusBookingResponse.pricing.currencyPrecision)).ToString())) + "','" + k.OfflnCnclPlcy + "','" + k.OfflnCnclRfnd + "','" + k.OnlnCnclPlcy + "'),";

                            int tr = 1;
                            bool cmn_tckt_url = false;

                            var pdfOption = bigBusBookingResponse?.unitItems?
                                            .FirstOrDefault()?.ticket?.deliveryOptions?
                                            .FirstOrDefault(i => i.deliveryFormat == "PDF_URL");

                            if (string.IsNullOrEmpty(pdfOption?.deliveryValue))
                                cmn_tckt_url = true;

                            foreach (var j in bigBusBookingResponse.unitItems)
                            {
                                string bar_cd_typ = "";
                                string bar_cd = "";
                                string tckt_url = "";

                                if (cmn_tckt_url)
                                {
                                    foreach (var r in bigBusBookingResponse?.voucher?.deliveryOptions)
                                    {
                                        if (r.deliveryFormat == "QRCODE")
                                        {
                                            bar_cd_typ = r.deliveryFormat;
                                            bar_cd = r.deliveryValue;
                                        }
                                        if (r.deliveryFormat == "PDF_URL")
                                        {
                                            tckt_url = r.deliveryValue;
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var r in j.ticket?.deliveryOptions)
                                    {
                                        if (r.deliveryFormat == "QRCODE")
                                        {
                                            bar_cd_typ = r.deliveryFormat;
                                            bar_cd = r.deliveryValue;
                                        }
                                        if (r.deliveryFormat == "PDF_URL")
                                        {
                                            tckt_url = r.deliveryValue;
                                        }
                                    }

                                }
                                sSQL_U_8 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + "," + tr + ",'" + j.uuid + "','" + j.supplierReference + "','" + j.status + "','" + j.unitType + "','" + j.unitId + "','" + WKG.General.Extensions.LfRoundAmount(((j.pricing.retail / Math.Pow(10, j.pricing.currencyPrecision)).ToString())) + "','" + bar_cd_typ + "','" + bar_cd + "','" + tckt_url + "',GETDATE(),'" + emp_cd + "'),";
                                tr++;
                            }

                            sSQL_U_7 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + bigBusBookingResponse.uuid + "','" + bigBusBookingResponse.availabilityId + "','" + bigBusBookingResponse.supplierReference + "','" + bigBusBookingResponse.status + "','" + k.ProductId + "','" + WKG.General.Extensions.LfRoundAmount(((bigBusBookingResponse.pricing.retail / Math.Pow(10, bigBusBookingResponse.pricing.currencyPrecision)).ToString())) + "','" + k.OfflnCnclPlcy + "','" + k.OfflnCnclRfnd + "','" + k.OnlnCnclPlcy + "'," + (cmn_tckt_url ? 1 : 0) + "),";
                        }
                    }
                }
                if (sSQL_U_7 != "")
                {
                    sSQL_U_7 = sSQL_U_7.Remove(sSQL_U_7.Length - 1, 1);
                    sSQL_U_9 = "UPDATE srv SET srv.bskt_id=SRC.SRC_bskt_id,srv.bskt_aval_id=SRC_bskt_aval_id,srv.bskt_supp_ref=SRC_bskt_supp_ref,srv.bskt_amt=SRC_bskt_amt," +
                        "bskt_sts=SRC_bskt_sts ,offln_cncl_plcy=SRC_offln_cncl_plcy,srv.onln_cncl_plcy=SRC_onln_cncl_plcy,srv.offln_cncl_rfnd=SRC_offln_cncl_rfnd,srv.cmn_tckt_url=SRC_cmn_tckt_url FROM rps_oth_srv_sales_bg_dtls srv" +
                                    " INNER JOIN(VALUES " + sSQL_U_7 + ") " +
                                     " AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_bskt_id,SRC_bskt_aval_id,SRC_bskt_supp_ref,SRC_bskt_sts,SRC_prod_id,SRC_bskt_amt,SRC_offln_cncl_plcy," +
                                     " SRC_offln_cncl_rfnd,SRC_onln_cncl_plcy,SRC_cmn_tckt_url) " +
                                     "ON SRC.SRC_OthSrvRqstNo = srv.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num;";



                    /*inserting supplier reference to bigbus sales details table*/
                    //sSQL_U_7 = sSQL_U_7.Remove(sSQL_U_7.Length - 1, 1);
                    //sSQL_U_9 = "INSERT INTO rps_oth_srv_sales_bg_dtls(Oth_srv_rqst_num,oth_srl_num,bskt_id,bskt_aval_id,bskt_supp_ref,bskt_sts,prod_id,bskt_amt,mod_dttm,mod_by_usr_cd,pckp_id,pckp_loc_nam,pckp_loc_addr,pckp_lat,pckp_lon,offln_cncl_plcy,offln_cncl_rfnd,onln_cncl_plcy) Values";
                    //sSQL_U_9 += sSQL_U_7;
                }

                if (sSQL_U_8 != "")
                {
                    sSQL_U_8 = sSQL_U_8.Remove(sSQL_U_8.Length - 1, 1);
                    sSQL_U_10 = "UPDATE srv SET srv.bskt_itm_sts=SRC_bskt_itm_sts,srv.bskt_itm_supp_ref=SRC_bskt_itm_supp_ref,srv.tckt_sell_rate=SRC_tckt_sell_rate," +
                        "srv.bar_cd_typ=SRC_bar_cd_typ,srv.bar_cd=SRC_bar_cd,srv.tckt_url=SRC_tckt_url" +
                        " FROM rps_oth_srv_sales_bg_tckt_dtls srv" +
                                    " INNER JOIN(VALUES " + sSQL_U_8 + ") " +
                                     " AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_tckt_srl,SRC_bskt_itm_id,SRC_bskt_itm_supp_ref,SRC_bskt_itm_sts,SRC_diff_cd,SRC_diff_id,SRC_tckt_sell_rate," +
                                     "SRC_bar_cd_typ,SRC_bar_cd,SRC_tckt_url,SRC_mod_dttm,SRC_mod_by_usr_cd) " +
                                     "ON SRC.SRC_OthSrvRqstNo = srv.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num and SRC.SRC_bskt_itm_id = srv.bskt_itm_id;";


                    ///*inserting ticket details to bigbus sales ticket details table*/
                    //sSQL_U_8 = sSQL_U_8.Remove(sSQL_U_8.Length - 1, 1);
                    //sSQL_U_10 = "INSERT INTO rps_oth_srv_sales_bg_tckt_dtls(Oth_srv_rqst_num,oth_srl_num,tckt_srl,bskt_itm_id,bskt_itm_supp_ref,bskt_itm_sts,diff_cd,diff_id,tckt_sell_rate,bar_cd_typ,bar_cd,tckt_url,mod_dttm,mod_by_usr_cd) Values";
                    //sSQL_U_10 += sSQL_U_8;
                }

                string sSQL_U_11 = "";
                string sSQL_U_12 = "";
                string sSQL_U_13 = "";
                string sSQL_U_14 = "";
                foreach (var k in items)
                {
                    if (k.Errors == null)
                    {
                        string tour_dt = "";
                        string tour_tm = "";
                        if (k.SuppMapId == "TUI")
                        {
                            TUIBookingResponse tUIBookingResponse = JsonConvert.DeserializeObject<TUIBookingResponse>(k.js_res);
                            TUIBook tUIBook = JsonConvert.DeserializeObject<TUIBook>(k.js_req);
                            foreach (var r in tUIBookingResponse.items)
                            {
                                string[] dttm = r.product.date.Split(' ');
                                tour_dt = WKG.General.Extensions.FormatDate(dttm[0].ToString(), "YYYY-MM-DD", "dd-MMM-yyyy");
                                tour_tm = dttm[1];
                            }



                            //var dbParamters1 = new DBParameters();
                            //string query_tui = $"SELECT pckp_id,pckp_loc_nam,pckp_lat,pckp_lon,tckt_typ_cd,tckt_typ_nam,slot_tm FROM wkg_tui_bskt_dtls WHERE bskt_id='" + tUIBook.cart_uuid + "'";
                            //DataSet ds_ub = await this.DBUtils(true).GetDataSetAsync(query_tui, dbParamters1);

                            //dbParamters = new DBParameters();
                            //dbParamters.Add("@pckp_lat", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_lat"].ToString()));
                            //dbParamters.Add("@pckp_lon", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_lon"].ToString()));
                            //dbParamters.Add("@pckp_id", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_id"].ToString()));
                            //dbParamters.Add("@pckp_loc_nam", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["pckp_loc_nam"].ToString()));
                            //dbParamters.Add("@tckt_typ_cd", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["tckt_typ_cd"].ToString()));
                            //dbParamters.Add("@tckt_typ_nam", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["tckt_typ_nam"].ToString()));
                            //dbParamters.Add("@slot_tm", WKG.General.Extensions.IsReqNull(ds_ub.Tables[0].Rows[0]["slot_tm"].ToString()));

                            //sSQL_U_11 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + tUIBookingResponse.total_price.value + "','" + tUIBook.cart_uuid + "','" + k.ProductId + "','" + tour_dt + "','" + tour_tm + "','" + tUIBookingResponse.uuid + "','" + tUIBookingResponse.identifier + "','" + tUIBookingResponse.status + "',GETDATE(),'13036',@pckp_id,@pckp_loc_nam,@pckp_lat,@pckp_lon,@tckt_typ_cd,@tckt_typ_nam,@slot_tm),";
                            sSQL_U_11 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + ",'" + tUIBookingResponse.total_price.value + "','" + tUIBook.cart_uuid + "','" + k.ProductId + "','" + tour_dt + "','" + tour_tm + "','" + tUIBookingResponse.uuid + "','" + tUIBookingResponse.identifier + "','" + tUIBookingResponse.status + "'),";

                            int tr = 1;
                            foreach (var j in tUIBookingResponse.items)
                            {
                                string tckt_url = "";
                                foreach (var r in j.vouchers)
                                {
                                    tckt_url = r.url;
                                }
                                //sSQL_U_12 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + "," + tr + ",'" + j.uuid + "','" + j.transaction_code + "','" + j.status + "','" + j.quantity + "','" + j.retail_price_in_order_currency.value + "','" + WKG.General.Extensions.LfRoundAmount((j.retail_price_in_order_currency.value * Convert.ToDecimal(j.quantity)).ToString()) + "','" + j.product.type + "',(select top 1 diff_code FROM wkg_tui_bskt_tckt_dtls WHERE diff_id ='" + j.product.id + "' and bskt_itm_id='" + j.cart_item_uuid + "'),'" + j.product.id + "','" + tckt_url + "',GETDATE(),'13036','"+k.OfflnCnclPlcy+"','"+k.OfflnCnclRfnd+"','"+k.OnlnCnclPlcy+"'),";
                                sSQL_U_12 += "('" + k.OthSrvRqstNo + "'," + k.OthSrlNo + "," + tr + ",'" + j.uuid + "','" + j.transaction_code + "','" + j.status + "','" + j.quantity + "','" + j.retail_price_in_order_currency.value + "','" + WKG.General.Extensions.LfRoundAmount((j.retail_price_in_order_currency.value * Convert.ToDecimal(j.quantity)).ToString()) + "','" + j.product.type + "',(select top 1 diff_code FROM wkg_tui_bskt_tckt_dtls WHERE diff_id ='" + j.product.id + "' and bskt_itm_id='" + j.cart_item_uuid + "'),'" + j.product.id + "','" + tckt_url + "','" + k.OfflnCnclPlcy + "','" + k.OfflnCnclRfnd + "','" + k.OnlnCnclPlcy + "'),";
                                tr++;
                            }
                        }
                    }
                }
                if (sSQL_U_11 != "")
                {

                    sSQL_U_11 = sSQL_U_11.Remove(sSQL_U_11.Length - 1, 1);
                    sSQL_U_13 = "UPDATE srv SET srv.tot_tckt_price=SRC.SRC_tot_tckt_price,srv.tour_dt=SRC_tour_dt," +
                        "srv.tour_tm=SRC_tour_tm,srv.cnfm_bskt_uuid=SRC_cnfm_bskt_uuid," +
                        "srv.cnfm_bskt_ref=SRC_cnfm_bskt_ref ,srv.cnfm_bskt_status=SRC_cnfm_bskt_status  " +
                        "FROM rps_oth_srv_sales_tui_dtls srv" +
                                    " INNER JOIN(VALUES " + sSQL_U_11 + ") " +
                                     " AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_tot_tckt_price,SRC_rsrv_bskt_id,SRC_prod_id,SRC_tour_dt," +
                                     "SRC_tour_tm,SRC_cnfm_bskt_uuid,SRC_cnfm_bskt_ref,SRC_cnfm_bskt_status) " +
                                     "ON SRC.SRC_OthSrvRqstNo = srv.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num;";


                    /*Inserting basket reference to TUI sales details table*/
                    //sSQL_U_11 = sSQL_U_11.Remove(sSQL_U_11.Length - 1, 1);
                    //sSQL_U_13 = "Insert into rps_oth_srv_sales_tui_dtls(Oth_srv_rqst_num,oth_srl_num,tot_tckt_price,rsrv_bskt_id,prod_id,tour_dt,tour_tm,cnfm_bskt_uuid,cnfm_bskt_ref,cnfm_bskt_status,mod_dttm,mod_by_usr_cd,pckp_id,pckp_loc_nam,pckp_lat,pckp_lon,tckt_typ_cd,tckt_typ_nam,slot_tm)Values ";
                    //sSQL_U_13 += sSQL_U_11;
                }
                if (sSQL_U_12 != "")
                {

                    sSQL_U_12 = sSQL_U_12.Remove(sSQL_U_12.Length - 1, 1);
                    sSQL_U_14 = "UPDATE srv SET srv.cnfm_itm_uuid=SRC_cnfm_itm_uuid,srv.cnfm_ref=SRC_cnfm_ref," +
                        "srv.cnfm_status=SRC_cnfm_status," +
                        "srv.tckt_qty=SRC_tckt_qty,srv.tckt_sell_rate=SRC_tckt_sell_rate,srv.tckt_sale_amt=SRC_tckt_sale_amt," +
                        "srv.tckt_typ=SRC_tckt_typ,srv.diff_code=SRC_diff_code,srv.diff_id=SRC_diff_id," +
                        "srv.tckt_url=SRC_tckt_url,srv.offln_cncl_plcy=dbo.rps_fn_Req_Null(SRC_offln_cncl_plcy),srv.offln_cncl_rfnd=SRC_offln_cncl_rfnd," +
                        "srv.onln_cncl_plcy=dbo.rps_fn_Req_Null(SRC_onln_cncl_plcy) " +
                        " FROM rps_oth_srv_sales_tui_tckt_dtls srv" +
                                    " INNER JOIN(VALUES " + sSQL_U_12 + ") " +
                                     " AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_tckt_srl,SRC_cnfm_itm_uuid,SRC_cnfm_ref,SRC_cnfm_status," +
                                     "SRC_tckt_qty,SRC_tckt_sell_rate,SRC_tckt_sale_amt," +
                                     "SRC_tckt_typ,SRC_diff_code,SRC_diff_id,SRC_tckt_url,SRC_offln_cncl_plcy,SRC_offln_cncl_rfnd,SRC_onln_cncl_plcy) " +
                                     "ON SRC.SRC_OthSrvRqstNo = srv.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num and SRC.SRC_diff_id = srv.diff_id;";



                    /*inserting ticket details to TUI sales ticket details table*/
                    //sSQL_U_12 = sSQL_U_12.Remove(sSQL_U_12.Length - 1, 1);
                    //sSQL_U_14 = "Insert into rps_oth_srv_sales_tui_tckt_dtls(Oth_srv_rqst_num,oth_srl_num,tckt_srl,cnfm_itm_uuid,cnfm_ref,cnfm_status,tckt_qty,tckt_sell_rate,tckt_sale_amt,tckt_typ,diff_code,diff_id,tckt_url,mod_dttm,mod_by_usr_cd,offln_cncl_plcy,offln_cncl_rfnd,onln_cncl_plcy)Values ";

                    //sSQL_U_14 += sSQL_U_12;
                }

                string sSQL_U_15 = "";
                if (ins_LP_dltd != "")
                {

                    sSQL_U_15 = "UPDATE srv SET srv.get_pass_url=SRC.SRC_get_pass_url,srv.prnt_pass_url=SRC_prnt_pass_url," +
                        "srv.mobl_pass_url=SRC_mobl_pass_url,srv.prod_id=SRC_prod_id," +
                        "srv.cnfm_ref=SRC_cnfm_ref   " +
                        "FROM rps_oth_srv_sales_lp_dtls srv" +
                                    " INNER JOIN(VALUES " + ins_LP_dltd + ") " +
                                     " AS SRC( SRC_OthSrvRqstNo, SRC_OthSrlNo,SRC_get_pass_url,SRC_prnt_pass_url,SRC_mobl_pass_url,SRC_prod_id," +
                                     "SRC_cnfm_ref) " +
                                     "ON SRC.SRC_OthSrvRqstNo = srv.Oth_srv_rqst_num and SRC.SRC_OthSrlNo=oth_srl_num;";



                    /*Inserting confirm reference and ticket url to Londonpass sales details table*/
                    //sSQL_U_15 = "INSERT INTO rps_oth_srv_sales_lp_dtls(Oth_srv_rqst_num,oth_srl_num,get_pass_url,prnt_pass_url,mobl_pass_url,prod_id,cnfm_ref,offln_cncl_plcy,offln_cncl_rfnd) Values";
                    //sSQL_U_15 += ins_LP_dltd;
                }

                string sql_qry = sSQL_U_1 + sSQL_U_2 + sSQL_U_3 + sSQL_U_4 + sSQL_U_5 + sSQL_U_6 + sSQL_U_9 + sSQL_U_10 + sSQL_U_13 + sSQL_U_14 + sSQL_U_15;

                if (sql_qry != "")
                {
                    var output = new OperationStatus();
                    //var dbParamters_IU = new List<DBParameter>();
                    //dbParamters_IU = null;
                    using (var dbService = this.GetDBService())
                    {
                        using (var dbTran = dbService.BeginTransaction())
                        {
                            try
                            {
                                await this.DBUtils(true).ExecuteSqlCommandAsync(sql_qry, dbParamters);

                                dbTran.Commit();
                                output.IsSuccess = true;
                            }
                            catch (Exception ex)
                            {
                                try
                                {
                                    dbTran.Rollback();
                                }
                                catch (Exception ex1)
                                {
                                    this.Logger.LogError(ex1, $"Method: {nameof(this.UpdateBasketDetails)}. Level: 1. Session: {sessionInfo?.ToJsonText()}. Input: {items?.ToJsonText()}");
                                }
                                this.Logger.LogError(ex, $"Method: {nameof(this.UpdateBasketDetails)}. Level: 2. Session: {sessionInfo?.ToJsonText()}. Input: {items?.ToJsonText()}");
                                output.Message = "×" + "Something went wrong";
                                return output.Message;
                            }
                        }
                    }
                }
                return "Success";
            }
            catch (Exception ex)
            {
                return "×" + ex.Message;
            }
        }


        /*Method to insert Notes to the database*/
        public async Task<string> InserttoNotesTable(List<CartDetails.rps_oth_srv_sales_notes> rps_Oth_Srv_Sales_s)
        {
            try
            {
                if (rps_Oth_Srv_Sales_s.Count > 0)
                {
                    string query = "";
                    var dbParamters = new DBParameters();
                    foreach (var item in rps_Oth_Srv_Sales_s)
                    {
                        query += "INSERT INTO rps_oth_srv_sales_notes(Oth_srv_rqst_num,oth_srl_num,Notes,Notes_typ,Notes_desc,Mod_dttm) values" +
                            "SELECT '" + item.Oth_srv_rqst_num.ToString() + "',1,'" + item.Notes + "',notes_typ_code,notes_typ_desc,Getdate() " +
                            " FROM  rps_oth_srv_notes_typ_mast where notes_typ_code='" + item.Notes + "';";

                    }
                    this.DBUtils(true).ExecuteSqlCommand(query, dbParamters);

                }
                return await Task.FromResult<string>("Success");

            }
            catch (Exception ex)
            {
                return await Task.FromResult<string>("Fail");
            }
        }


        /*Method to insert cancel details to the database*/
        public async Task<string> UpdatecancelDetails(SessionInfo sessionInfo, SupplierCancelOutput output, CancelInput input, string sale_ref, string SuppMapId)
        {
            try
            {
                this.Logger.LogError($"3.Session Info: {sessionInfo.ToJsonText()}, CancelOutput : {output.ToJsonText()},CancelInput : {input.ToJsonText()},Datetime:{DateTime.Now}");
                string bkr_id = "";
                string Outlt_cd = !string.IsNullOrEmpty(input.Outlet) ? input.Outlet : "";
                string query5 = "";
                string query2 = string.Empty;
                string query4 = string.Empty;
                string query6 = string.Empty;
                string query7 = string.Empty;
                var dbParamters1 = new DBParameters();
                if (output != null)
                {

                    var dbParamters = new DBParameters();
                    string query = $@"SELECT web_emp_cd FROM wkg_cntrl_param_mast ;
                                      {(SuppMapId != SupplierMapId.Majenta ? string.Empty :
                                      $@"SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IS NULL AND act_inact_ind = 'A' AND supp_cd IN (select maj_supp_cd  from rps_cntrl_param_mast);
                                      SELECT Cust_cd,ISNULL(fr_accnt_ref,'')fr_accnt_ref FROM rps_supp_cust_param_mast WHERE ISNULL(fr_accnt_ref,'') <> '' AND Cust_cd IN (select cust_cd from wkg_pos_ssm_config WHERE  ssm_id='{input.SSMId}') AND act_inact_ind = 'A' AND supp_cd  IN (select maj_supp_cd  from rps_cntrl_param_mast);")}";
                    DataSet dsc = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                    string as_fr_accnt_ref = string.Empty;
                    string emp_cd = !string.IsNullOrEmpty(input.Empcd) ? input.Empcd : dsc.Tables[0].Rows[0]["web_emp_cd"].ToString();
                    if (SuppMapId == SupplierMapId.Majenta)
                    {
                        if (dsc.Tables[1].Rows.Count > 0)
                        {
                            as_fr_accnt_ref = dsc.Tables[1].Rows[0]["fr_accnt_ref"].ToString();
                        }
                        if (dsc.Tables[2].Rows.Count > 0)
                        {
                            as_fr_accnt_ref = dsc.Tables[2].Rows[0]["fr_accnt_ref"].ToString();
                        }

                        string query1 = $"SELECT echo_bkr_id FROM rps_emp_mj_bkr_mpng WHERE  accnt_ref='{as_fr_accnt_ref}' and  emp_cd='{emp_cd}' ;";
                        DataSet dsc1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters);
                        if (dsc1.Tables[0].Rows.Count > 0)
                        {
                            bkr_id = dsc1.Tables[0].Rows[0]["echo_bkr_id"].ToString();
                        }
                        if (bkr_id != "")
                        {
                            string query3 = $"SELECT  Outlt_cd FROM rps_api_bkr_config WHERE api_bkrId = '{bkr_id}' ;";
                            DataSet dsc3 = await this.DBUtils(true).GetDataSetAsync(query3, dbParamters);
                            if (dsc3.Tables[0].Rows.Count > 0)
                            {
                                Outlt_cd = dsc3.Tables[0].Rows[0]["Outlt_cd"].ToString();
                            }
                        }
                    }

                    /*Inserting cancel details in sales details table*/
                    dbParamters1.Add("@Oth_srv_rqst_num", $"{input.OthSrvRqstNo}");
                    dbParamters1.Add("@oth_srl_num", $"{input.OthSrlNo}");
                    dbParamters1.Add("@Outlt_cd", Outlt_cd);
                    dbParamters1.Add("@Emp_cd", emp_cd);
                    dbParamters1.Add("@CancelCharge", string.IsNullOrEmpty(input.CancelCharge) ? "0" : input.CancelCharge);
                    dbParamters1.Add("@CancelRefundAmt", output.RefundAmount);
                    dbParamters1.Add("@CancelReference", output.CancelReference);
                    dbParamters1.Add("@Poscd", input.Poscd);
                    query2 = @" Insert into rps_oth_srv_sales_dtls(Oth_srv_rqst_num,oth_srl_num,Outlt_cd,Ancillary_id,sell_rate,Emp_Cmmsn,sale_qty,
                                       sale_Amount,Emp_cd,Gst_lname,Gst_fname,Status,rmrks,Rtrn_ind,Cncl_emp_cd,cncl_dttm,Mod_dttm,bkd_date,supp_ref_num,supp_paid,
                                       supp_inv_ref,prnt_srl_num,sec_dpst,rsn_cd,batch_id,cust_cd,Mod_by_usrcd,supp_tckt_num,bkng_fee,fee,proj_cd)";
                    if (SuppMapId == SupplierMapId.NationalExpress)
                    {
                        query2 += $@"SELECT Oth_srv_rqst_num,(SELECT ISNULL(MAX(oth_srl_num),0)FROM rps_oth_srv_sales_dtls WITH (NOLOCK) WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num =@oth_srl_num) + 1,CASE WHEN ISNULL(@Outlt_cd,'') = '' then Outlt_cd else @Outlt_cd end,Ancillary_id,sell_rate,Emp_Cmmsn,sale_qty * -1,
                                 sale_Amount * -1,Emp_cd,Gst_lname,Gst_fname,'C',rmrks,Rtrn_ind,Emp_cd,GETDATE(),GETDATE(),bkd_date,@CancelReference,supp_paid,supp_inv_ref,
                                 prnt_srl_num,sec_dpst,rsn_cd,(SELECT MAX(ISNULL(batch_id,0) + 1) FROM rps_oth_srv_sales_dtls WITH (NOLOCK) WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num =@oth_srl_num),cust_cd,@Emp_cd,supp_tckt_num,0.0,(sale_Amount-@CancelRefundAmt),@Poscd
                                 FROM rps_oth_srv_sales_dtls WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";
                    }
                    else
                    {
                        query2 += $@"SELECT Oth_srv_rqst_num,(SELECT ISNULL(MAX(oth_srl_num),0)FROM rps_oth_srv_sales_dtls WITH (NOLOCK) WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num =@oth_srl_num) + 1,CASE WHEN ISNULL(@Outlt_cd,'') = '' then Outlt_cd else @Outlt_cd end,Ancillary_id,sell_rate,Emp_Cmmsn,sale_qty * -1,
                                 sale_Amount * -1,Emp_cd,Gst_lname,Gst_fname,'C',rmrks,Rtrn_ind,Emp_cd,GETDATE(),GETDATE(),bkd_date,supp_ref_num,supp_paid,supp_inv_ref,
                                 prnt_srl_num,sec_dpst,rsn_cd,(SELECT MAX(ISNULL(batch_id,0) + 1) FROM rps_oth_srv_sales_dtls WITH (NOLOCK) WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num =@oth_srl_num),cust_cd,@Emp_cd,supp_tckt_num,0.0,@CancelCharge,@Poscd
                                 FROM rps_oth_srv_sales_dtls WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";
                    }
                    if (input.Poscd == "SSM")
                    {
                        /*Inserting cancel email log in booking email log details table*/
                        query4 = "INSERT INTO rps_api_bkr_email_log(Oth_srv_rqst_num,oth_srl_num,tmpl_id,email_id,sndr_email,mail_bcc,mail_cc,crtd_by_usr_cd,ctrd_dttm,email_typ,error_dtls)";

                        query4 += @"SELECT lg.Oth_srv_rqst_num,lg.oth_srl_num,NULL,email_id,sndr_email,mail_bcc,mail_cc,@Emp_cd,GETDATE(),
                                CASE WHEN supp.supp_map_id='UB' THEN 'UBRCNCL'  WHEN supp.supp_map_id='MJ' THEN 'WKLCNCL' WHEN supp.supp_map_id='BG' THEN 'BGCNCL' WHEN supp.supp_map_id='LTD' THEN 'LTDCNCL' WHEN supp.supp_map_id='TUI' THEN 'TUICNCL' WHEN supp.supp_map_id='LP' THEN 'LPCNCL' WHEN supp.supp_map_id='GT2' THEN 'GTCNCL' WHEN supp.supp_map_id='TB' THEN 'TBCNCL' WHEN supp.supp_map_id='DB' THEN 'DBCNCL' ELSE '' END,error_dtls
                                FROM rps_api_bkr_email_log lg INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = lg.Oth_srv_rqst_num AND sale.oth_srl_num = lg.oth_srl_num
                                INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                                INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                                WHERE lg.Oth_srv_rqst_num = @Oth_srv_rqst_num AND lg.oth_srl_num = @oth_srl_num
                                AND email_typ = CASE WHEN supp.supp_map_id = 'UB' THEN 'UBRBKNG' WHEN  supp.supp_map_id = 'MJ' THEN 'WKLBKNG' WHEN  supp.supp_map_id = 'LTD' THEN 'LTDBKNG' WHEN  supp.supp_map_id = 'TUI' THEN 'TUIBKNG' WHEN  supp.supp_map_id = 'BG' THEN 'BGBKNG' WHEN  supp.supp_map_id = 'LP' THEN 'LPBKNG' WHEN supp.supp_map_id='GT2' THEN 'GTBKNG' WHEN supp.supp_map_id='TB' THEN 'TBBKNG' WHEN supp.supp_map_id='DB' THEN 'DBBKNG' ELSE '' END;";

                    }
                    /*Updating cancel status in tui ticket details table*/
                    query6 = string.Empty;
                    if (SuppMapId == SupplierMapId.TUI)
                    {
                        query6 = "Update rps_oth_srv_sales_tui_tckt_dtls set tui_cncl_status='C' WHERE Oth_srv_rqst_num= @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num and ISNULL(tui_cncl_status,'')<>'C'; ";
                    }
                    query7 = "";
                    if (output.NonCancelledItems != null && output.NonCancelledItems.Count > 0)
                    {
                        string msg = "";
                        foreach (var item in output.NonCancelledItems)
                        {
                            msg += item.diff_code + " - " + item.tckt_qty + " ";
                            query6 += $"Update rps_oth_srv_sales_tui_tckt_dtls set tui_cncl_status='S' WHERE Oth_srv_rqst_num= @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num and diff_code='{item.diff_code}'  and ISNULL(tui_cncl_status,'')<>'C';";
                        }
                        /*Inserting into internal notes details table*/
                        query7 = $@"Insert into rps_srv_rqst_intrnl_notes(rmrks,Mod_by_usr_cd,mod_dttm,sale_ref,ref_typ,ref_num) values(
                                'Partially cancelled, still pending : {msg}',@Emp_cd,GETDATE(),'{sale_ref}','R','{input.OthSrvRqstNo}');";
                        query5 = query6 + query7;
                    }
                    else
                    {
                        query5 = query2 + query4 + query6;
                    }
                }

                var output1 = new OperationStatus();
                var dbParamters_IU = new List<DBParameter>();
                string sql = string.Empty;
                using (var dbService = this.GetDBService(true))
                {
                    using (var dbTran = dbService.BeginTransaction())
                    {
                        try
                        {

                            if (!string.IsNullOrEmpty(query2))
                            {
                                sql = query2;
                                await dbService.ExecuteSqlCommandAsync(query2, dbParamters1);
                            }
                            if (!string.IsNullOrEmpty(query4))
                            {
                                sql = query4;
                                await dbService.ExecuteSqlCommandAsync(query4, dbParamters1);
                            }

                            if (!string.IsNullOrEmpty(query6))
                            {
                                sql = query6;
                                await dbService.ExecuteSqlCommandAsync(query6, dbParamters1);
                            }

                            if (!string.IsNullOrEmpty(query7))
                            {
                                sql = query7;
                                await dbService.ExecuteSqlCommandAsync(query7, dbParamters1);
                            }

                            //await dbService.ExecuteSqlCommandAsync(query5, dbParamters1);


                            dbTran.Commit();
                            output1.IsSuccess = true;
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                dbTran.Rollback();
                            }
                            catch (Exception ex1)
                            {
                                this.Logger.LogError(ex1, $"Method: {nameof(this.AddBasketDetails)}. Level: 1. Session: {sessionInfo?.ToJsonText()}. Input: {output?.ToJsonText()}");
                            }
                            this.Logger.LogError(ex, $"Method: {nameof(this.AddBasketDetails)}. Level: 2. Session: {sessionInfo?.ToJsonText()}. Input: {output?.ToJsonText()}");
                            output1.Message = "×" + $"Something went wrong, {ex.ToJsonText()},sql:{sql}  ,Parameters:\n{string.Join(',', dbParamters1.Select(param => $"{param.Key}:{param.Value}\n"))}";
                            return output1.Message;
                        }
                    }
                }
                return await Task.FromResult<string>("Success");
            }
            catch (Exception ex)
            {
                return await Task.FromResult<string>("Fail");
            }
        }

        public async Task UpdateDeliveryTypeId(string delivery_type_id, string OthSrvReq)
        {
            try
            {
                //List<LogDets> log = new List<LogDets>();
                var dbParamters = new DBParameters();
                dbParamters.Add("@delivery_type_id", delivery_type_id);
                dbParamters.Add("@OthSrvRqstNo", OthSrvReq);
                string query = "update rps_oth_srv_sales_ltd_dtls set dlvry_id=@delivery_type_id where Oth_srv_rqst_num=@OthSrvRqstNo;"; ;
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
                                Logger.LogError(ex1, $"Method: {nameof(UpdateDeliveryTypeId)}");
                            }
                            Logger.LogError(ex, $"Method: {nameof(UpdateDeliveryTypeId)}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message, $"Method: {nameof(this.UpdateDeliveryTypeId)}");
            }
        }

        private void DbBookingStatus(SessionInfo sessionInfo, string reservationId, string Poscd, string SSMId, string othSrvReqNo, string departureTime)
        {
            var t = Task.Run(async () =>
            {
                using var scope = this.CreateScope();
                ISSMCoachService service = scope.ServiceProvider.GetService(typeof(ISSMCoachService)) as ISSMCoachService;
                _ = await service.DbBookingStatusUpdateAsync(sessionInfo, reservationId, Poscd, SSMId, othSrvReqNo, departureTime, true);
            });
        }
        private async Task<string> DbBookingStatusAwait(SessionInfo sessionInfo, string reservationId, string Poscd, string SSMId, string othSrvReqNo, string departureTime)
        {
            using var scope = this.CreateScope();
            ISSMCoachService service = scope.ServiceProvider.GetService(typeof(ISSMCoachService)) as ISSMCoachService;
            return await service.DbBookingStatusUpdateAsync(sessionInfo, reservationId, Poscd, SSMId, othSrvReqNo, departureTime, false);
        }
        private async Task UberPinUpdateAsync(SessionInfo sessionInfo, UberRefreshInput input)
        {
            using var scope = this.CreateScope();
            ISSMTransferService service = scope.ServiceProvider.GetService(typeof(ISSMTransferService)) as ISSMTransferService;
            _ = await service.FetchStatusUber(sessionInfo, input);
        }

        #endregion

    }
}