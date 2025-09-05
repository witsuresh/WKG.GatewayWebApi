using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Dynamic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
//using WKG.Tour.Core.Domain;
using WKL.Data;
//using static System.Collections.Specialized.BitVector32;
using static WKG.GatewaySSM.Model.CartDetails;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using static WKG.General.Common;

namespace WKG.GatewaySSM.Services
{
    public class SSMService: WKLServiceManger,ISSMService
    {

        #region elements
        private readonly string enableDbLog;
        #endregion

        #region Constructor

        public SSMService(IServiceProvider serviceProvider, ILogger<SSMService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }

        #endregion

        /*Method to get LTD Product Details*/
        public async Task<LTDProductDetails> GetLTDProductDetails(SessionInfo sessionInfo,string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new LTDProductDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", General.Common.SupplierMapId.LondonTheatreDirect);
                //string query = $"SELECT ltd_tckt_pln_prc, ltd_aval_mnts_for,ltd_rsrv_expry_min,ltd_bkng_fee,ltd_cncl_plcy,ltd_cncl_rfnd,ISNULL(ltd_max_tckts,6) ltd_max_tckts FROM wkg_cntrl_param_mast;";
                //query += $"SELECT lang_cd FROM wkg_pos_accptd_lang where lang_cd='en-GB';";
                //query += $"SELECT evnt_typ_id,evnt_typ_nam FROM wkg_ltd_evnt_typ_mast where ISNULL(act_inact_ind,0)=1 and ISNULL(evnt_typ_aval,0)=1;";
                //query += $"SELECT dlvry_typ_id,dlvry_typ_nam,dlvry_price FROM wkg_ltd_dlvry_typ_mast where ISNULL(act_inact_ind,0)=1 and ISNULL(dlvry_typ_aval,0)=1;";
                //query += $"SELECT P.ltd_prod_id,ISNULL(E.evnt_typ_id,'')evnt_typ_id,E.evnt_typ_nam" +
                //    $",CASE WHEN PEG.prod_nam IS NOT NULL  THEN PEG.prod_nam ELSE  ltd_evnt_nam END ltd_evnt_nam,0 EventType,evnt_dtls,venue_dtls," +
                //    $" CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam" +
                //    $",ISNULL(PE.wkg_markup,0)wkg_markup,ISNULL(ovrd.prod_featrd,0)prod_featrd,ISNULL(latitude,0)latitude,ISNULL(longitude,0)longitude,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ" +
                //    $" FROM wkg_ltd_prod_dtl P LEFT JOIN wkg_ltd_evnt_typ_mast E ON P.evnt_typ_id=E.evnt_typ_id" +
                //    $" LEFT JOIN wkg_supp_img_dtls I ON P.ltd_prod_id=I.prod_id AND I.supp_map_id='LTD' and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1" +
                //    $" INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId " +
                //    $" LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.ltd_prod_id and PEG.supp_map_id='LTD' and  PEG.lang_cd='en-GB'" +
                //    $" LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.ltd_prod_id=PE.Prod_id AND PE.supp_map_id='LTD' AND PE.pos_grp_id=ssm.pos_grp_id " +
                //    $" LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.ltd_prod_id AND ovrd.supp_map_id='LTD'" +
                //    $" LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1" +
                //    $" where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.ltd_prod_aval,0)=1  and ISNULL(PE.act_inact_ind,1)=1  and CAST(end_dt as date) >= CAST(getdate() as date);";
                //    query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='LTD';";

                string query = @"SELECT p.ltd_tckt_pln_prc, c.ltd_aval_mnts_for, c.ltd_rsrv_expry_min, c.ltd_bkng_fee, c.ltd_cncl_plcy, c.ltd_cncl_rfnd, c.ltd_max_tckts
                                 FROM wkg_cntrl_param_mast p CROSS JOIN (
                                 SELECT ISNULL(aval_mnts_for,0) AS ltd_aval_mnts_for, ISNULL(rsrv_expry_min,0) AS ltd_rsrv_expry_min, ISNULL(bkng_fee,0) AS ltd_bkng_fee, ISNULL(cncl_plcy,'') AS ltd_cncl_plcy,
                                 ISNULL(cncl_rfnd,0) AS ltd_cncl_rfnd, ISNULL(max_tckts_allwd,6) AS ltd_max_tckts FROM wkg_supp_config WHERE supp_map_id = @supp_map_id) c;
                                 
                                 SELECT lang_cd FROM wkg_pos_accptd_lang where lang_cd='en-GB';
                                 
                                 SELECT evnt_typ_id,evnt_typ_nam FROM wkg_ltd_evnt_typ_mast where ISNULL(act_inact_ind,0)=1 and ISNULL(evnt_typ_aval,0)=1
                                 
                                 SELECT dlvry_typ_id,dlvry_typ_nam,dlvry_price FROM wkg_ltd_dlvry_typ_mast where ISNULL(act_inact_ind,0)=1 and ISNULL(dlvry_typ_aval,0)=1
                                 
                                 SELECT P.ltd_prod_id,ISNULL(E.evnt_typ_id,'')evnt_typ_id,E.evnt_typ_nam
                                 ,CASE WHEN PEG.prod_nam IS NOT NULL  THEN PEG.prod_nam ELSE  ltd_evnt_nam END ltd_evnt_nam,0 EventType,evnt_dtls,venue_dtls,
                                 CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam
                                 ,ISNULL(PE.wkg_markup,0)wkg_markup,ISNULL(ovrd.prod_featrd,0)prod_featrd,ISNULL(latitude,0)latitude,ISNULL(longitude,0)longitude,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ
                                 FROM wkg_ltd_prod_dtl P LEFT JOIN wkg_ltd_evnt_typ_mast E ON P.evnt_typ_id=E.evnt_typ_id
                                 LEFT JOIN wkg_supp_img_dtls I ON P.ltd_prod_id=I.prod_id AND I.supp_map_id='LTD' and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId 
                                 LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.ltd_prod_id and PEG.supp_map_id='LTD' and  PEG.lang_cd='en-GB'
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.ltd_prod_id=PE.Prod_id AND PE.supp_map_id='LTD' AND PE.pos_grp_id=ssm.pos_grp_id 
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.ltd_prod_id AND ovrd.supp_map_id='LTD'
                                 LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1
                                 where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.ltd_prod_aval,0)=1  and ISNULL(PE.act_inact_ind,1)=1  and CAST(end_dt as date) >= CAST(getdate() as date);
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='LTD';";



                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable cnt_prm_dt = ds.Tables[0];
                DataTable lng_dt = ds.Tables[1];
                DataTable evnt_dt = ds.Tables[2];
                DataTable dlvry_dt = ds.Tables[3];
                DataTable prd_dt = ds.Tables[4];
                DataTable cnf_dt = ds.Tables[5];

                string evnt_typ_id = "";
                string evnt_typ_nam = "";
                List<WKG.GatewaySSM.Model.Theatre> theatreslist = new List<WKG.GatewaySSM.Model.Theatre>();
                LTDProductDetails lTDProductDetails = new LTDProductDetails();
                lTDProductDetails.SuppMapId = "LTD";
                for (int i = 0; i < lng_dt.Rows.Count; i++)
                {
                    WKG.GatewaySSM.Model.Theatre theatre = new WKG.GatewaySSM.Model.Theatre();
                    TheatreDtls theatreDtls = new TheatreDtls();
                    Product product = new Product();
                    theatre.Lang = lng_dt.Rows[i]["lang_cd"].ToString();
                    theatreDtls.max_tckts = cnt_prm_dt.Rows[0]["ltd_max_tckts"].ToString() == null ? "" : Base64Encode(cnt_prm_dt.Rows[0]["ltd_max_tckts"].ToString(), EncodeRequired);
                    theatreDtls.aval_mnths = cnt_prm_dt.Rows[0]["ltd_aval_mnts_for"].ToString()==null?"":Base64Encode(cnt_prm_dt.Rows[0]["ltd_aval_mnts_for"].ToString(),EncodeRequired);
                    theatreDtls.rsrv_expry_min = cnt_prm_dt.Rows[0]["ltd_rsrv_expry_min"].ToString()==null?"":Base64Encode(cnt_prm_dt.Rows[0]["ltd_rsrv_expry_min"].ToString(),EncodeRequired);
                    theatreDtls.tckt_pln_prc = cnt_prm_dt.Rows[0]["ltd_tckt_pln_prc"].ToString()==null?"":Base64Encode(cnt_prm_dt.Rows[0]["ltd_tckt_pln_prc"].ToString(), EncodeRequired);
                    theatreDtls.tckt_bkng_fee = cnt_prm_dt.Rows[0]["ltd_bkng_fee"].ToString() == null ? "" : Base64Encode(cnt_prm_dt.Rows[0]["ltd_bkng_fee"].ToString(), EncodeRequired);
                    theatreDtls.CancellationPolicy = cnt_prm_dt.Rows[0]["ltd_cncl_plcy"].ToString() == null ? "" : Base64Encode(cnt_prm_dt.Rows[0]["ltd_cncl_plcy"].ToString(), EncodeRequired);
                    theatreDtls.CancelRefund = cnt_prm_dt.Rows[0]["ltd_cncl_rfnd"].ToString() == null ? "0" : Base64Encode(cnt_prm_dt.Rows[0]["ltd_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    if (cnf_dt.Rows.Count > 0) {
                        theatreDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                        theatreDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                    }

                    List<EvntTyp> EvntTyplst = new List<EvntTyp>();
                    List<DlvryTyp> dlvryTypslst = new List<DlvryTyp>();
                    List<ProdDtls> productLst = new List<ProdDtls>();
                    for (int j = 0; j < evnt_dt.Rows.Count; j++)
                    {
                        if (evnt_dt.Rows[j]["evnt_typ_nam"].ToString() == "Others")
                        {
                            evnt_typ_id = Base64Encode(evnt_dt.Rows[j]["evnt_typ_id"].ToString(), EncodeRequired);
                            evnt_typ_nam = Base64Encode(evnt_dt.Rows[j]["evnt_typ_nam"].ToString(), EncodeRequired);
                        }
                        List<EvntTyp> evntTypkst = new List<EvntTyp>();
                        EvntTyp evntTyp = new EvntTyp();
                        evntTyp.evnt_typ_id = Base64Encode(evnt_dt.Rows[j]["evnt_typ_id"].ToString(), EncodeRequired);
                        evntTyp.evnt_typ_nam = Base64Encode(evnt_dt.Rows[j]["evnt_typ_nam"].ToString(), EncodeRequired);
                        evntTypkst.Add(evntTyp);
                        EvntTyplst.AddRange(evntTypkst);
                    }
                    for (int k = 0; k < dlvry_dt.Rows.Count; k++)
                    {
                        List<DlvryTyp> dlvryTyps = new List<DlvryTyp>();
                        DlvryTyp dlvryTyp = new DlvryTyp();
                        dlvryTyp.dlvry_typ_id = Base64Encode(dlvry_dt.Rows[k]["dlvry_typ_id"].ToString(), EncodeRequired);
                        dlvryTyp.dlvry_typ_nam = Base64Encode(dlvry_dt.Rows[k]["dlvry_typ_nam"].ToString(), EncodeRequired);
                        dlvryTyp.dlvry_price = Base64Encode(dlvry_dt.Rows[k]["dlvry_price"].ToString(), EncodeRequired);
                        dlvryTypslst.Add(dlvryTyp);
                        dlvryTypslst.AddRange(dlvryTyps);
                    }
                    for (int l = 0; l < prd_dt.Rows.Count; l++)
                    {
                        ProdDtls prodDtls = new ProdDtls();
                        List<ProdDtls> productList = new List<ProdDtls>();
                        prodDtls.EventId = Base64Encode(prd_dt.Rows[l]["ltd_prod_id"].ToString(), EncodeRequired);
                        prodDtls.evnt_typ_nam = prd_dt.Rows[l]["evnt_typ_id"].ToString() == "" ? evnt_typ_nam : Base64Encode(prd_dt.Rows[l]["evnt_typ_nam"].ToString(), EncodeRequired);
                        prodDtls.Name = Base64Encode(prd_dt.Rows[l]["ltd_evnt_nam"].ToString(), EncodeRequired);
                        prodDtls.EventType = prd_dt.Rows[l]["evnt_typ_id"].ToString() == "" ? Base64Encode(evnt_typ_id, EncodeRequired) : Base64Encode(prd_dt.Rows[l]["evnt_typ_id"].ToString(), EncodeRequired);
                        Event evn = JsonConvert.DeserializeObject<Event>(prd_dt.Rows[l]["evnt_dtls"].ToString());
                        if (prd_dt.Rows[l]["venue_dtls"].ToString() == "")
                        {
                            prodDtls.VenueId = "";
                            prodDtls.VenueName = "";
                            prodDtls.Address = "";
                            prodDtls.City = "";
                            prodDtls.Postcode = "";
                            prodDtls.NearestTube = "";
                            prodDtls.Train = "";
                        }
                        else
                        {
                            JObject VDTY = JObject.Parse(prd_dt.Rows[l]["venue_dtls"].ToString());
                            string venueResult = VDTY["Venue"].ToString();
                            Venue venues = JsonConvert.DeserializeObject<Venue>(venueResult);
                            prodDtls.VenueId = Base64Encode(venues.VenueId.ToString(), EncodeRequired);
                            prodDtls.VenueName = Base64Encode(venues.Name.ToString(), EncodeRequired);
                            prodDtls.Address = Base64Encode(venues.Address.ToString(), EncodeRequired);
                            prodDtls.City = Base64Encode(venues.City.ToString(), EncodeRequired);
                            prodDtls.Postcode = venues.Postcode == null ? "" : Base64Encode(venues.Postcode.ToString(), EncodeRequired);
                            prodDtls.NearestTube = venues.NearestTube == null ? "" : Base64Encode(venues.NearestTube.ToString(), EncodeRequired);
                            prodDtls.Train = venues.Train == null ? "" : Base64Encode(venues.Train.ToString(), EncodeRequired);
                        }
                        prodDtls.TagLine = evn.TagLine == null ? "" : Base64Encode(evn.TagLine.ToString(), EncodeRequired);
                        prodDtls.EventMinimumPrice = Base64Encode((evn.CurrentPrice + Convert.ToDecimal(prd_dt.Rows[l]["wkg_markup"])).ToString(), EncodeRequired);
                        prodDtls.MainImageUrl = (prd_dt.Rows[l]["img_nam"].ToString()==null || prd_dt.Rows[l]["img_nam"].ToString() =="")? "":Base64Encode("ltd/" + prd_dt.Rows[l]["img_nam"].ToString(), EncodeRequired);
                        prodDtls.Description = Base64Encode(evn.Description.ToString(), EncodeRequired);
                        prodDtls.ImportantNotice = evn.ImportantNotice == null ? "" : Base64Encode(evn.ImportantNotice.ToString(), EncodeRequired);
                        prodDtls.RunningTime = evn.RunningTime == null ? "" : Base64Encode(evn.RunningTime.ToString(), EncodeRequired);
                        prodDtls.MinimumAge = evn.MinimumAge == null ? "" : Base64Encode(evn.MinimumAge.ToString(), EncodeRequired);
                        prodDtls.prod_featrd = Base64Encode(prd_dt.Rows[l]["prod_featrd"].ToString(), EncodeRequired);
                        prodDtls.latitude = prd_dt.Rows[l]["latitude"].ToString()== "0.000000000" ? "": Base64Encode(prd_dt.Rows[l]["latitude"].ToString(), EncodeRequired);
                        prodDtls.longitude = prd_dt.Rows[l]["longitude"].ToString() == "0.000000000" ? "" : Base64Encode(prd_dt.Rows[l]["longitude"].ToString(), EncodeRequired);
                        prodDtls.excptn_sort = prd_dt.Rows[l]["excptn_sort"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[l]["excptn_sort"].ToString(), EncodeRequired);
                        prodDtls.ovrd_sort = prd_dt.Rows[l]["ovrd_sort"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[l]["ovrd_sort"].ToString(), EncodeRequired);
                        prodDtls.BookingFee = (prd_dt.Rows[l]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[l]["ovrd_bkng_fee"].ToString() == "")? ((prd_dt.Rows[l]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[l]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "")? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)):Base64Encode(prd_dt.Rows[l]["ssm_bkng_fee"].ToString(), EncodeRequired)): Base64Encode(prd_dt.Rows[l]["ovrd_bkng_fee"].ToString(), EncodeRequired)  ;
                        prodDtls.BookingFeeType = (prd_dt.Rows[l]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[l]["ovrd_bkng_fee_typ"].ToString() == "")? ((prd_dt.Rows[l]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[l]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "")? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)):Base64Encode(prd_dt.Rows[l]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)): Base64Encode(prd_dt.Rows[l]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired)  ;
                        productList.Add(prodDtls);
                        productLst.AddRange(productList);
                    }
                    theatre.Product = product;
                    theatre.TheatreDtls = theatreDtls;
                    theatreDtls.EvntTyp = EvntTyplst;
                    theatreDtls.DlvryTyp = dlvryTypslst;
                    theatre.Product.ProdDtls = productLst;
                    theatreslist.Add(theatre);
                }
                lTDProductDetails.Theatre = theatreslist;
                output = lTDProductDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<LTDError> { new LTDError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();

                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetLTDProductDetails", log);
                }
            }
            return output;
        }


        /*Method to get TUI Product Details*/
        public async Task<TUIProductDetails> GetTUIProductDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new TUIProductDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();

            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", General.Common.SupplierMapId.TUI);

                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_ssm_config POS INNER JOIN wkg_pos_grp_mast GRP ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id = @SSMId), ',')) ;

                                 SELECT p.api_gtwy_mode, c.tui_bkng_fee, c.tui_aval_mnts_for, c.tui_cncl_plcy, c.tui_cncl_rfnd, p.tui_dflt_flds, c.tui_max_tckts
                                 FROM wkg_cntrl_param_mast p CROSS JOIN (
                                 SELECT ISNULL(bkng_fee,0) AS tui_bkng_fee,ISNULL(aval_mnts_for,0) AS tui_aval_mnts_for,ISNULL(cncl_plcy,'') AS tui_cncl_plcy,ISNULL(cncl_rfnd,0) AS tui_cncl_rfnd,ISNULL(max_tckts_allwd,6)
                                 AS tui_max_tckts FROM wkg_supp_config WHERE supp_map_id = @supp_map_id) c;
                                 
                                 SELECT tui_prod_id,P.lang_cd,
                                 CASE WHEN PEG.prod_nam IS NOT NULL  THEN PEG.prod_nam ELSE  tui_prod_nam END tui_prod_nam,tui_prod_dtls,ISNULL(ovrd.tui_ctgry_ids,'OTH') tui_ctgry_ids,
                                 CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam
                                 ,ISNULL(PE.wkg_markup,0)wkg_markup,ISNULL(ovrd.prod_featrd,0)prod_featrd,ISNULL(ovrd.latitude,0)latitude,ISNULL(ovrd.longitude,0)longitude,isnull(ovrd.sort_ordr,9999)ovrd_sort
                                 ,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ,
                                 ISNULL(pssngr_info_req,0)pssngr_info_req,ISNULL(extra_data_req,0)extra_data_req
                                 FROM [dbo].wkg_tui_prod_dtl P
                                 INNER JOIN wkg_tui_city tcty ON tcty.tui_city_cd=p.tui_city_cd
                                 INNER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId
                                 LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_img_dtls I ON P.tui_prod_id = I.prod_id AND I.supp_map_id = @supp_map_id and ISNULL(I.act_inact_ind,0)= 1 and ISNULL(i.img_aval,0)= 1
                                 LEFT JOIN wkg_supp_prod_ovrd SO ON SO.prod_id=P.tui_prod_id
                                 LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.tui_prod_id and PEG.supp_map_id=@supp_map_id and  PEG.lang_cd=P.lang_cd
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.tui_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.tui_prod_id AND ovrd.supp_map_id=@supp_map_id
                                 LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1
                                 LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.wkg_city_cd=tcty.wkg_city_cd AND pcty.supp_map_id=@supp_map_id AND pcty.prod_id=p.tui_prod_id
                                 where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.tui_prod_aval,0)=1  and ISNULL(PE.act_inact_ind,1)=1 and( rcty.City_cd IN
                                 (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds,''), ',')))
                                 AND ISNULL(pcty.act_inact_ind,P.act_inact_ind)=1;
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id=@supp_map_id;";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lng_dt = ds.Tables[0];
                DataTable curr_dt = ds.Tables[1];
                DataTable prd_dt = ds.Tables[2];
                DataTable cnf_dt = ds.Tables[3];

                string CategoryTypes = "";
                List<WKG.GatewaySSM.Model.Tour> Tour_list = new List<WKG.GatewaySSM.Model.Tour>();
                TUIProductDetails tUIProductDetails = new TUIProductDetails();
                tUIProductDetails.SuppMapId = "TUI";
                for (int i = 0; i < lng_dt.Rows.Count; i++)
                {
                    WKG.GatewaySSM.Model.Tour tour = new WKG.GatewaySSM.Model.Tour();
                    tour.Lang = lng_dt.Rows[i]["lang_cd"].ToString();
                    TourDtls tourDtls = new TourDtls();
                    if (cnf_dt.Rows.Count > 0)
                    {
                        tourDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                        tourDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                    }
                    tourDtls.TuiMaxTckts = curr_dt.Rows[0]["tui_max_tckts"].ToString() == null ? "" : Base64Encode(curr_dt.Rows[0]["tui_max_tckts"].ToString(), EncodeRequired);
                    tourDtls.TuiDfltFlds = curr_dt.Rows[0]["tui_dflt_flds"].ToString() == null ? "" : Base64Encode(curr_dt.Rows[0]["tui_dflt_flds"].ToString(), EncodeRequired);
                    tourDtls.tui_aval_mnts_for = curr_dt.Rows[0]["tui_aval_mnts_for"].ToString() == null ? "" : Base64Encode(curr_dt.Rows[0]["tui_aval_mnts_for"].ToString(), EncodeRequired);
                    tourDtls.CancellationPolicy = curr_dt.Rows[0]["tui_cncl_plcy"].ToString() == null ? "" : Base64Encode(curr_dt.Rows[0]["tui_cncl_plcy"].ToString(), EncodeRequired);
                    tourDtls.CancelRefund = curr_dt.Rows[0]["tui_cncl_rfnd"].ToString() == null ? "0" : Base64Encode(curr_dt.Rows[0]["tui_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    TUI_Product product = new TUI_Product();
                    List<TourTyp> TourTyplist = new List<TourTyp>();
                    List<TourTyp> ActTyplist = new List<TourTyp>();
                    List<TUI_ProdDtls> productLst = new List<TUI_ProdDtls>();
                    for (int m = 0; m < prd_dt.Rows.Count; m++)
                    {
                        if (prd_dt.Rows[m]["lang_cd"].ToString() == lng_dt.Rows[i]["lang_cd"].ToString())
                        {
                            TUI_Activity actv = JsonConvert.DeserializeObject<TUI_Activity>(prd_dt.Rows[m]["tui_prod_dtls"].ToString());
                            /*To Allow only CALENDAR-TIMESLOTS and CALENDAR-NO-TIMESLOTS booking product type products*/
                            if (actv.max_confirmation_time!="" && actv.max_confirmation_time!=null&& Convert.ToInt32(WKG.General.Extensions.GetDays(actv.max_confirmation_time)==""?0: WKG.General.Extensions.GetDays(actv.max_confirmation_time)) > 0)
                            {

                            }
                            else if (actv.booking_type == "CALENDAR-TIMESLOTS" || actv.booking_type == "CALENDAR-NO-TIMESLOTS")
                            {
                                string voucherusage = "";
                                TUI_ProdDtls prodDtls = new TUI_ProdDtls();
                                List<TUI_ProdDtls> productList = new List<TUI_ProdDtls>();
                                prodDtls.Id = Base64Encode(prd_dt.Rows[m]["tui_prod_id"].ToString(), EncodeRequired);
                                prodDtls.title = Base64Encode(prd_dt.Rows[m]["tui_prod_nam"].ToString(), EncodeRequired);
                                if (actv.voucher_access_usage.ToString() == "MOBILE")
                                {
                                    voucherusage = "Mobile voucher accepted.";
                                }
                                else if (actv.voucher_access_usage.ToString() == "PRINTED")
                                {
                                    voucherusage = "Vouchers must be printed.";
                                }
                                else if (actv.voucher_access_usage.ToString() == "MIXED")
                                {
                                    voucherusage = "Vouchers must be printed.";
                                }
                                prodDtls.booking_type = actv.booking_type == null ? "" : Base64Encode(actv.booking_type.ToString(), EncodeRequired);
                                prodDtls.cutoff_time = actv.cutoff_time == null ? "" : Base64Encode(WKG.General.Extensions.GetDateinFormat(actv.cutoff_time.ToString()), EncodeRequired);// actv.cutoff_time.ToString();
                                prodDtls.cutoff_Days = actv.cutoff_time == null ? "" : (WKG.General.Extensions.GetDays(actv.cutoff_time.ToString()) != "" ? Base64Encode(WKG.General.Extensions.GetDays(actv.cutoff_time.ToString()), EncodeRequired) : "");
                                prodDtls.cutoff_Hours = actv.cutoff_time == null ? "" : (WKG.General.Extensions.GetHours(actv.cutoff_time.ToString()) != "" ? Base64Encode(WKG.General.Extensions.GetHours(actv.cutoff_time.ToString()), EncodeRequired) : "");
                                prodDtls.cutoff_Minutes = actv.cutoff_time == null ? "" : (WKG.General.Extensions.GetMinutes(actv.cutoff_time.ToString()) != "" ? Base64Encode(WKG.General.Extensions.GetMinutes(actv.cutoff_time.ToString()), EncodeRequired) : "");
                                prodDtls.description = actv.description == null ? "" : Base64Encode(actv.description.ToString(), EncodeRequired);

                                prodDtls.retail_price = Base64Encode((actv.retail_price.value + Convert.ToDecimal(prd_dt.Rows[m]["wkg_markup"])).ToString(), EncodeRequired);
                                prodDtls.currency = Base64Encode(actv.retail_price.currency.ToString(), EncodeRequired);
                                prodDtls.cover_image_url = prd_dt.Rows[m]["img_nam"].ToString() == null ? "" : Base64Encode("tui/" + prd_dt.Rows[m]["img_nam"].ToString(), EncodeRequired);
                                prodDtls.about = Base64Encode(actv.about.ToString(), EncodeRequired);
                                prodDtls.about_markdown = Base64Encode(actv.about_markdown.ToString(), EncodeRequired);
                                prodDtls.meeting_point = actv.meeting_point == null ? "" : Base64Encode(actv.meeting_point.ToString(), EncodeRequired);
                                List<string> strings = actv.included;
                                List<string> new_strings = new List<string>();
                                for (var r = 0; r < strings.Count; r++)
                                {
                                    string[] tokens = strings[r].Split(',');
                                    if (tokens.Any())
                                    {
                                        new_strings.Add(Base64Encode(tokens[0], EncodeRequired));
                                    }
                                }
                                prodDtls.included = new_strings;
                                List<string> new_strings_h = new List<string>();
                                List<string> hstrings = actv.highlights;
                                for (var r = 0; r < hstrings.Count; r++)
                                {
                                    string[] tokens = hstrings[r].Split(',');
                                    if (tokens.Any())
                                    {
                                        new_strings_h.Add(Base64Encode(tokens[0], EncodeRequired));
                                    }
                                }
                                prodDtls.highlights = new_strings_h;
                                List<string> new_strings_n = new List<string>();
                                List<string> nstrings = actv.not_included;
                                for (var r = 0; r < nstrings.Count; r++)
                                {
                                    string[] tokens = nstrings[r].Split(',');
                                    if (tokens.Any())
                                    {
                                        new_strings_n.Add(Base64Encode(tokens[0], EncodeRequired));
                                    }
                                }
                                prodDtls.not_included = new_strings_n;
                                prodDtls.operational_days = actv.operational_days == null ? "" : Base64Encode(actv.operational_days.ToString(), EncodeRequired);
                                prodDtls.voucher_access_usage = Base64Encode(voucherusage, EncodeRequired);
                                prodDtls.duration_range = actv.duration_range == null ? (actv.validity == null ? "" : Base64Encode(WKG.General.Extensions.GetDateinFormat(actv.validity.ToString()), EncodeRequired)) : Base64Encode(WKG.General.Extensions.GetDateinFormat(actv.duration_range.ToString()), EncodeRequired);
                                prodDtls.features = actv.features;
                                foreach (var h in prodDtls.features)
                                {
                                    h.code = Base64Encode(h.code, EncodeRequired);
                                    h.name = Base64Encode(h.name, EncodeRequired);
                                }
                                prodDtls.latitude = Base64Encode(actv.latitude.ToString(), EncodeRequired);
                                prodDtls.longitude = Base64Encode(actv.longitude.ToString(), EncodeRequired);
                                prodDtls.BookingFee = (prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee"].ToString(), EncodeRequired);
                                prodDtls.BookingFeeType = (prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
                                prodDtls.PssngrInfoReq= Base64Encode(prd_dt.Rows[m]["pssngr_info_req"].ToString(), EncodeRequired);
                                prodDtls.ExtraDataReq= Base64Encode(prd_dt.Rows[m]["extra_data_req"].ToString(), EncodeRequired);
                                List<string> new_strings_o = new List<string>();
                                List<string> ostrings = actv.order_box_elements;
                                for (var r = 0; r < ostrings.Count; r++)
                                {
                                    string[] tokens = ostrings[r].Split(',');
                                    if (tokens.Any())
                                    {
                                        new_strings_o.Add(Base64Encode(tokens[0], EncodeRequired));
                                    }
                                }
                                prodDtls.order_box_elements = new_strings_o;
                                prodDtls.free_cancellation = Base64Encode(actv.free_cancellation.ToString(), EncodeRequired);
                                productList.Add(prodDtls);
                                productLst.AddRange(productList);
                            }
                        }
                    }
                    tour.TourDtls = tourDtls;
                    product.ProdDtls = productLst;
                    tour.Product = product;
                    Tour_list.Add(tour);
                }
                tUIProductDetails.Tour = Tour_list;
                output = tUIProductDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls =ex.Message;
                output.Errors = new List<TUIError> { new TUIError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {Poscd}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var tourser = this.GetService<ISSMLogService>();
                    logDets.Type = "Response";

                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetTUIProductDetails", log);
                }
            }
            return output;
        }

        /*Method to get Home Page Details*/
        public async Task<HomeDetails> GetHomeDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            List<MultiLangCombo> mlcdtls = new List<MultiLangCombo>();
            List<BannerDtls> bnrdtls = new List<BannerDtls>();

            var output = new HomeDetails();
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");

                //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')), ',')) ;";
                //query += $"SELECT DISTINCT dflt_car_typ,hmpg_todo,hmpg_slide,hmpg_hlp,hmpg_flght,hmpg_cncl,dflt_arpt_jrny_typ from wkg_pos_grp_mast M INNER JOIN wkg_pos_ssm_config S ON M.pos_grp_id=S.pos_grp_id WHERE ssm_id='" + SSMId + "';";
                //query += $"SELECT * from wkg_pos_ssm_arpt_dtls A INNER JOIN wkg_pos_grp_mast H ON A.arpt_srl=H.dflt_arpt_srl WHERE pos_grp_id IN(SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id ='"+ SSMId + "');";
                //query += $"SELECT arpt_iata,arpt_nam,arpt_lat,arpt_lon,arpt_post_cd,arpt_shrt_nam from wkg_pos_ssm_arpt_dtls WHERE act_inact_ind=1  and arpt_srl IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT appl_arpt_srls FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')), ','));";
                //query += $"SELECT img_dir,img_nam,form_id,S.prod_id,S.supp_map_id,isnull(S.sort_ordr,9999)sort_ordr from wkg_pos_grp_slide_dtls S LEFT JOIN wkg_img_dtls I ON S.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1  WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "') and  S.act_inact_ind=1  ORDER BY isnull(S.sort_ordr,9999);";
                //query += $"SELECT sld_img_dir,todo_img_dir,ver_num  FROM wkg_cntrl_param_mast;"; //crncy_cd,crncy_symbl,
                //query += $"SELECT lang_cds,dflt_lang_cd,hmpg_typ FROM wkg_pos_grp_mast  WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "');";
                //query += $"SELECT loc_desc,loc_lat,loc_lon,loc_post_cd,loc_shrt_nam FROM wkg_pos_grp_poplr_destn  WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')  ORDER BY isnull(sort_ordr,9999);";
                //query += $"SELECT dflt_loc_desc,dflt_loc_lat,dflt_loc_lon,dflt_loc_post_cd,dflt_loc_shrt_nam FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "';";
                //query += $"SELECT ISNULL(pos_cntry_cd,'GB') pos_cntry_cd,ISNULL(pos_pymnt_typ, 'S')pos_pymnt_typ,ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd,ISNULL(ssm.hndpnt_srl_num,'') hndpnt_srl_num,ISNULL(ssm.hndpnt_trmnl_typ,'') hndpnt_trmnl_typ FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id WHERE ssm.ssm_id='" + SSMId + "'";
                ////query += $"SELECT lang_cd,lang_nam,cntry_cd FROM wkg_pos_accptd_lang WHERE act_inact_ind =1 ORDER BY lang_nam";
                //query += $"SELECT lang_cd, lang_nam, lang.cntry_cd,cntry.Cntry_desc FROM wkg_pos_accptd_lang lang";
                //query += $" INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd=lang.cntry_cd";
                //query += $" WHERE lang.act_inact_ind=1 ORDER BY ISNULL(cntry.Sort_ordr,9999)";

                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)), ',')) ;
                SELECT DISTINCT dflt_car_typ,hmpg_todo,hmpg_slide,hmpg_hlp,hmpg_flght,hmpg_cncl,dflt_arpt_jrny_typ from wkg_pos_grp_mast M INNER JOIN wkg_pos_ssm_config S ON M.pos_grp_id=S.pos_grp_id WHERE ssm_id=@SSMId;
                SELECT * from wkg_pos_ssm_arpt_dtls A INNER JOIN wkg_pos_grp_mast H ON A.arpt_srl=H.dflt_arpt_srl WHERE pos_grp_id IN(SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id =@SSMId);
                SELECT arpt_iata,arpt_nam,arpt_lat,arpt_lon,arpt_post_cd,arpt_shrt_nam from wkg_pos_ssm_arpt_dtls WHERE act_inact_ind=1  and arpt_srl IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT appl_arpt_srls FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)), ','));
                SELECT img_dir,img_nam,form_id,S.prod_id,S.supp_map_id,isnull(S.sort_ordr,9999)sort_ordr,wkg_ctgry_id from wkg_pos_grp_slide_dtls S LEFT JOIN wkg_img_dtls I ON S.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1  WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId) and  S.act_inact_ind=1  ORDER BY isnull(S.sort_ordr,9999);
                SELECT sld_img_dir,todo_img_dir,ver_num  FROM wkg_cntrl_param_mast;
                SELECT lang_cds,dflt_lang_cd,hmpg_typ FROM wkg_pos_grp_mast  WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId);
                SELECT loc_desc,loc_lat,loc_lon,loc_post_cd,loc_shrt_nam FROM wkg_pos_grp_poplr_destn  WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)  ORDER BY isnull(sort_ordr,9999);
                SELECT dflt_loc_desc,dflt_loc_lat,dflt_loc_lon,dflt_loc_post_cd,dflt_loc_shrt_nam,dflt_ubr_subzn_nam,dflt_ubr_acspnt_nam FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId;                
                SELECT ISNULL(pos_cntry_cd,'GB') pos_cntry_cd,ISNULL(ssm.pos_pymnt_typ,ISNULL(grp.pos_pymnt_typ, 'S')) pos_pymnt_typ,ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd,ISNULL(ssm.hndpnt_srl_num,'') 
                hndpnt_srl_num,ISNULL(ssm.hndpnt_trmnl_typ,'') hndpnt_trmnl_typ,
                ISNULL(ssm.frdm_str_id,'') frdm_str_id,ISNULL(ssm.frdm_trmnl_id,'') frdm_trmnl_id,ISNULL(ssm.frdm_dcc_req,1) frdm_dcc_req
                FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') 
                INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id 
                WHERE ssm.ssm_id=@SSMId;
                SELECT lang_cd, lang_nam, lang.cntry_cd,cntry.Cntry_desc FROM wkg_pos_accptd_lang lang
                INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd=lang.cntry_cd
                WHERE lang.act_inact_ind=1 
                AND lang.lang_cd IN(SELECT custpricetype 
                FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)), ','))
                ORDER BY ISNULL(cntry.Sort_ordr,9999);
                SELECT img_dir,img_nam,isnull(S.sort_ordr,9999)sort_ordr,ISNULL(is_video,0) is_video,ISNULL(img_play_second,5) img_play_second 
				FROM wkg_pos_grp_bnr_dtls S 
			    INNER JOIN wkg_img_dtls I ON S.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1  
				WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId) and  S.act_inact_ind=1  ORDER BY isnull(S.sort_ordr,9999);
                ";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lng_dt = ds.Tables[0];
                //DataTable terms_dt = ds.Tables[1];
                DataTable hmpg_dt = ds.Tables[1];
                DataTable sec_dt = new DataTable();
                DataTable def_arpt_dt = ds.Tables[2];
                DataTable arpt_dt = ds.Tables[3];
                DataTable sld_dt = ds.Tables[4];
                DataTable todo_dt = new DataTable();
                DataTable cnfg_dt = ds.Tables[5];
                DataTable pos_lng_dt = ds.Tables[6];
                DataTable plr_dst_dt = ds.Tables[7];
                DataTable loc_dt = ds.Tables[8];
                DataTable pos_grp = ds.Tables[9];
                DataTable lang_dt = ds.Tables[10];
                DataTable bnr_dtls = ds.Tables[11];
                DataTable arena_dt = new DataTable();


                for (int i = 0; i < lng_dt.Rows.Count; i++)
                {
                    /*Getting language related data from wkg_lang_data table based on the available language*/
                    string nquery = "SELECT COUNT(*) as Row_count FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'wkg_lang_data' AND COLUMN_NAME = '" + lng_dt.Rows[i]["lang_cd"].ToString().Replace('-','_') + "'";

                    DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(nquery, dbParamters);
                    if (Convert.ToInt32(ds1.Tables[0].Rows[0]["Row_count"].ToString()) > 0)
                    {
                        var dbParamtersn = new DBParameters();
                        dbParamtersn.Add("@SSMId", $"{SSMId}");
                        //dbParamtersn.Add("@lang_cd", lng_dt.Rows[i]["lang_cd"].ToString());

                        //    string nquery1 = "SELECT  DISTINCT '"+ lng_dt.Rows[i]["lang_cd"].ToString()+ "' lang_cd, H.hmpg_sctn_cd,L." + lng_dt.Rows[i]["lang_cd"].ToString().Replace('-','_') + " head_data,C." + lng_dt.Rows[i]["lang_cd"].ToString().Replace( '-','_') + " cptn_data,cptn_bg_clr,I.img_nam,I.img_dir,IH.img_nam Iimg_nam,IH.img_dir Iimg_dir,form_id,G.prod_id,ISNULL(G.sort_ordr,9999)sort_ordr" +
                        //$" from wkg_pos_grp_hmpg_dtls G  LEFT JOIN wkg_hmpg_sctn H ON G.hmpg_sctn_cd = H.hmpg_sctn_cd" +
                        //$" LEFT JOIN wkg_lang_data L ON G.head_data_srl = L.data_srl" +
                        //$" LEFT JOIN wkg_lang_data C ON G.cptn_data_srl = C.data_srl " +
                        //$" LEFT JOIN wkg_img_dtls I ON G.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1" +
                        //$" LEFT JOIN wkg_img_dtls IH ON G.head_img_srl=IH.img_srl and isnull(IH.act_inact_ind,0)=1" +
                        //$" WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')   ORDER BY isnull(G.sort_ordr,9999);" +
                        //" SELECT  DISTINCT '" + lng_dt.Rows[i]["lang_cd"].ToString() + "' lang_cd,img_dir,img_nam," + lng_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_') + " todo_nam,todo_bg_clr,todo_grdnt_clr,form_id,T.prod_id,isnull(T.sort_ordr,9999)sort_ordr,T.tui_ctgry_id,CASE WHEN (SELECT COUNT(*) FROM [dbo].[wkg_tui_ctgry]" +
                        //$" WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(T.tui_ctgry_id, ',')) and ISNULL(ctgry_typ_cds,'') like '%Tour%')> 0 THEN 1 else 0 END as tour" +
                        //$",CASE WHEN(SELECT COUNT(*) FROM [dbo].[wkg_tui_ctgry]" +
                        //$" WHERE tui_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(T.tui_ctgry_id,',')) and ISNULL(ctgry_typ_cds,'') like '%Acti%')> 0 THEN 1 else 0 END as Acti,T.supp_map_id from wkg_pos_grp_todo_dtls T" +
                        //$" LEFT JOIN wkg_lang_data L on T.data_srl=L.data_srl" +
                        //$" LEFT JOIN wkg_img_dtls I ON T.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1 WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "') and  T.act_inact_ind=1  ORDER BY isnull(T.sort_ordr,9999)";
                        string nquery1 = @$"SELECT  DISTINCT '{lng_dt.Rows[i]["lang_cd"].ToString()}' lang_cd, H.hmpg_sctn_cd,L.{lng_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_')} head_data,C.{lng_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_')} cptn_data,cptn_bg_clr,I.img_nam,I.img_dir,IH.img_nam Iimg_nam,IH.img_dir Iimg_dir,form_id,G.prod_id,ISNULL(G.sort_ordr,9999)sort_ordr,ISNULL(G.supp_map_id,'') supp_map_id,ISNULL(wkg_ctgry_id,'') wkg_ctgry_id
                         from wkg_pos_grp_hmpg_dtls G  LEFT JOIN wkg_hmpg_sctn H ON G.hmpg_sctn_cd = H.hmpg_sctn_cd
                         LEFT JOIN wkg_lang_data L ON G.head_data_srl = L.data_srl
                         LEFT JOIN wkg_lang_data C ON G.cptn_data_srl = C.data_srl 
                         LEFT JOIN wkg_img_dtls I ON G.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1
                         LEFT JOIN wkg_img_dtls IH ON G.head_img_srl=IH.img_srl and isnull(IH.act_inact_ind,0)=1
                         WHERE ISNULL(G.act_inact_ind,1)=1 AND pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)   ORDER BY isnull(G.sort_ordr,9999);
                         SELECT  DISTINCT '{lng_dt.Rows[i]["lang_cd"].ToString()}' lang_cd,img_dir,img_nam,L.{lng_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_')} todo_nam,todo_bg_clr,todo_grdnt_clr,form_id,T.prod_id,isnull(T.sort_ordr,9999)sort_ordr,T.tui_ctgry_id,CASE WHEN (SELECT COUNT(*) FROM [dbo].[wkg_tui_ctgry]
                         WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(T.tui_ctgry_id, ',')) and ISNULL(ctgry_typ_cds,'') like '%Tour%')> 0 THEN 1 else 0 END as tour
                         ,CASE WHEN(SELECT COUNT(*) FROM [dbo].[wkg_tui_ctgry]
                         WHERE tui_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(T.tui_ctgry_id,',')) and ISNULL(ctgry_typ_cds,'') like '%Acti%')> 0 THEN 1 else 0 END as Acti,T.supp_map_id,ISNULL(T.tot_aval_txt,'') tot_aval_txt,ISNULL(lng.{lng_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_')},'') aval_typ_data,ISNULL(T.sec_typ,'C') sec_typ
                         from wkg_pos_grp_todo_dtls T
                         LEFT OUTER JOIN wkg_lang_data lng ON T.aval_typ_data_srl = lng.data_srl
                         LEFT OUTER JOIN wkg_lang_data L on T.data_srl=L.data_srl
                         LEFT OUTER JOIN wkg_img_dtls I ON T.img_srl=I.img_srl and isnull(I.act_inact_ind,0)=1 WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId) and  T.act_inact_ind=1  ORDER BY isnull(T.sort_ordr,9999);
                         SELECT '{lng_dt.Rows[i]["lang_cd"].ToString()}' lang_cd,ISNULL(img.img_dir,'') [Pickup_Image_Dir],ISNULL(img.img_nam,'') [Pickup_Image],ISNULL(dat.{lng_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_')},'') [Pickup_Detail] FROM wkg_trnsfr_arena_loc_dtls loc
                         INNER JOIN wkg_pos_ssm_config ssm ON ssm.arena_loc_srl=loc.loc_srl
                         INNER JOIN wkg_lang_data dat ON dat.data_srl=loc.data_srl
                         INNER JOIN wkg_img_dtls img ON img.img_srl=loc.img_srl
                         WHERE ssm_id=@SSMId AND loc.act_inact_ind=1";


                        DataSet ds2 = await this.DBUtils(true).GetDataSetAsync(nquery1, dbParamters);
                        if(ds2.Tables[0].Rows.Count > 0)
                        {
                            if (sec_dt.Rows.Count > 0)
                            {
                                foreach (DataRow dr in ds2.Tables[0].Rows)
                                {
                                    sec_dt.Rows.Add(dr.ItemArray);
                                }
                            }
                            else
                            {
                                sec_dt = ds2.Tables[0];
                            }
                        }

                        if(ds2.Tables[1].Rows.Count > 0)
                        {
                            if (todo_dt.Rows.Count > 0)
                            {
                                foreach (DataRow dr in ds2.Tables[1].Rows)
                                {
                                    todo_dt.Rows.Add(dr.ItemArray);
                                }
                            }
                            else
                            {
                                todo_dt = ds2.Tables[1];
                            }
                        }

                        if (ds2.Tables[2].Rows.Count > 0)
                        {
                            if (arena_dt.Rows.Count > 0)
                            {
                                foreach (DataRow dr in ds2.Tables[2].Rows)
                                {
                                    arena_dt.Rows.Add(dr.ItemArray);
                                }
                            }
                            else
                            {
                                arena_dt = ds2.Tables[2];
                            }
                        }

                    }
                }

                List<Home> Home_list = new List<Home>();
                HomeDetails homeDetails = new HomeDetails();

                ConfigDtls configDtls = new ConfigDtls();
                for (int k = 0; k < hmpg_dt.Rows.Count; k++)
                {
                    configDtls.hmpg_car_typ = Base64Encode(hmpg_dt.Rows[k]["dflt_car_typ"].ToString(), EncodeRequired);
                    configDtls.hmpg_todo = Base64Encode(hmpg_dt.Rows[k]["hmpg_todo"].ToString(), EncodeRequired);
                    configDtls.hmpg_slide = Base64Encode(hmpg_dt.Rows[k]["hmpg_slide"].ToString(), EncodeRequired);
                    configDtls.hmpg_concier_hlp = Base64Encode(hmpg_dt.Rows[k]["hmpg_hlp"].ToString(), EncodeRequired);
                    configDtls.hmpg_concier_flght = Base64Encode(hmpg_dt.Rows[k]["hmpg_flght"].ToString(), EncodeRequired);
                    configDtls.hmpg_concier_cncl = Base64Encode(hmpg_dt.Rows[k]["hmpg_cncl"].ToString(), EncodeRequired);
                }
                for (int q = 0; q < pos_lng_dt.Rows.Count; q++)
                {
                    configDtls.lang_cds = Base64Encode(pos_lng_dt.Rows[q]["lang_cds"].ToString(), EncodeRequired);
                    configDtls.dflt_lang_cd = Base64Encode(pos_lng_dt.Rows[q]["dflt_lang_cd"].ToString(), EncodeRequired);
                    configDtls.HomePageType = pos_lng_dt.Rows[q]["hmpg_typ"].ToString()==null?"": Base64Encode(pos_lng_dt.Rows[q]["hmpg_typ"].ToString(), EncodeRequired);
                }
                for (int p = 0; p < cnfg_dt.Rows.Count; p++)
                {
                    //configDtls.crncy_cd = Base64Encode(cnfg_dt.Rows[p]["crncy_cd"].ToString(), EncodeRequired);
                    //configDtls.crncy_symbl = Base64Encode(cnfg_dt.Rows[p]["crncy_symbl"].ToString(), EncodeRequired);
                    configDtls.version = cnfg_dt.Rows[p]["ver_num"].ToString() == null ? "" : Base64Encode(cnfg_dt.Rows[p]["ver_num"].ToString(), EncodeRequired);
                }
                for (int p = 0; p < pos_grp.Rows.Count; p++)
                {
                    configDtls.crncy_cd = Base64Encode(pos_grp.Rows[p]["crncy_cd"].ToString(), EncodeRequired);
                    configDtls.crncy_symbl = Base64Encode(WKG.General.Extensions.GetCurrencySymbol(pos_grp.Rows[p]["crncy_cd"].ToString()), EncodeRequired);
                    configDtls.PosCntryCd = Base64Encode(pos_grp.Rows[p]["pos_cntry_cd"].ToString(), EncodeRequired);
                    configDtls.PosPymntTyp = Base64Encode(pos_grp.Rows[p]["pos_pymnt_typ"].ToString(), EncodeRequired);
                    configDtls.HandPointSerialNumber = Base64Encode(pos_grp.Rows[p]["hndpnt_srl_num"].ToString(), EncodeRequired);
                    configDtls.HandPointTerminalType = Base64Encode(pos_grp.Rows[p]["hndpnt_trmnl_typ"].ToString(), EncodeRequired);
                    configDtls.FrdmStrId = Base64Encode(pos_grp.Rows[p]["frdm_str_id"].ToString(), EncodeRequired);
                    configDtls.FrdmTrmnlId = Base64Encode(pos_grp.Rows[p]["frdm_trmnl_id"].ToString(), EncodeRequired);
                    configDtls.FrdmDccReq = Base64Encode(pos_grp.Rows[p]["frdm_dcc_req"].ToString(), EncodeRequired);
                }
                for (int p = 0; p < lang_dt.Rows.Count; p++)
                {
                    MultiLangCombo mlc = new MultiLangCombo();
                    mlc.LangCd = lang_dt.Rows[p]["lang_cd"].ToString() == null ? "" : Base64Encode(lang_dt.Rows[p]["lang_cd"].ToString(), EncodeRequired);
                    mlc.LangNam = lang_dt.Rows[p]["lang_nam"].ToString() == null ? "" : Base64Encode(lang_dt.Rows[p]["lang_nam"].ToString(), EncodeRequired);
                    mlc.CntryCd = lang_dt.Rows[p]["cntry_cd"].ToString() == null ? "" : Base64Encode(lang_dt.Rows[p]["cntry_cd"].ToString(), EncodeRequired);
                    mlc.CntryNam = lang_dt.Rows[p]["Cntry_desc"].ToString() == null ? "" : Base64Encode(lang_dt.Rows[p]["Cntry_desc"].ToString(), EncodeRequired);
                    mlcdtls.Add(mlc);

                }
                for (int p = 0; p < bnr_dtls.Rows.Count; p++)
                {
                    BannerDtls bnr = new BannerDtls();
                    bnr.ImgDir = bnr_dtls.Rows[p]["img_dir"].ToString() == null ? "" : Base64Encode(bnr_dtls.Rows[p]["img_dir"].ToString(), EncodeRequired);
                    bnr.ImgNam = bnr_dtls.Rows[p]["img_nam"].ToString() == null ? "" : Base64Encode(bnr_dtls.Rows[p]["img_nam"].ToString(), EncodeRequired);
                    bnr.SortOrdr = bnr_dtls.Rows[p]["sort_ordr"].ToString() == null ? "" : Base64Encode(bnr_dtls.Rows[p]["sort_ordr"].ToString(), EncodeRequired);
                    bnr.IsVideo = bnr_dtls.Rows[p]["is_video"].ToString() == null ? "" : Base64Encode(bnr_dtls.Rows[p]["is_video"].ToString(), EncodeRequired);
                    bnr.ImgPlaySecond = bnr_dtls.Rows[p]["img_play_second"].ToString() == null ? "" : Base64Encode(bnr_dtls.Rows[p]["img_play_second"].ToString(), EncodeRequired);
                    bnrdtls.Add(bnr);
                }
                for (int i = 0; i < lng_dt.Rows.Count; i++)
                {
                    SSMLoc SSMLoc = new SSMLoc();
                    List<Sld> Sld_list = new List<Sld>();
                    List<ToDo> ToDo_list = new List<ToDo>();
                    List<DfltArptDtls> ArptDtls_list = new List<DfltArptDtls>();
                    List<PoplrDestn> poplrDestns = new List<PoplrDestn>();

                    Home home = new Home();
                    home.Lang = lng_dt.Rows[i]["lang_cd"].ToString();
                    SldDtls sldDtls = new SldDtls();
                    ArptDtls arpt = new ArptDtls();
                    ToDoDtls toDoDtls = new ToDoDtls();
                    LangDtls langDtls = new LangDtls();
                    List<Section> sections = new List<Section>();
                    ArenaDtls ardtls = new ArenaDtls();

                    langDtls.tui_terms_rfnd = "";
                    langDtls.tui_terms_non_rfnd = "";
                    langDtls.ltd_terms_rfnd = "";
                    langDtls.ltd_terms_non_rfnd = "";
                    langDtls.bg_terms_rfnd = "";
                    langDtls.bg_terms_non_rfnd = "";
                    langDtls.lp_terms_rfnd = "";
                    langDtls.lp_terms_non_rfnd = "";
                    //for (int j = 0; j < terms_dt.Rows.Count; j++)
                    //{
                    //    if(lng_dt.Rows[i]["lang_cd"].ToString()== terms_dt.Rows[j]["lang_cd"].ToString())
                    //    {

                    //        langDtls.tui_terms_rfnd = terms_dt.Rows[j]["tui_terms_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["tui_terms_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.tui_terms_non_rfnd = terms_dt.Rows[j]["tui_terms_non_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["tui_terms_non_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.ltd_terms_rfnd = terms_dt.Rows[j]["ltd_terms_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["ltd_terms_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.ltd_terms_non_rfnd = terms_dt.Rows[j]["ltd_terms_non_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["ltd_terms_non_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.bg_terms_rfnd = terms_dt.Rows[j]["bg_terms_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["bg_terms_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.bg_terms_non_rfnd = terms_dt.Rows[j]["bg_terms_non_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["bg_terms_non_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.lp_terms_rfnd = terms_dt.Rows[j]["lp_terms_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["lp_terms_rfnd"].ToString(), EncodeRequired);
                    //        langDtls.lp_terms_non_rfnd = terms_dt.Rows[j]["lp_terms_non_rfnd"].ToString() == null ? "" : Base64Encode(terms_dt.Rows[j]["lp_terms_non_rfnd"].ToString(), EncodeRequired);

                    //    }
                    //}
                    for (int l = 0; l < sec_dt.Rows.Count; l++)
                    {
                        if (lng_dt.Rows[i]["lang_cd"].ToString() == sec_dt.Rows[l]["lang_cd"].ToString())
                        {
                            Section section=new Section();
                            string sectionCode = sec_dt.Rows[l]["hmpg_sctn_cd"].ToString();
                            section.sctn_cd = Base64Encode(sectionCode, EncodeRequired);
                            section.head_data = Base64Encode(sec_dt.Rows[l]["head_data"].ToString(), EncodeRequired);
                            section.cptn_data = Base64Encode(sec_dt.Rows[l]["cptn_data"].ToString(), EncodeRequired);
                            section.cptn_bg_clr = Base64Encode(sec_dt.Rows[l]["cptn_bg_clr"].ToString(), EncodeRequired);
                            section.bg_img = (sec_dt.Rows[l]["img_nam"].ToString() == null || sec_dt.Rows[l]["img_nam"].ToString() == "") ? "" : Base64Encode(sec_dt.Rows[l]["img_dir"].ToString() + "/" + sec_dt.Rows[l]["img_nam"].ToString(), EncodeRequired);
                            section.head_img = (sec_dt.Rows[l]["Iimg_nam"].ToString() == null || sec_dt.Rows[l]["Iimg_nam"].ToString() == "") ? "" : Base64Encode(sec_dt.Rows[l]["Iimg_dir"].ToString() + "/" + sec_dt.Rows[l]["Iimg_nam"].ToString(), EncodeRequired);
                            section.form_id = Base64Encode(sec_dt.Rows[l]["form_id"].ToString(), EncodeRequired);
                            section.prod_id = Base64Encode(sec_dt.Rows[l]["prod_id"].ToString(), EncodeRequired);
                            if(sectionCode.ToUpper() == "SEC5")
                            {
                                section.supp_map_id = Base64Encode(sec_dt.Rows[l]["supp_map_id"].ToString(), EncodeRequired);
                                section.wkg_ctgry_id = Base64Encode(sec_dt.Rows[l]["wkg_ctgry_id"].ToString(), EncodeRequired);
                            }
                            sections.Add(section);
                        }
                    }
                    for (int l = 0; l < arena_dt.Rows.Count; l++)
                    {
                        if (lng_dt.Rows[i]["lang_cd"].ToString() == arena_dt.Rows[l]["lang_cd"].ToString())
                        {
                            ardtls.PickupImageDir = Base64Encode(arena_dt.Rows[l]["Pickup_Image_Dir"].ToString(), EncodeRequired);
                            ardtls.PickupImage = Base64Encode(arena_dt.Rows[l]["Pickup_Image"].ToString(), EncodeRequired);
                            ardtls.PickupDetail = Base64Encode(arena_dt.Rows[l]["Pickup_Detail"].ToString(), EncodeRequired);

                        }
                    }

                    for (int m = 0; m < def_arpt_dt.Rows.Count; m++)
                    {
                        configDtls.arpt_jrny_typ = Base64Encode(def_arpt_dt.Rows[m]["dflt_arpt_jrny_typ"].ToString(), EncodeRequired);
                        configDtls.def_arpt_iata = Base64Encode(def_arpt_dt.Rows[m]["arpt_iata"].ToString(), EncodeRequired);
                    }
                    for (int m = 0; m < loc_dt.Rows.Count; m++)
                    {
                        SSMLoc.loc_desc = Base64Encode(loc_dt.Rows[m]["dflt_loc_desc"].ToString(), EncodeRequired);
                        SSMLoc.loc_lat = Base64Encode(loc_dt.Rows[m]["dflt_loc_lat"].ToString(), EncodeRequired);
                        SSMLoc.loc_lon = Base64Encode(loc_dt.Rows[m]["dflt_loc_lon"].ToString(), EncodeRequired);
                        SSMLoc.loc_post_cd = Base64Encode(loc_dt.Rows[m]["dflt_loc_post_cd"].ToString(), EncodeRequired);
                        SSMLoc.loc_shrt_nam = Base64Encode(loc_dt.Rows[m]["dflt_loc_shrt_nam"].ToString(), EncodeRequired);
                        SSMLoc.SubZoneNam = Base64Encode(loc_dt.Rows[m]["dflt_ubr_subzn_nam"].ToString(), EncodeRequired);
                        SSMLoc.AccssPntNam = Base64Encode(loc_dt.Rows[m]["dflt_ubr_acspnt_nam"].ToString(), EncodeRequired);
                    }
                    for (int n = 0; n < arpt_dt.Rows.Count; n++)
                    {
                        DfltArptDtls ArptDtls = new DfltArptDtls();
                        ArptDtls.arpt_iata = Base64Encode(arpt_dt.Rows[n]["arpt_iata"].ToString(), EncodeRequired);
                        ArptDtls.loc_desc = Base64Encode(arpt_dt.Rows[n]["arpt_nam"].ToString(), EncodeRequired);
                        ArptDtls.loc_lat = Base64Encode(arpt_dt.Rows[n]["arpt_lat"].ToString(), EncodeRequired);
                        ArptDtls.loc_lon = Base64Encode(arpt_dt.Rows[n]["arpt_lon"].ToString(), EncodeRequired);
                        ArptDtls.loc_post_cd = Base64Encode(arpt_dt.Rows[n]["arpt_post_cd"].ToString(), EncodeRequired);
                        ArptDtls.loc_shrt_nam = Base64Encode(arpt_dt.Rows[n]["arpt_shrt_nam"].ToString(), EncodeRequired);
                        ArptDtls_list.Add(ArptDtls);
                    }
                    for (int o = 0; o < sld_dt.Rows.Count; o++)
                    {
                        Sld Sld_Dtls = new Sld();
                        Sld_Dtls.slide_img = sld_dt.Rows[o]["img_nam"].ToString()==null?"": Base64Encode(sld_dt.Rows[o]["img_dir"].ToString()+"/"+sld_dt.Rows[o]["img_nam"].ToString(), EncodeRequired);
                        Sld_Dtls.form_id = Base64Encode(sld_dt.Rows[o]["form_id"].ToString(), EncodeRequired);
                        Sld_Dtls.prod_id = Base64Encode(sld_dt.Rows[o]["prod_id"].ToString(), EncodeRequired);
                        Sld_Dtls.supp_map_id = sld_dt.Rows[o]["supp_map_id"].ToString()==null?"":Base64Encode(sld_dt.Rows[o]["supp_map_id"].ToString(), EncodeRequired);
                        Sld_Dtls.wkg_ctgry_id = sld_dt.Rows[o]["wkg_ctgry_id"].ToString() == null ? "" : Base64Encode(sld_dt.Rows[o]["wkg_ctgry_id"].ToString(), EncodeRequired);
                        Sld_list.Add(Sld_Dtls);
                    }
                    if (todo_dt.Rows.Count > 0)
                    {
                        if (sld_dt.Rows.Count > 0)
                        {
                            for (int o = 0; o < todo_dt.Rows.Count/* && o < 4*/; o++)
                            {
                                if (lng_dt.Rows[i]["lang_cd"].ToString() == todo_dt.Rows[o]["lang_cd"].ToString())
                                {
                                    ToDo ToDo_Dtls = new ToDo();
                                    ToDo_Dtls.todo_nam = Base64Encode(todo_dt.Rows[o]["todo_nam"].ToString(), EncodeRequired);
                                    ToDo_Dtls.todo_bg_clr = Base64Encode(todo_dt.Rows[o]["todo_bg_clr"].ToString(), EncodeRequired);
                                    ToDo_Dtls.todo_grdnt_clr = Base64Encode(todo_dt.Rows[o]["todo_grdnt_clr"].ToString(), EncodeRequired);
                                    ToDo_Dtls.todo_img = todo_dt.Rows[o]["img_nam"].ToString() == null ? "" : Base64Encode(todo_dt.Rows[o]["img_dir"].ToString() + "/" + todo_dt.Rows[o]["img_nam"].ToString(), EncodeRequired);
                                    ToDo_Dtls.form_id = Base64Encode(todo_dt.Rows[o]["form_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.prod_id = Base64Encode(todo_dt.Rows[o]["prod_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.wkg_ctgry_id = todo_dt.Rows[o]["tui_ctgry_id"].ToString()==null?"": Base64Encode(todo_dt.Rows[o]["tui_ctgry_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.supp_map_id = todo_dt.Rows[o]["supp_map_id"].ToString()==null?"": Base64Encode(todo_dt.Rows[o]["supp_map_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.tot_aval_txt = string.IsNullOrEmpty(todo_dt.Rows[o]["tot_aval_txt"].ToString()) ? "": Base64Encode(todo_dt.Rows[o]["tot_aval_txt"].ToString(), EncodeRequired);
                                    ToDo_Dtls.aval_typ_data = string.IsNullOrEmpty(todo_dt.Rows[o]["aval_typ_data"].ToString()) ? "": Base64Encode(todo_dt.Rows[o]["aval_typ_data"].ToString(), EncodeRequired);
                                    ToDo_Dtls.sec_typ = string.IsNullOrEmpty(todo_dt.Rows[o]["sec_typ"].ToString()) ? "": Base64Encode(todo_dt.Rows[o]["sec_typ"].ToString(), EncodeRequired);
                                    if (ToDo_list.Count < 4)
                                    {
                                        ToDo_list.Add(ToDo_Dtls);
                                    }
                                }
                            }
                        }
                        else
                        {
                            for (int o = 0; o < todo_dt.Rows.Count/* && o < 8*/; o++)
                            {
                                if (lng_dt.Rows[i]["lang_cd"].ToString() == todo_dt.Rows[o]["lang_cd"].ToString())
                                {
                                    ToDo ToDo_Dtls = new ToDo();
                                    ToDo_Dtls.todo_nam = Base64Encode(todo_dt.Rows[o]["todo_nam"].ToString(), EncodeRequired);
                                    ToDo_Dtls.todo_bg_clr = Base64Encode(todo_dt.Rows[o]["todo_bg_clr"].ToString(), EncodeRequired);
                                    ToDo_Dtls.todo_grdnt_clr = Base64Encode(todo_dt.Rows[o]["todo_grdnt_clr"].ToString(), EncodeRequired);
                                    ToDo_Dtls.todo_img = todo_dt.Rows[o]["img_nam"].ToString() == null ? "" : Base64Encode(todo_dt.Rows[o]["img_dir"].ToString() + "/" + todo_dt.Rows[o]["img_nam"].ToString(), EncodeRequired);
                                    ToDo_Dtls.form_id = Base64Encode(todo_dt.Rows[o]["form_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.prod_id = Base64Encode(todo_dt.Rows[o]["prod_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.wkg_ctgry_id = todo_dt.Rows[o]["tui_ctgry_id"].ToString() == null ? "" : Base64Encode(todo_dt.Rows[o]["tui_ctgry_id"].ToString(), EncodeRequired);
                                    ToDo_Dtls.supp_map_id = todo_dt.Rows[o]["supp_map_id"].ToString() == null ? "" : Base64Encode(todo_dt.Rows[o]["supp_map_id"].ToString(), EncodeRequired);
                                    if (ToDo_list.Count < 8)
                                    {
                                        ToDo_list.Add(ToDo_Dtls);
                                    }
                                }
                            }
                        }
                    }
                    for (int p = 0; p < plr_dst_dt.Rows.Count; p++)
                    {
                        PoplrDestn poplrDestn=new PoplrDestn();
                        poplrDestn.loc_desc= plr_dst_dt.Rows[p]["loc_desc"].ToString()==null?"":Base64Encode(plr_dst_dt.Rows[p]["loc_desc"].ToString(), EncodeRequired);
                        poplrDestn.loc_lat= plr_dst_dt.Rows[p]["loc_lat"].ToString()==null?"":Base64Encode(plr_dst_dt.Rows[p]["loc_lat"].ToString(), EncodeRequired);
                        poplrDestn.loc_lon = plr_dst_dt.Rows[p]["loc_lon"].ToString()==null?"":Base64Encode(plr_dst_dt.Rows[p]["loc_lon"].ToString(), EncodeRequired);
                        poplrDestn.loc_post_cd = plr_dst_dt.Rows[p]["loc_post_cd"].ToString()==null?"":Base64Encode(plr_dst_dt.Rows[p]["loc_post_cd"].ToString(), EncodeRequired);
                        poplrDestn.loc_shrt_nam = plr_dst_dt.Rows[p]["loc_shrt_nam"].ToString()==null?"":Base64Encode(plr_dst_dt.Rows[p]["loc_shrt_nam"].ToString(), EncodeRequired);
                        poplrDestns.Add(poplrDestn);
                    }

                    home.LangDtls = langDtls;
                    home.SSMLoc = SSMLoc;
                    home.Section = sections;
                    sldDtls.Sld = Sld_list;
                    arpt.Arpt = ArptDtls_list;
                    toDoDtls.ToDo = ToDo_list;
                    home.SldDtls = sldDtls;
                    home.PoplrDestn = poplrDestns;
                    home.ArptDtls = arpt;
                    home.ToDoDtls = toDoDtls;
                    home.ArenaDtls = ardtls;
                    Home_list.Add(home);
                }
                homeDetails.Home = Home_list;
                homeDetails.ConfigDtls = configDtls;
                homeDetails.MultiLangComboDtls = mlcdtls;
                homeDetails.BannerDtls = bnrdtls;
                output = homeDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";

            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors =new List<HomeError> { new HomeError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();

                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetHomeDetails", log);
                }
            }
            return output;
        }


        /*Method to get Flight Details*/
        public async Task<FlightDetails> GetFlightDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string? ArptIata, string EncodeRequired)
        {
            bool hasError = false; 
            var output = new FlightDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var tdy = DateTime.Today.ToString("dd-MMM-yyyy");
                var tmr = DateTime.Today.AddDays(1).ToString("dd-MMM-yyyy");
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@ArptIata", $"{ArptIata}");

                string query = "";
                /*Today's departure flight details*/
                if (ArptIata == null)
                {
                    //query = $"SELECT arpt_iata FROM wkg_pos_ssm_arpt_dtls WHERE act_inact_ind=1 ;";
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR,  CAST(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt," +
                    //    $"CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)" +
                    //    $"WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)" +
                    //    $"ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE CONVERT(DATETIME,flght_dt +' '+" +
                    //    $" (CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + " +
                    //    $"CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')" +
                    //    $" +' ' + '23:59:59' and flght_mode='D';";

                    query = @"SELECT arpt_iata FROM wkg_pos_ssm_arpt_dtls WHERE act_inact_ind=1 ;
                               SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                                WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                                WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                                ELSE '' END AS dep_time,
                                CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR,  CAST(dep_actl_dttm as datetime),106)
                                WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_estmtd_dttm as datetime),106)
                                WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_schdld_dttm as datetime),106)
                                ELSE '' END AS dep_dt,
                               CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)
                                WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)
                               WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)
                               ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                                WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                                WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                                ELSE '' END AS arr_time,
                                CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)
                                WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)
                                WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)
                                ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                                else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE CONVERT(DATETIME,flght_dt +' '+
                                (CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_actl_dttm),108)
                                WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                                WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                                ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + 
                               CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')
                                +' ' + '23:59:59' and flght_mode='D';";


                    /*Tomorrow's departure flight details*/
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt,CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)" +
                    //    $" ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE flght_dt='"+ tmr + "' and flght_mode='D';";
                    query += $@"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                              WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                              WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                              ELSE '' END AS dep_time,
                              CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(dep_actl_dttm as datetime),106)
                              WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_estmtd_dttm as datetime),106)
                              WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_schdld_dttm as datetime),106)
                              ELSE '' END AS dep_dt,CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)
                              WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)
                              WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)
                              ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                              WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                              WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                              ELSE '' END AS arr_time,
                              CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)
                              WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)
                              WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)
                              ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                              else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE flght_dt='{tmr}' and flght_mode='D';";



                    /*Today's arrival flight details*/
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE " +
                    //    $" CONVERT(DATETIME,flght_dt +' '+" +
                    //    $" (CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + " +
                    //    $" CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')" +
                    //    $" +' ' + '23:59:59'  " +
                    //    $"and flght_mode='A';";

                    query += @"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                                 WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                                 WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                                 ELSE '' END AS dep_time,
                                 CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)
                                 WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)
                                 WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)
                                 ELSE '' END AS dep_dt,
                                 CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)
                                 WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)
                                 WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)
                                 ELSE '' END AS arr_dt,
                                 CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                                 WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                                 WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                                 ELSE '' END AS arr_time,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                                 else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE 
                                 CONVERT(DATETIME,flght_dt +' '+ 
                                 (CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_actl_dttm),108)
                                 WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                                 WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                                 ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + 
                                 CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')
                                 +' ' + '23:59:59'  
                                and flght_mode='A';";



                    /*Tomorrow's arrival flight details*/
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time," +
                    //    $"CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE flght_dt='" + tmr + "' and flght_mode='A';";

                    query += $@"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                       WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                       WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                       ELSE '' END AS dep_time,
                       CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)
                       WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)
                       WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)
                       ELSE '' END AS dep_dt,
                       CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)
                       WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)
                       WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)
                       ELSE '' END AS arr_dt,
                       CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                       WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                       WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                       ELSE '' END AS arr_time,
                      CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                       else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE flght_dt='{tmr}' and flght_mode='A';";


                }
                else
                {
                    //query = $"SELECT arpt_iata FROM wkg_pos_ssm_arpt_dtls WHERE act_inact_ind=1  and arpt_iata='" + ArptIata + "';";
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR,  CAST(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt," +
                    //    $"CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)" +
                    //    $"WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)" +
                    //    $"ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE CONVERT(DATETIME,flght_dt +' '+" +
                    //    $" (CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + " +
                    //    $"CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')" +
                    //    $" +' ' + '23:59:59' and flght_mode='D' and arpt_iata='"+ArptIata+"';";

                    query = @"SELECT arpt_iata FROM wkg_pos_ssm_arpt_dtls WHERE act_inact_ind=1  and arpt_iata=@ArptIata;
                           SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                         WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                         WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                         ELSE '' END AS dep_time,
                         CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR,  CAST(dep_actl_dttm as datetime),106)
                         WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_estmtd_dttm as datetime),106)
                         WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR,  CAST(dep_schdld_dttm as datetime),106)
                         ELSE '' END AS dep_dt,
                        CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)
                         WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)
                        WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)
                        ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                         WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                         WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                         ELSE '' END AS arr_time,
                         CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)
                         WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)
                         WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)
                         ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                         else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE CONVERT(DATETIME,flght_dt +' '+
                         (CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_actl_dttm),108)
                         WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                         WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                         ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + 
                        CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')
                         + ' ' + '23:59:59' and flght_mode='D' and arpt_iata=@ArptIata;";




                    /*Tomorrow's departure flight details*/
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt,CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)" +
                    //    $" ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE flght_dt='" + tmr + "' and flght_mode='D' and arpt_iata='" + ArptIata + "';";

                    query += $@"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                        WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                        WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                        ELSE '' END AS dep_time,
                        CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(dep_actl_dttm as datetime),106)
                        WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_estmtd_dttm as datetime),106)
                        WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(dep_schdld_dttm as datetime),106)
                        ELSE '' END AS dep_dt,CASE  WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dateadd(hour, -3, dep_actl_dttm)),108)
                        WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_estmtd_dttm)),108)
                        WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dateadd(hour, -3, dep_schdld_dttm)),108)
                        ELSE '' END AS check_in_from,CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                        WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                        WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                        ELSE '' END AS arr_time,
                        CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, CAST(arr_actl_dttm as datetime),106)
                        WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_estmtd_dttm as datetime),106)
                        WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, CAST(arr_schdld_dttm as datetime),106)
                        ELSE '' END AS arr_dt,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                        else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE flght_dt='{tmr}' and flght_mode='D' and arpt_iata=@ArptIata;";


                    /*Today's arrival flight details*/
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE " +
                    //    $" CONVERT(DATETIME,flght_dt +' '+" +
                    //    $" (CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + " +
                    //    $" CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')" +
                    //    $" +' ' + '23:59:59'  " +
                    //    $"and flght_mode='A' and arpt_iata='" + ArptIata + "';";
                    query += @"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                        WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                        WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                        ELSE '' END AS dep_time,
                        CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)
                        WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)
                        WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)
                        ELSE '' END AS dep_dt,
                        CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)
                        WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)
                        WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)
                        ELSE '' END AS arr_dt,
                        CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                        WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                        WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                        ELSE '' END AS arr_time,CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                        else flght_sts END flght_sts_upd FROM wkg_flght_dtls  WHERE 
                        CONVERT(DATETIME,flght_dt +' '+
                        (CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_actl_dttm),108)
                        WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                        WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                        ELSE '' END)) BETWEEN REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-') +' ' + 
                        CONVERT(VARCHAR(5), CONVERT(DATETIME, GETDATE()), 108)  AND REPLACE(CONVERT(VARCHAR, CONVERT(DATETIME, GETDATE()),106),' ','-')
                        +' ' + '23:59:59' 
                       and flght_mode='A' and arpt_iata=@ArptIata;";

                    /*Tomorrow's arrival flight details*/
                    //query += $"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)" +
                    //    $" ELSE '' END AS dep_time," +
                    //    $" CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS dep_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)" +
                    //    $" ELSE '' END AS arr_dt," +
                    //    $" CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)" +
                    //    $" WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)" +
                    //    $" WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)" +
                    //    $" ELSE '' END AS arr_time," +
                    //    $"CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'" +
                    //    $" else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE flght_dt='" + tmr + "' and flght_mode='A' and arpt_iata='" + ArptIata + "';";

                    query += $@"SELECT *,CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,dep_actl_dttm),108)
                       WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_estmtd_dttm),108)
                       WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, dep_schdld_dttm),108)
                       ELSE '' END AS dep_time,
                       CASE WHEN ISNULL(dep_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(dep_actl_dttm as datetime),106)
                       WHEN ISNULL(dep_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_estmtd_dttm as datetime),106)
                       WHEN ISNULL(dep_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(dep_schdld_dttm as datetime),106)
                       ELSE '' END AS dep_dt,
                       CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(NVARCHAR, Cast(arr_actl_dttm as datetime),106)
                       WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_estmtd_dttm as datetime),106)
                       WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(NVARCHAR, Cast(arr_schdld_dttm as datetime),106)
                       ELSE '' END AS arr_dt,
                       CASE WHEN ISNULL(arr_actl_dttm,'') <> '' THEN  CONVERT(VARCHAR(5),CONVERT(DATETIME,arr_actl_dttm),108)
                       WHEN ISNULL(arr_estmtd_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_estmtd_dttm),108)
                       WHEN ISNULL(arr_schdld_dttm,'') <> '' THEN CONVERT(VARCHAR(5),CONVERT(DATETIME, arr_schdld_dttm),108)
                       ELSE '' END AS arr_time,
                       CASE WHEN flght_sts = '' then '' when flght_sts IN('estimated', 'scheduled','Ontime') then 'On time'
                       else flght_sts END flght_sts_upd FROM wkg_flght_dtls WHERE flght_dt='{tmr}' and flght_mode='A' and arpt_iata=@ArptIata;";

                }
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);

                DataTable arpt_dt = ds.Tables[0];
                DataTable tdy_flght_dpt_dt = ds.Tables[1];
                DataTable tmr_flght_dpt_dt = ds.Tables[2];
                DataTable tdy_flght_arv_dt = ds.Tables[3];
                DataTable tmr_flght_arv_dt = ds.Tables[4];

                List<FlightInfo> FlightInfo_list = new List<FlightInfo>();
                FlightDetails FlightDetails = new FlightDetails();

                for (int i = 0; i < arpt_dt.Rows.Count; i++)
                {
                    FlightInfo FlightInfo = new FlightInfo();
                    FlightDtls FlightDtls = new FlightDtls();
                    List<FlightDtls> FlightDetails_list = new List<FlightDtls>();
                    List<TodayDtls> TodayDtls_lst = new List<TodayDtls>();
                    List<TomorrowDtls> TomorrowDtls_lst = new List<TomorrowDtls>();
                    Today today = new Today();
                    FlightInfo.IATA = arpt_dt.Rows[i]["arpt_iata"].ToString();
                    TodayDtls TodayDtls = new TodayDtls();
                    List<Departure> tdy_Departure_lst = new List<Departure>();
                    List<Arrival> tdy_arrival_lst = new List<Arrival>();
                    if (tdy_flght_dpt_dt.Rows.Count > 0)
                    {
                        TodayDtls.flght_dt = Base64Encode(tdy_flght_dpt_dt.Rows[0]["flght_dt"].ToString(), EncodeRequired);
                        /*Check In Before Hrs hardcoded as 3 hours*/
                        TodayDtls.CheckInBeforeHrs = Base64Encode("3", EncodeRequired);
                    }
                    for(int j = 0; j < tdy_flght_dpt_dt.Rows.Count; j++)
                    {
                        if(tdy_flght_dpt_dt.Rows[j]["arpt_iata"].ToString()== arpt_dt.Rows[i]["arpt_iata"].ToString())
                        {
                            Departure departure = new Departure();
                            departure.flght_sts = Base64Encode(tdy_flght_dpt_dt.Rows[j]["flght_sts_upd"].ToString(), EncodeRequired);
                            departure.arln_nam = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arln_nam"].ToString(), EncodeRequired);
                            departure.arln_iata = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arln_iata"].ToString(), EncodeRequired);
                            departure.flght_iata = Base64Encode(tdy_flght_dpt_dt.Rows[j]["flght_iata"].ToString(), EncodeRequired);
                            departure.dep_arprt = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_arprt"].ToString(), EncodeRequired);
                            departure.dep_iata = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_iata"].ToString(), EncodeRequired);
                            departure.dep_trmnl = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_trmnl"].ToString(), EncodeRequired);
                            departure.dep_gate = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_gate"].ToString(), EncodeRequired);
                            departure.dep_time = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_time"].ToString(), EncodeRequired);
                            departure.dep_city_nam = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_city_nam"].ToString(), EncodeRequired);
                            departure.arr_arprt = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_arprt"].ToString(), EncodeRequired);
                            departure.arr_iata = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_iata"].ToString(), EncodeRequired);
                            departure.arr_trmnl = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_trmnl"].ToString(), EncodeRequired);
                            departure.arr_gate = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_gate"].ToString(), EncodeRequired);
                            departure.arr_time = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_time"].ToString(), EncodeRequired);
                            departure.arr_city_nam = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_city_nam"].ToString(), EncodeRequired);
                            departure.code_share_iatas = Base64Encode(tdy_flght_dpt_dt.Rows[j]["code_share_iatas"].ToString(), EncodeRequired);
                            departure.check_in_from = Base64Encode(tdy_flght_dpt_dt.Rows[j]["check_in_from"].ToString(), EncodeRequired);
                            departure.dep_dt = Base64Encode(tdy_flght_dpt_dt.Rows[j]["dep_dt"].ToString().Replace(' ','-'), EncodeRequired);
                            departure.arr_dt = Base64Encode(tdy_flght_dpt_dt.Rows[j]["arr_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            tdy_Departure_lst.Add(departure);

                        }
                    }
                    for(int j = 0; j < tdy_flght_arv_dt.Rows.Count; j++)
                    {
                        if (tdy_flght_arv_dt.Rows[j]["arpt_iata"].ToString() == arpt_dt.Rows[i]["arpt_iata"].ToString())
                        {
                            Arrival arrival = new Arrival();
                            arrival.flght_sts = Base64Encode(tdy_flght_arv_dt.Rows[j]["flght_sts_upd"].ToString(), EncodeRequired);
                            arrival.arln_nam = Base64Encode(tdy_flght_arv_dt.Rows[j]["arln_nam"].ToString(), EncodeRequired);
                            arrival.arln_iata = Base64Encode(tdy_flght_arv_dt.Rows[j]["arln_iata"].ToString(), EncodeRequired);
                            arrival.flght_iata = Base64Encode(tdy_flght_arv_dt.Rows[j]["flght_iata"].ToString(), EncodeRequired);
                            arrival.dep_arprt = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_arprt"].ToString(), EncodeRequired);
                            arrival.dep_iata = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_iata"].ToString(), EncodeRequired);
                            arrival.dep_trmnl = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_trmnl"].ToString(), EncodeRequired);
                            arrival.dep_gate = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_gate"].ToString(), EncodeRequired);
                            arrival.dep_time = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_time"].ToString(), EncodeRequired);
                            arrival.dep_city_nam = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_city_nam"].ToString(), EncodeRequired);
                            arrival.arr_arprt = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_arprt"].ToString(), EncodeRequired);
                            arrival.arr_iata = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_iata"].ToString(), EncodeRequired);
                            arrival.arr_trmnl = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_trmnl"].ToString(), EncodeRequired);
                            arrival.arr_gate = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_gate"].ToString(), EncodeRequired);
                            arrival.arr_time = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_time"].ToString(), EncodeRequired);
                            arrival.arr_city_nam = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_city_nam"].ToString(), EncodeRequired);
                            arrival.code_share_iatas = Base64Encode(tdy_flght_arv_dt.Rows[j]["code_share_iatas"].ToString(), EncodeRequired);
                            arrival.dep_dt = Base64Encode(tdy_flght_arv_dt.Rows[j]["dep_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            arrival.arr_dt = Base64Encode(tdy_flght_arv_dt.Rows[j]["arr_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            tdy_arrival_lst.Add(arrival);
                        }
                    }
                    today.Departure = tdy_Departure_lst;
                    today.Arrival = tdy_arrival_lst;
                    TodayDtls.Today = today;
                    Tomorrow tomorrow = new Tomorrow();

                    TomorrowDtls TomorrowDtls = new TomorrowDtls();
                    List<Departure> tmr_Departure_lst = new List<Departure>();
                    List<Arrival> tmr_arrival_lst = new List<Arrival>();
                    if (tmr_flght_dpt_dt.Rows.Count > 0)
                    {
                        TomorrowDtls.flght_dt = Base64Encode(tmr_flght_dpt_dt.Rows[0]["flght_dt"].ToString(), EncodeRequired);
                        TomorrowDtls.CheckInBeforeHrs = Base64Encode("3", EncodeRequired);
                    }
                    for(int j = 0; j < tmr_flght_dpt_dt.Rows.Count; j++)
                    {
                        if (tmr_flght_dpt_dt.Rows[j]["arpt_iata"].ToString() == arpt_dt.Rows[i]["arpt_iata"].ToString())
                        {
                            Departure departure = new Departure();
                            departure.flght_sts = Base64Encode(tmr_flght_dpt_dt.Rows[j]["flght_sts_upd"].ToString(), EncodeRequired);
                            departure.arln_nam = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arln_nam"].ToString(), EncodeRequired);
                            departure.arln_iata = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arln_iata"].ToString(), EncodeRequired);
                            departure.flght_iata = Base64Encode(tmr_flght_dpt_dt.Rows[j]["flght_iata"].ToString(), EncodeRequired);
                            departure.dep_arprt = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_arprt"].ToString(), EncodeRequired);
                            departure.dep_iata = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_iata"].ToString(), EncodeRequired);
                            departure.dep_trmnl = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_trmnl"].ToString(), EncodeRequired);
                            departure.dep_gate = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_gate"].ToString(), EncodeRequired);
                            departure.dep_time = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_time"].ToString(), EncodeRequired);
                            departure.dep_city_nam = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_city_nam"].ToString(), EncodeRequired);
                            departure.arr_arprt = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_arprt"].ToString(), EncodeRequired);
                            departure.arr_iata = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_iata"].ToString(), EncodeRequired);
                            departure.arr_trmnl = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_trmnl"].ToString(), EncodeRequired);
                            departure.arr_gate = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_gate"].ToString(), EncodeRequired);
                            departure.arr_time = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_time"].ToString(), EncodeRequired);
                            departure.arr_city_nam = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_city_nam"].ToString(), EncodeRequired);
                            departure.code_share_iatas = Base64Encode(tmr_flght_dpt_dt.Rows[j]["code_share_iatas"].ToString(), EncodeRequired);
                            departure.dep_dt = Base64Encode(tmr_flght_dpt_dt.Rows[j]["dep_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            departure.arr_dt = Base64Encode(tmr_flght_dpt_dt.Rows[j]["arr_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            departure.check_in_from = Base64Encode(tmr_flght_dpt_dt.Rows[j]["check_in_from"].ToString(), EncodeRequired);
                            tmr_Departure_lst.Add(departure);
                        }
                    }
                    for(int j = 0; j < tmr_flght_arv_dt.Rows.Count; j++)
                    {
                        if (tmr_flght_arv_dt.Rows[j]["arpt_iata"].ToString() == arpt_dt.Rows[i]["arpt_iata"].ToString())
                        {
                            Arrival arrival = new Arrival();
                            arrival.flght_sts = Base64Encode(tmr_flght_arv_dt.Rows[j]["flght_sts_upd"].ToString(), EncodeRequired);
                            arrival.arln_nam = Base64Encode(tmr_flght_arv_dt.Rows[j]["arln_nam"].ToString(), EncodeRequired);
                            arrival.arln_iata = Base64Encode(tmr_flght_arv_dt.Rows[j]["arln_iata"].ToString(), EncodeRequired);
                            arrival.flght_iata = Base64Encode(tmr_flght_arv_dt.Rows[j]["flght_iata"].ToString(), EncodeRequired);
                            arrival.dep_arprt = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_arprt"].ToString(), EncodeRequired);
                            arrival.dep_iata = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_iata"].ToString(), EncodeRequired);
                            arrival.dep_trmnl = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_trmnl"].ToString(), EncodeRequired);
                            arrival.dep_gate = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_gate"].ToString(), EncodeRequired);
                            arrival.dep_time = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_time"].ToString(), EncodeRequired);
                            arrival.dep_city_nam = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_city_nam"].ToString(), EncodeRequired);
                            arrival.arr_arprt = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_arprt"].ToString(), EncodeRequired);
                            arrival.arr_iata = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_iata"].ToString(), EncodeRequired);
                            arrival.arr_trmnl = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_trmnl"].ToString(), EncodeRequired);
                            arrival.arr_gate = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_gate"].ToString(), EncodeRequired);
                            arrival.arr_time = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_time"].ToString(), EncodeRequired);
                            arrival.arr_city_nam = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_city_nam"].ToString(), EncodeRequired);
                            arrival.code_share_iatas = Base64Encode(tmr_flght_arv_dt.Rows[j]["code_share_iatas"].ToString(), EncodeRequired);
                            arrival.dep_dt = Base64Encode(tmr_flght_arv_dt.Rows[j]["dep_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            arrival.arr_dt = Base64Encode(tmr_flght_arv_dt.Rows[j]["arr_dt"].ToString().Replace(' ', '-'), EncodeRequired);
                            tmr_arrival_lst.Add(arrival);
                        }
                    }

                    tomorrow.Departure = tmr_Departure_lst;
                    tomorrow.Arrival = tmr_arrival_lst;
                    TomorrowDtls.Tomorrow = tomorrow;
                    FlightDtls.TodayDtls = TodayDtls;
                    FlightDtls.TomorrowDtls = TomorrowDtls;
                    FlightDetails_list.Add(FlightDtls);
                    FlightInfo.FlightDtls = FlightDetails_list;

                    FlightInfo_list.Add(FlightInfo);
                }
                FlightDetails.FlightInfo = FlightInfo_list;
                output = FlightDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<FlightError> { new FlightError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();

                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetFlightDetails", log);
                }
            }
                return output;
        }


        /*Method to get Big Bus Details*/
        public async Task<BGS_BigBus> GetBigBusDetails( SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired )
        {
            bool hasError = false;
            var output = new BGS_BigBus();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                string whereClause = string.Empty;
                var tdy = DateTime.Today.ToString("dd-MMM-yyyy");
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", SupplierMapId.Bigbus);

                string cityQuery = @"SELECT ISNULL(tui_city_cds,'') tui_city_cds FROM wkg_pos_grp_mast grp 
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id = grp.pos_grp_id
                             where ssm.ssm_id = @SSMId;";

                string cityCds = await DBUtils(true).GetEntityDataAsync<string>(cityQuery, dbParamters, r => r.GetValue<string>("tui_city_cds"));

                dbParamters.Add("@cty_cd", cityCds);
                if (!string.IsNullOrEmpty(cityCds))
                {
                    whereClause = string.Join(" OR ", cityCds.Split(',').Select(cd => $"pcty.wkg_city_cds LIKE CONCAT('%','{cd}','%')"));
                }

                string query = $@"
                                SELECT ISNULL(cncl_plcy,'') AS bg_cncl_plcy, ISNULL(cncl_rfnd,0) AS bg_cncl_rfnd, ISNULL(max_tckts_allwd,6) AS bg_max_tckts 
                                FROM wkg_supp_config WHERE supp_map_id = @supp_map_id;

                                SELECT DISTINCT P.vntrt_prod_id bg_prod_id,P.vntrt_prod_nam bg_prod_nam,P.vntrt_prod_dtls bg_prod_dtls,
                                P.act_inact_ind,P.vntrt_prod_aval bg_prod_aval,
                                CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam,ovrd.cncl_plcy,ovrd.cncl_rfnd,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ
                                FROM wkg_vntrt_prod_dtl P
                                INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd=p.vntrt_prod_cty_cd AND tcty.supp_map_id = @supp_map_id
                                LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                                INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId
                                INNER JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id
                                LEFT JOIN wkg_supp_img_dtls I ON P.vntrt_prod_id=I.prod_id AND I.supp_map_id=@supp_map_id and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1
                                LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id
                                LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.vntrt_prod_id AND ovrd.supp_map_id=@supp_map_id
                                LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1
                                LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.prod_id=p.vntrt_prod_id AND
                                pcty.supp_map_id=@supp_map_id AND
                                ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                                {(string.IsNullOrEmpty(whereClause) ? "" : $@"AND ((ISNULL(pcty.wkg_city_cds,'') = '' OR ({whereClause})))")})
                                where ISNULL(P.act_inact_ind,0)=1 and ISNULL(PE.act_inact_ind,1)=1 and ISNULL(P.vntrt_prod_aval,0)=1
                                and ISNULL(PE.act_inact_ind,1)=1 AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(@cty_cd,''), ',')))
                                OR (pcty.wkg_city_cds IS NOT NULL {(string.IsNullOrEmpty(whereClause) ? "" : $@"OR ({whereClause})")}))
                                AND P.supp_map_id=@supp_map_id AND ISNULL(pcty.act_inact_ind,P.act_inact_ind)=1;

                                SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config 
                                where supp_map_id=@supp_map_id;

                                SELECT ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON 
                                cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id 
                                WHERE ssm.ssm_id=@SSMId;";



                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable hmpg_dt = ds.Tables[0];
                DataTable prd_dt = ds.Tables[1];
                DataTable cnf_dt = ds.Tables[2];
                DataTable pos_grp = ds.Tables[3];

                BGS_BigBus BGS_BigBus_det = new BGS_BigBus();
                BGS_BigBus_det.SuppMapId = SupplierMapId.Bigbus;
                List<BGS_Tour> BGS_Tour_lst = new List<BGS_Tour>();
                List<BGS_ProdDtls> BGS_ProdDtls_lst = new List<BGS_ProdDtls>();
                BGS_Tour Tour = new BGS_Tour();
                BGS_Product bgs_product = new BGS_Product();
                bgs_product.bg_max_tckts = hmpg_dt.Rows[0]["bg_max_tckts"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["bg_max_tckts"].ToString(), EncodeRequired);
                if (cnf_dt.Rows.Count > 0)
                {
                    bgs_product.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                    bgs_product.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                }
                for (int j = 0; j < prd_dt.Rows.Count; j++)
                {
                    BGS_ProdDtls product = new BGS_ProdDtls();
                    List<BGpickupPoints> pickups=new List<BGpickupPoints>();
                    Tour.Lang = "en-GB";
                    product.id = Base64Encode(prd_dt.Rows[j]["bg_prod_id"].ToString(), EncodeRequired);
                    product.title = Base64Encode(prd_dt.Rows[j]["bg_prod_nam"].ToString(), EncodeRequired);
                    Ventrata bigBuses = JsonConvert.DeserializeObject<Ventrata>(prd_dt.Rows[j]["bg_prod_dtls"].ToString());
                    product.description = bigBuses.description==null?"": Base64Encode(bigBuses.description.ToString(), EncodeRequired);
                    product.shortDescription = bigBuses.shortDescription == null ? "": Base64Encode(bigBuses.shortDescription.ToString(), EncodeRequired);
                    product.cover_image_url = bigBuses.coverImageUrl == null ? "": Base64Encode(bigBuses.coverImageUrl.ToString(), EncodeRequired);
                    product.cover_image_url = (prd_dt.Rows[j]["img_nam"].ToString() == null || prd_dt.Rows[j]["img_nam"].ToString()=="") ? "" : Base64Encode("bg/" + prd_dt.Rows[j]["img_nam"].ToString(), EncodeRequired);
                    product.CancellationPolicy =(prd_dt.Rows[j]["cncl_plcy"].ToString()==null|| prd_dt.Rows[j]["cncl_plcy"].ToString() == "" )? ((hmpg_dt.Rows[0]["bg_cncl_plcy"].ToString()==null || hmpg_dt.Rows[0]["bg_cncl_plcy"].ToString() =="")? "":Base64Encode(hmpg_dt.Rows[0]["bg_cncl_plcy"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["cncl_plcy"].ToString(), EncodeRequired);
                    product.OnlineCancellationPolicy = bigBuses.cancellationPolicy==null?"" : Base64Encode(bigBuses.cancellationPolicy, EncodeRequired);
                    product.CancelRefund = (prd_dt.Rows[j]["cncl_rfnd"].ToString() == null || prd_dt.Rows[j]["cncl_rfnd"].ToString() == "")?hmpg_dt.Rows[0]["bg_cncl_rfnd"].ToString()==null?"0" : Base64Encode(hmpg_dt.Rows[0]["bg_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired):Base64Encode(prd_dt.Rows[j]["cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    product.availabilityType = Base64Encode(bigBuses.availabilityType, EncodeRequired);

                    List<string> strings = bigBuses.inclusions;
                    List<string> new_strings = new List<string>();
                    for (var r = 0; r < strings.Count; r++)
                    {
                        string[] tokens = strings[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }
                    List<string> strings_ex = bigBuses.exclusions;
                    List<string> new_strings_ex = new List<string>();
                    for (var r = 0; r < strings_ex.Count; r++)
                    {
                        string[] tokens = strings_ex[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings_ex.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }
                    List<string> strings_hg = bigBuses.highlights;
                    List<string> new_strings_hg = new List<string>();
                    for (var r = 0; r < strings_hg.Count; r++)
                    {
                        string[] tokens = strings_hg[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings_hg.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }

                    product.included = new_strings;
                    product.excluded = new_strings_ex;
                    product.highlights = new_strings_hg;
                    product.instantConfirmation = Base64Encode(bigBuses.instantConfirmation.ToString(), EncodeRequired);
                    product.instantDelivery = Base64Encode(bigBuses.instantDelivery.ToString(), EncodeRequired);
                    List<Option> _options = new List<Option>();
                    _options = bigBuses.options;
                    foreach (var option in _options)
                    {
                        //if (option.Default == true)
                        //{
                            if (option.duration != null)
                            {
                                product.duration = Base64Encode(option.duration.ToString(), EncodeRequired);
                            }
                        //}
                    }
                    var optionList = new List<_option>();
                    List<_units> unitsLst=new List<_units>();
                    foreach (var t in _options)
                    {
                        foreach (var u in t.units)
                        {
                            _units units=new _units();
                            units.id = Base64Encode(u.id.ToString(), EncodeRequired);
                            units.internalName = Base64Encode(u.internalName.ToString(), EncodeRequired);
                            units.minAge = Base64Encode(u.restrictions.minAge.ToString(), EncodeRequired);
                            units.maxAge = Base64Encode(u.restrictions.maxAge.ToString(), EncodeRequired);
                            units.paxCount = Base64Encode(u.restrictions.paxCount.ToString(), EncodeRequired);
                            if (u.pricingFrom != null)
                            {
                                foreach (var h in u.pricingFrom)
                                {
                                    if (pos_grp.Rows.Count > 0 && pos_grp.Rows[0]["crncy_cd"].ToString() == h.currency)
                                    {
                                        units.Price = Base64Encode(WKG.General.Extensions.LfRoundAmount(((h.retail / Math.Pow(10, h.currencyPrecision)).ToString())), EncodeRequired);
                                    }
                                }
                            }
                            unitsLst.Add(units);
                        }
                        optionList.Add(new _option { id = Base64Encode(t.id, EncodeRequired),name= Base64Encode(t.title, EncodeRequired),units = unitsLst.DeepClone() });
                        unitsLst.Clear();
                        if (t.pickupPoints != null)
                        {
                            foreach (var p in t.pickupPoints)
                            {
                                BGpickupPoints pickupPoints = new BGpickupPoints();
                                pickupPoints.id= p.id==null?"":Base64Encode(p.id.ToString(), EncodeRequired);
                                pickupPoints.name= p.name==null?"":Base64Encode(p.name.ToString(), EncodeRequired);
                                pickupPoints.address = p.address==null?"":Base64Encode(p.address.ToString(), EncodeRequired);
                                pickupPoints.latitude = p.latitude.ToString()==null?"":Base64Encode(p.latitude.ToString(), EncodeRequired);
                                pickupPoints.longitude = p.longitude.ToString()==null?"":Base64Encode(p.longitude.ToString(), EncodeRequired);
                                pickupPoints.street = p.street==null?"":Base64Encode(p.street.ToString(), EncodeRequired);
                                pickupPoints.postalCode = p.postalCode==null?"":Base64Encode(p.postalCode.ToString(), EncodeRequired);
                                pickups.Add(pickupPoints);
                            }

                        }
                    }

                    product.pickupPoints= pickups;
                    product.latitude = bigBuses.destination.latitude==null?"": Base64Encode(bigBuses.destination.latitude.ToString(), EncodeRequired);
                    product.longitude = bigBuses.destination.longitude == null ? "" : Base64Encode(bigBuses.destination.longitude.ToString(), EncodeRequired);
                    product.BookingFee = (prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee"].ToString(), EncodeRequired);
                    product.BookingFeeType = (prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
                    product.options = optionList;
                    BGS_ProdDtls_lst.Add(product);
                }
                bgs_product.ProdDtls = BGS_ProdDtls_lst;
                Tour.Product = bgs_product;
                BGS_Tour_lst.Add(Tour);
                BGS_BigBus_det.Tour = BGS_Tour_lst;
                output = BGS_BigBus_det;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<BigBusError> { new BigBusError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetBigBusDetails", log);
                }
            }
            return output;
        }


        /*Method to get Uber Details*/
        public async Task<UberDetails> GetUberDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new UberDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where lang_cd='en-GB' ;";
                //query += $"SELECT ubr_bkng_fee,ub_cncl_rfnd,ub_cncl_plcy FROM wkg_cntrl_param_mast;";
                //query += $"SELECT ubr_all_cars,ubr_supp,bkng_fee,bkng_fee_typ FROM wkg_pos_grp_mast GRP INNER JOIN wkg_pos_ssm_config POS ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id='" + SSMId + "'; ";
                //query += $"SELECT * FROM wkg_trnsfr_prod_dtls  WHERE jrny_typ='U';";
                //query += $"SELECT vchl_id,ISNULL(CONVERT(VARCHAR,no_of_lugg),'') no_of_lugg FROM rps_supp_vchl_dtls WHERE supp_cd In(SELECT uber_supp_cd FROM rps_cntrl_param_mast);";
                //query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='UB';";

                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", SupplierMapId.Uber);
                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where lang_cd='en-GB';

                                 SELECT ISNULL(bkng_fee,0) AS ubr_bkng_fee,ISNULL(cncl_rfnd,0) AS ub_cncl_rfnd,ISNULL(cncl_plcy,'') AS ub_cncl_plcy from wkg_supp_config WHERE supp_map_id = @supp_map_id;
                                 
                                 SELECT ubr_all_cars,ubr_supp,bkng_fee,bkng_fee_typ,ubr_bkngfee_dsply FROM wkg_pos_grp_mast GRP INNER JOIN wkg_pos_ssm_config POS ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id=@SSMId ;
                                 
                                 SELECT * FROM wkg_trnsfr_prod_dtls  WHERE jrny_typ='U';
                                 
                                 SELECT vchl_id,ISNULL(CONVERT(VARCHAR,no_of_lugg),'') no_of_lugg FROM rps_supp_vchl_dtls WHERE supp_cd In(SELECT uber_supp_cd FROM rps_cntrl_param_mast);
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id=@supp_map_id;";




                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lang_dt = ds.Tables[0];
                DataTable hmpg_dt = ds.Tables[1];
                DataTable ubr_dt = ds.Tables[2];
                DataTable prd_dt = ds.Tables[3];
                DataTable vchl_dt = ds.Tables[4];
                DataTable cnf_dt = ds.Tables[5];
                UberDetails uberDetails = new UberDetails();
                List<UberTransfer> uberTransfers = new List<UberTransfer>();
                for (int i = 0; i < lang_dt.Rows.Count; i++)
                {
                    uberDetails.SuppMapId = SupplierMapId.Uber;
                    UberTransfer uberTransfer = new UberTransfer();
                    List<TransferProduct> transferProducts = new List<TransferProduct>();
                    List<VchlDtls> vchlDtls1 = new List<VchlDtls>();
                    uberTransfer.Lang = lang_dt.Rows[i]["lang_cd"].ToString();
                    TransferDtls transferDtls = new TransferDtls();
                    for (int j = 0; j < hmpg_dt.Rows.Count; j++)
                    {
                        transferDtls.UberBkngFee = hmpg_dt.Rows[j]["ubr_bkng_fee"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[j]["ubr_bkng_fee"].ToString(), EncodeRequired);
                        transferDtls.CancellationPolicy = hmpg_dt.Rows[j]["ub_cncl_plcy"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[j]["ub_cncl_plcy"].ToString(), EncodeRequired);
                        transferDtls.CancelRefund = hmpg_dt.Rows[j]["ub_cncl_rfnd"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[j]["ub_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    }
                    for (int l = 0; l < ubr_dt.Rows.Count; l++)
                    {                        
                        transferDtls.UbrBkngfeeDsply = ubr_dt.Rows[l]["ubr_bkngfee_dsply"].ToString() == null ? "" : Base64Encode(ubr_dt.Rows[l]["ubr_bkngfee_dsply"].ToString(), EncodeRequired);
                        transferDtls.UberAllCars = ubr_dt.Rows[l]["ubr_all_cars"].ToString() == null ? "" : Base64Encode(ubr_dt.Rows[l]["ubr_all_cars"].ToString(),EncodeRequired) ;
                        transferDtls.ubr_supp = ubr_dt.Rows[l]["ubr_supp"].ToString() == null ? "" : Base64Encode(ubr_dt.Rows[l]["ubr_supp"].ToString(),EncodeRequired) ;
                        transferDtls.BookingFee =( ubr_dt.Rows[l]["bkng_fee"].ToString() == null || ubr_dt.Rows[l]["bkng_fee"].ToString() == "") ?((cnf_dt.Rows[l]["bkng_fee"].ToString() == null || cnf_dt.Rows[l]["bkng_fee"].ToString() == "")?"": Base64Encode(cnf_dt.Rows[l]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(ubr_dt.Rows[l]["bkng_fee"].ToString(), EncodeRequired);
                        transferDtls.BookingFeeType = ( ubr_dt.Rows[l]["bkng_fee_typ"].ToString() == null || ubr_dt.Rows[l]["bkng_fee_typ"].ToString() == "") ?((cnf_dt.Rows[l]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[l]["bkng_fee_typ"].ToString() == "")?"": Base64Encode(cnf_dt.Rows[l]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(ubr_dt.Rows[l]["bkng_fee_typ"].ToString(), EncodeRequired);
                    }
                    if (cnf_dt.Rows.Count > 0)
                    {
                        transferDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                        transferDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                    }
                    for (int k = 0; k < prd_dt.Rows.Count; k++)
                    {
                        TransferProduct transferProduct = new TransferProduct();
                        transferProduct.ProdId = prd_dt.Rows[k]["prod_id"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[k]["prod_id"].ToString(),EncodeRequired);
                        transferProduct.JourneyTyp = prd_dt.Rows[k]["jrny_typ"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[k]["jrny_typ"].ToString(),EncodeRequired);
                        transferProducts.Add(transferProduct);
                    }
                    for(int m = 0; m < vchl_dt.Rows.Count; m++)
                    {
                        VchlDtls vchlDtls=new VchlDtls();
                        vchlDtls.VchlId = vchl_dt.Rows[m]["vchl_id"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[m]["vchl_id"].ToString(), EncodeRequired);
                        vchlDtls.NoOfLuggage = vchl_dt.Rows[m]["no_of_lugg"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[m]["no_of_lugg"].ToString(), EncodeRequired);
                        vchlDtls1.Add(vchlDtls);
                    }
                    uberTransfer.Product = transferProducts;
                    uberTransfer.TransferDtls = transferDtls;
                    uberTransfer.VchlDtls = vchlDtls1;
                    uberTransfers.Add(uberTransfer);
                }
                uberDetails.Transfer = uberTransfers;
                output = uberDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<UberError> { new UberError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetUberDetails", log);
                }
            }
            return output;
        }


        /*Method to get Majenta Details*/
        public async Task<MajentaDetails> GetMajentaDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new MajentaDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", SupplierMapId.Majenta);

                //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where lang_cd='en-GB' ;";
                //query += $"SELECT mj_bkng_fee,mj_cncl_rfnd,mj_cncl_plcy FROM wkg_cntrl_param_mast;";
                //query += $"SELECT * FROM wkg_trnsfr_param_mast;";
                //query += $"SELECT * FROM wkg_trnsfr_prod_dtls WHERE jrny_typ<>'U';";
                //query += $"SELECT * FROM wkg_trnsfr_mj_vchl_mpng ;";
                //query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='MJ';";
                //query += $"SELECT bkng_fee,bkng_fee_typ FROM wkg_pos_ssm_config where ssm_id='" +SSMId+"';";
                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where lang_cd='en-GB';

                                 SELECT ISNULL(bkng_fee,0) AS mj_bkng_fee, ISNULL(cncl_rfnd,0) AS mj_cncl_rfnd, ISNULL(cncl_plcy,'') AS mj_cncl_plcy FROM wkg_supp_config WHERE supp_map_id = @supp_map_id;
                                 
                                 SELECT * FROM wkg_trnsfr_param_mast;
                                 
                                 SELECT * FROM wkg_trnsfr_prod_dtls WHERE jrny_typ<>'U';
                                 
                                 SELECT * FROM wkg_trnsfr_mj_vchl_mpng ;
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id=@supp_map_id;
                                 
                                 SELECT bkng_fee,bkng_fee_typ FROM wkg_pos_ssm_config where ssm_id=@SSMId;";


                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lang_dt = ds.Tables[0];
                DataTable hmpg_dt = ds.Tables[1];
                DataTable mj_dt = ds.Tables[2];
                DataTable prd_dt = ds.Tables[3];
                DataTable vchl_dt = ds.Tables[4];
                DataTable cnf_dt = ds.Tables[5];
                DataTable bkn_dt = ds.Tables[6];
                MajentaDetails majentaDetails = new MajentaDetails();
                List<MajentaTransferDetails> majentaTransferDetails = new List<MajentaTransferDetails>();
                for (int i = 0; i < lang_dt.Rows.Count; i++)
                {
                    majentaDetails.SuppMapId = "MJ";
                    MajentaTransferDetails majentaTransfer= new MajentaTransferDetails();
                    List<TransferProduct> transferProducts = new List<TransferProduct>();
                    List<MajentaVchlDtls> majentaVchlDtls1 = new List<MajentaVchlDtls>();
                    majentaTransfer.Lang = lang_dt.Rows[i]["lang_cd"].ToString();
                    MajentaTransferDtls transferDtls = new MajentaTransferDtls();
                    for (int j = 0; j < hmpg_dt.Rows.Count; j++)
                    {
                        transferDtls.MajBkngFee = hmpg_dt.Rows[j]["mj_bkng_fee"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[j]["mj_bkng_fee"].ToString(),EncodeRequired);
                        transferDtls.CancellationPolicy = hmpg_dt.Rows[j]["mj_cncl_plcy"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[j]["mj_cncl_plcy"].ToString(),EncodeRequired);
                        transferDtls.CancelRefund = hmpg_dt.Rows[j]["mj_cncl_rfnd"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[j]["mj_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    }
                    if (cnf_dt.Rows.Count > 0)
                    {
                        transferDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                        transferDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                        transferDtls.BookingFee = (cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? ((bkn_dt.Rows[0]["bkng_fee"].ToString() == null || bkn_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(bkn_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired);
                        transferDtls.BookingFeeType = (cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? ((bkn_dt.Rows[0]["bkng_fee_typ"].ToString() == null || bkn_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(bkn_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired);
                    }
                    for (int l=0;l< mj_dt.Rows.Count; l++)
                    {
                        transferDtls.MaxPax= mj_dt.Rows[l]["mj_max_pax"].ToString()==null ?"":Base64Encode(mj_dt.Rows[l]["mj_max_pax"].ToString(),EncodeRequired) ;
                        transferDtls.MaxCheckin= mj_dt.Rows[l]["mj_max_chckn_lugg"].ToString()==null ?"":Base64Encode(mj_dt.Rows[l]["mj_max_chckn_lugg"].ToString(),EncodeRequired) ;
                        transferDtls.MaxCheckinSmall= mj_dt.Rows[l]["mj_max_chcknsml_lugg"].ToString()==null ?"":Base64Encode(mj_dt.Rows[l]["mj_max_chcknsml_lugg"].ToString(),EncodeRequired) ;
                        transferDtls.MaxXl = mj_dt.Rows[l]["mj_max_xl_lugg"].ToString()==null ?"":Base64Encode(mj_dt.Rows[l]["mj_max_xl_lugg"].ToString(),EncodeRequired) ;
                        transferDtls.MaxHandLuggage = mj_dt.Rows[l]["mj_max_hnd_lugg"].ToString()==null ?"":Base64Encode(mj_dt.Rows[l]["mj_max_hnd_lugg"].ToString(),EncodeRequired) ;
                        transferDtls.ShrdVchlId = mj_dt.Rows[l]["mj_shrd_vchl"].ToString()==null ?"":Base64Encode(mj_dt.Rows[l]["mj_shrd_vchl"].ToString(),EncodeRequired) ;
                    }
                    for (int k = 0; k < prd_dt.Rows.Count; k++)
                    {
                        TransferProduct transferProduct = new TransferProduct();
                        transferProduct.ProdId = prd_dt.Rows[k]["prod_id"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[k]["prod_id"].ToString(), EncodeRequired);
                        transferProduct.JourneyTyp = prd_dt.Rows[k]["jrny_typ"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[k]["jrny_typ"].ToString(), EncodeRequired);
                        transferProducts.Add(transferProduct);
                    }
                    for (int n = 0; n < vchl_dt.Rows.Count; n++)
                    {
                        MajentaVchlDtls majentaVchlDtls = new MajentaVchlDtls();
                        majentaVchlDtls.VchlId = vchl_dt.Rows[n]["vchl_id"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["vchl_id"].ToString(), EncodeRequired);
                        majentaVchlDtls.VchlDesc = vchl_dt.Rows[n]["vchl_nam"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["vchl_nam"].ToString(), EncodeRequired);
                        majentaVchlDtls.RtrnVchl = vchl_dt.Rows[n]["rtrn_vchl"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["rtrn_vchl"].ToString(), EncodeRequired);
                        majentaVchlDtls.SortOrder = vchl_dt.Rows[n]["sort_order"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["sort_order"].ToString(), EncodeRequired);
                        majentaVchlDtls.CarEco = vchl_dt.Rows[n]["car_eco"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["car_eco"].ToString(), EncodeRequired);
                        majentaVchlDtls.NoOfPassenger = vchl_dt.Rows[n]["no_of_psngr"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["no_of_psngr"].ToString(), EncodeRequired);
                        majentaVchlDtls.NoOfLuggage = vchl_dt.Rows[n]["no_of_lugg"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["no_of_lugg"].ToString(), EncodeRequired);
                        majentaVchlDtls.NoOfHandLuggage = vchl_dt.Rows[n]["no_of_hnd_lugg"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["no_of_hnd_lugg"].ToString(), EncodeRequired);
                        majentaVchlDtls.JourneyTime = vchl_dt.Rows[n]["jrny_tm"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["jrny_tm"].ToString(), EncodeRequired);
                        majentaVchlDtls.CarImage = vchl_dt.Rows[n]["car_img"].ToString() == null ? "" : Base64Encode(vchl_dt.Rows[n]["car_img"].ToString(), EncodeRequired);
                        majentaVchlDtls1.Add(majentaVchlDtls);
                    }
                    majentaTransfer.Product = transferProducts;
                    majentaTransfer.TransferDtls = transferDtls;
                    majentaTransfer.VchlDtls = majentaVchlDtls1;
                    majentaTransferDetails.Add(majentaTransfer);
                }
                majentaDetails.Transfer = majentaTransferDetails;
                output = majentaDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<MajentaError> { new MajentaError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetMajentaDetails", log);
                }
            }
            return output;
        }


        /*Method to get Booking Details*/
        public async Task<FindBookingOutput> FindBookings(SessionInfo sessionInfo,FindBookingInput input)
        {
            bool hasError = false;
            var output = new FindBookingOutput();
            string error = "";
            string as_cncl_msg = "N";
            string supp_map_id = "";
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            LogDets logDets1 = new LogDets();
            logDets1.Logdt = DateTime.Now;
            logDets.errordtls = "";
            logDets1.errordtls = "";
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@RefNo", $"{WKG.General.Extensions.FormatUserInput(input.RefNo)}");
                dbParamters.Add("@Email", $"{WKG.General.Extensions.FormatUserInput(input.Email)}");

                string transferRefreshQuery = @"SELECT sale.Oth_srv_rqst_num,sale.oth_srl_num,prvdr_id FROM rps_oth_srv_sales_dtls sale
                                                INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                                INNER JOIN rps_oth_srv_sales_taxi_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                                                AND ISNULL(gst_email,'')= @Email 
                                                where sale_ref = @RefNo AND ref_typ = 'A';";

                DataSet dsRf = await this.DBUtils(true).GetDataSetAsync(transferRefreshQuery, dbParamters);
                DataTable dtRf1= dsRf.Tables[0];
                foreach (DataRow row in dtRf1.Rows)
                {
                    string transferProviderId = row["prvdr_id"].ToString();
                    string OthSrvRqstNo = row["Oth_srv_rqst_num"]?.ToString() ?? "";
                    string OthSrlNo = row["oth_srl_num"]?.ToString() ?? "";

                    if (transferProviderId == "WKL")
                    {
                        var service = this.GetService<ISSMTransferService>();
                        Transfer.Core.Domain.MajentaRefreshInput RefreshInput = new Transfer.Core.Domain.MajentaRefreshInput { Poscd = input.Poscd, SSMId = input.SSMId, OthSrvRqstNo = OthSrvRqstNo, OthSrlNo = OthSrlNo };
                        await service.FetchStatusMajenta(sessionInfo, RefreshInput);
                        //error = refreshOutput.Status;
                    }
                    else if(transferProviderId == "UBER")
                    {
                        var service = this.GetService<ISSMTransferService>();
                        Transfer.Core.Domain.UberRefreshInput RefreshInput = new Transfer.Core.Domain.UberRefreshInput { Poscd = input.Poscd, SSMId = input.SSMId, OthSrvRqstNo = OthSrvRqstNo, OthSrlNo = OthSrlNo, UsrId  = null};
                        await service.FetchStatusUber(sessionInfo, RefreshInput);
                        //error = refreshOutput.Status;
                    }
                }

                /*Checking whether the sale ref and email id passed are valid*/
                //string query = $"SELECT ref_num FROM rps_room_anc_lnk WHERE sale_ref=@RefNo AND ref_typ='A'	 ;";
                //query += $"SELECT Oth_srv_rqst_num FROM rps_oth_srv_sales_dtls sale INNER JOIN rps_room_anc_lnk tmp " +
                //    $" ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 where  sale_ref=@RefNo AND ref_typ='A';" +
                //    $" SELECT Oth_srv_rqst_num FROM rps_oth_srv_sales_dtls sale INNER JOIN rps_room_anc_lnk tmp ON " +
                //    $" tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 AND ISNULL(gst_email,'')=@Email  where  sale_ref=@RefNo AND ref_typ='A'; " +
                //    $" SELECT oth.Oth_srv_rqst_num,oth.prnt_srl_num FROM rps_oth_srv_sales_dtls oth " +
                //    $" INNER JOIN(SELECT sale.Oth_srv_rqst_num, sale.prnt_srl_num FROM rps_room_anc_lnk tmp" +
                //    $" INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = tmp.ref_num AND sale.oth_srl_num = 1" +
                //    $" INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                //    $" INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd WHERE Status IN('S','E')  and sale_ref = @RefNo AND ref_typ = 'A' )" +
                //    $" tmp ON tmp.Oth_srv_rqst_num = oth.Oth_srv_rqst_num AND tmp.prnt_srl_num = oth.prnt_srl_num" +
                //    $" WHERE Status IN('S', 'C','E') GROUP BY oth.Oth_srv_rqst_num,oth.prnt_srl_num HAVING SUM(ISNULL(oth.sale_qty, 0)) > 0; ; " +
                //    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale" +
                //    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                //    $" INNER JOIN rps_oth_srv_sales_bg_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                //    $" AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';" +
                //    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale" +
                //    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                //    $" INNER JOIN rps_oth_srv_sales_ltd_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                //    $" AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';" +
                //    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale" +
                //    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                //    $" INNER JOIN rps_oth_srv_sales_tui_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                //    $" AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';" +
                //    $" SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale" +
                //    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                //    $" INNER JOIN rps_oth_srv_sales_taxi_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                //    $" AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A'; " +
                //    $"SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale" +
                //    $" INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                //    $" INNER JOIN rps_oth_srv_sales_lp_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1" +
                //    $" AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';";
                string query = @"SELECT ref_num FROM rps_room_anc_lnk WHERE sale_ref=@RefNo AND ref_typ='A'	 ;
                    SELECT Oth_srv_rqst_num FROM rps_oth_srv_sales_dtls sale INNER JOIN rps_room_anc_lnk tmp 
                     ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 where  sale_ref=@RefNo AND ref_typ='A';
                     SELECT Oth_srv_rqst_num FROM rps_oth_srv_sales_dtls sale INNER JOIN rps_room_anc_lnk tmp ON 
                     tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 AND ISNULL(gst_email,'')=@Email  where  sale_ref=@RefNo AND ref_typ='A'; 
                     SELECT oth.Oth_srv_rqst_num,oth.prnt_srl_num FROM rps_oth_srv_sales_dtls oth 
                     INNER JOIN(SELECT sale.Oth_srv_rqst_num, sale.prnt_srl_num FROM rps_room_anc_lnk tmp
                     INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = tmp.ref_num AND sale.oth_srl_num = 1
                     INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                     INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd WHERE Status IN('S','E')  and sale_ref = @RefNo AND ref_typ = 'A' )
                     tmp ON tmp.Oth_srv_rqst_num = oth.Oth_srv_rqst_num AND tmp.prnt_srl_num = oth.prnt_srl_num
                     WHERE Status IN('S', 'C','E') GROUP BY oth.Oth_srv_rqst_num,oth.prnt_srl_num HAVING SUM(ISNULL(oth.sale_qty, 0)) > 0; ; 
                     SELECT sale.Oth_srv_rqst_num,Ancillary_id,BG.supp_map_id FROM rps_oth_srv_sales_dtls sale
                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                     INNER JOIN rps_oth_srv_sales_bg_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                     AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';
                     SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale
                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                     INNER JOIN rps_oth_srv_sales_ltd_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                     AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';
                     SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale
                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                     INNER JOIN rps_oth_srv_sales_tui_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                     AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';
                     SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale
                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                     INNER JOIN rps_oth_srv_sales_taxi_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                     AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A'; 
                    SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale
                     INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                     INNER JOIN rps_oth_srv_sales_lp_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                     AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';
                    SELECT sale.Oth_srv_rqst_num,Ancillary_id FROM rps_oth_srv_sales_dtls sale
                    INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                    INNER JOIN rps_oth_srv_sales_db_dtls BG ON BG.Oth_srv_rqst_num = sale.Oth_srv_rqst_num  AND BG.oth_srl_num = 1
                    AND ISNULL(gst_email,'')= @Email  where sale_ref = @RefNo AND ref_typ = 'A';";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        error = WKG.General.Common.Messages.InvalidRefNo;
                    }
                    if (ds.Tables[1].Rows.Count == 0)
                    {
                        error = WKG.General.Common.Messages.InvalidRefNo;
                    }
                    if (ds.Tables[2].Rows.Count == 0)
                    {
                        error = WKG.General.Common.Messages.InvalidEmail;
                    }

                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        as_cncl_msg = "Y";
                    }
                    if (as_cncl_msg == "N")
                    {
                        error = WKG.General.Common.Messages.AlreadyCancelled;

                    }
                    if (ds.Tables[4].Rows.Count > 0)
                    {
                        supp_map_id = ds.Tables[4].Rows[0]["supp_map_id"].ToString();
                    }
                    else if (ds.Tables[5].Rows.Count > 0)
                    {
                        supp_map_id = WKG.General.Common.SupplierMapId.LondonTheatreDirect;
                    }
                    else if (ds.Tables[6].Rows.Count > 0)
                    {
                        supp_map_id = WKG.General.Common.SupplierMapId.TUI;
                    }
                    else if (ds.Tables[7].Rows.Count > 0)
                    {
                        supp_map_id = WKG.General.Common.SupplierMapId.Majenta;
                    }
                    else if (ds.Tables[8].Rows.Count > 0)
                    {
                        supp_map_id = WKG.General.Common.SupplierMapId.LondonPass;
                    }
                    else if (ds.Tables[9].Rows.Count > 0)
                    {
                        supp_map_id = WKG.General.Common.SupplierMapId.Distribusion;
                    }

                    if (supp_map_id == WKG.General.Common.SupplierMapId.Majenta)
                    {
                        var dbParamters1 = new DBParameters();
                        dbParamters1.Add("@RefNo", $"{input.RefNo}");
                        /*To check whether the booking can be cancelled*/
                        //string tquery = "SELECT sale.Oth_srv_rqst_num,sale.prnt_srl_num FROM rps_room_anc_lnk tmp	" +
                        //    " INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = tmp.ref_num AND taxi.oth_srl_num = 1" +
                        //    " INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND sale.oth_srl_num = taxi.oth_srl_num" +
                        //    "  INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                        //    "  INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd " +
                        //    "WHERE sale_ref = @RefNo AND ref_typ = 'A' and CONVERT(DATETIME, (taxi.pick_up_dt +' ' + taxi.pick_up_tm)) > GETDATE()";
                        string tquery = @"SELECT sale.Oth_srv_rqst_num,sale.prnt_srl_num FROM rps_room_anc_lnk tmp	
                            INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = tmp.ref_num AND taxi.oth_srl_num = 1
                            INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND sale.oth_srl_num = taxi.oth_srl_num
                            INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                            INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd 
                            WHERE sale_ref = @RefNo AND ref_typ = 'A' and CONVERT(DATETIME, (taxi.pick_up_dt +' ' + taxi.pick_up_tm)) > GETDATE()";


                        DataSet tds1 = await this.DBUtils(true).GetDataSetAsync(tquery, dbParamters1);
                        if (tds1.Tables.Count > 0 && tds1.Tables[0].Rows.Count==0)
                        {
                            error = WKG.General.Common.Messages.CannotBeCancelled;
                        }
                        if (error == "")
                        {
                            /*To check whether the booking can be cancelled*/
                            //string query1 = $"SELECT 'N' as_cncl_msg FROM rps_room_anc_lnk tmp" +
                            //    $" INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = tmp.ref_num AND taxi.oth_srl_num = 1" +
                            //    $" INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND " +
                            //    $" sale.oth_srl_num = taxi.oth_srl_num INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                            //    $" INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                            //    $" WHERE((taxi.trgt_job_status IN('accepted', 'arriving', 'in_progress', 'completed', 'driver_redispatched') " +
                            //    $" OR ISNULL(taxi.trgt_job_status, '') = '')) AND supp.supp_map_id = 'UB'  and sale_ref = @RefNo AND ref_typ = 'A'" +
                            //    $" SELECT 'N' as_cncl_msg FROM rps_room_anc_lnk tmp " +
                            //    $" INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = tmp.ref_num AND taxi.oth_srl_num = 1" +
                            //    $" INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND sale.oth_srl_num = taxi.oth_srl_num" +
                            //    $" INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id " +
                            //    $" INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                            //    $" WHERE((taxi.trgt_job_status IN('arrived', 'on route', 'completed') OR ISNULL(taxi.trgt_job_status,'') = ''))" +
                            //    $" AND supp.supp_map_id = 'MJ' and sale_ref = @RefNo AND ref_typ = 'A'; ";
                            string query1 = @"SELECT 'N' as_cncl_msg FROM rps_room_anc_lnk tmp
                               INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = tmp.ref_num AND taxi.oth_srl_num = 1
                               INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND 
                               sale.oth_srl_num = taxi.oth_srl_num INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                               INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                               WHERE((taxi.trgt_job_status IN('accepted', 'arriving', 'in_progress', 'completed', 'driver_redispatched') 
                               OR ISNULL(taxi.trgt_job_status, '') = '')) AND supp.supp_map_id = 'UB'  and sale_ref = @RefNo AND ref_typ = 'A'
                               SELECT 'N' as_cncl_msg FROM rps_room_anc_lnk tmp 
                               INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = tmp.ref_num AND taxi.oth_srl_num = 1
                               INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND sale.oth_srl_num = taxi.oth_srl_num
                               INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id 
                               INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                               WHERE((taxi.trgt_job_status IN('arrived', 'on route', 'completed') OR ISNULL(taxi.trgt_job_status,'') = ''))
                               AND supp.supp_map_id = 'MJ' and sale_ref = @RefNo AND ref_typ = 'A'; ";


                            DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters1);
                            if (ds1.Tables[0].Rows.Count > 0)
                            {
                                as_cncl_msg = ds1.Tables[0].Rows[0]["as_cncl_msg"].ToString();
                            }
                            if (ds1.Tables[1].Rows.Count > 0)
                            {
                                as_cncl_msg = ds1.Tables[1].Rows[0]["as_cncl_msg"].ToString();
                            }
                            if (as_cncl_msg == "N" && error == "")
                            {
                                error = WKG.General.Common.Messages.CannotBeCancelled;
                            }

                        }
                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.LondonTheatreDirect)
                    {
                        /*To check whether the booking can be cancelled*/
                        var dbParamters1 = new DBParameters();
                        dbParamters1.Add("@RefNo", $"{input.RefNo}");
                        //string query1 = $"select bkng_ref,ltd_evnt_dt,ltd_evnt_tm from rps_room_anc_lnk tmp INNER JOIN  rps_oth_srv_sales_ltd_dtls ltd" +
                        //    $" ON ltd.Oth_srv_rqst_num = tmp.ref_num AND ltd.oth_srl_num = 1  where bkng_ref<> ''" +
                        //    $" and sale_ref = @RefNo AND ref_typ = 'A'  and CAST(ltd_evnt_dt+' '+ltd_evnt_tm as datetime)>Getdate(); ";
                        string query1 = @"select bkng_ref,ltd_evnt_dt,ltd_evnt_tm from rps_room_anc_lnk tmp INNER JOIN  rps_oth_srv_sales_ltd_dtls ltd
                              ON ltd.Oth_srv_rqst_num = tmp.ref_num AND ltd.oth_srl_num = 1  where bkng_ref<> ''
                              and sale_ref = @RefNo AND ref_typ = 'A'  and CAST(ltd_evnt_dt+' '+ltd_evnt_tm as datetime)>Getdate(); ";

                        DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters1);
                        error = WKG.General.Common.Messages.CannotBeCancelled;
                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.TUI)
                    {
                        /*To check whether the booking can be cancelled*/
                        var dbParamters1 = new DBParameters();
                        dbParamters1.Add("@RefNo", $"{input.RefNo}");
                        //string query1 = $"select rsrv_bskt_id  from rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_tui_dtls tui" +
                        //    $" ON tui.Oth_srv_rqst_num = tmp.ref_num AND tui.oth_srl_num = 1" +
                        //    $" INNER JOIN rps_oth_srv_sales_tui_tckt_dtls tckt ON tui.Oth_srv_rqst_num=tckt.Oth_srv_rqst_num and tckt.tckt_srl=1" +
                        //    $"  where ISNULL(tckt_url,'')<>''" +
                        //    $" and sale_ref = @RefNo" +
                        //    $" AND ref_typ = 'A' and CAST(tour_dt+' ' + tour_tm as datetime)> GETDATE(); ";
                        string query1 = @"select rsrv_bskt_id  from rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_tui_dtls tui
                            ON tui.Oth_srv_rqst_num = tmp.ref_num AND tui.oth_srl_num = 1
                            INNER JOIN rps_oth_srv_sales_tui_tckt_dtls tckt ON tui.Oth_srv_rqst_num=tckt.Oth_srv_rqst_num and tckt.tckt_srl=1
                             where ISNULL(tckt_url,'')<>''
                            and sale_ref = @RefNo
                            AND ref_typ = 'A' and CAST(tour_dt+' ' + tour_tm as datetime)> GETDATE(); ";

                        DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters1);
                        if (ds1.Tables[0].Rows.Count == 0)
                        {
                            error = WKG.General.Common.Messages.CannotBeCancelled;
                        }
                    }
                    else if (SupplierMapId.ventrataTours.Contains(supp_map_id))
                    {
                        /*To check whether the booking can be cancelled*/
                        var dbParamters1 = new DBParameters();
                        dbParamters1.Add("@RefNo", $"{input.RefNo}");
                        dbParamters1.Add("@vntrtsupp_map_id", supp_map_id);
                        //string query1 = $"select bskt_aval_id from rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_bg_dtls BG" +
                        //    $" ON BG.Oth_srv_rqst_num = tmp.ref_num AND BG.oth_srl_num = 1 where bskt_sts = 'confirmed'  and sale_ref = @RefNo    " +
                        //    $" AND ref_typ = 'A'  and CAST(SUBSTRING(bskt_aval_id,0,11) as datetime)> getdate(); ";
                        string query1 = @"select bskt_aval_id from rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_bg_dtls BG
                           ON BG.Oth_srv_rqst_num = tmp.ref_num AND BG.oth_srl_num = 1 where bskt_sts = 'confirmed'  and sale_ref = @RefNo    
                           AND ref_typ = 'A' and CAST(SUBSTRING(bskt_aval_id,0,11) as datetime)> getdate() AND BG.supp_map_id = @vntrtsupp_map_id AND BG.onln_cncl_ind = 1;";

                        DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters1);
                        if (ds1.Tables[0].Rows.Count == 0)
                        {
                            error = WKG.General.Common.Messages.CannotBeCancelled;
                        }
                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.LondonPass)
                    {
                        /*To check whether the booking can be cancelled*/
                        var dbParamters1 = new DBParameters();
                        dbParamters1.Add("@RefNo", $"{input.RefNo}");
                        //string query1 = $"select BG.Oth_srv_rqst_num from rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_lp_dtls BG" +
                        //    $" ON BG.Oth_srv_rqst_num = tmp.ref_num AND BG.oth_srl_num = 1 where sale_ref = @RefNo    " +
                        //    $" AND ref_typ = 'A' ";
                        string query1 = @"select BG.Oth_srv_rqst_num from rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_lp_dtls BG
                            ON BG.Oth_srv_rqst_num = tmp.ref_num AND BG.oth_srl_num = 1 where sale_ref = @RefNo    
                            AND ref_typ = 'A' ";

                        DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters1);
                        if (ds1.Tables[0].Rows.Count == 0)
                        {
                            error = WKG.General.Common.Messages.CannotBeCancelled;
                        }
                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.Distribusion)
                    {
                        /*To check whether the booking can be cancelled*/
                        var dbParamters1 = new DBParameters();
                        dbParamters1.Add("@RefNo", $"{input.RefNo}");
                        string query1 = @"select BG.Oth_srv_rqst_num FROM rps_room_anc_lnk tmp INNER JOIN rps_oth_srv_sales_db_dtls BG
                            ON BG.Oth_srv_rqst_num = tmp.ref_num AND BG.oth_srl_num = 1 where sale_ref = @RefNo    
                            AND ref_typ = 'A' ";
                        DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(query1, dbParamters1);
                        if (ds1.Tables[0].Rows.Count == 0)
                        {
                            error = WKG.General.Common.Messages.CannotBeCancelled;
                        }
                    }
                    FindBookingOutput findBookingOutput = new FindBookingOutput();
                    //if (error == "")
                    //{
                    string dquery = "";
                    var dbParamters2 = new DBParameters();
                    dbParamters2.Add("@RefNo", $"{input.RefNo}");
                    dbParamters2.Add("@lang_cd", $"{input.lang_cd}");
                    if (supp_map_id == WKG.General.Common.SupplierMapId.Majenta)
                    {
                        /*Getting Sales details related to Majenta supplier*/
                        //dquery = "SELECT ISNULL(sale.Gst_fname, '') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num,sale.oth_srl_num," +
                        //    " srv.supp_cd,ISNULL(supp.supp_map_id, '')[SuppMapId],  " +
                        //    " CASE WHEN trf.jrny_typ IN ('SO','S') AND taxi.vhcl_id = '64' THEN 'Hotel-eShuttle' " +
                        //    " WHEN trf.jrny_typ IN ('SO','S') AND taxi.vhcl_id <> '64'THEN 'Private Ride'" +
                        //    " WHEN trf.jrny_typ IN ('SI') AND taxi.vhcl_id = '64' THEN 'Hotel-eShuttle' " +
                        //    " WHEN trf.jrny_typ IN ('SI') AND taxi.vhcl_id <> '64' THEN 'Private Ride'" +
                        //    " WHEN trf.jrny_typ IN ('O') THEN 'Car Transfer Single Journey'" +
                        //    " WHEN trf.jrny_typ IN ('RO') THEN 'Car Transfer Return Outbound' " +
                        //    " WHEN trf.jrny_typ IN ('RI') THEN 'Car Transfer Return Inbound' " +
                        //    " WHEN taxi.prvdr_id = 'UBER' THEN ISNULL(vchl.vchl_nam, taxi.vhcl_id)" +
                        //    " ELSE srv.anc_desc END AS 'prod_nam',taxi.vhcl_id prod_id,taxi.pick_up_dt tour_dt,taxi.pick_up_tm tour_tm," +
                        //    " (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp" +
                        //    " WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num AND stop_no = 1)[pick_up_addr]," +
                        //    " (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp " +
                        //    " WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num ORDER BY stop_no DESC)[drop_addr]," +
                        //    " sale.sale_Amount[sale_Amount],ISNULL(sale.bkng_fee, 0)[bkng_fee],sale.sale_Amount[tot_paid]," +
                        //    " sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,sale.Ancillary_id,ISNULL(taxi.prvdr_id,'')prvdr_id,trf.jrny_typ," +
                        //    " CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' " +
                        //    " FROM rps_oth_srv_sales_dtls sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 " +
                        //    " INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND taxi.oth_srl_num = sale.oth_srl_num" +
                        //    " INNER JOIN rps_supp_vchl_dtls vchl ON vchl.vchl_id = taxi.vhcl_id AND vchl.supp_cd IN" +
                        //    " (SELECT maj_supp_cd FROM rps_cntrl_param_mast UNION SELECT uber_supp_cd FROM rps_cntrl_param_mast) " +
                        //    " INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                        //    " LEFT OUTER JOIN wkg_trnsfr_prod_dtls trf on trf.prod_id=sale.Ancillary_id  " +
                        //    " INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                        //    " LEFT JOIN rps_pay_dtls pay ON pay.sale_ref = tmp.sale_ref" +
                        //    " where tmp.sale_ref=@RefNo AND ref_typ='A' " +

                        //    " AND trf.jrny_typ IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT TOP 1 CASE" +
                        //    " WHEN sale.Ancillary_id =(SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'U') THEN 'U'" +
                        //    " WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'SI') THEN 'SO,SI'" +
                        //    " WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'RO') THEN 'RO,RI'" +
                        //    " WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'RI') THEN 'RO,RI'" +
                        //    " WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'O') THEN 'O' " +
                        //    " WHEN sale.Ancillary_id<>(SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'SI') THEN 'S'" +
                        //    " END AS typ" +
                        //    " FROM rps_room_anc_lnk lnk" +
                        //    " INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = lnk.ref_num" +
                        //    " WHERE sale_ref =@RefNo ORDER BY Ancillary_id DESC),','));" +

                        //    " SELECT * FROM rps_oth_srv_sales_taxi_stop_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1  where sale_ref=@RefNo AND ref_typ='A';" +
                        //    "SELECT ub_cncl_plcy, ub_cncl_rfnd, mj_cncl_plcy, mj_cncl_rfnd FROM wkg_cntrl_param_mast;";
                        dquery = @"SELECT ISNULL(sale.Gst_fname, '') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num,sale.oth_srl_num,
                           srv.supp_cd,ISNULL(supp.supp_map_id, '')[SuppMapId],  
                           CASE WHEN trf.jrny_typ IN ('SO','S') AND taxi.vhcl_id = '64' THEN 'Hotel-eShuttle' 
                           WHEN trf.jrny_typ IN ('SO','S') AND taxi.vhcl_id <> '64'THEN 'Private Ride'
                           WHEN trf.jrny_typ IN ('SI') AND taxi.vhcl_id = '64' THEN 'Hotel-eShuttle' 
                           WHEN trf.jrny_typ IN ('SI') AND taxi.vhcl_id <> '64' THEN 'Private Ride'
                           WHEN trf.jrny_typ IN ('O') THEN 'Car Transfer Single Journey'
                           WHEN trf.jrny_typ IN ('RO') THEN 'Car Transfer Return Outbound' 
                           WHEN trf.jrny_typ IN ('RI') THEN 'Car Transfer Return Inbound' 
                           WHEN taxi.prvdr_id = 'UBER' THEN ISNULL(vchl.vchl_nam, taxi.vhcl_id)
                           ELSE srv.anc_desc END AS 'prod_nam',taxi.vhcl_id prod_id,taxi.pick_up_dt tour_dt,taxi.pick_up_tm tour_tm,
                           (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp
                           WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num AND stop_no = 1)[pick_up_addr],
                           (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp 
                           WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num ORDER BY stop_no DESC)[drop_addr],
                           sale.sale_Amount[sale_Amount],ISNULL(sale.bkng_fee, 0)[bkng_fee],sale.sale_Amount[tot_paid],
                           sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,sale.Ancillary_id,ISNULL(taxi.prvdr_id,'')prvdr_id,trf.jrny_typ,
                           CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' 
                           FROM rps_oth_srv_sales_dtls sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1 
                           INNER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND taxi.oth_srl_num = sale.oth_srl_num
                           INNER JOIN rps_supp_vchl_dtls vchl ON vchl.vchl_id = taxi.vhcl_id AND vchl.supp_cd IN
                           (SELECT maj_supp_cd FROM rps_cntrl_param_mast UNION SELECT uber_supp_cd FROM rps_cntrl_param_mast) 
                           INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                           LEFT OUTER JOIN wkg_trnsfr_prod_dtls trf on trf.prod_id=sale.Ancillary_id  
                           INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                           LEFT JOIN rps_pay_dtls pay ON pay.sale_ref = tmp.sale_ref
                           where tmp.sale_ref=@RefNo AND ref_typ='A' 
                           AND trf.jrny_typ IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT TOP 1 CASE
                           WHEN sale.Ancillary_id =(SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'U') THEN 'U'
                           WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'SI') THEN 'SO,SI'
                           WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'RO') THEN 'RO,RI'
                           WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'RI') THEN 'RO,RI'
                           WHEN sale.Ancillary_id = (SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'O') THEN 'O' 
                           WHEN sale.Ancillary_id<>(SELECT prod_id FROM wkg_trnsfr_prod_dtls WHERE jrny_typ = 'SI') THEN 'S'
                           END AS typ
                           FROM rps_room_anc_lnk lnk
                           INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num = lnk.ref_num
                           WHERE sale_ref =@RefNo ORDER BY Ancillary_id DESC),','));

                           SELECT * FROM rps_oth_srv_sales_taxi_stop_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1  where sale_ref=@RefNo AND ref_typ='A';

                           SELECT ISNULL(p.cncl_plcy,'') AS ub_cncl_plcy, ISNULL(p.cncl_rfnd,0) AS ub_cncl_rfnd,c.mj_cncl_plcy,c.mj_cncl_rfnd FROM wkg_supp_config p 
                           CROSS JOIN (SELECT ISNULL(cncl_plcy,'') AS mj_cncl_plcy, ISNULL(cncl_rfnd,0) AS mj_cncl_rfnd FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.Majenta}') c 
                           WHERE p.supp_map_id = '{SupplierMapId.Uber}';";

                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.TUI)
                    {
                        /*Getting Sales details related to TUI supplier*/
                        //dquery = "SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num ,sale.oth_srl_num ,srv.supp_cd," +
                        //    " ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.tui_prod_nam AS 'prod_nam',tui.tour_dt,tui.tour_tm," +
                        //    " sale.sale_Amount,ISNULL(sale.bkng_fee, 0)bkng_fee,sale.sale_Amount [tot_paid]," +
                        //    " sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.tui_prod_id  as prod_id," +
                        //    " CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' " +
                        //    " FROM rps_oth_srv_sales_dtls sale" +
                        //    " INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                        //    " INNER JOIN rps_oth_srv_sales_tui_dtls tui ON tui.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND " +
                        //    " tui.oth_srl_num = sale.oth_srl_num" +
                        //    " INNER JOIN wkg_tui_prod_dtl WKGP ON WKGP.tui_prod_id = tui.prod_id and WKGP.lang_cd=@lang_cd" +
                        //    " INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                        //    " INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                        //    " LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref" +
                        //    " where tmp.sale_ref = @RefNo AND ref_typ = 'A';" +
                        //    " SELECT Oth_srv_rqst_num,sum(tckt_qty)tckt_qty,diff_code FROM rps_oth_srv_sales_tui_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num" +
                        //    " where sale_ref = @RefNo AND ref_typ = 'A'  GROUP BY Oth_srv_rqst_num,diff_code;" +
                        //    " SELECT TOP 1 Oth_srv_rqst_num,CASE WHEN ISNULL(onln_cncl_plcy,'') <> '' THEN onln_cncl_plcy ELSE offln_cncl_plcy  END AS 'CancelPolicy',offln_cncl_rfnd 'CancelRefund'  FROM rps_oth_srv_sales_tui_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num" +
                        //    " where sale_ref = @RefNo AND ref_typ = 'A'; ";
                        dquery = @"SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num ,sale.oth_srl_num ,srv.supp_cd,
                           ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.tui_prod_nam AS 'prod_nam',tui.tour_dt,tui.tour_tm,
                           sale.sale_Amount,ISNULL(sale.bkng_fee, 0)bkng_fee,sale.sale_Amount [tot_paid],
                           sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.tui_prod_id  as prod_id,
                           CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' 
                           FROM rps_oth_srv_sales_dtls sale
                           INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                           INNER JOIN rps_oth_srv_sales_tui_dtls tui ON tui.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND 
                           tui.oth_srl_num = sale.oth_srl_num
                           INNER JOIN wkg_tui_prod_dtl WKGP ON WKGP.tui_prod_id = tui.prod_id and WKGP.lang_cd=@lang_cd
                           INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                           INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                           LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref
                           where tmp.sale_ref = @RefNo AND ref_typ = 'A';
                           SELECT Oth_srv_rqst_num,sum(tckt_qty)tckt_qty,diff_code FROM rps_oth_srv_sales_tui_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num
                           where sale_ref = @RefNo AND ref_typ = 'A'  GROUP BY Oth_srv_rqst_num,diff_code;
                           SELECT TOP 1 Oth_srv_rqst_num,CASE WHEN ISNULL(onln_cncl_plcy,'') <> '' THEN onln_cncl_plcy ELSE offln_cncl_plcy  END AS 'CancelPolicy',offln_cncl_rfnd 'CancelRefund'  FROM rps_oth_srv_sales_tui_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num
                           where sale_ref = @RefNo AND ref_typ = 'A'; ";

                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.LondonTheatreDirect)
                    {
                        /*Getting Sales details related to LTD supplier*/
                        //dquery = "SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num ,sale.oth_srl_num ,srv.supp_cd," +
                        //    " ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.ltd_evnt_nam AS 'prod_nam',tui.ltd_evnt_dt tour_dt,tui.ltd_evnt_tm tour_tm," +
                        //    " sale.sale_Amount,ISNULL(sale.bkng_fee, 0)bkng_fee,sale.sale_Amount [tot_paid]," +
                        //    " sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.ltd_prod_id  as prod_id" +
                        //    " ,tui.offln_cncl_plcy 'CancelPolicy',tui.offln_cncl_rfnd 'CancelRefund'," +
                        //    " CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' " +
                        //    " FROM rps_oth_srv_sales_dtls sale" +
                        //    " INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                        //    " INNER JOIN rps_oth_srv_sales_ltd_dtls tui ON tui.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND " +
                        //    " tui.oth_srl_num = sale.oth_srl_num" +
                        //    " INNER JOIN wkg_ltd_prod_dtl WKGP ON WKGP.ltd_prod_id = tui.ltd_evnt_id" +
                        //    " INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                        //    " INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                        //    " LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref" +
                        //    " where tmp.sale_ref = @RefNo AND ref_typ = 'A';" +
                        //    " SELECT Oth_srv_rqst_num,Count(*)tckt_qty FROM rps_oth_srv_sales_ltd_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num" +
                        //    " where sale_ref = @RefNo AND ref_typ = 'A'  GROUP BY Oth_srv_rqst_num; ";
                        dquery = @"SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num ,sale.oth_srl_num ,srv.supp_cd,
                         ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.ltd_evnt_nam AS 'prod_nam',tui.ltd_evnt_dt tour_dt,tui.ltd_evnt_tm tour_tm,
                         sale.sale_Amount,ISNULL(sale.bkng_fee, 0)bkng_fee,sale.sale_Amount [tot_paid],
                         sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.ltd_prod_id  as prod_id
                         ,tui.offln_cncl_plcy 'CancelPolicy',tui.offln_cncl_rfnd 'CancelRefund',
                         CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' 
                         FROM rps_oth_srv_sales_dtls sale
                         INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                         INNER JOIN rps_oth_srv_sales_ltd_dtls tui ON tui.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND 
                         tui.oth_srl_num = sale.oth_srl_num
                         INNER JOIN wkg_ltd_prod_dtl WKGP ON WKGP.ltd_prod_id = tui.ltd_evnt_id
                         INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                         INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                         LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref
                         where tmp.sale_ref = @RefNo AND ref_typ = 'A';
                         SELECT Oth_srv_rqst_num,Count(*)tckt_qty FROM rps_oth_srv_sales_ltd_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num
                         where sale_ref = @RefNo AND ref_typ = 'A'  GROUP BY Oth_srv_rqst_num; ";
                    }
                    else if (SupplierMapId.ventrataTours.Contains(supp_map_id))
                    {
                        /*Getting Sales details related to Bigbus supplier*/
                        //dquery = "SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email'," +
                        //    " sale.Oth_srv_rqst_num,sale.oth_srl_num,srv.supp_cd," +
                        //    " ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.bg_prod_nam AS 'prod_nam',substring(bg.bskt_aval_id, 0, 11)tour_dt,''tour_tm," +
                        //    " bg.bskt_aval_id,sale.sale_Amount,ISNULL(sale.bkng_fee, 0)[bkng_fee],sale.sale_Amount[tot_paid]," +
                        //    " sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.bg_prod_id as prod_id" +
                        //    " ,CASE WHEN ISNULL(bg.onln_cncl_plcy,'') <> '' THEN bg.onln_cncl_plcy ELSE bg.offln_cncl_plcy  END AS 'CancelPolicy',bg.offln_cncl_rfnd 'CancelRefund'," +
                        //    " CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' " +
                        //    " FROM rps_oth_srv_sales_dtls sale" +
                        //    " INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                        //    " INNER JOIN rps_oth_srv_sales_bg_dtls bg ON bg.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND bg.oth_srl_num = sale.oth_srl_num" +
                        //    " INNER JOIN wkg_bg_prod_dtl WKGP ON WKGP.bg_prod_id = bg.prod_id   and WKGP.lang_cd=@lang_cd" +
                        //    " INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                        //    " INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                        //    " LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref" +
                        //    " where tmp.sale_ref = @RefNo AND ref_typ = 'A';" +
                        //    " SELECT Oth_srv_rqst_num,Count(*)tckt_qty,diff_cd as diff_code FROM rps_oth_srv_sales_bg_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num" +
                        //    " where sale_ref = @RefNo AND ref_typ = 'A'  GROUP BY Oth_srv_rqst_num,diff_cd;";
                        dbParamters2.Add("@supp_map_id", supp_map_id);
                        dquery = @"SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',
                                   sale.Oth_srv_rqst_num,sale.oth_srl_num,srv.supp_cd,
                                   ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.vntrt_prod_nam AS 'prod_nam',substring(bg.bskt_aval_id, 0, 11)tour_dt,''tour_tm,
                                   bg.bskt_aval_id,sale.sale_Amount,ISNULL(sale.bkng_fee, 0)[bkng_fee],sale.sale_Amount[tot_paid],
                                   sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.vntrt_prod_id as prod_id
                                   ,CASE WHEN ISNULL(bg.onln_cncl_plcy,'') <> '' THEN bg.onln_cncl_plcy ELSE bg.offln_cncl_plcy  END AS 'CancelPolicy',bg.offln_cncl_rfnd 'CancelRefund',
                                   CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' 
                                   FROM rps_oth_srv_sales_dtls sale
                                   INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                   INNER JOIN rps_oth_srv_sales_bg_dtls bg ON bg.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND bg.oth_srl_num = sale.oth_srl_num
                                   INNER JOIN wkg_vntrt_prod_dtl WKGP ON WKGP.vntrt_prod_id = bg.prod_id and WKGP.supp_map_id = @supp_map_id
                                   INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                                   INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                                   LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref
                                   where tmp.sale_ref = @RefNo AND ref_typ = 'A';
                                   SELECT Oth_srv_rqst_num,Count(*)tckt_qty,diff_cd as diff_code FROM rps_oth_srv_sales_bg_tckt_dtls  sale INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num
                                   where sale_ref = @RefNo AND ref_typ = 'A'  GROUP BY Oth_srv_rqst_num,diff_cd";

                    }

                    else if (supp_map_id == WKG.General.Common.SupplierMapId.LondonPass)
                    {
                        /*Getting Sales details related to LondonPass supplier*/
                        //dquery = "SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email'," +
                        //    " sale.Oth_srv_rqst_num,sale.oth_srl_num,srv.supp_cd," +
                        //    " ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.lp_prod_nam AS 'prod_nam'," +
                        //    " sale.sale_Amount,ISNULL(sale.bkng_fee, 0)[bkng_fee],sale.sale_Amount[tot_paid]," +
                        //    " sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.lp_prod_id as prod_id" +
                        //    " ,bg.offln_cncl_plcy 'CancelPolicy',bg.offln_cncl_rfnd 'CancelRefund',lp_prod_typ," +
                        //    " CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' " +
                        //    " FROM rps_oth_srv_sales_dtls sale" +
                        //    " INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1" +
                        //    " INNER JOIN rps_oth_srv_sales_lp_dtls bg ON bg.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND bg.oth_srl_num = sale.oth_srl_num" +
                        //    " INNER JOIN wkg_lp_prod_dtl WKGP ON WKGP.lp_prod_id = bg.prod_id " +
                        //    " INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                        //    " INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd" +
                        //    " LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref" +
                        //    " where tmp.sale_ref = @RefNo AND ref_typ = 'A';" +
                        //    " SELECT diffrt_desc,prod_qty FROM rps_oth_srv_diffrt_dtls D INNER JOIN rps_diffrt_mast M on D.diffrt_cd=M.diffrt_cd" +
                        //    " INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = D.Oth_srv_rqst_num" +
                        //    " where sale_ref = @RefNo AND ref_typ = 'A'  ;" +
                        //    " SELECT lp_prod_nam,lp_prod_typ FROM wkg_lp_prod_info WHERE lang_cd='" + input.lang_cd + "'";
                        dquery = @"SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',
                          sale.Oth_srv_rqst_num,sale.oth_srl_num,srv.supp_cd,
                          ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.lp_prod_nam AS 'prod_nam',
                          sale.sale_Amount,ISNULL(sale.bkng_fee, 0)[bkng_fee],sale.sale_Amount[tot_paid],
                          sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.lp_prod_id as prod_id
                          ,bg.offln_cncl_plcy 'CancelPolicy',bg.offln_cncl_rfnd 'CancelRefund',lp_prod_typ,
                          CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status' 
                          FROM rps_oth_srv_sales_dtls sale
                          INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                          INNER JOIN rps_oth_srv_sales_lp_dtls bg ON bg.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND bg.oth_srl_num = sale.oth_srl_num
                          INNER JOIN wkg_lp_prod_dtl WKGP ON WKGP.lp_prod_id = bg.prod_id 
                          INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                          INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                          LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref
                          where tmp.sale_ref = @RefNo AND ref_typ = 'A';
                          SELECT diffrt_desc,prod_qty FROM rps_oth_srv_diffrt_dtls D INNER JOIN rps_diffrt_mast M on D.diffrt_cd=M.diffrt_cd
                          INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = D.Oth_srv_rqst_num
                          where sale_ref = @RefNo AND ref_typ = 'A'  ;
                          SELECT lp_prod_nam,lp_prod_typ FROM wkg_lp_prod_info WHERE lang_cd=@lang_cd";

                    }
                    else if (supp_map_id == WKG.General.Common.SupplierMapId.Distribusion)
                    {
                        /*Getting Sales details related to Distribusion supplier*/

                        //FindBookings
                        //CancelCart

                        //round trip
                        //outbound ,date & time
                        //from and to station
                        //fare class name
                        //total number passengers
                        //total amount
                        //promotion

                        dquery = @"SELECT ISNULL(sale.Gst_fname,'') 'frst_nam',ISNULL(sale.Gst_lname,'') 'lst_nam',ISNULL(sale.Gst_email, '') 'email',sale.Oth_srv_rqst_num ,
                                   sale.oth_srl_num ,srv.supp_cd,
                                   ISNULL(supp.supp_map_id,'') [SuppMapId],WKGP.crrg_nam AS 'prod_nam','' tour_dt,'' tour_tm,
                                   sale.sale_Amount,ISNULL(sale.bkng_fee, 0)bkng_fee,sale.sale_Amount [tot_paid],
                                   sale.sale_Amount[rfnd_amt],(SELECT help_email FROM rps_api_bkr_ubr_param_mast) help_email,WKGP.crrg_id as prod_id,
                                   CASE WHEN pay.sale_ref is null then 'No payment exists' else sale.Status END 'status',
                                   sale.sale_Amount,bkng_fee,(tot_Amount-sale_Amount) AS discnt_amt,discnt_cd,(SELECT COUNT(*) FROM rps_oth_srv_sales_db_sgmnt_dtls 
                                   WHERE Oth_srv_rqst_num = sale.Oth_srv_rqst_num) as sgmnt_cnt,db.fare_nam,db.bkng_psngr_pax,ISNULL(db.dprt_dttm,'') AS dprt_dttm,
                                   ISNULL(db.arvl_dttm,'') AS arvl_dttm,ISNULL(db.rtrn_dprt_dttm,'') AS rtrn_dprt_dttm,
                                   ISNULL(db.rtrn_arvl_dttm,'') AS rtrn_arvl_dttm,stn1.stn_nam AS dprt_stn,stn2.stn_nam AS arvl_stn
                                   FROM rps_oth_srv_sales_dtls sale
                                   INNER JOIN rps_room_anc_lnk tmp ON tmp.ref_num = sale.Oth_srv_rqst_num AND sale.oth_srl_num = 1
                                   INNER JOIN rps_oth_srv_sales_db_dtls db ON db.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND 
                                   db.oth_srl_num = sale.oth_srl_num
                                   INNER JOIN wkg_dstrbsn_carriage_dtls WKGP ON WKGP.crrg_id = db.crrg_id and WKGP.lang_cd=@lang_cd
                                   INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                                   INNER JOIN rps_supp_mast supp ON supp.supp_cd = srv.supp_cd
                                   LEFT JOIN rps_pay_dtls pay ON pay.sale_ref=tmp.sale_ref
                                   INNER JOIN wkg_dstrbsn_loc_stn_dtls stn1 ON db.dprt_stn = stn1.stn_cd
                                   INNER JOIN wkg_dstrbsn_loc_stn_dtls stn2 ON db.arvl_stn = stn2.stn_cd
                                   where tmp.sale_ref = @RefNo AND ref_typ = 'A';";

                    }
                    if (dquery != "")
                    {
                        DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(dquery, dbParamters2);
                        if (ds1.Tables.Count > 0)
                        {
                            if (ds1.Tables[0].Rows.Count > 0)
                            {
                                decimal Amount = 0;
                                decimal bkng_fee = 0;
                                List<FindBookingCartDtls> bookingCartDtls = new List<FindBookingCartDtls>();
                                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                                {
                                    FBTransferDtls fBTransferDtls = new FBTransferDtls();
                                    Amount = Amount + Convert.ToDecimal(ds1.Tables[0].Rows[i]["tot_paid"]);
                                    findBookingOutput.GstFname = ds1.Tables[0].Rows[i]["frst_nam"].ToString();
                                    findBookingOutput.GstLname = ds1.Tables[0].Rows[i]["lst_nam"].ToString();
                                    findBookingOutput.GstEmail = ds1.Tables[0].Rows[i]["email"].ToString();
                                    findBookingOutput.Status = ds1.Tables[0].Rows[i]["Status"].ToString();
                                    List<TicketDtls> ticketDtls1 = new List<TicketDtls>();
                                    List<Stops> Stopslst = new List<Stops>();
                                    int tckt = 0;
                                    FindBookingCartDtls findBookingCartDtls = new FindBookingCartDtls();
                                    findBookingCartDtls.SuppMapId = ds1.Tables[0].Rows[i]["SuppMapId"].ToString();
                                    findBookingCartDtls.OthSrvRqstNo = ds1.Tables[0].Rows[i]["Oth_srv_rqst_num"].ToString();
                                    findBookingCartDtls.OthSrlNo = ds1.Tables[0].Rows[i]["oth_srl_num"].ToString();
                                    findBookingCartDtls.WkgId = ds1.Tables[0].Rows[i]["oth_srl_num"].ToString();
                                    findBookingCartDtls.WkgName = ds1.Tables[0].Rows[i]["oth_srl_num"].ToString();
                                    findBookingCartDtls.Amount = ds1.Tables[0].Rows[i]["sale_Amount"].ToString();
                                    findBookingCartDtls.BkngFee = ds1.Tables[0].Rows[i]["bkng_fee"].ToString();
                                    bkng_fee = bkng_fee + Convert.ToDecimal(ds1.Tables[0].Rows[i]["bkng_fee"]);
                                    FBTourDtls fBTourDtls = new FBTourDtls();
                                    FBTourPassDtls tourPassDtls = new FBTourPassDtls();
                                    FBTheatreDtls thdtls = new FBTheatreDtls();
                                    if (supp_map_id == WKG.General.Common.SupplierMapId.TUI || SupplierMapId.ventrataTours.Contains(supp_map_id))
                                    {
                                        fBTourDtls.ProductId = ds1.Tables[0].Rows[i]["prod_id"].ToString();
                                        fBTourDtls.ProductName = ds1.Tables[0].Rows[i]["prod_nam"].ToString();
                                        fBTourDtls.PickUpDt = ds1.Tables[0].Rows[i]["tour_dt"].ToString();
                                        fBTourDtls.PickUpTm = ds1.Tables[0].Rows[i]["tour_tm"].ToString();
                                        if (SupplierMapId.ventrataTours.Contains(supp_map_id))
                                        {
                                            fBTourDtls.CancelPolicy = ds1.Tables[0].Rows[i]["CancelPolicy"].ToString();
                                            fBTourDtls.CancelRefund = ds1.Tables[0].Rows[i]["CancelRefund"].ToString();
                                        }
                                        for (int j = 0; j < ds1.Tables[1].Rows.Count; j++)
                                        {
                                            if (ds1.Tables[1].Rows[j]["Oth_srv_rqst_num"].ToString() == ds1.Tables[0].Rows[i]["Oth_srv_rqst_num"].ToString())
                                            {
                                                tckt = tckt + Convert.ToInt16(ds1.Tables[1].Rows[j]["tckt_qty"]);
                                            }
                                            TicketDtls ticketDtls = new TicketDtls();
                                            ticketDtls.DiffName = ds1.Tables[1].Rows[j]["diff_code"].ToString();
                                            ticketDtls.Quantity = ds1.Tables[1].Rows[j]["tckt_qty"].ToString();
                                            ticketDtls1.Add(ticketDtls);

                                        }

                                        if (supp_map_id == WKG.General.Common.SupplierMapId.TUI)
                                        {
                                            foreach (DataRow dr in ds1.Tables[2].Rows)
                                            {
                                                fBTourDtls.CancelPolicy = dr["CancelPolicy"].ToString();
                                                fBTourDtls.CancelRefund = dr["CancelRefund"].ToString();
                                            }
                                        }
                                        fBTourDtls.TicketDtls = ticketDtls1;
                                        fBTourDtls.TotalTickets = tckt.ToString();
                                        findBookingCartDtls.TourDtls = fBTourDtls;

                                    }
                                    else if (supp_map_id == WKG.General.Common.SupplierMapId.LondonTheatreDirect)
                                    {
                                        thdtls.ProductId = ds1.Tables[0].Rows[i]["prod_id"].ToString();
                                        thdtls.ProductName = ds1.Tables[0].Rows[i]["prod_nam"].ToString();
                                        thdtls.PickUpDt = ds1.Tables[0].Rows[i]["tour_dt"].ToString();
                                        thdtls.PickUpTm = ds1.Tables[0].Rows[i]["tour_tm"].ToString();
                                        fBTourDtls.CancelPolicy = ds1.Tables[0].Rows[i]["CancelPolicy"].ToString();
                                        fBTourDtls.CancelRefund = ds1.Tables[0].Rows[i]["CancelRefund"].ToString();
                                        for (int j = 0; j < ds1.Tables[1].Rows.Count; j++)
                                        {
                                            if (ds1.Tables[1].Rows[j]["Oth_srv_rqst_num"].ToString() == ds1.Tables[0].Rows[i]["Oth_srv_rqst_num"].ToString())
                                            {
                                                tckt = tckt + Convert.ToInt16(ds1.Tables[1].Rows[j]["tckt_qty"]);
                                            }

                                        }
                                        thdtls.CancelPolicy = ds1.Tables[0].Rows[i]["CancelPolicy"].ToString();
                                        thdtls.CancelRefund = ds1.Tables[0].Rows[i]["CancelRefund"].ToString();
                                        thdtls.TotalTickets = tckt.ToString();
                                        findBookingCartDtls.TheatreDtls = thdtls;

                                    }
                                    else if (supp_map_id == WKG.General.Common.SupplierMapId.LondonPass)
                                    {
                                        int ttltkts = 0;
                                        tourPassDtls.ProductId = ds1.Tables[0].Rows[i]["prod_id"].ToString();
                                        tourPassDtls.ProductName = ds1.Tables[0].Rows[i]["prod_nam"].ToString();
                                        fBTourDtls.CancelPolicy = ds1.Tables[0].Rows[i]["CancelPolicy"].ToString();
                                        fBTourDtls.CancelRefund = ds1.Tables[0].Rows[i]["CancelRefund"].ToString();
                                        if (ds1.Tables[2].Rows.Count > 0)
                                        {
                                            foreach (DataRow dr in ds1.Tables[2].Rows)
                                            {
                                                if (ds1.Tables[0].Rows[i]["lp_prod_typ"].ToString().ToUpper() == dr["lp_prod_typ"].ToString().ToUpper())
                                                {
                                                    tourPassDtls.ProductType = dr["lp_prod_nam"].ToString();
                                                }
                                            }
                                        }
                                        List<FBDiffDtls> fBDiffDtls = new List<FBDiffDtls>();
                                        for (int r = 0; r < ds1.Tables[1].Rows.Count; r++)
                                        {
                                            ttltkts = ttltkts + Convert.ToInt16(ds1.Tables[1].Rows[r]["prod_qty"].ToString());
                                            FBDiffDtls fBDiffDtls1 = new FBDiffDtls();
                                            fBDiffDtls1.DiffName = ds1.Tables[1].Rows[r]["diffrt_desc"].ToString();
                                            fBDiffDtls1.Quantity = ds1.Tables[1].Rows[r]["prod_qty"].ToString();
                                            fBDiffDtls.Add(fBDiffDtls1);
                                        }
                                        tourPassDtls.CancelPolicy = ds1.Tables[0].Rows[i]["CancelPolicy"].ToString();
                                        tourPassDtls.CancelRefund = ds1.Tables[0].Rows[i]["CancelRefund"].ToString();
                                        tourPassDtls.TotalTickets = ttltkts.ToString();
                                        tourPassDtls.DiffDtls = fBDiffDtls;
                                        findBookingCartDtls.TourPassDtls = tourPassDtls;
                                    }
                                    else if(supp_map_id == SupplierMapId.Distribusion)
                                    {
                                        string returnDprtDttm = ds1.Tables[0].Rows[i].Field<string>("rtrn_dprt_dttm");
                                        string returnArvlDttm = ds1.Tables[0].Rows[i].Field<string>("rtrn_arvl_dttm");
                                        string onwardDprtDttm = ds1.Tables[0].Rows[i].Field<string>("dprt_dttm");
                                        string onwardArvlDttm = ds1.Tables[0].Rows[i].Field<string>("arvl_dttm");
                                        string productName = ds1.Tables[0].Rows[i].Field<string>("prod_nam");
                                        string totalAmt = $"{ds1.Tables[0].Rows[i].Field<decimal>("tot_paid")}";
                                        string bookingFee = $"{ds1.Tables[0].Rows[i].Field<decimal>("bkng_fee")}";
                                        string fareName = ds1.Tables[0].Rows[i].Field<string>("fare_nam");
                                        short passengerCount = ds1.Tables[0].Rows[i].Field<short>("bkng_psngr_pax");
                                        int segmentCount = ds1.Tables[0].Rows[i].Field<int>("sgmnt_cnt");
                                        string dprtStn = ds1.Tables[0].Rows[i].Field<string>("dprt_stn");
                                        string arclStn = ds1.Tables[0].Rows[i].Field<string>("arvl_stn");
                                        string productId = ds1.Tables[0].Rows[i].Field<string>("prod_id");
                                        string promoCode = ds1.Tables[0].Rows[i].Field<string>("discnt_cd");
                                        string discount = $"{ds1.Tables[0].Rows[i].Field<decimal>("discnt_amt")}";
                                        findBookingCartDtls.PromoCode = promoCode;
                                        findBookingCartDtls.DiscountAmt = discount;
                                        if (!string.IsNullOrEmpty(returnDprtDttm) && !string.IsNullOrEmpty(returnArvlDttm))
                                        {
                                            findBookingCartDtls.DistribusionDtls = new FBDBDtls
                                            {
                                                ProductName = productName,
                                                ProductId = productId,
                                                IsRoundTrip = ds1.Tables[0].Rows.Count > 1,
                                                FareName = fareName,
                                                PsngrCnt = passengerCount,
                                                ReturnDprtDttm = returnDprtDttm,
                                                ReturnArvlDttm = returnArvlDttm,
                                                Returnsgmnts = segmentCount,
                                                ReturnDprtStn = dprtStn,
                                                ReturnArvlStn = arclStn,
                                            };
                                        }
                                        else
                                        {
                                            findBookingCartDtls.DistribusionDtls = new FBDBDtls
                                            {
                                                ProductName = productName,
                                                ProductId = productId,
                                                IsRoundTrip = ds1.Tables[0].Rows.Count > 1,
                                                FareName = fareName,
                                                PsngrCnt = passengerCount,
                                                OnwardDprtDttm = onwardDprtDttm,
                                                OnwardArvlDttm = onwardArvlDttm,
                                                Onwardsgmnts = segmentCount,
                                                OnwardDprtStn = dprtStn,
                                                OnwardArvlStn = arclStn,
                                            };
                                        }
                                    }
                                    else
                                    {
                                        fBTransferDtls.VhclId = ds1.Tables[0].Rows[i]["prod_id"].ToString();
                                        fBTransferDtls.VhclName = ds1.Tables[0].Rows[i]["prod_nam"].ToString();
                                        fBTransferDtls.PickUpDt = ds1.Tables[0].Rows[i]["tour_dt"].ToString();
                                        fBTransferDtls.PickUpTm = ds1.Tables[0].Rows[i]["tour_tm"].ToString();
                                        fBTransferDtls.PrvdrId = ds1.Tables[0].Rows[i]["prvdr_id"].ToString();
                                        for (int j = 0; j < ds1.Tables[1].Rows.Count; j++)
                                        {
                                            if (ds1.Tables[1].Rows[j]["Oth_srv_rqst_num"].ToString() == ds1.Tables[0].Rows[i]["Oth_srv_rqst_num"].ToString())
                                            {
                                                Stops stops = new Stops();
                                                stops.StopNo = ds1.Tables[1].Rows[j]["stop_no"].ToString();
                                                stops.StopAddr = ds1.Tables[1].Rows[j]["stop_Addr"].ToString();
                                                stops.StopLat = ds1.Tables[1].Rows[j]["stop_lat"].ToString();
                                                stops.StopLong = ds1.Tables[1].Rows[j]["stop_long"].ToString();
                                                stops.StopPost = ds1.Tables[1].Rows[j]["stop_post"].ToString();
                                                stops.FlightNo = ds1.Tables[1].Rows[j]["flight_no"].ToString();
                                                Stopslst.Add(stops);
                                            }
                                        }
                                        fBTransferDtls.JourneyTyp = ds1.Tables[0].Rows[i]["jrny_typ"].ToString();
                                        //for (int j = 0; j < ds1.Tables[2].Rows.Count; j++)
                                        //{
                                        //}
                                        UberDtls uberDtls = new UberDtls();
                                        if (ds1.Tables[0].Rows[i]["SuppMapId"].ToString() == "UB")
                                        {
                                            foreach (DataRow dr in ds1.Tables[2].Rows)
                                            {
                                                fBTransferDtls.CancelPolicy = dr["ub_cncl_plcy"].ToString();
                                                fBTransferDtls.CancelRefund = dr["ub_cncl_rfnd"].ToString();
                                            }
                                            uberDtls.ProductId = ds1.Tables[0].Rows[i]["Ancillary_id"].ToString();
                                            fBTransferDtls.UberDtls = uberDtls;
                                        }
                                        else
                                        {
                                            foreach (DataRow dr in ds1.Tables[2].Rows)
                                            {
                                                fBTransferDtls.CancelPolicy = dr["mj_cncl_plcy"].ToString();
                                                fBTransferDtls.CancelRefund = dr["mj_cncl_rfnd"].ToString();
                                            }
                                        }
                                        fBTransferDtls.Stops = Stopslst;
                                        findBookingCartDtls.TransferDtls = fBTransferDtls;
                                    }
                                    bookingCartDtls.Add(findBookingCartDtls);
                                }

                                findBookingOutput.TotalAmt = Amount.ToString();
                                findBookingOutput.TotalBkngFee = bkng_fee.ToString();
                                findBookingOutput.CartDtls = bookingCartDtls;
                            }
                        }
                    }
                    //}
                    //else
                    //{
                    findBookingOutput.Message = error;
                    //}
                    findBookingOutput.SaleRef = input.RefNo;
                    output = findBookingOutput;
                }
                else
                {
                    error = WKG.General.Common.Messages.InvalidRefNo;
                }
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<FindBookingError> { new FindBookingError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {input.RefNo}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    logDets1.Log_res = JsonConvert.SerializeObject(input);
                    logDets1.Type = "Request";
                    //logDets1.Logdt = DateTime.Now;
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);
                    log.Add(logDets1);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "FindBookings", log);
                }
            }
            return output;

        }


        /*Method to get LondonPass Details*/
        public async Task<LondonPassDetails> GetLondonPassDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new LondonPassDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", General.Common.SupplierMapId.LondonPass);
                //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')), ','))  ;";
                //query += $"SELECT lp_bkng_fee,img_dir,img_nam,lp_cncl_plcy,lp_cncl_rfnd,lp_max_tckts FROM wkg_cntrl_param_mast CP LEFT JOIN wkg_img_dtls IM ON CP.lp_prod_id=IM.prod_id and IM.supp_map_id='LP'  AND lp_prod_typ='Lndnps'  and IM.act_inact_ind=1;";
                //query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='LP';";
                //query += $"select * from wkg_lp_prod_info  WHERE lp_prod_typ='Lndnps';";
                //query += $"select * from wkg_lp_prod_note_dtls  WHERE lp_prod_typ='Lndnps';";
                //query += $"select P.*,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ  from wkg_lp_prod_dtl P" +
                //    $" INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId " +
                //    $" LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.lp_prod_id and PEG.supp_map_id='LP' and  PEG.lang_cd='en-GB'" +
                //    $" LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.lp_prod_id=PE.Prod_id AND PE.supp_map_id='LP' AND PE.pos_grp_id=ssm.pos_grp_id " +
                //    $" LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.lp_prod_id AND ovrd.supp_map_id='LP'  WHERE lp_prod_typ='Lndnps'  and ISNULL(PE.act_inact_ind,1)=1 " +
                //    $" ORDER BY ISNULL(P.sort_ordr,9999)";
                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)), ','))  ;

                                 SELECT ISNULL(bkng_fee,0) AS lp_bkng_fee, img.img_dir, img.img_nam, ISNULL(cncl_plcy,'') AS lp_cncl_plcy, ISNULL(cncl_rfnd,0) AS lp_cncl_rfnd,
                                 ISNULL(max_tckts_allwd,6) AS lp_max_tckts 
                                 FROM wkg_supp_config p
                                 LEFT JOIN wkg_img_dtls img ON 
                                 p.prod_id = img.prod_id AND img.supp_map_id = @supp_map_id AND img.lp_prod_typ = 'Lndnps' AND img.act_inact_ind = 1
                                 WHERE p.supp_map_id = @supp_map_id;

                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id=@supp_map_id;

                                 select * from wkg_lp_prod_info  WHERE lp_prod_typ='Lndnps';

                                 select * from wkg_lp_prod_note_dtls  WHERE lp_prod_typ='Lndnps';

                                 select P.*,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ  from wkg_lp_prod_dtl P
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId 
                                 LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.lp_prod_id and PEG.supp_map_id=@supp_map_id and  PEG.lang_cd='en-GB'
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.lp_prod_id=PE.Prod_id AND PE.supp_map_id=@supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id 
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.lp_prod_id AND ovrd.supp_map_id=@supp_map_id WHERE lp_prod_typ='Lndnps'  and ISNULL(PE.act_inact_ind,1)=1 
                                 ORDER BY ISNULL(P.sort_ordr,9999)";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lng_dt = ds.Tables[0];
                DataTable cnt_prm_dt = ds.Tables[1];
                DataTable cnf_dt = ds.Tables[2];
                DataTable prd_inf_dt = ds.Tables[3];
                DataTable prd_nts_dt = ds.Tables[4];
                DataTable prd_dt = ds.Tables[5];

                LondonPassDetails londonPassDetails = new LondonPassDetails();
                londonPassDetails.SuppMapId = "LP";
                List<WKG.GatewaySSM.Model.TourPass> tourPasses = new List<WKG.GatewaySSM.Model.TourPass>();
                for (int i = 0; i < lng_dt.Rows.Count; i++)
                {
                    LP_Product lP_Product1 = new LP_Product();
                    WKG.GatewaySSM.Model.TourPass tourPass = new WKG.GatewaySSM.Model.TourPass();
                    tourPass.Lang = lng_dt.Rows[i]["lang_cd"].ToString();
                    WKG.GatewaySSM.Model.TourPassDtls tourPassDtls = new WKG.GatewaySSM.Model.TourPassDtls();
                    tourPassDtls.lp_bkng_fee= cnt_prm_dt.Rows[0]["lp_bkng_fee"].ToString()==null?"": Base64Encode(cnt_prm_dt.Rows[0]["lp_bkng_fee"].ToString(), EncodeRequired);
                    tourPassDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                    tourPassDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                    tourPassDtls.CancellationPolicy = cnt_prm_dt.Rows[0]["lp_cncl_plcy"].ToString() == null ? "": Base64Encode(cnt_prm_dt.Rows[0]["lp_cncl_plcy"].ToString(), EncodeRequired);
                    tourPassDtls.CancelRefund = cnt_prm_dt.Rows[0]["lp_cncl_rfnd"].ToString() == null ? "0": Base64Encode(cnt_prm_dt.Rows[0]["lp_cncl_rfnd"].ToString().ToUpper()=="TRUE"?"1":"0", EncodeRequired);
                    tourPassDtls.MaxTckts = cnt_prm_dt.Rows[0]["lp_max_tckts"].ToString() == null ? "": Base64Encode(cnt_prm_dt.Rows[0]["lp_max_tckts"].ToString(), EncodeRequired);

                    for (int j = 0; j < prd_inf_dt.Rows.Count; j++)
                    {
                        if(prd_inf_dt.Rows[j]["lang_cd"].ToString()== lng_dt.Rows[i]["lang_cd"].ToString())
                        {
                            tourPassDtls.title = prd_inf_dt.Rows[j]["lp_prod_nam"].ToString()==null?"": Base64Encode(prd_inf_dt.Rows[j]["lp_prod_nam"].ToString(), EncodeRequired);
                            tourPassDtls.description = prd_inf_dt.Rows[j]["lp_info_desc"].ToString()==null?"": Base64Encode(prd_inf_dt.Rows[j]["lp_info_desc"].ToString(), EncodeRequired);
                            tourPassDtls.descriptionhead = prd_inf_dt.Rows[j]["lp_info_head"].ToString()==null?"": Base64Encode(prd_inf_dt.Rows[j]["lp_info_head"].ToString(), EncodeRequired);
                            tourPassDtls.cover_image_url = (cnt_prm_dt.Rows[0]["img_dir"].ToString()==null|| cnt_prm_dt.Rows[0]["img_nam"].ToString() ==null)? "": Base64Encode(cnt_prm_dt.Rows[0]["img_dir"].ToString()+"/"+ cnt_prm_dt.Rows[0]["img_nam"].ToString(), EncodeRequired);
                            List<string> list = new List<string>();
                            for(int k = 0; k < prd_nts_dt.Rows.Count; k++)
                            {
                                if(prd_nts_dt.Rows[k]["lp_srl"].ToString() == prd_inf_dt.Rows[j]["lp_srl"].ToString())
                                {
                                    list.Add(Base64Encode(prd_nts_dt.Rows[k]["note"].ToString(), EncodeRequired));
                                }
                            }
                            tourPassDtls.notes = list;
                        }
                    }

                    List<LPProdDtls> lPProdDtlslst=new List<LPProdDtls>();
                    for (int m = 0; m < prd_dt.Rows.Count; m++)
                    {
                        WKG.GatewaySSM.Model.LPProdDtls lP_Product =new LPProdDtls();
                        lP_Product.title = Base64Encode(prd_dt.Rows[m]["lp_prod_nam"].ToString(), EncodeRequired);
                        lP_Product.id = Base64Encode(prd_dt.Rows[m]["lp_prod_id"].ToString(), EncodeRequired);
                        lP_Product.excptn_sort = Base64Encode(prd_dt.Rows[m]["excptn_sort"].ToString(), EncodeRequired);
                        lP_Product.ovrd_sort = Base64Encode(prd_dt.Rows[m]["ovrd_sort"].ToString(), EncodeRequired);
                        lP_Product.BookingFee = (prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee"].ToString(), EncodeRequired);
                        lP_Product.BookingFeeType = (prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
                        List<DiffDtls> diffDtlslst = new List<DiffDtls>();
                        if (Convert.ToBoolean(prd_dt.Rows[m]["adult_aval"].ToString()))
                        {
                            DiffDtls diffDtls = new DiffDtls();
                            diffDtls.id = Base64Encode("ART", EncodeRequired);
                            diffDtls.name = Base64Encode("Adult", EncodeRequired);
                            diffDtls.price = Base64Encode(prd_dt.Rows[m]["adult_price"].ToString(), EncodeRequired);
                            diffDtlslst.Add(diffDtls);
                        }
                        if (Convert.ToBoolean(prd_dt.Rows[m]["child_aval"].ToString()))
                        {
                            DiffDtls diffDtls = new DiffDtls();
                            diffDtls.id = Base64Encode("CRT", EncodeRequired);
                            diffDtls.name = Base64Encode("Child", EncodeRequired);
                            diffDtls.price = Base64Encode(prd_dt.Rows[m]["child_price"].ToString(), EncodeRequired);
                            diffDtlslst.Add(diffDtls);
                        }
                        lP_Product.DiffDtls= diffDtlslst;
                        lPProdDtlslst.Add(lP_Product);
                        lP_Product1.ProdDtls = lPProdDtlslst;
                    }
                    tourPassDtls.Product = lP_Product1;
                    tourPass.TourPassDtls = tourPassDtls;
                    tourPasses.Add(tourPass);
                }
                londonPassDetails.TourPass = tourPasses;
                output = londonPassDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<LondonPassError> { new LondonPassError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetLondonPassDetails", log);
                }
            }
            return output;
        }


        /*Method to get ExplorerPass Details*/
        public async Task<LondonPassDetails> GetExplorerPassDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new LondonPassDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", SupplierMapId.LondonPass);
                //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')), ','))  ;";
                //query += $"SELECT lp_bkng_fee,img_dir,img_nam,lp_cncl_plcy,lp_cncl_rfnd,lp_max_tckts FROM wkg_cntrl_param_mast CP LEFT JOIN wkg_img_dtls IM ON CP.lp_prod_id=IM.prod_id and IM.supp_map_id='LP' AND  lp_prod_typ='Explrps'   and IM.act_inact_ind=1;";
                //query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='LP';";
                //query += $"select * from wkg_lp_prod_info WHERE lp_prod_typ='Explrps';";
                //query += $"select * from wkg_lp_prod_note_dtls WHERE lp_prod_typ='Explrps';";
                //query += $"select P.*,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ  from wkg_lp_prod_dtl P" +
                //    $" INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId " +
                //    $" LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.lp_prod_id and PEG.supp_map_id='LP' and  PEG.lang_cd='en-GB'" +
                //    $" LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.lp_prod_id=PE.Prod_id AND PE.supp_map_id='LP' AND PE.pos_grp_id=ssm.pos_grp_id " +
                //    $" LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.lp_prod_id AND ovrd.supp_map_id='LP'  WHERE lp_prod_typ='Explrps'  and ISNULL(PE.act_inact_ind,1)=1 " +
                //    $" ORDER BY ISNULL(P.sort_ordr,9999)";
                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)), ','))  ;

                                 SELECT ISNULL(bkng_fee,0) AS lp_bkng_fee, img.img_dir, img.img_nam, ISNULL(cncl_plcy,'') AS lp_cncl_plcy, ISNULL(cncl_rfnd,0) AS lp_cncl_rfnd,
                                 ISNULL(max_tckts_allwd,6) AS lp_max_tckts 
                                 FROM wkg_supp_config p
                                 LEFT JOIN wkg_img_dtls img ON 
                                 p.prod_id = img.prod_id AND img.supp_map_id = @supp_map_id AND img.lp_prod_typ = 'Explrps' AND img.act_inact_ind = 1
                                 WHERE p.supp_map_id = @supp_map_id;
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id=@supp_map_id;
                                 
                                 select * from wkg_lp_prod_info WHERE lp_prod_typ='Explrps';
                                 
                                 select * from wkg_lp_prod_note_dtls WHERE lp_prod_typ='Explrps';
                                 
                                 select P.*,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ  from wkg_lp_prod_dtl P
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId 
                                 LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.lp_prod_id and PEG.supp_map_id=@supp_map_id and  PEG.lang_cd='en-GB'
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.lp_prod_id=PE.Prod_id AND PE.supp_map_id=@supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id 
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.lp_prod_id AND ovrd.supp_map_id=@supp_map_id  WHERE lp_prod_typ='Explrps'  and ISNULL(PE.act_inact_ind,1)=1 
                                 ORDER BY ISNULL(P.sort_ordr,9999)";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lng_dt = ds.Tables[0];
                DataTable cnt_prm_dt = ds.Tables[1];
                DataTable cnf_dt = ds.Tables[2];
                DataTable prd_inf_dt = ds.Tables[3];
                DataTable prd_nts_dt = ds.Tables[4];
                DataTable prd_dt = ds.Tables[5];

                LondonPassDetails londonPassDetails = new LondonPassDetails();
                londonPassDetails.SuppMapId = "LP";
                List<WKG.GatewaySSM.Model.TourPass> tourPasses = new List<WKG.GatewaySSM.Model.TourPass>();
                for (int i = 0; i < lng_dt.Rows.Count; i++)
                {
                    LP_Product lP_Product1 = new LP_Product();
                    WKG.GatewaySSM.Model.TourPass tourPass = new WKG.GatewaySSM.Model.TourPass();
                    tourPass.Lang = lng_dt.Rows[i]["lang_cd"].ToString();
                    WKG.GatewaySSM.Model.TourPassDtls tourPassDtls = new WKG.GatewaySSM.Model.TourPassDtls();
                    tourPassDtls.lp_bkng_fee = cnt_prm_dt.Rows[0]["lp_bkng_fee"].ToString() == null ? "" : Base64Encode(cnt_prm_dt.Rows[0]["lp_bkng_fee"].ToString(), EncodeRequired);
                    tourPassDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                    tourPassDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                    tourPassDtls.CancellationPolicy = cnt_prm_dt.Rows[0]["lp_cncl_plcy"].ToString() == null ? "" : Base64Encode(cnt_prm_dt.Rows[0]["lp_cncl_plcy"].ToString(), EncodeRequired);
                    tourPassDtls.CancelRefund = cnt_prm_dt.Rows[0]["lp_cncl_rfnd"].ToString() == null ? "0" : Base64Encode(cnt_prm_dt.Rows[0]["lp_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    tourPassDtls.MaxTckts = cnt_prm_dt.Rows[0]["lp_max_tckts"].ToString() == null ? "" : Base64Encode(cnt_prm_dt.Rows[0]["lp_max_tckts"].ToString(), EncodeRequired);

                    for (int j = 0; j < prd_inf_dt.Rows.Count; j++)
                    {
                        if (prd_inf_dt.Rows[j]["lang_cd"].ToString() == lng_dt.Rows[i]["lang_cd"].ToString())
                        {
                            tourPassDtls.title = prd_inf_dt.Rows[j]["lp_prod_nam"].ToString() == null ? "" : Base64Encode(prd_inf_dt.Rows[j]["lp_prod_nam"].ToString(), EncodeRequired);
                            tourPassDtls.description = prd_inf_dt.Rows[j]["lp_info_desc"].ToString() == null ? "" : Base64Encode(prd_inf_dt.Rows[j]["lp_info_desc"].ToString(), EncodeRequired);
                            tourPassDtls.descriptionhead = prd_inf_dt.Rows[j]["lp_info_head"].ToString() == null ? "" : Base64Encode(prd_inf_dt.Rows[j]["lp_info_head"].ToString(), EncodeRequired);
                            tourPassDtls.cover_image_url = (cnt_prm_dt.Rows[0]["img_dir"].ToString() == null || cnt_prm_dt.Rows[0]["img_nam"].ToString() == null) ? "" : Base64Encode(cnt_prm_dt.Rows[0]["img_dir"].ToString() + "/" + cnt_prm_dt.Rows[0]["img_nam"].ToString(), EncodeRequired);
                            List<string> list = new List<string>();
                            for (int k = 0; k < prd_nts_dt.Rows.Count; k++)
                            {
                                if (prd_nts_dt.Rows[k]["lp_srl"].ToString() == prd_inf_dt.Rows[j]["lp_srl"].ToString())
                                {
                                    list.Add(Base64Encode(prd_nts_dt.Rows[k]["note"].ToString(), EncodeRequired));
                                }
                            }
                            tourPassDtls.notes = list;
                        }
                    }

                    List<LPProdDtls> lPProdDtlslst = new List<LPProdDtls>();
                    for (int m = 0; m < prd_dt.Rows.Count; m++)
                    {
                        WKG.GatewaySSM.Model.LPProdDtls lP_Product = new LPProdDtls();
                        lP_Product.title = Base64Encode(prd_dt.Rows[m]["lp_prod_nam"].ToString(), EncodeRequired);
                        lP_Product.id = Base64Encode(prd_dt.Rows[m]["lp_prod_id"].ToString(), EncodeRequired);
                        lP_Product.excptn_sort = Base64Encode(prd_dt.Rows[m]["excptn_sort"].ToString(), EncodeRequired);
                        lP_Product.ovrd_sort = Base64Encode(prd_dt.Rows[m]["ovrd_sort"].ToString(), EncodeRequired);
                        lP_Product.BookingFee = (prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee"].ToString(), EncodeRequired);
                        lP_Product.BookingFeeType = (prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
                        List<DiffDtls> diffDtlslst = new List<DiffDtls>();
                        if (Convert.ToBoolean(prd_dt.Rows[m]["adult_aval"].ToString()))
                        {
                            DiffDtls diffDtls = new DiffDtls();
                            diffDtls.id = Base64Encode("ART", EncodeRequired);
                            diffDtls.name = Base64Encode("Adult", EncodeRequired);
                            diffDtls.price = Base64Encode(prd_dt.Rows[m]["adult_price"].ToString(), EncodeRequired);
                            diffDtlslst.Add(diffDtls);
                        }
                        if (Convert.ToBoolean(prd_dt.Rows[m]["child_aval"].ToString()))
                        {
                            DiffDtls diffDtls = new DiffDtls();
                            diffDtls.id = Base64Encode("CRT", EncodeRequired);
                            diffDtls.name = Base64Encode("Child", EncodeRequired);
                            diffDtls.price = Base64Encode(prd_dt.Rows[m]["child_price"].ToString(), EncodeRequired);
                            diffDtlslst.Add(diffDtls);
                        }
                        lP_Product.DiffDtls = diffDtlslst;
                        lPProdDtlslst.Add(lP_Product);
                        lP_Product1.ProdDtls = lPProdDtlslst;
                    }
                    tourPassDtls.Product = lP_Product1;
                    tourPass.TourPassDtls = tourPassDtls;
                    tourPasses.Add(tourPass);
                }
                londonPassDetails.TourPass = tourPasses;
                output = londonPassDetails;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<LondonPassError> { new LondonPassError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetLondonPassDetails", log);
                }
            }
            return output;
        }


        /*Method to get Booking Details to print*/
        public async Task<BookingReceiptOutput> BookingReceipt(SessionInfo sessionInfo, BookingReceiptInput input)
        {
            bool hasError = false;
            var output = new BookingReceiptOutput();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            LogDets logDets1 = new LogDets();
            logDets1.Logdt = DateTime.Now;
            logDets.errordtls = "";
            logDets1.errordtls = "";
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@sale_ref", $"{input.SaleRef}");
                //string query = $"SELECT DISTINCT CASE" +
                //    $" WHEN tpd.jrny_typ IN('S','SO') AND taxi.vhcl_id = '64' THEN 'Shared Ride'" +
                //    $" WHEN tpd.jrny_typ IN('S','SO') AND taxi.vhcl_id <> '64'THEN 'Private Ride'" +
                //    $" WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id = '64' THEN 'Shared Ride'" +
                //    $" WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id <> '64' THEN 'Private Ride'" +
                //    $" WHEN vchl.vchl_id IN('42','48') THEN 'Hotel eShuttle – Private Ride'" +
                //    $" WHEN vchl.vchl_id IN('43','49') THEN 'Hotel eShuttle – Private Ride'" +
                //    $" WHEN ISNULL(mjvchl.vchl_nam, mjrtvchl.vchl_nam) <> '' THEN ISNULL(mjvchl.vchl_nam, mjrtvchl.vchl_nam)" +
                //    $" WHEN taxi.prvdr_id = 'UBER' THEN ISNULL(vchl.vchl_nam, taxi.vhcl_id)" +
                //    $" WHEN sale.Ancillary_id IN(SELECT ltd_prod_id FROM wkg_cntrl_param_mast) THEN prod.ltd_evnt_nam" +
                //    $" WHEN sale.Ancillary_id IN(SELECT tui_prod_id FROM wkg_cntrl_param_mast) THEN tuiprod.tui_prod_nam" +
                //    $" WHEN sale.Ancillary_id IN(SELECT bg_prod_id FROM wkg_cntrl_param_mast) THEN bgprod.bg_prod_nam" +
                //    $" WHEN sale.Ancillary_id IN(SELECT lp_prod_id FROM wkg_cntrl_param_mast) THEN lpprod.lp_prod_nam" +
                //    $" ELSE 'Uber'" +
                //    $" END AS 'service'," +
                //    $" (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp" +
                //    $" WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num AND stop_no = 1)[pick_up_addr]," +
                //    $" (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp" +
                //    $" WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num ORDER BY stop_no DESC)[drop_addr]," +
                //    $" taxi.pick_up_dt[pick_up_dt]," +
                //    $" taxi.pick_up_tm[pick_up_tm]," +
                //    $" CAST(ISNULL(sale_Amount, 0) AS NUMERIC(10, 2))[sale_Amount]," +
                //    $" CAST(ISNULL(bkng_fee, 0) AS NUMERIC(10, 2))[bkng_fee]," +
                //    $" CAST(sale_Amount as numeric(10, 2)) + CAST(ISNULL(bkng_fee, 0) AS NUMERIC(10, 2))[sale_total]," +
                //    $" CASE" +
                //    $" WHEN tpd.jrny_typ IN('S','SO')  AND taxi.vhcl_id = '64' THEN 'Hotel eShuttle - Shared Ride'" +
                //    $" WHEN tpd.jrny_typ IN('S','SO') AND taxi.vhcl_id <> '64'THEN 'Hotel eShuttle – Private Ride'" +
                //    $" WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id = '64' THEN 'Hotel eShuttle - Shared Ride'" +
                //    $" WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id <> '64' THEN 'Hotel eShuttle – Private Ride'" +
                //    $" WHEN tpd.jrny_typ IN('O') THEN 'Car Transfer Single Journey'" +
                //    $" WHEN tpd.jrny_typ IN('RO') THEN 'Car Transfer Return Outbound'" +
                //    $" WHEN tpd.jrny_typ IN('RI') THEN 'Car Transfer Return Inbound'" +
                //    $" WHEN taxi.prvdr_id = 'UBER' THEN 'Uber'" +
                //    $" ELSE srv.anc_desc END AS 'AncItem'," +
                //    $" ISNULL(CONVERT(VARCHAR, (select" +
                //    $" CASE WHEN ISNULL(srv.bcv_discnt_amt, 'Y') = 'Y' THEN cast(cast(sum(sale_Amount) as numeric(10, 2)) + cast(SUM(ISNULL(bkng_fee, 0)) as numeric(10, 2)) as numeric(10, 2))" +
                //    $" WHEN ISNULL(srv.bcv_discnt_amt, 'Y') = 'N' THEN cast(cast(sum(ISNULL(tot_Amount, sale_Amount)) as numeric(10, 2)) + cast(SUM(ISNULL(bkng_fee, 0)) as numeric(10, 2)) as numeric(10, 2))" +
                //    $" ELSE cast(cast(sum(sale_Amount) as numeric(10, 2)) + cast(SUM(ISNULL(bkng_fee, 0)) as numeric(10, 2)) as numeric(10, 2)) END from rps_oth_srv_sales_dtls si" +
                //    $" INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                //    $" where si.Oth_srv_rqst_num = sale.oth_srv_rqst_num AND isnull(si.prnt_srl_num, si.oth_srl_num) = sale.oth_srl_num" +
                //    $" group by isnull(prnt_srl_num, oth_srl_num), ISNULL(srv.bcv_discnt_amt, 'Y'))),'') 'AmountandBkngFee'," +
                //    $" sale.oth_srv_rqst_num OthReqNum," +
                //    $" sale.oth_srl_num OthSrlNum," +
                //    $" ISNULL(taxi.trgt_job_id, '') [jobno]," +
                //    $" taxi.pick_up_dt + ' ' + pick_up_tm[Pickup_date]," +
                //    $" ISNULL((SELECT TOP 1 fld_val" +
                //    $" FROM rps_oth_srv_addnl_fld_sale addn" +
                //    $" INNER JOIN rps_oth_srv_addnl_fld_mast mast ON mast.fld_pk = addn.fld_pk AND mast.anc_id = srv.anc_id AND mast.fld_ctgry_id = 'NP'" +
                //    $" WHERE ISNULL(fld_val, '') <> '' AND addn.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND addn.oth_srl_num = sale.oth_srl_num),'') [no_of_passngr]," +
                //    $" ISNULL((SELECT TOP 1 fld_val" +
                //    $" FROM rps_oth_srv_addnl_fld_sale addn" +
                //    $" INNER JOIN rps_oth_srv_addnl_fld_mast mast ON mast.fld_pk = addn.fld_pk AND mast.anc_id = srv.anc_id AND mast.fld_ctgry_id = 'LU'" +
                //    $" WHERE ISNULL(fld_val, '') <> '' AND addn.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND addn.oth_srl_num = sale.oth_srl_num),'') [luggage]," +
                //    $" ISNULL((SELECT TOP 1 fld_val" +
                //    $" FROM rps_oth_srv_addnl_fld_sale addn" +
                //    $" INNER JOIN rps_oth_srv_addnl_fld_mast mast ON mast.fld_pk = addn.fld_pk AND mast.anc_id = srv.anc_id AND mast.fld_ctgry_id = 'HL'" +
                //    $" WHERE ISNULL(fld_val, '') <> '' AND addn.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND addn.oth_srl_num = sale.oth_srl_num),'') [handluggage]," +
                //    $" CASE" +
                //    $" WHEN tpd.jrny_typ IN('S','SO','SI')  AND(SELECT ISNULL(shtl_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast) > 0 THEN" +
                //    $" REPLACE(CONVERT(VARCHAR, (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(shtl_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast)," +
                //    $" CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))), 106),' ','-')+' ' +" +
                //    $" CONVERT(VARCHAR(5), (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(shtl_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast), " +
                //    $" CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))),108)" +
                //    $" WHEN tpd.jrny_typ NOT IN('S', 'SO', 'SI')  AND(SELECT ISNULL(car_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast) > 0 THEN" +
                //    $" REPLACE(CONVERT(VARCHAR, (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(car_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast), " +
                //    $" CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))), 106),' ','-')+' ' +" +
                //    $" CONVERT(VARCHAR(5), (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(car_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast), " +
                //    $" CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))),108)" +
                //    $" ELSE taxi.pick_up_dt + ' ' + pick_up_tm END AS[cncl_rfnd_tm]" +
                //    $" FROM rps_oth_srv_sales_dtls sale" +
                //    $" INNER JOIN rps_room_anc_lnk lnk ON lnk.ref_num = sale.Oth_srv_rqst_num AND ref_typ = 'A' AND sale.oth_srl_num = 1" +
                //    $" LEFT OUTER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND taxi.oth_srl_num = sale.oth_srl_num" +
                //    $" LEFT OUTER JOIN rps_supp_vchl_dtls vchl ON vchl.vchl_id = taxi.vhcl_id AND vchl.supp_cd IN(SELECT maj_supp_cd FROM rps_cntrl_param_mast" +
                //    $"  UNION SELECT uber_supp_cd FROM rps_cntrl_param_mast)" +
                //    $" INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id" +
                //    $" LEFT OUTER JOIN wkg_trnsfr_mj_vchl_mpng mjvchl ON mjvchl.vchl_id = vchl.vchl_id" +
                //    $" LEFT OUTER JOIN wkg_trnsfr_mj_vchl_mpng mjrtvchl ON mjrtvchl.rtrn_vchl = vchl.vchl_id" +
                //    $" LEFT OUTER JOIN wkg_trnsfr_prod_dtls tpd ON tpd.prod_id = sale.Ancillary_id" +
                //    $" LEFT OUTER JOIN rps_oth_srv_sales_ltd_dtls ltd ON ltd.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND ltd.oth_srl_num = sale.oth_srl_num" +
                //    $" LEFT OUTER JOIN wkg_ltd_prod_dtl prod ON prod.ltd_prod_id = ltd.ltd_evnt_id" +
                //    $" LEFT OUTER JOIN rps_oth_srv_sales_tui_dtls tui ON tui.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND tui.oth_srl_num = sale.oth_srl_num" +
                //    $" LEFT OUTER JOIN wkg_tui_prod_dtl tuiprod ON tuiprod.tui_prod_id = tui.prod_id AND tuiprod.lang_cd = 'en-gb'" +
                //    $" LEFT OUTER JOIN rps_oth_srv_sales_bg_dtls bg ON bg.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND bg.oth_srl_num = sale.oth_srl_num" +
                //    $" LEFT OUTER JOIN wkg_bg_prod_dtl bgprod ON bgprod.bg_prod_id = bg.prod_id AND bgprod.lang_cd = 'en-gb'" +
                //    $" LEFT OUTER JOIN rps_oth_srv_sales_lp_dtls lp ON lp.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND lp.oth_srl_num = sale.oth_srl_num" +
                //    $" LEFT OUTER JOIN wkg_lp_prod_dtl lpprod ON lpprod.lp_prod_id = lp.prod_id" +
                //    $" WHERE sale_ref = @sale_ref; ";
                string query = $@"SELECT DISTINCT CASE
                                  WHEN tpd.jrny_typ IN('S','SO') AND taxi.vhcl_id = '64' THEN 'Shared Ride'
                                  WHEN tpd.jrny_typ IN('S','SO') AND taxi.vhcl_id <> '64'THEN 'Private Ride'
                                  WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id = '64' THEN 'Shared Ride'
                                  WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id <> '64' THEN 'Private Ride'
                                  WHEN vchl.vchl_id IN('42','48') THEN 'Hotel eShuttle – Private Ride'
                                  WHEN vchl.vchl_id IN('43','49') THEN 'Hotel eShuttle – Private Ride'
                                  WHEN ISNULL(mjvchl.vchl_nam, mjrtvchl.vchl_nam) <> '' THEN ISNULL(mjvchl.vchl_nam, mjrtvchl.vchl_nam)
                                  WHEN taxi.prvdr_id = 'UBER' THEN ISNULL(vchl.vchl_nam, taxi.vhcl_id)
                                  WHEN sale.Ancillary_id IN(SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.LondonTheatreDirect}') THEN prod.ltd_evnt_nam
                                  WHEN sale.Ancillary_id IN(SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.TUI}') THEN tuiprod.tui_prod_nam
                                  WHEN sale.Ancillary_id IN(SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.Bigbus}') THEN bgprod.vntrt_prod_nam
                                  WHEN sale.Ancillary_id IN(SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.GoldenTours}') THEN bgprod.vntrt_prod_nam
                                  WHEN sale.Ancillary_id IN(SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.ToothBus}') THEN bgprod.vntrt_prod_nam
                                  WHEN sale.Ancillary_id IN(SELECT prod_id FROM wkg_supp_config WHERE supp_map_id = '{SupplierMapId.LondonPass}') THEN lpprod.lp_prod_nam
                                  ELSE 'Uber'
                                  END AS 'service',
                                  (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp
                                  WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num AND stop_no = 1)[pick_up_addr],
                                  (SELECT TOP 1 stop_Addr FROM rps_oth_srv_sales_taxi_stop_dtls stp
                                  WHERE stp.Oth_srv_rqst_num = taxi.Oth_srv_rqst_num AND stp.oth_srl_num = taxi.oth_srl_num ORDER BY stop_no DESC)[drop_addr],
                                  taxi.pick_up_dt[pick_up_dt],
                                  taxi.pick_up_tm[pick_up_tm],
                                  CAST(ISNULL(sale_Amount, 0) AS NUMERIC(10, 2))[sale_Amount],
                                  CAST(ISNULL(bkng_fee, 0) AS NUMERIC(10, 2))[bkng_fee],
                                  CAST(sale_Amount as numeric(10, 2)) + CAST(ISNULL(bkng_fee, 0) AS NUMERIC(10, 2))[sale_total],
                                  CASE 
                                  WHEN tpd.jrny_typ IN('S','SO')  AND taxi.vhcl_id = '64' THEN 'Hotel eShuttle - Shared Ride'
                                  WHEN tpd.jrny_typ IN('S','SO') AND taxi.vhcl_id <> '64'THEN 'Hotel eShuttle – Private Ride'
                                  WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id = '64' THEN 'Hotel eShuttle - Shared Ride'
                                  WHEN tpd.jrny_typ IN('SI') AND taxi.vhcl_id <> '64' THEN 'Hotel eShuttle – Private Ride'
                                  WHEN tpd.jrny_typ IN('O') THEN 'Car Transfer Single Journey'
                                  WHEN tpd.jrny_typ IN('RO') THEN 'Car Transfer Return Outbound'
                                  WHEN tpd.jrny_typ IN('RI') THEN 'Car Transfer Return Inbound'
                                  WHEN taxi.prvdr_id = 'UBER' THEN 'Uber'
                                  ELSE srv.anc_desc END AS 'AncItem',
                                  ISNULL(CONVERT(VARCHAR, (select
                                  CASE WHEN ISNULL(srv.bcv_discnt_amt, 'Y') = 'Y' THEN cast(cast(sum(sale_Amount) as numeric(10, 2)) + cast(SUM(ISNULL(bkng_fee, 0)) as numeric(10, 2)) as numeric(10, 2))
                                  WHEN ISNULL(srv.bcv_discnt_amt, 'Y') = 'N' THEN cast(cast(sum(ISNULL(tot_Amount, sale_Amount)) as numeric(10, 2)) + cast(SUM(ISNULL(bkng_fee, 0)) as numeric(10, 2)) as numeric(10, 2))
                                  ELSE cast(cast(sum(sale_Amount) as numeric(10, 2)) + cast(SUM(ISNULL(bkng_fee, 0)) as numeric(10, 2)) as numeric(10, 2)) END from rps_oth_srv_sales_dtls si
                                  INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                                  where si.Oth_srv_rqst_num = sale.oth_srv_rqst_num AND isnull(si.prnt_srl_num, si.oth_srl_num) = sale.oth_srl_num
                                  group by isnull(prnt_srl_num, oth_srl_num), ISNULL(srv.bcv_discnt_amt, 'Y'))),'') 'AmountandBkngFee',
                                  sale.oth_srv_rqst_num OthReqNum,
                                  sale.oth_srl_num OthSrlNum,
                                  ISNULL(taxi.trgt_job_id, '') [jobno],
                                  taxi.pick_up_dt + ' ' + pick_up_tm[Pickup_date],
                                  ISNULL(uber.pin_bkng,0)[pin_bkng],ISNULL(uber.pin_no, '') [pin_no],
                                  ISNULL((SELECT TOP 1 fld_val
                                  FROM rps_oth_srv_addnl_fld_sale addn
                                  INNER JOIN rps_oth_srv_addnl_fld_mast mast ON mast.fld_pk = addn.fld_pk AND mast.anc_id = srv.anc_id AND mast.fld_ctgry_id = 'NP'
                                  WHERE ISNULL(fld_val, '') <> '' AND addn.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND addn.oth_srl_num = sale.oth_srl_num),'') [no_of_passngr],
                                  ISNULL((SELECT TOP 1 fld_val
                                  FROM rps_oth_srv_addnl_fld_sale addn
                                  INNER JOIN rps_oth_srv_addnl_fld_mast mast ON mast.fld_pk = addn.fld_pk AND mast.anc_id = srv.anc_id AND mast.fld_ctgry_id = 'LU'
                                  WHERE ISNULL(fld_val, '') <> '' AND addn.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND addn.oth_srl_num = sale.oth_srl_num),'') [luggage],
                                  ISNULL((SELECT TOP 1 fld_val
                                  FROM rps_oth_srv_addnl_fld_sale addn
                                  INNER JOIN rps_oth_srv_addnl_fld_mast mast ON mast.fld_pk = addn.fld_pk AND mast.anc_id = srv.anc_id AND mast.fld_ctgry_id = 'HL'
                                  WHERE ISNULL(fld_val, '') <> '' AND addn.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND addn.oth_srl_num = sale.oth_srl_num),'') [handluggage],
                                  CASE
                                  WHEN tpd.jrny_typ IN('S','SO','SI')  AND(SELECT ISNULL(shtl_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast) > 0 THEN
                                  REPLACE(CONVERT(VARCHAR, (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(shtl_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast),
                                  CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))), 106),' ','-')+' ' +
                                  CONVERT(VARCHAR(5), (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(shtl_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast), 
                                  CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))),108)
                                  WHEN tpd.jrny_typ NOT IN('S', 'SO', 'SI')  AND(SELECT ISNULL(car_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast) > 0 THEN
                                  REPLACE(CONVERT(VARCHAR, (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(car_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast), 
                                  CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))), 106),' ','-')+' ' +
                                  CONVERT(VARCHAR(5), (CONVERT(DATETIME, DATEADD(HOUR, -(SELECT ISNULL(car_cncl_bfr_hrs, 0) FROM rps_taxi_cntrl_param_mast), 
                                  CONVERT(DATETIME, taxi.pick_up_dt + ' ' + pick_up_tm)))),108)
                                  ELSE taxi.pick_up_dt + ' ' + pick_up_tm END AS[cncl_rfnd_tm]
                                  ,(SELECT TOP 1 crncy_cd FROM rps_pay_dtls WHERE sale_ref=@sale_ref AND vchr_stat='SET' ORDER BY trn_dt)  crncy_cd,
                                  cmpny.cmpny_nam,cmpny.cmpny_addr1,cmpny.cmpny_addr2,cmpny.cmpny_vat_dtls,cmpny.custsrvc_email,cmpny.custsrvc_tel
                                  ,cmpny.cmpny_rcpt_note,cmpny.cmpny_rcpt_info,cmpny.cmpny_rcpt_nam,cmpny.custsrvc_dmn,custsrvc_cntrlr_tel,
                                  mast.cntry_cd
                                  FROM rps_oth_srv_sales_dtls sale
                                  INNER JOIN rps_room_anc_lnk lnk ON lnk.ref_num = sale.Oth_srv_rqst_num AND ref_typ = 'A' AND sale.oth_srl_num = 1
                                  LEFT OUTER JOIN rps_oth_srv_sales_taxi_dtls taxi ON taxi.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND taxi.oth_srl_num = sale.oth_srl_num
                                  LEFT OUTER JOIN rps_oth_srv_sales_taxi_uber_dtls uber ON uber.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND uber.oth_srl_num = sale.oth_srl_num
                                  LEFT OUTER JOIN rps_supp_vchl_dtls vchl ON vchl.vchl_id = taxi.vhcl_id AND vchl.supp_cd IN(SELECT maj_supp_cd FROM rps_cntrl_param_mast
                                  UNION SELECT uber_supp_cd FROM rps_cntrl_param_mast)
                                  INNER JOIN rps_supp_srv_mast srv ON srv.anc_id = sale.Ancillary_id
                                  LEFT OUTER JOIN wkg_trnsfr_mj_vchl_mpng mjvchl ON mjvchl.vchl_id = vchl.vchl_id
                                  LEFT OUTER JOIN wkg_trnsfr_mj_vchl_mpng mjrtvchl ON mjrtvchl.rtrn_vchl = vchl.vchl_id
                                  LEFT OUTER JOIN wkg_trnsfr_prod_dtls tpd ON tpd.prod_id = sale.Ancillary_id
                                  LEFT OUTER JOIN rps_oth_srv_sales_ltd_dtls ltd ON ltd.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND ltd.oth_srl_num = sale.oth_srl_num
                                  LEFT OUTER JOIN wkg_ltd_prod_dtl prod ON prod.ltd_prod_id = ltd.ltd_evnt_id
                                  LEFT OUTER JOIN rps_oth_srv_sales_tui_dtls tui ON tui.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND tui.oth_srl_num = sale.oth_srl_num
                                  LEFT OUTER JOIN wkg_tui_prod_dtl tuiprod ON tuiprod.tui_prod_id = tui.prod_id AND tuiprod.lang_cd = 'en-gb'
                                  LEFT OUTER JOIN rps_oth_srv_sales_bg_dtls bg ON bg.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND bg.oth_srl_num = sale.oth_srl_num
                                  LEFT OUTER JOIN wkg_vntrt_prod_dtl bgprod ON bgprod.vntrt_prod_id = bg.prod_id AND bgprod.supp_map_id = bg.supp_map_id
                                  LEFT OUTER JOIN rps_oth_srv_sales_lp_dtls lp ON lp.Oth_srv_rqst_num = sale.Oth_srv_rqst_num AND lp.oth_srl_num = sale.oth_srl_num
                                  LEFT OUTER JOIN wkg_lp_prod_dtl lpprod ON lpprod.lp_prod_id = lp.prod_id
                                  LEFT OUTER JOIN wkg_cmpny_dtls_mast cmpny ON 1=1
                                  LEFT OUTER JOIN wkg_cntrl_param_mast mast ON 1=1
                                  WHERE sale_ref = @sale_ref;";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                BookingReceiptOutput bookingReceiptOutput=new BookingReceiptOutput();
                bookingReceiptOutput.SaleRef = input.SaleRef;
                List<BRCartDtls> bRCartDtls1=new List<BRCartDtls>();
                if (ds.Tables.Count > 0)
                {
                    for (int r = 0; r < ds.Tables[0].Rows.Count; r++)
                    {
                        BRCartDtls bRCartDtls = new BRCartDtls();
                        bRCartDtls.service = ds.Tables[0].Rows[r]["service"].ToString() == null ? "" : ds.Tables[0].Rows[r]["service"].ToString();
                        bRCartDtls.pick_up_addr = ds.Tables[0].Rows[r]["pick_up_addr"].ToString() == null ? "" : ds.Tables[0].Rows[r]["pick_up_addr"].ToString();
                        bRCartDtls.drop_addr = ds.Tables[0].Rows[r]["drop_addr"].ToString() == null ? "" : ds.Tables[0].Rows[r]["drop_addr"].ToString();
                        bRCartDtls.pick_up_dt = ds.Tables[0].Rows[r]["pick_up_dt"].ToString() == null ? "" : ds.Tables[0].Rows[r]["pick_up_dt"].ToString();
                        bRCartDtls.pick_up_tm = ds.Tables[0].Rows[r]["pick_up_tm"].ToString() == null ? "" : ds.Tables[0].Rows[r]["pick_up_tm"].ToString();
                        bRCartDtls.sale_Amount = ds.Tables[0].Rows[r]["sale_Amount"].ToString() == null ? "" : ds.Tables[0].Rows[r]["sale_Amount"].ToString();
                        bRCartDtls.bkng_fee = ds.Tables[0].Rows[r]["bkng_fee"].ToString() == null ? "" : ds.Tables[0].Rows[r]["bkng_fee"].ToString();
                        bRCartDtls.sale_total = ds.Tables[0].Rows[r]["sale_total"].ToString() == null ? "" : ds.Tables[0].Rows[r]["sale_total"].ToString();
                        bRCartDtls.AncItem = ds.Tables[0].Rows[r]["AncItem"].ToString() == null ? "" : ds.Tables[0].Rows[r]["AncItem"].ToString();
                        bRCartDtls.AmountandBkngFee = ds.Tables[0].Rows[r]["AmountandBkngFee"].ToString() == null ? "" : ds.Tables[0].Rows[r]["AmountandBkngFee"].ToString();
                        bRCartDtls.OthReqNum = ds.Tables[0].Rows[r]["OthReqNum"].ToString() == null ? "" : ds.Tables[0].Rows[r]["OthReqNum"].ToString();
                        bRCartDtls.OthSrlNum = ds.Tables[0].Rows[r]["OthSrlNum"].ToString() == null ? "" : ds.Tables[0].Rows[r]["OthSrlNum"].ToString();
                        bRCartDtls.jobno = ds.Tables[0].Rows[r]["jobno"].ToString() == null ? "" : ds.Tables[0].Rows[r]["jobno"].ToString();
                        bRCartDtls.Pickup_date = ds.Tables[0].Rows[r]["Pickup_date"].ToString() == null ? "" : ds.Tables[0].Rows[r]["Pickup_date"].ToString();
                        bRCartDtls.no_of_passngr = ds.Tables[0].Rows[r]["no_of_passngr"].ToString() == null ? "" : ds.Tables[0].Rows[r]["no_of_passngr"].ToString();
                        bRCartDtls.luggage = ds.Tables[0].Rows[r]["luggage"].ToString() == null ? "" : ds.Tables[0].Rows[r]["luggage"].ToString();
                        bRCartDtls.handluggage = ds.Tables[0].Rows[r]["handluggage"].ToString() == null ? "" : ds.Tables[0].Rows[r]["handluggage"].ToString();
                        bRCartDtls.cncl_rfnd_tm = ds.Tables[0].Rows[r]["cncl_rfnd_tm"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cncl_rfnd_tm"].ToString();
                        bRCartDtls.crncy_cd = ds.Tables[0].Rows[r]["crncy_cd"].ToString() == null ? "" : ds.Tables[0].Rows[r]["crncy_cd"].ToString();
                        bRCartDtls.CntryCd = ds.Tables[0].Rows[r]["cntry_cd"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cntry_cd"].ToString();
                        bRCartDtls.CmpnyNam = ds.Tables[0].Rows[r]["cmpny_nam"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_nam"].ToString();
                        bRCartDtls.CmpnyAddr1 = ds.Tables[0].Rows[r]["cmpny_addr1"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_addr1"].ToString();
                        bRCartDtls.CmpnyAddr2 = ds.Tables[0].Rows[r]["cmpny_addr2"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_addr2"].ToString();
                        bRCartDtls.CmpnyVatDtls = ds.Tables[0].Rows[r]["cmpny_vat_dtls"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_vat_dtls"].ToString();
                        bRCartDtls.CustSrvcEmail = ds.Tables[0].Rows[r]["custsrvc_email"].ToString() == null ? "" : ds.Tables[0].Rows[r]["custsrvc_email"].ToString();
                        bRCartDtls.CustSrvcTel = ds.Tables[0].Rows[r]["custsrvc_tel"].ToString() == null ? "" : ds.Tables[0].Rows[r]["custsrvc_tel"].ToString();
                        bRCartDtls.CmpnyRcptNote = ds.Tables[0].Rows[r]["cmpny_rcpt_note"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_rcpt_note"].ToString();
                        bRCartDtls.CmpnyRcptInfo = ds.Tables[0].Rows[r]["cmpny_rcpt_info"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_rcpt_info"].ToString();
                        bRCartDtls.CmpnyRcptNam = ds.Tables[0].Rows[r]["cmpny_rcpt_nam"].ToString() == null ? "" : ds.Tables[0].Rows[r]["cmpny_rcpt_nam"].ToString();
                        bRCartDtls.CustSrvcDmn = ds.Tables[0].Rows[r]["custsrvc_dmn"].ToString() == null ? "" : ds.Tables[0].Rows[r]["custsrvc_dmn"].ToString();
                        bRCartDtls.CustsrvcCntrlrTel = ds.Tables[0].Rows[r]["custsrvc_cntrlr_tel"].ToString() == null ? "" : ds.Tables[0].Rows[r]["custsrvc_cntrlr_tel"].ToString(); 
                        bRCartDtls.pin_bkng = ds.Tables[0].Rows[r]["pin_bkng"] != DBNull.Value && Convert.ToBoolean(ds.Tables[0].Rows[r]["pin_bkng"]);
                        bRCartDtls.pin_no = ds.Tables[0].Rows[r]["pin_no"].ToString() == null ? "" : ds.Tables[0].Rows[r]["pin_no"].ToString();
                        bRCartDtls1.Add(bRCartDtls);
                    }
                }
                bookingReceiptOutput.CartDtls = bRCartDtls1;
                output=bookingReceiptOutput;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);

            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<BookingReceiptError> { new BookingReceiptError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {input.SaleRef}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    logDets1.Log_res = JsonConvert.SerializeObject(input);
                    logDets1.Type = "Request";
                    //logDets1.Logdt = DateTime.Now;
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);
                    log.Add(logDets1);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(input.SSMId, input.Poscd, "BookingReceipt", log);
                }
            }
            return output;

        }


        /*Method to get Label Details*/
        public async Task<Dictionary<string, object>> GetLabelDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            Dictionary<string, object> output = new Dictionary<string, object>();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");

                //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id='" + SSMId + "')), ','))  ;";
                string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_grp_mast WHERE pos_grp_id IN (SELECT pos_grp_id FROM wkg_pos_ssm_config WHERE ssm_id=@SSMId)), ','))  ;";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable lang_dt = ds.Tables[0];
                DataTable dtl_dt = new DataTable();


                for (int i = 0; i < lang_dt.Rows.Count; i++)
                {
                    dbParamters.Add($"@SSMId{i}", $"{lang_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_')}");
                    /*Getting language related data from wkg_lang_data_mast table based on the available language*/
                    //string nquery = "SELECT COUNT(*) as Row_count FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'wkg_lang_data_mast' AND COLUMN_NAME = '" + lang_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_') + "'";
                    string nquery = $"SELECT COUNT(*) as Row_count FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'wkg_lang_data_mast' AND COLUMN_NAME = @SSMId{i}";

                    DataSet ds1 = await this.DBUtils(true).GetDataSetAsync(nquery, dbParamters);
                    if (Convert.ToInt32(ds1.Tables[0].Rows[0]["Row_count"].ToString()) > 0)
                    {
                        string nquery1 = $"SELECT DISTINCT data_srl, '{ lang_dt.Rows[i]["lang_cd"].ToString()}'  lang_cd,  { lang_dt.Rows[i]["lang_cd"].ToString().Replace('-', '_') }  as data_typ_nm,TY.data_typ_cd FROM wkg_lang_data_mast DM  INNER JOIN  wkg_lang_data_typ_mast TY ON DM.data_typ_cd=TY.data_typ_cd WHERE TY.data_typ_cd IN ('Info','Lbl','Msg','UBERARENA','HTML')  ORDER BY data_srl";

                        DataSet ds2 = await this.DBUtils(true).GetDataSetAsync(nquery1, dbParamters);
                        if (ds2.Tables[0].Rows.Count > 0)
                        {
                            if (dtl_dt.Rows.Count > 0)
                            {
                                foreach (DataRow dr in ds2.Tables[0].Rows)
                                {
                                    dtl_dt.Rows.Add(dr.ItemArray);
                                }
                            }
                            else
                            {
                                dtl_dt = ds2.Tables[0];
                            }
                        }

                    }
                }
                string json = JsonConvert.SerializeObject(dtl_dt, Formatting.Indented);

                //var dc = new Dictionary<string, object>();
                //var dc1 = new Dictionary<string, object>();
                //dc1.Add("Lang", "sdssd");
                //dc.Add("Labels", dc1);

                StringBuilder jd = new StringBuilder();
                jd.Append("{");
                jd.Append("\"Labels\": [");

                Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
                for (int i = 0; i < lang_dt.Rows.Count; i++)
                {
                    int arenacnt = 0;
                    int infcnt = 0;
                    int msgcnt = 0;
                    int lblcnt = 0;
                    int htmlcnt = 0;
                    jd.Append("{");
                    jd.Append("\"Lang\":");
                    jd.Append("\""+lang_dt.Rows[i]["lang_cd"].ToString() + "\",");
                    jd.Append("\"Lbl\": {");
                    for (int j = 0; j < dtl_dt.Rows.Count; j++)
                    {
                        if (dtl_dt.Rows[j]["lang_cd"].ToString() == lang_dt.Rows[i]["lang_cd"].ToString())
                        {
                            if (dtl_dt.Rows[j]["data_typ_cd"].ToString() == "Lbl")
                            {
                                lblcnt = lblcnt + 1;
                                jd.Append("\"" + dtl_dt.Rows[j]["data_srl"].ToString() + "\":\"" + Base64Encode(dtl_dt.Rows[j]["data_typ_nm"].ToString(), EncodeRequired) + "\",");
                            }
                        }
                    }
                    if (lblcnt > 0)
                    {
                        jd = jd.Remove(jd.Length - 1, 1);
                    }
                    jd.Append("},");
                    jd.Append("\"Msg\": {");
                    for (int j = 0; j < dtl_dt.Rows.Count; j++)
                    {
                        if (dtl_dt.Rows[j]["lang_cd"].ToString() == lang_dt.Rows[i]["lang_cd"].ToString())
                        {
                            if (dtl_dt.Rows[j]["data_typ_cd"].ToString() == "Msg")
                            {
                                msgcnt = msgcnt + 1;
                                jd.Append("\"" + dtl_dt.Rows[j]["data_srl"].ToString() + "\":\"" + Base64Encode(dtl_dt.Rows[j]["data_typ_nm"].ToString(), EncodeRequired) + "\",");
                            }
                        }
                    }
                    if (msgcnt > 0)
                    {
                        jd = jd.Remove(jd.Length - 1, 1);
                    }
                    jd.Append("},");

                    jd.Append("\"Info\": {");
                    for (int j = 0; j < dtl_dt.Rows.Count; j++)
                    {
                        if (dtl_dt.Rows[j]["lang_cd"].ToString() == lang_dt.Rows[i]["lang_cd"].ToString())
                        {
                            if (dtl_dt.Rows[j]["data_typ_cd"].ToString() == "Info")
                            {
                                infcnt = infcnt + 1;
                                jd.Append("\"" + dtl_dt.Rows[j]["data_srl"].ToString() + "\":\"" + Base64Encode(dtl_dt.Rows[j]["data_typ_nm"].ToString(), EncodeRequired) + "\",");
                            }
                        }
                    }
                    if (infcnt > 0)
                    {
                        jd = jd.Remove(jd.Length - 1, 1);
                    }
                    jd.Append("},");

                    jd.Append("\"HTML\": {");
                    for (int j = 0; j < dtl_dt.Rows.Count; j++)
                    {
                        if (dtl_dt.Rows[j]["lang_cd"].ToString() == lang_dt.Rows[i]["lang_cd"].ToString())
                        {
                            if (dtl_dt.Rows[j]["data_typ_cd"].ToString() == "HTML")
                            {
                                htmlcnt = htmlcnt + 1;
                                jd.Append("\"" + dtl_dt.Rows[j]["data_srl"].ToString() + "\":\"" + Base64Encode(dtl_dt.Rows[j]["data_typ_nm"].ToString(), EncodeRequired) + "\",");
                            }
                        }
                    }
                    if (htmlcnt > 0)
                    {
                        jd = jd.Remove(jd.Length - 1, 1);
                    }
                    jd.Append("},");

                    jd.Append("\"UBERARENA\": {");
                    for (int j = 0; j < dtl_dt.Rows.Count; j++)
                    {
                        if (dtl_dt.Rows[j]["lang_cd"].ToString() == lang_dt.Rows[i]["lang_cd"].ToString())
                        {
                            if (dtl_dt.Rows[j]["data_typ_cd"].ToString() == "UBERARENA")
                            {
                                arenacnt = arenacnt + 1;
                                jd.Append("\"" + dtl_dt.Rows[j]["data_srl"].ToString() + "\":\"" + Base64Encode(dtl_dt.Rows[j]["data_typ_nm"].ToString(), EncodeRequired) + "\",");
                            }
                        }
                    }
                    if (arenacnt > 0)
                    {
                        jd = jd.Remove(jd.Length - 1, 1);
                    }
                    jd.Append("}");
                    jd.Append("},");


                    if (i == lang_dt.Rows.Count - 1)
                    {
                        jd = jd.Remove(jd.Length - 1, 1);
                    }
                }
                jd.Append("]");
                jd.Append("}");
                output = jd.ToString().ToJsonObject<Dictionary<string, object>>();
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = output.ToJsonText();
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetLabelDetails", log);
                }
                
            }
            return output;
        }


        /*Method to get DialCode Details*/
        public async Task<List<DialCode>> GetDialCode(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {
            bool hasError = false;
            var output = new List<DialCode>();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                List<DialCode> dialCodes = new List<DialCode>();
                var dbParamters = new DBParameters();
                string query = $"SELECT Cntry_cd,Cntry_desc,mj_dial_cd,mj_dial_sort from rps_cntry_mast where Act_inact_ind='A' AND ISNULL(mj_dial_cd,'') <> '' ORDER BY cntry_desc";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable dl_dt = ds.Tables[0];
                for (int i = 0; i < dl_dt.Rows.Count; i++)
                {
                    DialCode dialCode = new DialCode();
                    dialCode.name = dl_dt.Rows[i]["Cntry_desc"].ToString();
                    dialCode.dial_code = dl_dt.Rows[i]["mj_dial_cd"].ToString();
                    dialCode.code = dl_dt.Rows[i]["Cntry_cd"].ToString();
                    dialCode.order = dl_dt.Rows[i]["mj_dial_sort"].ToString();
                    dialCodes.Add(dialCode);
                }
                output = dialCodes;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetDialCode", log);
                }  
            }
            return output;
        }


        /*Method to get Transfer Hybrid Filter Details*/
        public async Task<List<TransferFilter>>TransferHybridFilter(SessionInfo sessionInfo, string Poscd, string SSMId)
        {
            bool hasError = false;
            var output = new List<TransferFilter>();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                List<TransferFilter> transferFilters = new List<TransferFilter>();
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                //string query = $"SELECT DISTINCT post_cd Avalpostcd,ISNULL(dflt_htl,0) DefaultHotel,ISNULL(dflt_arpt,0) DefaultAirport,ISNULL(eshuttle,0) Eshuttle" +
                //    $" from wkg_pos_grp_trnsfr_post_fltr FLT INNER JOIN wkg_pos_grp_mast GM ON GM.pos_grp_id = FLT.pos_grp_id" +
                //    $" INNER JOIN wkg_pos_ssm_config SM ON SM.pos_grp_id = GM.pos_grp_id where car_typ = 'B' AND FLT.act_inact_ind = 1 and ssm_id='"+SSMId+"'";
                string query = @"SELECT DISTINCT post_cd Avalpostcd,ISNULL(dflt_htl,0) DefaultHotel,ISNULL(dflt_arpt,0) DefaultAirport,ISNULL(eshuttle,0) Eshuttle
                    from wkg_pos_grp_trnsfr_post_fltr FLT INNER JOIN wkg_pos_grp_mast GM ON GM.pos_grp_id = FLT.pos_grp_id
                    INNER JOIN wkg_pos_ssm_config SM ON SM.pos_grp_id = GM.pos_grp_id where car_typ = 'B' AND FLT.act_inact_ind = 1 and ssm_id=@SSMId";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable dl_dt = ds.Tables[0];
                for (int i = 0; i < dl_dt.Rows.Count; i++)
                {
                    TransferFilter transfer = new TransferFilter();
                    transfer.Avalpostcd = dl_dt.Rows[i]["Avalpostcd"].ToString();
                    transfer.DefaultAirport = Convert.ToBoolean(dl_dt.Rows[i]["DefaultAirport"].ToString()) == true ? 1 : 0;
                    transfer.DefaultHotel = Convert.ToBoolean(dl_dt.Rows[i]["DefaultHotel"].ToString()) == true ? 1 : 0;
                    transfer.Eshuttle = Convert.ToBoolean(dl_dt.Rows[i]["Eshuttle"].ToString()) == true ? 1 : 0;
                    transferFilters.Add(transfer);
                }
                output = transferFilters;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "TransferHybridFilter", log);
                }
            }
            return output;
        }


        /*Method to get Transfer Eshuttle Filter Details*/
        public async Task<List<TransferFilter>> TransferEshuttleFilter(SessionInfo sessionInfo, string Poscd, string SSMId)
        {
            bool hasError = false; 
            var output = new List<TransferFilter>();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                List<TransferFilter> transferFilters = new List<TransferFilter>();
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMid", $"{SSMId}");
                //string query = $"SELECT DISTINCT post_cd Avalpostcd,ISNULL(dflt_htl,0) DefaultHotel,ISNULL(dflt_arpt,0) DefaultAirport,ISNULL(eshuttle,0) Eshuttle" +
                //    $" from wkg_pos_grp_trnsfr_post_fltr FLT INNER JOIN wkg_pos_grp_mast GM ON GM.pos_grp_id = FLT.pos_grp_id" +
                //    $" INNER JOIN wkg_pos_ssm_config SM ON SM.pos_grp_id = GM.pos_grp_id where car_typ = 'E' AND FLT.act_inact_ind = 1 and ssm_id='"+SSMId+"'";
                string query = @"SELECT DISTINCT post_cd Avalpostcd,ISNULL(dflt_htl,0) DefaultHotel,ISNULL(dflt_arpt,0) DefaultAirport,ISNULL(eshuttle,0) Eshuttle
                   from wkg_pos_grp_trnsfr_post_fltr FLT INNER JOIN wkg_pos_grp_mast GM ON GM.pos_grp_id = FLT.pos_grp_id
                   INNER JOIN wkg_pos_ssm_config SM ON SM.pos_grp_id = GM.pos_grp_id where car_typ = 'E' AND FLT.act_inact_ind = 1 and ssm_id=@SSMid";
                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable dl_dt = ds.Tables[0];
                for (int i = 0; i < dl_dt.Rows.Count; i++)
                {
                    TransferFilter transfer = new TransferFilter();
                    transfer.Avalpostcd = dl_dt.Rows[i]["Avalpostcd"].ToString();
                    transfer.DefaultAirport = Convert.ToBoolean(dl_dt.Rows[i]["DefaultAirport"].ToString())== true ? 1 : 0;
                    transfer.DefaultHotel = Convert.ToBoolean(dl_dt.Rows[i]["DefaultHotel"].ToString()) == true ? 1 : 0;
                    transfer.Eshuttle = Convert.ToBoolean(dl_dt.Rows[i]["Eshuttle"].ToString()) == true ? 1 : 0;
                    transferFilters.Add(transfer);
                }
                output = transferFilters;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "TransferEshuttleFilter", log);
                }                
            }
            return output;
        }


        /*Method to Update SSM Refresh Details called from signalR*/
        public async Task ReceiveMessageAsync(SessionInfo sessionInfo, string SSMId, string MessageType, bool Status)
        {
            try
            {
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@MESSAGETYPE", $"{MessageType}");
                dbParamters.Add("@STATUS", $"{Status}");
                string updtquery = "";

                if(MessageType == "REFRESHDBCONFIG")
                {                   
                    updtquery += @" UPDATE wkg_pos_ssm_config SET dstrbsn_loc_upd_dttm=GETDATE()
                                WHERE ssm_id =@SSMId";
                }
                else if (MessageType.Contains(","))
                {
                    string[] vs = MessageType.Split(',');
                    dbParamters.Add("@VS", $"{vs[1]}");
                    if (vs.Length > 1)
                    {
                        //updtquery += " Update wkg_pos_ssm_config SET ver_num='" + vs[1] + "' where ssm_id='" + SSMId + "'";
                        updtquery = @" Update wkg_pos_ssm_config SET ver_num=@VS where ssm_id=@SSMId";
                    }
                }
                else
                {
                    //updtquery += "Update wkg_pos_ssm_rfrsh_log set ssm_rfrsh_stat='" + Status + "',cmpl_dttm=GETDATE() where ssm_rfrsh_typ='" + MessageType + "' and ssm_id='" + SSMId + "' and cmpl_dttm is null; ";
                    updtquery = @"Update wkg_pos_ssm_rfrsh_log set ssm_rfrsh_stat=@STATUS,cmpl_dttm=GETDATE() where ssm_rfrsh_typ=@MESSAGETYPE and ssm_id=@SSMId and cmpl_dttm is null; ";

                    if (Status)
                    {
                        if (MessageType == "AUTORESTART")
                        {
                            //updtquery += " UPDATE wkg_pos_ssm_config SET last_rfrsh=GETDATE(),auto_rfrshd_dttm=GETDATE()  WHERE ssm_id = '" + SSMId + "';";
                            updtquery += @" UPDATE wkg_pos_ssm_config SET last_rfrsh=GETDATE(),auto_rfrshd_dttm=GETDATE()  WHERE ssm_id = @SSMId;";
                        }
                        else
                        {
                            //updtquery += " UPDATE wkg_pos_ssm_config SET rfrsh_compl=GETDATE(),last_rfrsh=GETDATE() " +
                            //    "where ssm_id = '" + SSMId + "'";
                            updtquery += @" UPDATE wkg_pos_ssm_config SET rfrsh_compl=GETDATE(),last_rfrsh=GETDATE()
                                where ssm_id =@SSMId";
                        }
                    }

                }
                this.DBUtils(true).ExecuteSqlCommand(updtquery, dbParamters);
            }
            catch (Exception ex)
            {

            }
        }

        public static string Base64Encode(string plainText, string EncodeRequired)
        {
            if (EncodeRequired.ToUpper() == "TRUE")
            {
                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
                return System.Convert.ToBase64String(plainTextBytes);
            }
            else
            {
                return plainText;
            }
        }

        public async Task<WKGPromoOutput> WKGDiscount( SessionInfo sessionInfo, WKGPromoInput input )
        {
            bool hasError = false;
            var output = new WKGPromoOutput();
            output.DiscountDtls = new List<PromoDiscountDtls>();
            output.Errors = new List<PromoError>();

            List<LogDets> log = new List<LogDets>();
            log.Add(new LogDets {
                Log_res = input.ToJsonText(),
                errordtls = "",
                Type = "Request",
                Logdt = DateTime.Now
            });
            try
            {
                var rps_discnt_rule_mast = new List<rps_discnt_rule_mast>();
                var rps_discnt_anc_dtls = new List<rps_discnt_anc_dtls>();
                var rps_supp_srv_mast = new Dictionary<string,string>();
                var supp_ancId = new List<string>();
                var dbParamters = new DBParameters();
                dbParamters.Add("@discnt_cd", input.DiscntCd);
                string query = $@"
                         select discnt_cd,act_inact_ind,discnt_frm_dt,discnt_to_dt,discnt_rule_typ,min_bskt_val,cust_cds,discnt_val,discnt_desc,discnt_typ,max_dis_prod_val from 
                         rps_discnt_rule_mast where discnt_cd=@discnt_cd 
                         AND (SELECT vrtl_cust_cd FROM wkg_cntrl_param_mast)IN(SELECT custpricetype 
                         FROM dbo.rms_fn_commasplit(cust_cds,','));

                         select discnt_cd,anc_id,discnt_ind,anc_discnt_val,adult_pax,child_pax from rps_discnt_anc_dtls where discnt_cd=@discnt_cd;

                         SELECT supp_map_id, prod_id AS anc_id FROM wkg_supp_config WHERE supp_map_id IN ('{SupplierMapId.LondonTheatreDirect}','{SupplierMapId.TUI}','{SupplierMapId.Bigbus}','{SupplierMapId.LondonPass}','{SupplierMapId.GoldenTours}','{SupplierMapId.ToothBus}','{SupplierMapId.Distribusion}');
                         
                         select srv.anc_id from 
                         rps_discnt_rule_mast rl
                         INNER JOIN rps_supp_srv_mast srv ON srv.supp_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(discnt_rule_cds,','))
                         where discnt_cd=@discnt_cd
                         AND (SELECT vrtl_cust_cd FROM wkg_cntrl_param_mast)IN(SELECT custpricetype 
                         FROM dbo.rms_fn_commasplit(cust_cds,',')) AND srv.act_inact_ind='A';
                       ";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable Qtable1 = ds.Tables[0];
                DataTable Qtable2 = ds.Tables[1];
                DataTable Qtable3 = ds.Tables[2];
                DataTable Qtable4 = ds.Tables[3];


                // Retrieving anc_id for supp_map id (3rd query)
                foreach (DataRow row in Qtable3.Rows)
                {
                    rps_supp_srv_mast.Add(row["supp_map_id"]?.ToString() ?? "", row["anc_id"]?.ToString() ?? "");
                }

                // Retrieving anc_id that is applicable for the procided promo code
                foreach (DataRow row in Qtable4.Rows)
                {
                    supp_ancId.Add(row["anc_id"]?.ToString() ?? "");
                }
                // temp collection that has differential details after pulling the missing details
                var tempDiffDtls = new List<PromoDiffDtlsTemp>();
                // all the supp_map_id's that needs to pull details from db
                var supp_map_ids = new List<string> { SupplierMapId.TUI,SupplierMapId.LondonTheatreDirect, SupplierMapId.Distribusion };
                supp_map_ids.AddRange(SupplierMapId.ventrataTours);
                // Differntial code for child and infant
                var diffList = new List<string> { "CRT","ENF" };
                var dbParamtersSupp = new DBParameters();

                int BsktitemQty = 0;
                double Bsktprice = 0;
                var groups = new Dictionary<string, PromoDiffDtlsTemp>();

                foreach (var item in input.DiffDtls)
                {
                    if (supp_map_ids.Contains(item.SuppMapId.ToUpper()))
                    {
                        dbParamtersSupp = new DBParameters();
                        dbParamtersSupp.Add("@bskt_id", item.BasketId);
                        string querySupp = string.Empty;

                        switch (item.SuppMapId.ToUpper())
                        {
                            case "GT2":
                            case "TB":
                            case "BG":
                                querySupp = @"select '1' itm_qty,tckt_sell_rate itm_price,diff.diffrt_cd  
                            from wkg_bg_bskt_tckt_dtls tckt
                            INNER JOIN rps_diffrt_mast diff ON diff.bg_unit=tckt.diff_cd
                            where bskt_id=@bskt_id;";
                                break;
                            case "TUI":
                                querySupp = @"select tckt.tckt_qty itm_qty,tckt_sell_rate itm_price,diff.diffrt_cd  
                            from wkg_tui_bskt_tckt_dtls tckt
                            INNER JOIN rps_diffrt_mast diff ON diff.tui_unit=tckt.diff_code
                            where bskt_id=@bskt_id;";
                                break;
                            case "LTD":
                                querySupp = @"select '1' itm_qty,sell_price itm_price,'ART' diffrt_cd  
                            from wkg_ltd_bskt_tckt_dtls tckt
                            where bskt_id=@bskt_id;";
                                break;
                            case "DB":
                                querySupp = @"select rsvn_psngr_pax itm_qty,CAST(ISNULL(rsvn_tot,0)/ISNULL(rsvn_psngr_pax,0) AS DECIMAL(10, 2)) itm_price,'ART' diffrt_cd  
                            from wkg_dstrbsn_rsvn_dtls tckt
                            where rsvn_id=@bskt_id;";
                                break;
                        }

                        DataSet dsSupp = await this.DBUtils(true).GetDataSetAsync(querySupp, dbParamtersSupp);
                        DataTable table = dsSupp.Tables[0];
                        // pulling details from db based on supp_map_id and bsk_id
                        foreach (DataRow row in table.Rows)
                        {
                            BsktitemQty += General.Extensions.LfConvertToInt(row["itm_qty"]?.ToString() ?? "0");
                            Bsktprice += General.Extensions.LfConvertToDouble(row["itm_price"]?.ToString() ?? "0") * General.Extensions.LfConvertToInt(row["itm_qty"]?.ToString() ?? "0");

                            string diffrtCd = row["diffrt_cd"]?.ToString() ?? "";
                            string anc_id = rps_supp_srv_mast?[item.SuppMapId] ?? "";
                            // grouping adult and child
                            UpdateGroup(groups, item.ProductIndex, row["itm_qty"]?.ToString() ?? "0", row["itm_price"]?.ToString() ?? "0", item.ProductCd, row["diffrt_cd"]?.ToString() ?? "", item.SuppMapId, item.BasketId, anc_id);
                            AddToTempDiffDtls(tempDiffDtls, item, row, anc_id);
                        }
                    }
                    else
                    {
                        BsktitemQty += General.Extensions.LfConvertToInt(item.ItemQty);
                        Bsktprice += General.Extensions.LfConvertToDouble(item.ItemPrice) * General.Extensions.LfConvertToInt(item.ItemQty);
                        string anc_id = rps_supp_srv_mast?[item.SuppMapId] ?? "";
                        // grouping adult and child
                        UpdateGroup(groups, item.ProductIndex, item.ItemQty, item.ItemPrice, item.ProductCd, item.DiffrtCd, item.SuppMapId, item.BasketId, anc_id);
                        tempDiffDtls.Add(new PromoDiffDtlsTemp {
                            ProductIndex = item.ProductIndex,
                            ProductCd = item.ProductCd,
                            ItemQty = item.ItemQty,
                            ItemPrice = item.ItemPrice,
                            DiffrtCd = item.DiffrtCd,
                            SuppMapId = item.SuppMapId,
                            BasketId = item.BasketId,
                            AncId = anc_id,
                        });
                    }
                }
                // invalid promo code condition
                if (Qtable1 != null && Qtable2 != null && Qtable1.Rows.Count == 0 && Qtable2.Rows.Count == 0)
                {
                    PromocodeAddToOutput(output, WKG.General.Common.Messages.InvalidProp,"F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd,"","","","", input.DiffDtls.FirstOrDefault().BasketId);
                    output.Errors.Add(new PromoError { ErrorText = WKG.General.Common.Messages.InvalidProp });
                    log.Add(new LogDets
                    {
                        Log_res = output.ToJsonText(),
                        errordtls = "",
                        Type = "Response",
                        Logdt = DateTime.Now
                    });
                    await ProcodesLogging(log,input.SSMId,input.Poscd, "WKGDiscount");
                    return output;
                }
                else
                {
                    // Expired promo code condition when act_inact_ind is "I"
                    if (rps_discnt_rule_mast.Any(rec => rec.discnt_cd == input.DiscntCd && rec.act_inact_ind == "I"))
                    {
                        PromocodeAddToOutput(output, General.Common.Messages.ExpiredPromo,"F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd,"","","","", input.DiffDtls.FirstOrDefault().BasketId);
                        output.Errors.Add(new PromoError { ErrorText = General.Common.Messages.ExpiredPromo });
                        log.Add(new LogDets
                        {
                            Log_res = output.ToJsonText(),
                            errordtls = "",
                            Type = "Response",
                            Logdt = DateTime.Now
                        });
                        await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                        return output;
                    }
                    // Expired promo code condition when act_inact_ind is "A" but discnt_frm_dt and discnt_frm_dt didn't meet the expiration condition
                    else if (rps_discnt_rule_mast.Any(rec => rec.discnt_cd == input.DiscntCd && rec.act_inact_ind == "A" &&
                             (rec.discnt_frm_dt != null && General.Extensions.LfConvertToDateTime(rec.discnt_frm_dt) <= DateTime.Now && General.Extensions.LfConvertToDateTime(rec.discnt_to_dt) >= DateTime.Now)))
                    {
                        PromocodeAddToOutput(output, General.Common.Messages.ExpiredPromo,"F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd,"","","","", input.DiffDtls.FirstOrDefault().BasketId);
                        output.Errors.Add(new PromoError { ErrorText = General.Common.Messages.ExpiredPromo });
                        log.Add(new LogDets
                        {
                            Log_res = output.ToJsonText(),
                            errordtls = "",
                            Type = "Response",
                            Logdt = DateTime.Now
                        });
                        await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                        return output;
                    }
                    else
                    {
                        // processing result from rps_discnt_rule_mast and rps_discnt_anc_dtls table from the first query
                        foreach (DataRow row in Qtable1.Rows)
                        {
                            rps_discnt_rule_mast.Add(new rps_discnt_rule_mast
                            {
                                discnt_cd = row["discnt_cd"]?.ToString() ?? "",
                                act_inact_ind = row["act_inact_ind"]?.ToString() ?? "",
                                discnt_frm_dt = (row["discnt_frm_dt"]?.ToString() != "" ? row["discnt_frm_dt"]?.ToString() : null),
                                discnt_to_dt = (row["discnt_to_dt"]?.ToString() != "" ? row["discnt_to_dt"]?.ToString() : null),
                                discnt_rule_typ = row["discnt_rule_typ"]?.ToString() ?? "",
                                discnt_val = row["discnt_val"]?.ToString() ?? "",
                                discnt_desc = row["discnt_desc"]?.ToString() ?? "",
                                min_bskt_val = row["min_bskt_val"]?.ToString() ?? "",
                                cust_cds = row["cust_cds"]?.ToString() ?? "",
                                discnt_typ = row["discnt_typ"]?.ToString() ?? "",
                                max_dis_prod_val = row["max_dis_prod_val"]?.ToString() ?? "",
                            });
                        }

                        foreach (DataRow row in Qtable2.Rows)
                        {
                            rps_discnt_anc_dtls.Add(new rps_discnt_anc_dtls
                            {
                                discnt_cd = row["discnt_cd"]?.ToString() ?? "",
                                anc_id = row["anc_id"]?.ToString() ?? "",
                                discnt_ind = row["discnt_ind"]?.ToString() ?? "",
                                anc_discnt_val = row["anc_discnt_val"]?.ToString() ?? "",
                                adult_pax = row["adult_pax"]?.ToString() ?? "",
                                child_pax = row["child_pax"]?.ToString() ?? "",
                            });
                        }
                        var rule = rps_discnt_rule_mast.FirstOrDefault();
                        string discountRuleType = rule?.discnt_rule_typ ?? "";
                        // for discount rule type "Supplier"
                        if (discountRuleType.ToUpper() == "S")
                        {
                            double minBskPrice = General.Extensions.LfConvertToDouble(rule?.min_bskt_val ?? "0");
                            foreach (var group in tempDiffDtls.GroupBy(rec => rec.ProductIndex))
                            {
                                var totalItemPrice = group.Sum(item => General.Extensions.LfConvertToDouble(item.ItemPrice) * General.Extensions.LfConvertToInt(item.ItemQty));
                                // grouping based on product index
                                var item = group.FirstOrDefault();

                                if (item != null && rps_supp_srv_mast[item.SuppMapId] == item.AncId && minBskPrice <= Bsktprice && supp_ancId.Contains(item.AncId))
                                {
                                    string totalDiscount = rule.discnt_typ == "F"
                                            ? rule.discnt_val
                                            : General.Extensions.LfRoundAmount($"{((General.Extensions.LfConvertToDouble(rule.discnt_val) / 100) * totalItemPrice)}");
                                    PromocodeAddToOutput(output,"", "S",item.ProductIndex, item.ProductCd, input.DiscntCd, rule.discnt_desc, rule.discnt_val, rule.discnt_typ, totalDiscount, item.BasketId);
                                }
                                else if (item != null && minBskPrice > Bsktprice && rps_supp_srv_mast[item.SuppMapId] == item.AncId)
                                {
                                    PromocodeAddToOutput(output, $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}", "F", item.ProductIndex, item.ProductCd, input.DiscntCd, rule.discnt_desc, rule.discnt_val, rule.discnt_typ, "", item.BasketId);
                                    output.Errors.Add(new PromoError { ErrorText = $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}" });
                                }
                            }
                            if (output.DiscountDtls.Any())
                            {
                                log.Add(new LogDets
                                {
                                    Log_res = output.ToJsonText(),
                                    errordtls = "",
                                    Type = "Response",
                                    Logdt = DateTime.Now
                                });
                                await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                                return output;
                            }
                            else if (!output.DiscountDtls.Any())
                            {
                                PromocodeAddToOutput(output, General.Common.Messages.NotApplicable, "F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd, "", "", "", "", input.DiffDtls.FirstOrDefault().BasketId);
                                output.Errors.Add(new PromoError { ErrorText = General.Common.Messages.NotApplicable });
                                log.Add(new LogDets
                                {
                                    Log_res = output.ToJsonText(),
                                    errordtls = "",
                                    Type = "Response",
                                    Logdt = DateTime.Now
                                });
                                await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                                return output;
                            }
                            else if (minBskPrice > Bsktprice)
                            {
                                PromocodeAddToOutput(output, $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}", "F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd, "", "", "", "", input.DiffDtls.FirstOrDefault().BasketId);
                                output.Errors.Add(new PromoError { ErrorText = $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}" });
                                log.Add(new LogDets
                                {
                                    Log_res = output.ToJsonText(),
                                    errordtls = "",
                                    Type = "Response",
                                    Logdt = DateTime.Now
                                });
                                await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                                return output;
                            }
                        }
                        // for discount rule type "Product"
                        else if (discountRuleType.ToUpper() == "P")
                        {
                            double minBskPrice = General.Extensions.LfConvertToDouble(rule?.min_bskt_val ?? "0");
                            double maxDisCountProdPrice = General.Extensions.LfConvertToDouble(rule?.max_dis_prod_val ?? "0");
                            foreach (var record in rps_discnt_anc_dtls)
                            {
                                foreach (var group in tempDiffDtls.GroupBy(rec => rec.ProductIndex))
                                {
                                    var totalItemPrice = group.Sum(item => General.Extensions.LfConvertToDouble(item.ItemPrice) * General.Extensions.LfConvertToInt(item.ItemQty));
                                    var groupDiff = group.Select(grp => new
                                    {
                                        DiffrtCd = diffList.Contains(grp.DiffrtCd)? "child": "adult",
                                        ItemQty = grp.ItemQty
                                    }).ToList();
                                    int childCount = groupDiff.Where(c => c.DiffrtCd == "child").Sum(ex => General.Extensions.LfConvertToInt(ex.ItemQty));

                                    int adultCount = groupDiff.Where(c => c.DiffrtCd == "adult").Sum(ex => General.Extensions.LfConvertToInt(ex.ItemQty));
                                    // grouping based on product index
                                    var item = group.FirstOrDefault();
                                    // condition includes if there adult pax and child pax condition is met from rps_discnt_anc_dtls table
                                    if (item != null && adultCount >= General.Extensions.LfConvertToInt(record.adult_pax) && childCount >= General.Extensions.LfConvertToInt(record.child_pax) && record.anc_id == item.AncId && minBskPrice <= Bsktprice && (maxDisCountProdPrice == 0 || maxDisCountProdPrice >= totalItemPrice))
                                    {
                                        string totalDiscount = record.discnt_ind == "F"
                                                ? record.anc_discnt_val
                                                : General.Extensions.LfRoundAmount($"{((General.Extensions.LfConvertToDouble(record.anc_discnt_val) / 100) * totalItemPrice)}");
                                        PromocodeAddToOutput(output, "", "S", item.ProductIndex, item.ProductCd, input.DiscntCd, rule.discnt_desc, record.anc_discnt_val, record.discnt_ind, totalDiscount, item.BasketId);
                                    }
                                    else if (item != null && record.anc_id == item.AncId && (adultCount < General.Extensions.LfConvertToInt(record.adult_pax) || childCount < General.Extensions.LfConvertToInt(record.child_pax)))
                                    {
                                        PromocodeAddToOutput(output, General.Common.Messages.InvalidProp, "F", item.ProductIndex, item.ProductCd, input.DiscntCd, rule.discnt_desc, record.anc_discnt_val, record.discnt_ind, "", item.BasketId);
                                        output.Errors.Add(new PromoError { ErrorText = General.Common.Messages.InvalidProp });
                                    }
                                    else if (item != null && minBskPrice > Bsktprice && record.anc_id == item.AncId)
                                    {
                                        PromocodeAddToOutput(output, $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}", "F", item.ProductIndex, item.ProductCd, input.DiscntCd, rule.discnt_desc, record.anc_discnt_val, record.discnt_ind, "", item.BasketId);
                                        output.Errors.Add(new PromoError { ErrorText = $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}" });
                                    }

                                }

                            }
                            if (output.DiscountDtls.Any())
                            {
                                log.Add(new LogDets
                                {
                                    Log_res = output.ToJsonText(),
                                    errordtls = "",
                                    Type = "Response",
                                    Logdt = DateTime.Now
                                });
                                await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                                return output;
                            }
                            else if(!output.DiscountDtls.Any())
                            {
                                PromocodeAddToOutput(output, General.Common.Messages.NotApplicable, "F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd, "", "", "", "", input.DiffDtls.FirstOrDefault().BasketId);
                                output.Errors.Add(new PromoError { ErrorText = General.Common.Messages.NotApplicable });
                                log.Add(new LogDets
                                {
                                    Log_res = output.ToJsonText(),
                                    errordtls = "",
                                    Type = "Response",
                                    Logdt = DateTime.Now
                                });
                                await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                                return output;
                            }
                            else if (minBskPrice > Bsktprice)
                            {
                                PromocodeAddToOutput(output, $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}", "F", input.DiffDtls.FirstOrDefault().ProductIndex, input.DiffDtls.FirstOrDefault().ProductCd, input.DiscntCd, "", "", "", "", input.DiffDtls.FirstOrDefault().BasketId);
                                output.Errors.Add(new PromoError { ErrorText = $"{General.Common.Messages.MinmumBskAmt}{minBskPrice}" });
                                log.Add(new LogDets
                                {
                                    Log_res = output.ToJsonText(),
                                    errordtls = "",
                                    Type = "Response",
                                    Logdt = DateTime.Now
                                });
                                await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount");
                                return output;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = ex.ToJsonText(),
                    errordtls = ex.Message,
                    Type = "Error",
                    Logdt = DateTime.Now
                });

                output.Errors.Add(new PromoError { ErrorText = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.Add(new LogDets
                    {
                        Log_res = output.ToJsonText(),
                        errordtls = "",
                        Type = "Response",
                        Logdt = DateTime.Now
                    });
                    await ProcodesLogging(log, input.SSMId, input.Poscd, "WKGDiscount", true);
                }
            }
            return output;
        }

        private void PromocodeAddToOutput( WKGPromoOutput output, string Message, string Status, string ProductIndex, string ProductCd, string DiscountCd, string DiscountDesc, string DiscountValue, string DiscountType, string TotalDiscount, string BasketId )
        {
            output.DiscountDtls.Add(new PromoDiscountDtls
            {
                Message = Message,
                Status = Status,
                ProductIndex = ProductIndex,
                ProductCd = ProductCd,
                DiscountCd = DiscountCd,
                DiscountDesc = DiscountDesc,
                DiscountValue = DiscountValue,
                DiscountType = DiscountType,
                TotalDiscount = TotalDiscount,
                BasketId = BasketId
            });
        }

        private async Task ProcodesLogging(List<LogDets> log, string SSMId, string Poscd, string logName, bool hasError = false )
        {
            if (enableDbLog == "Y" || hasError)
            {
                var tourser = this.GetService<ISSMLogService>();
                await tourser.AddLogDetails(SSMId, Poscd, logName, log);
            }
        }

        private void UpdateGroup( Dictionary<string, PromoDiffDtlsTemp> groups, string key, string itemQty, string itemPrice, string productCd, string diffrtCd, string suppMapId, string basketId, string ancId )
        {
            if (groups.ContainsKey(key))
            {
                groups[key].ItemQty = $"{General.Extensions.LfConvertToInt(groups[key].ItemQty) + General.Extensions.LfConvertToInt(itemQty)}";
                groups[key].ItemPrice = $"{General.Extensions.LfConvertToDouble(groups[key].ItemPrice) + General.Extensions.LfConvertToDouble(itemPrice)}";
            }
            else
            {
                groups.Add(key, new PromoDiffDtlsTemp
                {
                    ItemQty = itemQty,
                    ItemPrice = itemPrice,
                    ProductIndex = key,
                    ProductCd = productCd,
                    DiffrtCd = diffrtCd,
                    SuppMapId = suppMapId,
                    BasketId = basketId,
                    AncId = ancId,
                });
            }
        }

        private void AddToTempDiffDtls( List<PromoDiffDtlsTemp> tempDiffDtls, PromoDiffDtls item, DataRow row , string anc_id )
        {
            tempDiffDtls.Add(new PromoDiffDtlsTemp
            {
                ProductIndex = item.ProductIndex,
                ProductCd = item.ProductCd,
                ItemQty = row["itm_qty"]?.ToString() ?? "",
                ItemPrice = row["itm_price"]?.ToString() ?? "",
                DiffrtCd = row["diffrt_cd"]?.ToString() ?? "",
                SuppMapId = item.SuppMapId,
                BasketId = item.BasketId,
                AncId = anc_id
            });
        }

        /*Method to get GoldenTours Details*/
        public async Task<GoldenToursDetails> GetGoldenToursDetails( SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired )
        {
            bool hasError = false;
            var output = new GoldenToursDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                string whereClause = string.Empty;
                var tdy = DateTime.Today.ToString("dd-MMM-yyyy");
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", SupplierMapId.GoldenTours);

                string cityQuery = @"SELECT ISNULL(tui_city_cds,'') tui_city_cds FROM wkg_pos_grp_mast grp 
                                     INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id = grp.pos_grp_id
                                     where ssm.ssm_id = @SSMId;";

                string cityCds = await DBUtils(true).GetEntityDataAsync<string>(cityQuery, dbParamters,r=> r.GetValue<string>("tui_city_cds"));
                
                dbParamters.Add("@cty_cd", cityCds);
                if (!string.IsNullOrEmpty(cityCds))
                {
                    whereClause = string.Join(" OR ", cityCds.Split(',').Select(cd => $"pcty.wkg_city_cds LIKE CONCAT('%','{cd}','%')"));
                }

                string query = $@"
                                 SELECT ISNULL(cncl_plcy,'') AS gt_cncl_plcy, ISNULL(cncl_rfnd,0) AS gt_cncl_rfnd, ISNULL(max_tckts_allwd,6) AS gt_max_tckts,
                                 ISNULL(aval_mnts_for,0) AS gt_aval_mnts_for  FROM wkg_supp_config WHERE supp_map_id = @supp_map_id;
                                 
                                 SELECT DISTINCT P.vntrt_prod_id bg_prod_id,P.vntrt_prod_nam bg_prod_nam,P.vntrt_prod_dtls bg_prod_dtls,
                                 P.act_inact_ind,P.vntrt_prod_aval bg_prod_aval,
                                 CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam,ovrd.cncl_plcy,ovrd.cncl_rfnd,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ
                                 FROM wkg_vntrt_prod_dtl P
                                 INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd=p.vntrt_prod_cty_cd AND tcty.supp_map_id = @supp_map_id
                                 LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId
                                 INNER JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_img_dtls I ON P.vntrt_prod_id=I.prod_id AND I.supp_map_id=@supp_map_id and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.vntrt_prod_id AND ovrd.supp_map_id=@supp_map_id
                                 LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1
                                 LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.prod_id=p.vntrt_prod_id AND
                                 pcty.supp_map_id=@supp_map_id AND
                                 ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                                 {(string.IsNullOrEmpty(whereClause) ? "" : $@"AND ((ISNULL(pcty.wkg_city_cds,'') = '' OR ({whereClause})))")})
                                 where ISNULL(P.act_inact_ind,0)=1 and ISNULL(PE.act_inact_ind,1)=1 and ISNULL(P.vntrt_prod_aval,0)=1
                                 and ISNULL(PE.act_inact_ind,1)=1 AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(@cty_cd,''), ',')))
                                 OR (pcty.wkg_city_cds IS NOT NULL {(string.IsNullOrEmpty(whereClause) ? "" : $@"OR ({whereClause})")}))
                                 AND P.supp_map_id=@supp_map_id AND ISNULL(pcty.act_inact_ind,P.act_inact_ind)=1;
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config 
                                 where supp_map_id=@supp_map_id;
                                 
                                 SELECT ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON 
                                 cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id 
                                 WHERE ssm.ssm_id=@SSMId;";



                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable hmpg_dt = ds.Tables[0];
                DataTable prd_dt = ds.Tables[1];
                DataTable cnf_dt = ds.Tables[2];
                DataTable pos_grp = ds.Tables[3];

                GoldenToursDetails GT_det = new GoldenToursDetails();
                GT_det.SuppMapId = SupplierMapId.GoldenTours;
                List<GT_Tour> GT_Tour_lst = new List<GT_Tour>();
                List<GT_ProdDtls> GT_ProdDtls_lst = new List<GT_ProdDtls>();
                GT_Tour Tour = new GT_Tour();
                GT_Product gt_product = new GT_Product();
                gt_product.gt_max_tckts = hmpg_dt.Rows[0]["gt_max_tckts"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["gt_max_tckts"].ToString(), EncodeRequired);
                gt_product.AvalMntsFor = hmpg_dt.Rows[0]["gt_aval_mnts_for"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["gt_aval_mnts_for"].ToString(), EncodeRequired);
                if (cnf_dt.Rows.Count > 0)
                {
                    gt_product.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                    gt_product.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                }
                for (int j = 0; j < prd_dt.Rows.Count; j++)
                {
                    GT_ProdDtls product = new GT_ProdDtls();
                    List<GTpickupPoints> pickups = new List<GTpickupPoints>();
                    Tour.Lang = "en-GB";
                    product.id = Base64Encode(prd_dt.Rows[j]["bg_prod_id"].ToString(), EncodeRequired);
                    product.title = Base64Encode(prd_dt.Rows[j]["bg_prod_nam"].ToString(), EncodeRequired);
                    Ventrata goldentours = JsonConvert.DeserializeObject<Ventrata>(prd_dt.Rows[j]["bg_prod_dtls"].ToString());
                    product.description = goldentours.description == null ? "" : Base64Encode(goldentours.description.ToString(), EncodeRequired);
                    product.shortDescription = goldentours.shortDescription == null ? "" : Base64Encode(goldentours.shortDescription.ToString(), EncodeRequired);
                    product.cover_image_url = goldentours.coverImageUrl == null ? "" : Base64Encode(goldentours.coverImageUrl.ToString(), EncodeRequired);
                    product.cover_image_url = (prd_dt.Rows[j]["img_nam"].ToString() == null || prd_dt.Rows[j]["img_nam"].ToString() == "") ? "" : Base64Encode("gt/" + prd_dt.Rows[j]["img_nam"].ToString(), EncodeRequired);
                    product.CancellationPolicy = (prd_dt.Rows[j]["cncl_plcy"].ToString() == null || prd_dt.Rows[j]["cncl_plcy"].ToString() == "") ? ((hmpg_dt.Rows[0]["gt_cncl_plcy"].ToString() == null || hmpg_dt.Rows[0]["gt_cncl_plcy"].ToString() == "") ? "" : Base64Encode(hmpg_dt.Rows[0]["gt_cncl_plcy"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["cncl_plcy"].ToString(), EncodeRequired);
                    product.OnlineCancellationPolicy = goldentours.cancellationPolicy == null ? "" : Base64Encode(goldentours.cancellationPolicy, EncodeRequired);
                    product.CancelRefund = (prd_dt.Rows[j]["cncl_rfnd"].ToString() == null || prd_dt.Rows[j]["cncl_rfnd"].ToString() == "") ? hmpg_dt.Rows[0]["gt_cncl_rfnd"].ToString() == null ? "0" : Base64Encode(hmpg_dt.Rows[0]["gt_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired) : Base64Encode(prd_dt.Rows[j]["cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    product.availabilityType = Base64Encode(goldentours.availabilityType, EncodeRequired);

                    List<string> strings = goldentours.inclusions;
                    List<string> new_strings = new List<string>();
                    for (var r = 0; r < strings.Count; r++)
                    {
                        string[] tokens = strings[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }
                    List<string> strings_ex = goldentours.exclusions;
                    List<string> new_strings_ex = new List<string>();
                    for (var r = 0; r < strings_ex.Count; r++)
                    {
                        string[] tokens = strings_ex[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings_ex.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }
                    List<string> strings_hg = goldentours.highlights;
                    List<string> new_strings_hg = new List<string>();
                    for (var r = 0; r < strings_hg.Count; r++)
                    {
                        string[] tokens = strings_hg[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings_hg.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }

                    product.included = new_strings;
                    product.excluded = new_strings_ex;
                    product.highlights = new_strings_hg;
                    product.instantConfirmation = Base64Encode(goldentours.instantConfirmation.ToString(), EncodeRequired);
                    product.instantDelivery = Base64Encode(goldentours.instantDelivery.ToString(), EncodeRequired);
                    List<Option> _options = new List<Option>();
                    _options = goldentours.options;
                    foreach (var option in _options)
                    {
                        //if (option.Default == true)
                        //{
                            if (option.duration != null)
                            {
                                product.duration = Base64Encode(option.duration.ToString(), EncodeRequired);
                            }
                        //}
                    }
                    var optionList = new List<GT_option>();
                    List<GT_units> unitsLst = new List<GT_units>();
                    foreach (var t in _options)
                    {
                        foreach (var u in t.units)
                        {
                            GT_units units = new GT_units();
                            units.id = Base64Encode(u.id.ToString(), EncodeRequired);
                            units.internalName = Base64Encode(u.internalName.ToString(), EncodeRequired);
                            units.minAge = Base64Encode(u.restrictions.minAge.ToString(), EncodeRequired);
                            units.maxAge = Base64Encode(u.restrictions.maxAge.ToString(), EncodeRequired);
                            units.paxCount = Base64Encode(u.restrictions.paxCount.ToString(), EncodeRequired);
                            if (u.pricingFrom != null)
                            {
                                foreach (var h in u.pricingFrom)
                                {
                                    if (pos_grp.Rows.Count > 0 && pos_grp.Rows[0]["crncy_cd"].ToString() == h.currency)
                                    {
                                        units.Price = Base64Encode(WKG.General.Extensions.LfRoundAmount(((h.retail / Math.Pow(10, h.currencyPrecision)).ToString())), EncodeRequired);
                                    }
                                }
                            }
                            unitsLst.Add(units);
                        }
                        optionList.Add(new GT_option { id = Base64Encode(t.id, EncodeRequired), name = Base64Encode(t.title, EncodeRequired), units = unitsLst.DeepClone() });
                        unitsLst.Clear();
                        if (t.pickupPoints != null)
                        {
                            foreach (var p in t.pickupPoints)
                            {
                                GTpickupPoints pickupPoints = new GTpickupPoints();
                                pickupPoints.id = p.id == null ? "" : Base64Encode(p.id.ToString(), EncodeRequired);
                                pickupPoints.name = p.name == null ? "" : Base64Encode(p.name.ToString(), EncodeRequired);
                                pickupPoints.address = p.address == null ? "" : Base64Encode(p.address.ToString(), EncodeRequired);
                                pickupPoints.latitude = p.latitude.ToString() == null ? "" : Base64Encode(p.latitude.ToString(), EncodeRequired);
                                pickupPoints.longitude = p.longitude.ToString() == null ? "" : Base64Encode(p.longitude.ToString(), EncodeRequired);
                                pickupPoints.street = p.street == null ? "" : Base64Encode(p.street, EncodeRequired);
                                pickupPoints.postalCode = p.postalCode == null ? "" : Base64Encode(p.postalCode.ToString(), EncodeRequired);
                                pickups.Add(pickupPoints);
                            }

                        }
                    }

                    product.pickupPoints = pickups;
                    product.latitude = goldentours.destination.latitude == null ? "" : Base64Encode(goldentours.destination.latitude.ToString(), EncodeRequired);
                    product.longitude = goldentours.destination.longitude == null ? "" : Base64Encode(goldentours.destination.longitude.ToString(), EncodeRequired);
                    product.BookingFee = (prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee"].ToString(), EncodeRequired);
                    product.BookingFeeType = (prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
                    product.options = optionList;
                    GT_ProdDtls_lst.Add(product);
                }
                gt_product.ProdDtls = GT_ProdDtls_lst;
                Tour.Product = gt_product;
                GT_Tour_lst.Add(Tour);
                GT_det.Tour = GT_Tour_lst;
                output = GT_det;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<GTError> { new GTError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    log.Add(logDets);
                    var tourser = this.GetService<ISSMLogService>();   
                    
                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    await tourser.AddLogDetails(SSMId, Poscd, "GetBigBusDetails", log);
                }
            }
            return output;
        }

        /*Method to get ToothBus Details*/
        public async Task<ToothBusDetails> GetToothBusDetails( SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired )
        {
            bool hasError = false;
            var output = new ToothBusDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                string whereClause = string.Empty;
                var tdy = DateTime.Today.ToString("dd-MMM-yyyy");
                var dbParamters = new DBParameters();
                dbParamters.Add("@SSMId", $"{SSMId}");
                dbParamters.Add("@supp_map_id", SupplierMapId.ToothBus);

                string cityQuery = @"SELECT ISNULL(tui_city_cds,'') tui_city_cds FROM wkg_pos_grp_mast grp 
                                     INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id = grp.pos_grp_id
                                     where ssm.ssm_id = @SSMId;";

                string cityCds = await DBUtils(true).GetEntityDataAsync<string>(cityQuery, dbParamters, r => r.GetValue<string>("tui_city_cds"));

                dbParamters.Add("@cty_cd", cityCds);
                if (!string.IsNullOrEmpty(cityCds))
                {
                    whereClause = string.Join(" OR ", cityCds.Split(',').Select(cd => $"pcty.wkg_city_cds LIKE CONCAT('%','{cd}','%')"));
                }

                string query = $@"
                                 SELECT ISNULL(cncl_plcy,'') AS tb_cncl_plcy, ISNULL(cncl_rfnd,0) AS tb_cncl_rfnd, ISNULL(max_tckts_allwd,6) AS tb_max_tckts,
                                 ISNULL(aval_mnts_for,0) AS tb_aval_mnts_for  FROM wkg_supp_config WHERE supp_map_id = @supp_map_id;
                                 
                                 SELECT DISTINCT P.vntrt_prod_id bg_prod_id,P.vntrt_prod_nam bg_prod_nam,P.vntrt_prod_dtls bg_prod_dtls,
                                 P.act_inact_ind,P.vntrt_prod_aval bg_prod_aval,
                                 CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam,ovrd.cncl_plcy,ovrd.cncl_rfnd,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ
                                 FROM wkg_vntrt_prod_dtl P
                                 INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd=p.vntrt_prod_cty_cd AND tcty.supp_map_id = @supp_map_id
                                 LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId
                                 INNER JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_img_dtls I ON P.vntrt_prod_id=I.prod_id AND I.supp_map_id=@supp_map_id and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.vntrt_prod_id AND ovrd.supp_map_id=@supp_map_id
                                 LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1
                                 LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.prod_id=p.vntrt_prod_id AND
                                 pcty.supp_map_id=@supp_map_id AND
                                 ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                                 {(string.IsNullOrEmpty(whereClause) ? "" : $@"AND ((ISNULL(pcty.wkg_city_cds,'') = '' OR ({whereClause})))")})
                                 where ISNULL(P.act_inact_ind,0)=1 and ISNULL(PE.act_inact_ind,1)=1 and ISNULL(P.vntrt_prod_aval,0)=1
                                 and ISNULL(PE.act_inact_ind,1)=1 AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(@cty_cd,''), ',')))
                                 OR (pcty.wkg_city_cds IS NOT NULL {(string.IsNullOrEmpty(whereClause) ? "" : $@"OR ({whereClause})")}))
                                 AND P.supp_map_id=@supp_map_id AND ISNULL(pcty.act_inact_ind,P.act_inact_ind)=1;
                                 
                                 SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config 
                                 where supp_map_id=@supp_map_id;
                                 
                                 SELECT ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON 
                                 cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id 
                                 WHERE ssm.ssm_id=@SSMId;";



                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
                DataTable hmpg_dt = ds.Tables[0];
                DataTable prd_dt = ds.Tables[1];
                DataTable cnf_dt = ds.Tables[2];
                DataTable pos_grp = ds.Tables[3];

                ToothBusDetails TB_det = new ToothBusDetails();
                TB_det.SuppMapId = SupplierMapId.ToothBus;
                List<TB_Tour> TB_Tour_lst = new List<TB_Tour>();
                List<TB_ProdDtls> TB_ProdDtls_lst = new List<TB_ProdDtls>();
                TB_Tour Tour = new TB_Tour();
                TB_Product tb_product = new TB_Product();
                tb_product.tb_max_tckts = hmpg_dt.Rows[0]["tb_max_tckts"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["tb_max_tckts"].ToString(), EncodeRequired);
                tb_product.AvalMntsFor = hmpg_dt.Rows[0]["tb_aval_mnts_for"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["tb_aval_mnts_for"].ToString(), EncodeRequired);
                if (cnf_dt.Rows.Count > 0)
                {
                    tb_product.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
                    tb_product.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
                }
                for (int j = 0; j < prd_dt.Rows.Count; j++)
                {
                    TB_ProdDtls product = new TB_ProdDtls();
                    List<TBpickupPoints> pickups = new List<TBpickupPoints>();
                    Tour.Lang = "en-GB";
                    product.id = Base64Encode(prd_dt.Rows[j]["bg_prod_id"].ToString(), EncodeRequired);
                    product.title = Base64Encode(prd_dt.Rows[j]["bg_prod_nam"].ToString(), EncodeRequired);
                    Ventrata toothbus = JsonConvert.DeserializeObject<Ventrata>(prd_dt.Rows[j]["bg_prod_dtls"].ToString());
                    product.description = toothbus.description == null ? "" : Base64Encode(toothbus.description.ToString(), EncodeRequired);
                    product.shortDescription = toothbus.shortDescription == null ? "" : Base64Encode(toothbus.shortDescription.ToString(), EncodeRequired);
                    product.cover_image_url = toothbus.coverImageUrl == null ? "" : Base64Encode(toothbus.coverImageUrl.ToString(), EncodeRequired);
                    product.cover_image_url = (prd_dt.Rows[j]["img_nam"].ToString() == null || prd_dt.Rows[j]["img_nam"].ToString() == "") ? "" : Base64Encode("tb/" + prd_dt.Rows[j]["img_nam"].ToString(), EncodeRequired);
                    product.CancellationPolicy = (prd_dt.Rows[j]["cncl_plcy"].ToString() == null || prd_dt.Rows[j]["cncl_plcy"].ToString() == "") ? ((hmpg_dt.Rows[0]["tb_cncl_plcy"].ToString() == null || hmpg_dt.Rows[0]["tb_cncl_plcy"].ToString() == "") ? "" : Base64Encode(hmpg_dt.Rows[0]["tb_cncl_plcy"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["cncl_plcy"].ToString(), EncodeRequired);
                    product.OnlineCancellationPolicy = toothbus.cancellationPolicy == null ? "" : Base64Encode(toothbus.cancellationPolicy, EncodeRequired);
                    product.CancelRefund = (prd_dt.Rows[j]["cncl_rfnd"].ToString() == null || prd_dt.Rows[j]["cncl_rfnd"].ToString() == "") ? hmpg_dt.Rows[0]["tb_cncl_rfnd"].ToString() == null ? "0" : Base64Encode(hmpg_dt.Rows[0]["tb_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired) : Base64Encode(prd_dt.Rows[j]["cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
                    product.availabilityType = Base64Encode(toothbus.availabilityType, EncodeRequired);

                    List<string> strings = toothbus.inclusions;
                    List<string> new_strings = new List<string>();
                    for (var r = 0; r < strings.Count; r++)
                    {
                        string[] tokens = strings[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }
                    List<string> strings_ex = toothbus.exclusions;
                    List<string> new_strings_ex = new List<string>();
                    for (var r = 0; r < strings_ex.Count; r++)
                    {
                        string[] tokens = strings_ex[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings_ex.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }
                    List<string> strings_hg = toothbus.highlights;
                    List<string> new_strings_hg = new List<string>();
                    for (var r = 0; r < strings_hg.Count; r++)
                    {
                        string[] tokens = strings_hg[r].Split(',');
                        if (tokens.Any())
                        {
                            new_strings_hg.Add(Base64Encode(tokens[0], EncodeRequired));
                        }
                    }

                    product.included = new_strings;
                    product.excluded = new_strings_ex;
                    product.highlights = new_strings_hg;
                    product.instantConfirmation = Base64Encode(toothbus.instantConfirmation.ToString(), EncodeRequired);
                    product.instantDelivery = Base64Encode(toothbus.instantDelivery.ToString(), EncodeRequired);
                    List<Option> _options = new List<Option>();
                    _options = toothbus.options;
                    foreach (var option in _options)
                    {
                        //if (option.Default == true)
                        //{
                            if (option.duration != null)
                            {
                                product.duration = Base64Encode(option.duration.ToString(), EncodeRequired);
                            }
                        //}
                    }
                    var optionList = new List<TB_option>();
                    List<TB_units> unitsLst = new List<TB_units>();
                    foreach (var t in _options)
                    {
                        foreach (var u in t.units)
                        {
                            TB_units units = new TB_units();
                            units.id = Base64Encode(u.id.ToString(), EncodeRequired);
                            units.internalName = Base64Encode(u.internalName.ToString(), EncodeRequired);
                            units.minAge = Base64Encode(u.restrictions.minAge.ToString(), EncodeRequired);
                            units.maxAge = Base64Encode(u.restrictions.maxAge.ToString(), EncodeRequired);
                            units.paxCount = Base64Encode(u.restrictions.paxCount.ToString(), EncodeRequired);
                            if (u.pricingFrom != null)
                            {
                                foreach (var h in u.pricingFrom)
                                {
                                    if (pos_grp.Rows.Count > 0 && pos_grp.Rows[0]["crncy_cd"].ToString() == h.currency)
                                    {
                                        units.Price = Base64Encode(WKG.General.Extensions.LfRoundAmount(((h.retail / Math.Pow(10, h.currencyPrecision)).ToString())), EncodeRequired);
                                    }
                                }
                            }
                            unitsLst.Add(units);
                        }
                        optionList.Add(new TB_option { id = Base64Encode(t.id, EncodeRequired), name = Base64Encode(t.title, EncodeRequired), units = unitsLst.DeepClone() });
                        unitsLst.Clear();
                        if (t.pickupPoints != null)
                        {
                            foreach (var p in t.pickupPoints)
                            {
                                TBpickupPoints pickupPoints = new TBpickupPoints();
                                pickupPoints.id = p.id == null ? "" : Base64Encode(p.id.ToString(), EncodeRequired);
                                pickupPoints.name = p.name == null ? "" : Base64Encode(p.name.ToString(), EncodeRequired);
                                pickupPoints.address = p.address == null ? "" : Base64Encode(p.address.ToString(), EncodeRequired);
                                pickupPoints.latitude = p.latitude.ToString() == null ? "" : Base64Encode(p.latitude.ToString(), EncodeRequired);
                                pickupPoints.longitude = p.longitude.ToString() == null ? "" : Base64Encode(p.longitude.ToString(), EncodeRequired);
                                pickupPoints.street = p.street == null ? "" : Base64Encode(p.street.ToString(), EncodeRequired);
                                pickupPoints.postalCode = p.postalCode == null ? "" : Base64Encode(p.postalCode.ToString(), EncodeRequired);
                                pickups.Add(pickupPoints);
                            }

                        }
                    }

                    product.pickupPoints = pickups;
                    product.latitude = toothbus.destination.latitude == null ? "" : Base64Encode(toothbus.destination.latitude.ToString(), EncodeRequired);
                    product.longitude = toothbus.destination.longitude == null ? "" : Base64Encode(toothbus.destination.longitude.ToString(), EncodeRequired);
                    product.BookingFee = (prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee"].ToString(), EncodeRequired);
                    product.BookingFeeType = (prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
                    product.options = optionList;
                    TB_ProdDtls_lst.Add(product);
                }
                tb_product.ProdDtls = TB_ProdDtls_lst;
                Tour.Product = tb_product;
                TB_Tour_lst.Add(Tour);
                TB_det.Tour = TB_Tour_lst;
                output = TB_det;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = JsonConvert.SerializeObject(output);
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;
                output.Errors = new List<TBError> { new TBError { ErrorText = ex.Message } };
                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    log.Add(logDets);


                    /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
                    var tourser = this.GetService<ISSMLogService>();
                    await tourser.AddLogDetails(SSMId, Poscd, "GetBigBusDetails", log);
                }
            }
            return output;
        }

        /*Method to get Category screen Details*/
        public async Task<TourCategoryDetails> TourCategories( SessionInfo sessionInfo, string Poscd, string SSMId, string Langcd, string EncodeRequired )
        {
            bool hasError = false;
            var output = new TourCategoryDetails();
            var logDets = new LogDets();
            try
            {
                string langcd = Langcd.ToLower();
                string engb = General.WkgConfig.ENGBLangCd.ToLower();
                string selector = Langcd.Replace('-', '_');
                var dbParamters = new DBParameters();
                dbParamters.Add("@ssm_id", SSMId);
                dbParamters.Add("@lang_cd", Langcd);
                string query = @$"SELECT DISTINCT tour_ctgry_id,ISNULL(wkg.sort_ordr,9999) sort_ordr,ldata.{selector}
                                    FROM wkg_tour_ctgry wkg
                                    INNER JOIN wkg_lang_data ldata ON ldata.data_srl=wkg.lang_data_srl AND data_typ_cd='CTGRY'
                                    INNER JOIN 
                                    (SELECT wkg_ctgry_ids FROM wkg_tui_ctgry tui WHERE act_inact_ind=1 AND ISNULL(tui_ctgry_aval,0)=1
                                    UNION ALL
                                    SELECT wkg_ctgry_ids FROM wkg_vntrt_ctgry WHERE act_inact_ind=1 AND ISNULL(vntrt_ctgry_aval,0)=1
                                    ) t
                                    ON wkg.tour_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(t.wkg_ctgry_ids,''), ','))
                                    WHERE ISNULL(wkg.act_inact_ind,0)=1 AND ldata.en_GB <> 'other' AND ldata.{selector} <> ''                               
                                    UNION ALL
                                    SELECT DISTINCT tour_ctgry_id,ISNULL(wkg.sort_ordr,9999) sort_ordr,ldata.{selector}
                                    FROM wkg_tour_ctgry wkg
                                    INNER JOIN wkg_lang_data ldata ON ldata.data_srl=wkg.lang_data_srl AND data_typ_cd='CTGRY'
                                    where ISNULL(wkg.act_inact_ind,0)=1 AND ldata.en_GB='other' AND ldata.{selector} <> ''
                                    ORDER BY sort_ordr;

                                    SELECT DISTINCT tour_ctgry_id
                                    FROM wkg_tour_ctgry wkg
                                    INNER JOIN wkg_lang_data ldata ON ldata.data_srl=wkg.lang_data_srl AND data_typ_cd='CTGRY'
                                    where ISNULL(wkg.act_inact_ind,0)=1 AND ldata.en_GB='other';

                                    SELECT ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd,ISNULL(tui_city_cds,'') tui_city_cds FROM wkg_pos_grp_mast grp 
                                    INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') 
                                    INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id WHERE ssm.ssm_id=@ssm_id;
                                    ";
                DataSet ds = await DBUtils(true).GetDataSetAsync(query, dbParamters);
                var table1 = ds.Tables[0];
                var table2 = ds.Tables[1];
                var table3 = ds.Tables[2];
                string currencyCd = table3.Rows[0]["crncy_cd"].ToString();
                string cityCds = table3.Rows[0]["tui_city_cds"].ToString();
                var products = new List<TourCategoryProductModel>();
                if(langcd == engb)
                {
                    var tasks = new List<Task<List<TourCategoryProductModel>>> { TUITourCategoryProducts(SSMId, Langcd) };
                    foreach (string supp_map_id in SupplierMapId.ventrataTours)
                    {
                        tasks.Add(VentraTourCategoryProducts(supp_map_id, SSMId, currencyCd, cityCds));
                    }
                    await Task.WhenAll(tasks);
                    foreach(var task in tasks)
                    {
                        products.AddRange(task.Result);
                    }
                }
                else
                {
                    var tuiProds = await TUITourCategoryProducts(SSMId, Langcd);
                    products.AddRange(tuiProds);
                }
                var lookup = new HashSet<string>();
                string defaultCategory = table2.Rows[0]["tour_ctgry_id"]?.ToString() ?? string.Empty;
                foreach (var item in products)
                {
                    if (!string.IsNullOrEmpty(item?.SuppMapId))
                    {
                        var suppMapId = item.SuppMapId ?? string.Empty;
                        string prodId = item.id ?? string.Empty;
                        string ProdName = item.prod_nam ?? string.Empty;
                        if (langcd == engb)
                        {
                            var rule = item.wkg_markup_typ ?? string.Empty;
                            var markUp = item.wkg_markup ?? string.Empty;
                            var categories = !string.IsNullOrEmpty(item.ctgry_ids)  ? item.ctgry_ids : defaultCategory;
                            if (!string.IsNullOrEmpty(categories))
                            {
                                lookup.UnionWith(categories.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                            }
                            var temp = new TourCategoryProduct
                            {
                                Id = Base64Encode(prodId, EncodeRequired),
                                SId = Base64Encode(suppMapId, EncodeRequired),
                                N = Base64Encode(ProdName, EncodeRequired),
                                D = Base64Encode(item.description ?? string.Empty, EncodeRequired),
                                I = Base64Encode(item.img_nam ?? string.Empty, EncodeRequired),
                                F = Base64Encode(item.prod_featrd ?? string.Empty, EncodeRequired),
                                ES = Base64Encode(item.excptn_sort ?? string.Empty, EncodeRequired),
                                OS = Base64Encode(item.ovrd_sort ?? string.Empty, EncodeRequired),
                                CIds = Base64Encode(categories, EncodeRequired),
                            };
                            if (rule == "F")
                            {
                                var price = Convert.ToDecimal(item.price ?? string.Empty) + Convert.ToDecimal(!string.IsNullOrEmpty(markUp) ? markUp : "0");
                                temp.P = Base64Encode(price.ToString("F2"), EncodeRequired);
                            }
                            else
                            {
                                var price = (Convert.ToDecimal(item.price) + (Convert.ToDecimal(!string.IsNullOrEmpty(markUp) ? markUp : "0") * Convert.ToDecimal(item.price)) / 100);
                                temp.P = Base64Encode(price.ToString("F2"), EncodeRequired);
                            }
                            output.Products.Add(temp);
                        }
                        else
                        {
                            output.OtherLangProducts.Add($"{prodId}|{suppMapId}",new OtherLangProduct
                            {
                                N = Base64Encode(ProdName ?? string.Empty, EncodeRequired),
                                D = Base64Encode(item.description ?? string.Empty, EncodeRequired)
                            });
                        }
                    }
                }
                foreach (DataRow row in table1.Rows)
                {
                    string category = row["tour_ctgry_id"]?.ToString() ?? string.Empty;
                    if (!lookup.Contains(category)) continue;

                    output.Categories.Add(new TourCategory
                    {
                        CId = Base64Encode(category, EncodeRequired),
                        N = Base64Encode(row[selector]?.ToString() ?? string.Empty, EncodeRequired)
                    });
                }
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = output.ToJsonText();
                logDets.errordtls = string.Empty;
            }
            catch(Exception ex)
            {
                hasError = true;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = string.Empty;
                logDets.errordtls = ex.ToJsonText();
                output.Errors.Add(new TourCategoryError { ErrorText = ex.Message});
                Logger.LogError(ex, $"SSMService.TourCategories-{Langcd}, Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var log = new List<LogDets> { logDets };
                    var tourser = GetService<ISSMLogService>();
                    await tourser.AddLogDetails(SSMId, Poscd, $"SSMService.TourCategories-{Langcd}", log);
                }
            }
            return output;
        }

        private async Task<List<TourCategoryProductModel>> VentraTourCategoryProducts(string SuppMapId,string SSMId, string currencyCd,string cityCds )
        {
            var dbParamtersProd = new DBParameters();
            dbParamtersProd.Add("@ssm_id", SSMId);
            dbParamtersProd.Add("@supp_map_id", SuppMapId);
            string whereClause = string.Empty;
            dbParamtersProd.Add("@cty_cd", cityCds);
            if (!string.IsNullOrEmpty(cityCds))
            {
                whereClause = string.Join(" OR ",cityCds.Split(',').Select(cd=> $"pcty.wkg_city_cds LIKE CONCAT('%','{cd}','%')"));
            }
            string categoryIdsSelector = string.Empty;
            //if(SupplierMapId.ToothBus == SuppMapId)
            //{
            //    categoryIdsSelector = @"(SELECT STUFF((SELECT N',' + LTRIM(RTRIM(tour_ctgry_id)) FROM wkg_tour_ctgry wkg
            //                            INNER JOIN(SELECT tui_ctgry_ids FROM wkg_supp_prod_ovrd po WHERE po.prod_id=ovrd.prod_id AND po.supp_map_id=ovrd.supp_map_id 
            //                            AND ISNULL(tui_ctgry_ids,'') <> '' ) o
            //                            ON wkg.tour_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(o.tui_ctgry_ids,''), ','))
            //                            FOR XML PATH(''),TYPE) .value('text()[1]','nvarchar(max)'),1,1,'')) ctgry_ids";
            //}
            //else
            //{
            //    categoryIdsSelector = @"(SELECT STUFF((SELECT N',' + LTRIM(RTRIM(tour_ctgry_id)) FROM wkg_tour_ctgry wkg
            //                            INNER JOIN(SELECT vntrt_ctgry_id,wkg_ctgry_ids FROM wkg_vntrt_ctgry WHERE ISNULL(vntrt_ctgry_aval,0)=1) t
            //                            ON wkg.tour_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(t.wkg_ctgry_ids,''), ','))
            //                            where ISNULL(wkg.act_inact_ind,0)=1 AND t.vntrt_ctgry_id
            //                            IN (SELECT DISTINCT prod_ctgry_id FROM wkg_vntrt_prod_ctgry ctgry WHERE ctgry.vntrt_prod_id=P.vntrt_prod_id
            //                            AND ISNULL(vntrt_ctgry_aval,0)=1) FOR XML PATH(''),TYPE) .value('text()[1]','nvarchar(max)'),1,1,'')) ctgry_ids";
            //}

            categoryIdsSelector = @"(SELECT STUFF((SELECT DISTINCT N',' + LTRIM(RTRIM(tour_ctgry_id)) FROM wkg_tour_ctgry wkg
                                    LEFT OUTER JOIN(SELECT vntrt_ctgry_id,wkg_ctgry_ids FROM wkg_vntrt_ctgry WHERE ISNULL(vntrt_ctgry_aval,0)=1 AND supp_map_id=@supp_map_id
                                    ) t
                                    ON wkg.tour_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(t.wkg_ctgry_ids,''), ','))
                                    where ISNULL(wkg.act_inact_ind,0)=1 AND
                                    ((ISNULL(ovrd.tui_ctgry_ids,'') <> '' AND wkg.tour_ctgry_id IN(SELECT DISTINCT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,''), ',')))
                                    OR
                                    (ISNULL(ovrd.tui_ctgry_ids,'') = '' AND t.vntrt_ctgry_id
                                    IN (SELECT DISTINCT prod_ctgry_id FROM wkg_vntrt_prod_ctgry ctgry WHERE ctgry.vntrt_prod_id=P.vntrt_prod_id
                                    AND ISNULL(vntrt_ctgry_aval,0)=1))
                                    ) FOR XML PATH(''),TYPE) .value('text()[1]','nvarchar(max)'),1,1,'')) ctgry_ids";


            string prodQuery = $@"SELECT vntrt_prod_id [id],@supp_map_id [SuppMapId],vntrt_prod_nam [prod_nam],
                                 vntrt_prod_dtls [prod_dtls],CASE WHEN IM.img_nam IS NOT NULL THEN img_dir+'/'+IM.img_nam
                                 WHEN ISNULL(I.img_nam,'') <> '' THEN (SELECT supp_ftp_img_dir FROM wkg_supp_config WHERE supp_map_id=@supp_map_id)+'/'+ ISNULL(I.img_nam,'')
                                 END [img_nam],ISNULL(ovrd.prod_featrd,0) [prod_featrd],ISNULL(PE.sort_ordr,9999)excptn_sort,ISNULL(ovrd.sort_ordr,9999)ovrd_sort,
                                 ISNULL(CONVERT(VARCHAR,PE.wkg_markup),'')wkg_markup,ISNULL(PE.wkg_markup_typ,'F') wkg_markup_typ,
                                 {categoryIdsSelector} FROM wkg_vntrt_prod_dtl P
                                 INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd=p.vntrt_prod_cty_cd  AND tcty.supp_map_id = @supp_map_id
                                 LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@ssm_id
                                 INNER JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id AND @supp_map_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.apis_enbld,''), ','))
                                 LEFT JOIN wkg_supp_img_dtls I ON P.vntrt_prod_id = I.prod_id AND I.supp_map_id = @supp_map_id and ISNULL(I.act_inact_ind,0)= 1 and ISNULL(i.img_aval,0)= 1
                                 LEFT JOIN wkg_supp_prod_ovrd SO ON SO.prod_id=P.vntrt_prod_id
                                 LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id=ssm.pos_grp_id
                                 LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.vntrt_prod_id AND ovrd.supp_map_id=@supp_map_id
                                 LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and ISNULL(IM.act_inact_ind,0)=1
                                 LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.prod_id=p.vntrt_prod_id AND
                                 pcty.supp_map_id=@supp_map_id AND ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                                 {(string.IsNullOrEmpty(whereClause) ? string.Empty : $@"AND ((ISNULL(pcty.wkg_city_cds,'') = '' OR
                                 ({whereClause})))")}) where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.vntrt_prod_aval,0)=1
                                 AND ISNULL(PE.act_inact_ind,1)=1 AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN(
                                 SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(@cty_cd,''), ','))) OR (pcty.wkg_city_cds IS NOT NULL 
                                 {(string.IsNullOrEmpty(whereClause) ? string.Empty : $@"OR ({whereClause})")}))
                                 AND ISNULL(pcty.act_inact_ind,P.act_inact_ind)=1;";

            var output = await DBUtils(true).GetEntityDataListAsync<TourCategoryProductModel>(prodQuery, dbParamtersProd, r =>
            {
                var prod = r.GetValue<string>("prod_dtls").ToJsonObject<Ventrata>();
                string price = "0";
                bool found = false;
                if (prod == null)
                {
                    return new TourCategoryProductModel();
                }
                
                foreach (var optn in prod.options)
                {
                    if (found) break;
                    foreach (var unt in optn.units)
                    {
                        if (found) break;
                        foreach (var h in unt.pricingFrom)
                        {
                            if (currencyCd == h.currency)
                            {
                                found = true;
                                price = WKG.General.Extensions.LfRoundAmount(((h.retail / Math.Pow(10, h.currencyPrecision)).ToString()));
                                break;
                            }
                        }
                    }
                }
                return new TourCategoryProductModel
                {
                    id = r.GetValue<string>("id"),
                    SuppMapId = r.GetValue<string>("SuppMapId"),
                    prod_nam = r.GetValue<string>("prod_nam"),
                    prod_dtls = r.GetValue<string>("prod_dtls"),
                    img_nam = r.GetValue<string>("img_nam"),
                    prod_featrd = r.GetValue<string>("prod_featrd"),
                    excptn_sort = r.GetValue<string>("excptn_sort"),
                    ovrd_sort = r.GetValue<string>("ovrd_sort"),
                    wkg_markup = r.GetValue<string>("wkg_markup"),
                    wkg_markup_typ = r.GetValue<string>("wkg_markup_typ"),
                    ctgry_ids = r.GetValue<string>("ctgry_ids"),
                    price = price,
                    description = prod.shortDescription
                };
            });
            return output;
        }

        private async Task<List<TourCategoryProductModel>> TUITourCategoryProducts( string SSMId ,string Langcd )
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@ssm_id", SSMId);
            dbParamters.Add("@lang_cd", Langcd);

            string query = @"SELECT tui_prod_id [id],'TUI' [SuppMapId],
                             CASE WHEN PEG.prod_nam IS NOT NULL  THEN PEG.prod_nam ELSE tui_prod_nam END [prod_nam],
                             tui_prod_dtls [prod_dtls],CASE WHEN IM.img_nam IS NOT NULL THEN img_dir+'/'+IM.img_nam
                             WHEN ISNULL(I.img_nam,'') <> '' THEN (SELECT supp_ftp_img_dir FROM wkg_supp_config WHERE supp_map_id='TUI')+'/'+ ISNULL(I.img_nam,'')
                             END [img_nam],
                             ISNULL(ovrd.prod_featrd,0) [prod_featrd],ISNULL(PE.sort_ordr,9999)excptn_sort,ISNULL(ovrd.sort_ordr,9999)ovrd_sort
                             ,ISNULL(CONVERT(VARCHAR,PE.wkg_markup),'')wkg_markup,ISNULL(PE.wkg_markup_typ,'F') wkg_markup_typ,
                             (SELECT STUFF(
                             (SELECT N',' + LTRIM(RTRIM(tour_ctgry_id))
                             FROM wkg_tour_ctgry wkg
                             INNER JOIN(SELECT tui_ctgry_id,wkg_ctgry_ids FROM wkg_tui_ctgry tui WHERE ISNULL(tui_ctgry_aval,0)=1
                             ) t
                             ON wkg.tour_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(t.wkg_ctgry_ids,''), ','))
                             where ISNULL(wkg.act_inact_ind,0)=1
                             AND
                             t.tui_ctgry_id
                             IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(CASE
                             WHEN ISNULL(ovrd.tui_ctgry_ids,'') <> '' THEN ovrd.tui_ctgry_ids
                             WHEN ISNULL(P.tui_ctgry_ids,'') <> '' THEN P.tui_ctgry_ids
                             END
                             , ','))
                             FOR XML PATH(''),TYPE)
                             .value('text()[1]','nvarchar(max)'),1,1,'')) ctgry_ids
                             FROM [dbo].wkg_tui_prod_dtl P
                             INNER JOIN wkg_tui_city tcty ON tcty.tui_city_cd=p.tui_city_cd
                             INNER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@ssm_id                             
                             INNER JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id AND 'TUI' IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.apis_enbld,''), ','))
                             LEFT JOIN wkg_supp_img_dtls I ON P.tui_prod_id = I.prod_id AND I.supp_map_id = 'TUI' and ISNULL(I.act_inact_ind,0)= 1 and ISNULL(i.img_aval,0)= 1
                             LEFT JOIN wkg_supp_prod_ovrd SO ON SO.prod_id=P.tui_prod_id
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.tui_prod_id and PEG.supp_map_id='TUI' and  PEG.lang_cd=P.lang_cd
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.tui_prod_id = PE.Prod_id AND PE.supp_map_id = 'TUI' AND PE.pos_grp_id=ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.tui_prod_id AND ovrd.supp_map_id='TUI'
                             LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and ISNULL(IM.act_inact_ind,0)=1
                             LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.wkg_city_cd=tcty.wkg_city_cd AND pcty.supp_map_id='TUI' AND pcty.prod_id=p.tui_prod_id
                             where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.tui_prod_aval,0)=1
                             AND P.lang_cd=@lang_cd
                             and ISNULL(PE.act_inact_ind,1)=1
                             and( rcty.City_cd IN
                             (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds,''), ',')))
                             AND ISNULL(pcty.act_inact_ind,P.act_inact_ind)=1;";

            var output = await DBUtils(true).GetEntityDataListAsync<TourCategoryProductModel>(query, dbParamters, row =>
            {

                var prod = row.GetValue<string>("prod_dtls").ToJsonObject<ProductDetailResponse>();

                if (prod == null)
                {
                    return new TourCategoryProductModel();
                }
                return new TourCategoryProductModel
                 {
                        id = row.GetValue<string>("id"),
                        SuppMapId = row.GetValue<string>("SuppMapId"),
                        prod_nam = row.GetValue<string>("prod_nam"),
                        prod_dtls = row.GetValue<string>("prod_dtls"),
                        img_nam = row.GetValue<string>("img_nam"),
                        prod_featrd = row.GetValue<string>("prod_featrd"),
                        excptn_sort = row.GetValue<string>("excptn_sort"),
                        ovrd_sort = row.GetValue<string>("ovrd_sort"),
                        wkg_markup = row.GetValue<string>("wkg_markup"),
                        wkg_markup_typ = row.GetValue<string>("wkg_markup_typ"),
                        ctgry_ids = row.GetValue<string>("ctgry_ids"),
                        price = prod.retail_price.value.ToString(),
                        description = prod.description,
                 };            
            });
            return output;
        }

        public async Task<DistribusionDetails> GetDistribusionDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        {

            var output = new DistribusionDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParameters = new DBParameters();
                dbParameters.Add("@SSMId", $"{SSMId}");

                string query = @"select ISNULL(bkng_min,10),prod_id,email_req,mobile_req,cncl_plcy,cncl_rfnd,grp.dstrbsn_cnctd_stn,grp.dstrbsn_crrg_ids
                                ,bkng_fee,bkng_fee_typ,bkng_min,supp_ftp_img_dir,rsrv_expry_min
                                 from wkg_supp_config 
                                 CROSS JOIN(SELECT grp.dstrbsn_cnctd_stn,grp.dstrbsn_crrg_ids FROM wkg_pos_grp_mast grp
                                 INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id AND ssm.ssm_id=@SSMId) grp
                                 WHERE supp_map_id='DB';                                

                                SELECT dloc.ssm_dflt_stn,loc.stn_cd,loc.stn_nam,dloc.tm_to_stop_mnts,area.area_cd,area.en_GB AS area_nam,
                                CASE dloc.loc_typ
                                WHEN 'C' THEN 'city'
                                WHEN 'A' THEN 'area'
                                WHEN 'S' THEN loc.stn_typ
                                END AS stn_typ,
                                CASE dloc.loc_typ
                                WHEN 'C' THEN city.en_GB
                                WHEN 'A' THEN arecty.en_GB
                                WHEN 'S' THEN ctydtls.en_GB
                                END AS cty_nam,
                                CASE dloc.loc_typ
                                WHEN 'C' THEN city.cty_cd
                                WHEN 'A' THEN arecty.cty_cd
                                WHEN 'S' THEN ctydtls.cty_cd
                                END AS cty_cd,dloc.loc_typ,
                                CASE 
                                WHEN ISNULL(img.img_nam, '') <> '' 
                                THEN img.img_dir + '/' + img.img_nam 
                                ELSE '' END AS img_nam FROM wkg_pos_ssm_config ssm
                                INNER JOIN wkg_pos_ssm_dstrbsn_loc_dtls dloc ON dloc.ssm_id = ssm.ssm_id
                                LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls loc ON loc.stn_cd = dloc.stn_cd
                                LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls ctydtls ON ctydtls.cty_cd = loc.cty_cd
                                LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls city ON city.cty_cd = dloc.stn_cd
                                LEFT OUTER JOIN wkg_dstrbsn_loc_area_dtls area ON area.area_cd = dloc.stn_cd
                                LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls arecty ON arecty.cty_cd = area.area_cty
                                LEFT OUTER JOIN wkg_img_dtls img ON img.img_srl = dloc.stn_img_srl
                                WHERE ssm.ssm_id = @SSMId  ORDER BY ISNULL(dloc.sort_ordr, 9999),cty_nam,
                                CASE dloc.loc_typ
                                WHEN 'C' THEN 1
                                WHEN 'A' THEN 2
                                WHEN 'S' THEN 3
                                ELSE 4 END,area.en_GB,loc.stn_nam;                            

                                SELECT img.prod_id,crrg_nam,img_nam,cd.crrg_trms_url  
                                ,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ
                                ,supp.bkng_fee,supp.bkng_fee_typ
                                FROM wkg_supp_img_dtls img
                                INNER JOIN wkg_dstrbsn_carriage_dtls cd ON cd.crrg_id=img.prod_id AND lang_cd='en-gb'
                                INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId
                                LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=cd.crrg_id AND ovrd.supp_map_id='DB'
                                INNER JOIN wkg_pos_grp_mast grp ON grp.pos_grp_id=ssm.pos_grp_id
                                INNER JOIN wkg_supp_config supp ON supp.supp_map_id='DB'
                                WHERE img.supp_map_id='DB'  AND img.act_inact_ind=1 AND img.img_aval=1
                                AND img.prod_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(grp.dstrbsn_crrg_ids,''), ','))
                                
                                SELECT DISTINCT fclty_cd,img_dir+'/'+img_nam [img_nam] from wkg_dstrbsn_carriage_fclty_dtls fclty
                                INNER JOIN wkg_img_dtls img ON img.img_srl=fclty.wkg_img_srl
                                WHERE fclty.act_inact_ind=1

                                select lang_cd from wkg_pos_accptd_lang where act_inact_ind=1;
                                select * from wkg_lang_data_html where data_typ_cd in('DSTRBSNEXT','DSTRBSNINF');";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParameters);

                DataTable coachDtls = ds.Tables[0];
                DataTable dbLoc = ds.Tables[1];
                DataTable imgDtls = ds.Tables[2];
                DataTable fctlyDtls = ds.Tables[3];
                DataTable lang_cd = ds.Tables[4];
                DataTable html_lang = ds.Tables[5];

                output = new DistribusionDetails();                
                output.SuppMapId = WKG.General.Common.SupplierMapId.Distribusion;

                if (coachDtls.Rows.Count > 0)
                {
                    DataRow row = coachDtls.Rows[0];
             
                    output.CoachDtls = new CoachDtls
                    {
                        ProdId = row["prod_id"] != DBNull.Value ? Base64Encode(row["prod_id"].ToString(), EncodeRequired) : string.Empty,
                        EmailReq = row["email_req"] != DBNull.Value ? Base64Encode(row["email_req"].ToString(), EncodeRequired) : string.Empty,
                        MobileReq = row["mobile_req"] != DBNull.Value ? Base64Encode(row["mobile_req"].ToString(), EncodeRequired) : string.Empty,
                        CancellationPolicy = row["cncl_plcy"] != DBNull.Value ? Base64Encode(row["cncl_plcy"].ToString(), EncodeRequired) : string.Empty,
                        CancelRefund = row["cncl_plcy"] != DBNull.Value ? Base64Encode(row["cncl_rfnd"].ToString(), EncodeRequired) : string.Empty,
                        BookingFee = row["bkng_fee"] != DBNull.Value ? Base64Encode(row["bkng_fee"].ToString(), EncodeRequired) : string.Empty,
                        BookingFeeType = row["bkng_fee_typ"] != DBNull.Value ? Base64Encode(row["bkng_fee_typ"].ToString(), EncodeRequired) : string.Empty,
                        BookingMin = row["bkng_min"] != DBNull.Value ? Base64Encode(row["bkng_min"].ToString(), EncodeRequired) : string.Empty,
                        SuppFtpImgDir = row["supp_ftp_img_dir"] != DBNull.Value ? Base64Encode(row["supp_ftp_img_dir"].ToString(), EncodeRequired) : string.Empty,
                        RsrvExpryMin = row["rsrv_expry_min"] != DBNull.Value ? Base64Encode(row["rsrv_expry_min"].ToString(), EncodeRequired) : string.Empty,
                        DbCnctdStn = row["dstrbsn_cnctd_stn"] != DBNull.Value ? Base64Encode(row["dstrbsn_cnctd_stn"].ToString(), EncodeRequired) : string.Empty,
                        DbCarrierIds = row["dstrbsn_crrg_ids"] != DBNull.Value ? Base64Encode(row["dstrbsn_crrg_ids"].ToString(), EncodeRequired) : string.Empty,
                    };
                }

                //output.Data.Result.DBDfltLocation = new List<DBDfltLocation>();
                //foreach (DataRow row in dbLoc.Rows)
                //{
                //    output.Data.Result.DBDfltLocation.Add(new DBDfltLocation
                //    {
                //        Lang = "en-GB",
                //        DBLoc = new DBLoc
                //        {
                //            StationCode = row["stn_cd"] != DBNull.Value ? Base64Encode(row["stn_cd"].ToString(), EncodeRequired):string.Empty,
                //            StationName = row["stn_nam"] != DBNull.Value ? Base64Encode(row["stn_nam"].ToString(), EncodeRequired): string.Empty,
                //            StationType = row["stn_typ"] != DBNull.Value ? Base64Encode(row["stn_typ"].ToString(), EncodeRequired): string.Empty,
                //            TmToStopMnts = row["tm_to_stop_mnts"] != DBNull.Value ? Base64Encode(row["tm_to_stop_mnts"].ToString(), EncodeRequired): string.Empty,
                //            DbCnctdStn = row["dstrbsn_cnctd_stn"] != DBNull.Value ? Base64Encode(row["dstrbsn_cnctd_stn"].ToString(), EncodeRequired): string.Empty,
                //            DbCarrierIds = row["dstrbsn_crrg_ids"] != DBNull.Value ? Base64Encode(row["dstrbsn_crrg_ids"].ToString(), EncodeRequired): string.Empty,
                //        }
                //    });
                //}
                output.DiffRates = new List<DiffRate>();

                //foreach (DataRow row in dbLoc.Rows)
                //{
                    output.DiffRates.AddRange(new List<DiffRate>
                       {
                         new DiffRate
                           {
                             Code = Base64Encode("ART", EncodeRequired),
                             Name = Base64Encode("Adult (16+ years)", EncodeRequired),
                             MaxQty = Base64Encode("10", EncodeRequired),
                             Qty = Base64Encode("1", EncodeRequired)
                            },
                         new DiffRate
                           {
                             Code = Base64Encode("CRT", EncodeRequired),
                             Name = Base64Encode("Child (4-15 years)", EncodeRequired),
                             MaxQty = Base64Encode("10", EncodeRequired),
                             Qty = Base64Encode("0", EncodeRequired)
                            },
                         new DiffRate
                            {
                              Code = Base64Encode("ENF", EncodeRequired),
                              Name = Base64Encode("Infant (0-3 years)", EncodeRequired),
                              MaxQty = Base64Encode("10", EncodeRequired),
                              Qty = Base64Encode("0", EncodeRequired)
                            }
                        });
                //}

                output.GstDtlId = new List<GstDtlIds>();
                output.GstDtlId.AddRange(new List<GstDtlIds>
                {
                    new GstDtlIds
                    {
                        WKGId = Base64Encode("first_name", EncodeRequired),
                        DbId = Base64Encode("first_name", EncodeRequired),                             
                    },
                    new GstDtlIds
                    {
                        WKGId = Base64Encode("last_name", EncodeRequired),
                        DbId = Base64Encode("last_name", EncodeRequired),
                    },
                    new GstDtlIds
                    {
                        WKGId = Base64Encode("email", EncodeRequired),
                        DbId = Base64Encode("email", EncodeRequired),
                    },
                    new GstDtlIds
                    {
                        WKGId = Base64Encode("phone", EncodeRequired),
                        DbId = Base64Encode("phone", EncodeRequired),
                    }
                });

                output.CarrierDtls = new List<CarrierDtls>();
                foreach (DataRow row in imgDtls.Rows)
                {
                    output.CarrierDtls.Add(new CarrierDtls
                    {
                        CarrierId = row["prod_id"] != DBNull.Value ? Base64Encode(row["prod_id"].ToString(), EncodeRequired) : string.Empty,
                        CarrierName = row["crrg_nam"] != DBNull.Value ? Base64Encode(row["crrg_nam"].ToString(), EncodeRequired) : string.Empty,
                        ImgNam = row["img_nam"] != DBNull.Value ? Base64Encode(row["img_nam"].ToString(), EncodeRequired) : string.Empty,
                        CrrgTrmsUrl = row["crrg_trms_url"] != DBNull.Value ? Base64Encode(row["crrg_trms_url"].ToString(), EncodeRequired) : string.Empty,
                        BookingFee =
                        (row["ovrd_bkng_fee"].ToString() == null || row["ovrd_bkng_fee"].ToString() == "") ?
                        ((row["ssm_bkng_fee"].ToString() == null || row["ssm_bkng_fee"].ToString() == "") ?
                        ((row["bkng_fee"].ToString() == null || row["bkng_fee"].ToString() == "") ? "" :
                         Base64Encode(row["bkng_fee"].ToString(), EncodeRequired)) :
                         Base64Encode(row["ssm_bkng_fee"].ToString(), EncodeRequired)) :
                         Base64Encode(row["ovrd_bkng_fee"].ToString(), EncodeRequired),
                        BookingFeeType = 
                        (row["ovrd_bkng_fee_typ"].ToString() == null || row["ovrd_bkng_fee_typ"].ToString() == "") ? 
                        ((row["ssm_bkng_fee_typ"].ToString() == null || row["ssm_bkng_fee_typ"].ToString() == "") ? 
                        ((row["bkng_fee_typ"].ToString() == null || row["bkng_fee_typ"].ToString() == "") ? "" : 
                        Base64Encode(row["bkng_fee_typ"].ToString(), EncodeRequired)) : 
                        Base64Encode(row["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : 
                        Base64Encode(row["ovrd_bkng_fee_typ"].ToString(), EncodeRequired)


                    });
                }
                output.FacilityImgDtls = new List<FacilityImgDtls>();
                foreach (DataRow row in fctlyDtls.Rows)
                {
                    output.FacilityImgDtls.Add(new FacilityImgDtls
                    {
                        FacilityCode = row["fclty_cd"] != DBNull.Value ? Base64Encode(row["fclty_cd"].ToString(), EncodeRequired) : string.Empty,
                        ImgName = row["img_nam"] != DBNull.Value ? Base64Encode(row["img_nam"].ToString(), EncodeRequired) : string.Empty
                    });
                }
              
                foreach(DataRow row in lang_cd.Rows)
                {
                    string lanCd = row.Field<string>("lang_cd");
                    string selector = lanCd.Replace('-', '_');
                    var temp = new Model.Coach { Lang = lanCd };

                    if (lanCd.ToUpper()=="EN-GB")
                    {
                        temp.DBDfltLocation = new DBDfltLocation();
                        temp.DBDfltLocation.DBLoc = new List<DBLoc>();
                        //List<City> cityList = new List<City>();
                        //List<DBLoc> stnList = new List<DBLoc>();
                        //var groupedData = dbLoc.AsEnumerable().GroupBy(row => row["cty_cd"].ToString().Trim());

                        //foreach (var group in groupedData)
                        //{
                        //    City city = null;
                        //    var cityRow = group.FirstOrDefault(row => row["loc_typ"].ToString().Trim() == "C");
                        //    if (cityRow != null)
                        //    {
                        //        city = new City
                        //        {
                        //            CityCode = cityRow["cty_cd"] != DBNull.Value ? Base64Encode(cityRow["cty_cd"].ToString(), EncodeRequired) : string.Empty,
                        //            CityName = cityRow["cty_nam"] != DBNull.Value ? Base64Encode(cityRow["cty_nam"].ToString(), EncodeRequired) : string.Empty,
                        //            SSMDfltStn = cityRow["ssm_dflt_stn"] != DBNull.Value ? Base64Encode(cityRow["ssm_dflt_stn"].ToString(), EncodeRequired) : string.Empty,
                        //            LocTyp = cityRow["loc_typ"] != DBNull.Value ? Base64Encode((cityRow["loc_typ"].ToString().ToUpper()), EncodeRequired) : string.Empty,
                        //            ImgNam = cityRow["img_nam"] != DBNull.Value ? Base64Encode(cityRow["img_nam"].ToString(), EncodeRequired) : string.Empty
                        //        };
                        //        cityList.Add(city);
                        //    }
                        //    foreach (var row1 in group)
                        //    {
                        //        string locType = row1["loc_typ"].ToString().ToUpper();
                        //        if (locType == "S")
                        //        {
                        //            DBLoc station = new DBLoc
                        //            {
                        //                StationCode = row1["stn_cd"] != DBNull.Value ? Base64Encode(row1["stn_cd"].ToString(), EncodeRequired) : string.Empty,
                        //                StationName = row1["stn_nam"] != DBNull.Value ? Base64Encode(row1["stn_nam"].ToString(), EncodeRequired) : string.Empty,
                        //                StationType = row1["stn_typ"] != DBNull.Value ? Base64Encode(row1["stn_typ"].ToString(), EncodeRequired) : string.Empty,
                        //                TmToStopMnts = row1["tm_to_stop_mnts"] != DBNull.Value ? Base64Encode(row1["tm_to_stop_mnts"].ToString(), EncodeRequired) : string.Empty,
                        //                ImgNam = row1["img_nam"] != DBNull.Value ? Base64Encode(row1["img_nam"].ToString(), EncodeRequired) : string.Empty,
                        //                SSMDfltStn = row1["ssm_dflt_stn"] != DBNull.Value ? Base64Encode((row1["ssm_dflt_stn"].ToString().ToUpper()), EncodeRequired) : string.Empty,
                        //                LocTyp = row1["loc_typ"] != DBNull.Value ? Base64Encode((row1["loc_typ"].ToString().ToUpper()), EncodeRequired) : string.Empty,
                        //            }; 
                        //             if (city != null)
                        //                    city.DBStn.Add(station);
                        //             else
                        //                    stnList.Add(station);

                        //        }
                        //    }

                        //}
                        //temp.DBDfltLocation.DBLoc = cityList;
                        //temp.DBDfltLocation.DBStn = stnList;

                        foreach (DataRow row1 in dbLoc.Rows)
                        {
                            temp.DBDfltLocation.DBLoc.Add(new DBLoc
                            {
                                CityCode = row1["cty_cd"] != DBNull.Value ? Base64Encode(row1["cty_cd"].ToString(), EncodeRequired) : string.Empty,
                                CityName = row1["cty_nam"] != DBNull.Value ? Base64Encode(row1["cty_nam"].ToString().Trim(), EncodeRequired) : string.Empty,
                                AreaCode = row1["area_cd"] != DBNull.Value ? Base64Encode(row1["area_cd"].ToString(), EncodeRequired) : string.Empty,
                                AreaName = row1["area_nam"] != DBNull.Value ? Base64Encode(row1["area_nam"].ToString().Trim(), EncodeRequired) : string.Empty,
                                StationCode = row1["stn_cd"] != DBNull.Value ? Base64Encode(row1["stn_cd"].ToString(), EncodeRequired) : string.Empty,
                                StationName = row1["stn_nam"] != DBNull.Value ? Base64Encode(row1["stn_nam"].ToString().Trim(), EncodeRequired) : string.Empty,
                                StationType = row1["stn_typ"] != DBNull.Value ? Base64Encode(row1["stn_typ"].ToString(), EncodeRequired) : string.Empty,
                                TmToStopMnts = row1["tm_to_stop_mnts"] != DBNull.Value ? Base64Encode(row1["tm_to_stop_mnts"].ToString(), EncodeRequired) : string.Empty,
                                ImgNam = row1["img_nam"] != DBNull.Value ? Base64Encode(row1["img_nam"].ToString(), EncodeRequired) : string.Empty,
                                SSMDfltStn = row1["ssm_dflt_stn"] != DBNull.Value ? Base64Encode((row1["ssm_dflt_stn"].ToString().ToUpper()), EncodeRequired) : string.Empty,
                                LocTyp = row1["loc_typ"] != DBNull.Value ? Base64Encode((row1["loc_typ"].ToString().ToUpper()), EncodeRequired) : string.Empty,
                            });

                        }
                    }

                    foreach (DataRow r in html_lang.Rows)
                    {
                        string type = r.Field<string>("data_typ_cd");
                        if (type == "DSTRBSNEXT")
                        {
                            temp.ExtrasDesc.Add(new ExtraDescription 
                            { 
                                Cd = r["data_srl"] != DBNull.Value ? Base64Encode(r["data_srl"].ToString(), EncodeRequired) : string.Empty,
                                DataCd= r["data_cd"] != DBNull.Value ? Base64Encode(r["data_cd"].ToString(), EncodeRequired) : string.Empty,
                                Desc = r[selector] != DBNull.Value ? Base64Encode(r[selector].ToString(), EncodeRequired) : string.Empty,
                            });
                        }
                        else
                        {
                            temp.Info.Add(new InfoDetail 
                            {
                                Cd = r["data_srl"] != DBNull.Value ? Base64Encode(r["data_srl"].ToString(), EncodeRequired) : string.Empty,
                                Desc = r[selector] != DBNull.Value ? Base64Encode(r[selector].ToString(), EncodeRequired) : string.Empty,
                            });
                        }
                       
                    }
                    output.Coach.Add(temp);

                }
                return output;
            }
            catch (Exception ex)
            {
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = string.Empty;
                logDets.errordtls = ex.ToJsonText();
                output.Errors.Add(new ErrorDb { ErrorText = ex.Message });
                Logger.LogError(ex, $"SSMService,GetDistribusionDetails Session Info: {sessionInfo.ToJsonText()}");
            }
            return output;
        }


   

        public async Task<DynamicConfig> GetDynamicConfigDetails(SessionInfo sessionInfo, string Poscd, string SSMId)
        {
            DynamicConfig response = new DynamicConfig();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParameters = new DBParameters();
                dbParameters.Add("@SSMId", $"{SSMId}");
                dbParameters.Add("@Poscd", $"{Poscd}");
                dbParameters.Add("@supp_map_id", $"{WKG.General.Common.SupplierMapId.Distribusion}");

                string query = @" SELECT ssn_tmout_scnd, auto_cls_tmout_scnd, onln_tmout_mscnd, onln_chck_intrvl_mscnd, 
                                  pay_wt_mnts, pay_dvc_loc, gmap_key,gmap_styl_id, theme_nam, ftp_url, ftp_uid, ftp_pwd,barcd_rtry 
                                  FROM wkg_pos_ssm_app_config WHERE ssm_id=@SSMId;

                                  SELECT apis_enbld,lang_cds,pos_cntry_cd
                                  FROM wkg_pos_grp_mast WHERE pos_grp_id=(SELECT pos_grp_id from wkg_pos_ssm_config WHERE ssm_id = @SSMId);
        
                                SELECT combntn_file_nam,ISNULL(end_pnt_key4,2) cty_dsply_cnt,ISNULL(CONVERT(VARCHAR,dstrbsn_loc_upd_dttm),'') dstrbsn_loc_upd_dttm from wkg_dstrbsn_file_combntn fc
                                INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId
                                INNER JOIN wkg_pos_grp_mast grp ON grp.pos_grp_id=ssm.pos_grp_id
                                INNER JOIN wkg_supp_config supp ON supp.supp_map_id=@supp_map_id
                                LEFT OUTER JOIN wkg_supp_pos_config pos ON pos.supp_map_id=supp.supp_map_id AND pos.pos_cd = @Poscd
                                LEFT OUTER JOIN wkg_supp_end_pnts ep ON ep.end_pnt_nam=(CASE WHEN pos.pos_actv_end_pnt='S' 
                                THEN supp.sndbx_end_pnt_nam ELSE supp.prod_end_pnt_nam END)
                                WHERE fc.act_inact_ind=1 AND grp.act_inact_ind=1 
                                AND grp.pos_grp_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(fc.pos_grp_ids,','))
                                SELECT combntn_file_nam,ISNULL(end_pnt_key4,2) cty_dsply_cnt,'ALLLOC' dstrbsn_loc_upd_dttm from wkg_dstrbsn_file_combntn fc
                                INNER JOIN wkg_supp_config supp ON supp.supp_map_id=@supp_map_id
                                LEFT OUTER JOIN wkg_supp_pos_config pos ON pos.supp_map_id=supp.supp_map_id AND pos.pos_cd = @Poscd
                                LEFT OUTER JOIN wkg_supp_end_pnts ep ON ep.end_pnt_nam=(CASE WHEN pos.pos_actv_end_pnt='S' 
                                THEN supp.sndbx_end_pnt_nam ELSE supp.prod_end_pnt_nam END)
                                WHERE fc.act_inact_ind=1 AND ISNULL(fc.pos_grp_ids,'') ='';";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParameters);

                DataTable appConfigDt = ds.Tables[0]; // wkg_pos_ssm_app_config
                DataTable posGroupDt = ds.Tables[1]; // wkg_pos_grp_mast
                DataTable ssmfile = ds.Tables[2]; // wkg_dstrbsn_file_combntn
                DataTable file = ds.Tables[3]; // wkg_dstrbsn_file_combntn

                if (appConfigDt.Rows.Count > 0)
                {
                    DataRow row = appConfigDt.Rows[0];
                    response.session_timeout = row["ssn_tmout_scnd"]?.ToString() ?? string.Empty;
                    response.auto_close_timout = row["auto_cls_tmout_scnd"]?.ToString() ?? string.Empty;
                    response.online_timeout = row["onln_tmout_mscnd"]?.ToString() ?? string.Empty;
                    response.online_check_interval = row["onln_chck_intrvl_mscnd"]?.ToString() ?? string.Empty;
                    response.payment_wait_minutes = row["pay_wt_mnts"]?.ToString() ?? string.Empty;
                    response.payment_device_location = row["pay_dvc_loc"]?.ToString() ?? string.Empty;
                    response.GmapKey = row["gmap_key"]?.ToString() ?? string.Empty;
                    response.GmapStyleId = row["gmap_styl_id"]?.ToString() ?? string.Empty;
                    response.Theme = row["theme_nam"]?.ToString() ?? string.Empty;
                    response.ftp_url = row["ftp_url"]?.ToString() ?? string.Empty;
                    response.ftp_uid = row["ftp_uid"]?.ToString() ?? string.Empty;
                    response.ftp_pwd =row["ftp_pwd"]?.ToString() ?? string.Empty;
                    response.BarcdRtry= row["barcd_rtry"]?.ToString() ?? string.Empty;

                }

                if (posGroupDt.Rows.Count > 0)
                {
                    DataRow row = posGroupDt.Rows[0];

                    response.ApisEnabled = row["apis_enbld"]?.ToString() ?? string.Empty;
                    response.LanguageEnabled = row["lang_cds"]?.ToString() ?? string.Empty;
                    response.GmapCountryCode = row["pos_cntry_cd"]?.ToString() ?? string.Empty; 
                }

                if (ssmfile.Rows.Count > 0)
                {
                    DataRow row = ssmfile.Rows[0];

                    response.FilePath = row["combntn_file_nam"]?.ToString() ?? string.Empty;
                    response.CityCount = row["cty_dsply_cnt"]?.ToString() ?? string.Empty;
                    response.LocUpdDttm= row["dstrbsn_loc_upd_dttm"]?.ToString() ?? string.Empty;


                }

                if (file.Rows.Count > 0 && string.IsNullOrEmpty(response.FilePath))
                {
                    DataRow row = file.Rows[0];
                    response.FilePath = row["combntn_file_nam"]?.ToString() ?? string.Empty;
                    response.CityCount = row["cty_dsply_cnt"]?.ToString() ?? string.Empty;
                    response.LocUpdDttm = row["dstrbsn_loc_upd_dttm"]?.ToString() ?? string.Empty;
                }

                return response;
               
            }
            catch (Exception ex)
            {
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = string.Empty;
                logDets.errordtls = ex.ToJsonText();
                response.Errors.Add(new ErrorConfig { ErrorText = ex.Message });
                Logger.LogError(ex, $"SSMService,DynamicConfigDetails Session Info: {sessionInfo.ToJsonText()}");
            }
            
            return response;

        }

        public async Task<TermsAndCondition> GetTermsAndCondition(SessionInfo sessionInfo, string Poscd, string SSMId, string SuppMapId)
        {
            bool hasError = false;
            TermsAndCondition response = new TermsAndCondition();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var dbParameters = new DBParameters();
                dbParameters.Add("@SSMId", $"{SSMId}");
                dbParameters.Add("@Poscd", $"{Poscd}");
                dbParameters.Add("@supp_map_id", $"{SuppMapId}");

                string query = @"IF EXISTS (SELECT 1 FROM wkg_pos_grp_mast grp
		                                   INNER JOIN wkg_pos_ssm_config ssm ON grp.pos_grp_id = ssm.pos_grp_id
		                                   WHERE ssm.ssm_id = @SSMId AND ISNULL(grp.trm_appl_cds, '') <> '')
                                BEGIN
		                                DECLARE @FirstTrmSrl INT;

		                                SELECT TOP 1 @FirstTrmSrl = terms.trm_srl 
		                                FROM wkg_pos_ssm_config ssm INNER JOIN wkg_pos_grp_mast grp ON grp.pos_grp_id = ssm.pos_grp_id
		                                INNER JOIN wkg_supp_terms_mast terms ON terms.trm_srl IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(grp.trm_appl_cds, ''), ','))
		                                WHERE ssm.ssm_id = @SSMId AND @supp_map_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(terms.appl_supp_cds, ''), ','))

		                                IF @FirstTrmSrl IS NOT NULL
		                                BEGIN
			                                SELECT dtls.lang_cd, dtls.trm_desc, terms.appl_supp_cds
			                                FROM wkg_supp_terms_dtls dtls
			                                INNER JOIN wkg_supp_terms_mast terms ON dtls.trm_srl = terms.trm_srl
			                                WHERE dtls.trm_srl = @FirstTrmSrl;
		                                END 
		                                ELSE
		                                BEGIN
			                                SELECT dtls.lang_cd, dtls.trm_desc, terms.appl_supp_cds 
			                                FROM wkg_supp_terms_dtls dtls 
			                                INNER JOIN wkg_supp_terms_mast terms ON terms.trm_srl = dtls.trm_srl 
			                                WHERE terms.trm_dflt = 1 
			                                AND @supp_map_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(terms.appl_supp_cds,''), ','))
		                                END
                                END
                                ELSE
                                BEGIN
		                                SELECT dtls.lang_cd, dtls.trm_desc, terms.appl_supp_cds 
		                                FROM wkg_supp_terms_dtls dtls 
		                                INNER JOIN wkg_supp_terms_mast terms ON terms.trm_srl = dtls.trm_srl 
		                                WHERE terms.trm_dflt = 1 
		                                AND @supp_map_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(terms.appl_supp_cds,''), ','))
                                END;";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParameters);
                 
                DataTable termsDt = ds?.Tables[0];

                if (termsDt != null && termsDt.Rows.Count > 0)
                {
                    foreach (DataRow row in termsDt.Rows)
                    {
                        response.TrmsAndCndtn.Add(new TCItem
                        {
                            Lang = row["lang_cd"]?.ToString() ?? string.Empty,
                            Desc = row["trm_desc"]?.ToString() ?? string.Empty,
                        });
                    }
                }
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = response.ToJsonText();
                logDets.errordtls = "";
            }
            catch (Exception ex)
            {
                hasError = true;
                logDets.Logdt = DateTime.Now;
                logDets.Log_res = string.Empty;
                logDets.errordtls = ex.ToJsonText();
                response.Errors.Add(new ErrorTc { ErrorText = ex.Message });
                Logger.LogError(ex, $"SSMService,GetTermsAndCondition Session Info: {sessionInfo.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    logDets.Type = "Response";
                    var tourser = this.GetService<ISSMLogService>();
                    log.Add(logDets);

                    await tourser.AddLogDetails(SSMId, Poscd, "GetTermsAndCondition", log);
                }
            }

            return response;

        }

        #region commented

        //public async Task<BGS_BigBus> GetBigBusDetails_NotInUse( SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired )
        //{
        //    var output = new BGS_BigBus();
        //    List<LogDets> log = new List<LogDets>();
        //    LogDets logDets = new LogDets();
        //    try
        //    {
        //        var tdy = DateTime.Today.ToString("dd-MMM-yyyy");
        //        var dbParamters = new DBParameters();
        //        dbParamters.Add("@SSMId", $"{SSMId}");
        //        //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_ssm_config POS INNER JOIN wkg_pos_grp_mast GRP ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id = '" + SSMId + "'), ',')) ;";
        //        //query += $"SELECT bg_bkng_fee,bg_cncl_plcy,bg_cncl_rfnd,bg_max_tckts FROM wkg_cntrl_param_mast;"; //crncy_cd,
        //        //query += $"SELECT DISTINCT P.bg_prod_id,P.lang_cd,CASE WHEN PEG.prod_nam IS NOT NULL THEN PEG.prod_nam ELSE P.bg_prod_nam END bg_prod_nam,P.bg_prod_dtls,P.act_inact_ind,P.bg_prod_aval,ovrd.prod_featrd," +
        //        //    $" isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam,ovrd.cncl_plcy,ovrd.cncl_rfnd,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ " +
        //        //    $" FROM wkg_bg_prod_dtl P" +
        //        //    $" INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId " +
        //        //    $" LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.bg_prod_id and PEG.supp_map_id='BG' and  PEG.lang_cd=P.lang_cd" +
        //        //    $" LEFT JOIN wkg_supp_img_dtls I ON P.bg_prod_id=I.prod_id AND I.supp_map_id='BG' and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1" +
        //        //    $" LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.bg_prod_id = PE.Prod_id AND PE.supp_map_id = 'BG' AND PE.pos_grp_id=ssm.pos_grp_id " +
        //        //    $" LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.bg_prod_id AND ovrd.supp_map_id='BG' " +
        //        //    $" LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1 " +
        //        //    $" where ISNULL(P.act_inact_ind,0)=1   and ISNULL(PE.act_inact_ind,1)=1 ; ";
        //        //query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='BG';";
        //        //query += $"SELECT ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id WHERE ssm.ssm_id='" + SSMId + "'";
        //        string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_ssm_config POS INNER JOIN wkg_pos_grp_mast GRP ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id = @SSMId), ',')) ;
        //               SELECT bg_bkng_fee,bg_cncl_plcy,bg_cncl_rfnd,bg_max_tckts FROM wkg_cntrl_param_mast;
        //               SELECT DISTINCT P.bg_prod_id,P.lang_cd,CASE WHEN PEG.prod_nam IS NOT NULL THEN PEG.prod_nam ELSE P.bg_prod_nam END bg_prod_nam,P.bg_prod_dtls,P.act_inact_ind,P.bg_prod_aval,ovrd.prod_featrd,
        //                isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam,ovrd.cncl_plcy,ovrd.cncl_rfnd,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ 
        //                FROM wkg_bg_prod_dtl P
        //                INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId 
        //                LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.bg_prod_id and PEG.supp_map_id='BG' and  PEG.lang_cd=P.lang_cd
        //                LEFT JOIN wkg_supp_img_dtls I ON P.bg_prod_id=I.prod_id AND I.supp_map_id='BG' and ISNULL(I.act_inact_ind,0)=1 and ISNULL(i.img_aval,0)=1
        //                LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.bg_prod_id = PE.Prod_id AND PE.supp_map_id = 'BG' AND PE.pos_grp_id=ssm.pos_grp_id 
        //                LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.bg_prod_id AND ovrd.supp_map_id='BG' 
        //                LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1 
        //                where ISNULL(P.act_inact_ind,0)=1   and ISNULL(PE.act_inact_ind,1)=1 ; 
        //                SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='BG';
        //                SELECT ISNULL(cntry.Crncy_cd, 'GBP') crncy_cd FROM wkg_pos_grp_mast grp INNER JOIN rps_cntry_mast cntry ON cntry.Cntry_cd = ISNULL(grp.pos_cntry_cd, 'GB') INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id=grp.pos_grp_id WHERE ssm.ssm_id=@SSMId";



        //        DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
        //        DataTable lang_dt = ds.Tables[0];
        //        DataTable hmpg_dt = ds.Tables[1];
        //        DataTable prd_dt = ds.Tables[2];
        //        DataTable cnf_dt = ds.Tables[3];
        //        DataTable pos_grp = ds.Tables[4];

        //        BGS_BigBus BGS_BigBus_det = new BGS_BigBus();
        //        BGS_BigBus_det.SuppMapId = "BG";
        //        List<BGS_Tour> BGS_Tour_lst = new List<BGS_Tour>();
        //        for (int i = 0; i < lang_dt.Rows.Count; i++)
        //        {
        //            List<BGS_ProdDtls> BGS_ProdDtls_lst = new List<BGS_ProdDtls>();
        //            BGS_Tour Tour = new BGS_Tour();
        //            BGS_Product bgs_product = new BGS_Product();
        //            bgs_product.tckt_bkng_fee = hmpg_dt.Rows[0]["bg_bkng_fee"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["bg_bkng_fee"].ToString(), EncodeRequired);
        //            bgs_product.bg_max_tckts = hmpg_dt.Rows[0]["bg_max_tckts"].ToString() == null ? "" : Base64Encode(hmpg_dt.Rows[0]["bg_max_tckts"].ToString(), EncodeRequired);
        //            if (cnf_dt.Rows.Count > 0)
        //            {
        //                bgs_product.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
        //                bgs_product.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
        //            }
        //            for (int j = 0; j < prd_dt.Rows.Count; j++)
        //            {
        //                BGS_ProdDtls product = new BGS_ProdDtls();
        //                List<BGpickupPoints> pickups = new List<BGpickupPoints>();
        //                if (prd_dt.Rows[j]["lang_cd"].ToString() == lang_dt.Rows[i]["lang_cd"].ToString())
        //                {
        //                    Tour.Lang = prd_dt.Rows[j]["lang_cd"].ToString();
        //                    product.id = Base64Encode(prd_dt.Rows[j]["bg_prod_id"].ToString(), EncodeRequired);
        //                    product.title = Base64Encode(prd_dt.Rows[j]["bg_prod_nam"].ToString(), EncodeRequired);
        //                    WKG.GatewaySSM.Model.BigBus bigBuses = JsonConvert.DeserializeObject<WKG.GatewaySSM.Model.BigBus>(prd_dt.Rows[j]["bg_prod_dtls"].ToString());
        //                    product.description = bigBuses.description == null ? "" : Base64Encode(bigBuses.description.ToString(), EncodeRequired);
        //                    product.shortDescription = bigBuses.shortDescription == null ? "" : Base64Encode(bigBuses.shortDescription.ToString(), EncodeRequired);
        //                    product.cover_image_url = bigBuses.coverImageUrl == null ? "" : Base64Encode(bigBuses.coverImageUrl.ToString(), EncodeRequired);
        //                    product.cover_image_url = (prd_dt.Rows[j]["img_nam"].ToString() == null || prd_dt.Rows[j]["img_nam"].ToString() == "") ? "" : Base64Encode("bg/" + prd_dt.Rows[j]["img_nam"].ToString(), EncodeRequired);
        //                    product.CancellationPolicy = (prd_dt.Rows[j]["cncl_plcy"].ToString() == null || prd_dt.Rows[j]["cncl_plcy"].ToString() == "") ? ((hmpg_dt.Rows[0]["bg_cncl_plcy"].ToString() == null || hmpg_dt.Rows[0]["bg_cncl_plcy"].ToString() == "") ? "" : Base64Encode(hmpg_dt.Rows[0]["bg_cncl_plcy"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["cncl_plcy"].ToString(), EncodeRequired);
        //                    product.OnlineCancellationPolicy = bigBuses.cancellationPolicy == null ? "" : Base64Encode(bigBuses.cancellationPolicy, EncodeRequired);
        //                    product.CancelRefund = (prd_dt.Rows[j]["cncl_rfnd"].ToString() == null || prd_dt.Rows[j]["cncl_rfnd"].ToString() == "") ? hmpg_dt.Rows[0]["bg_cncl_rfnd"].ToString() == null ? "0" : Base64Encode(hmpg_dt.Rows[0]["bg_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired) : Base64Encode(prd_dt.Rows[j]["cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);

        //                    List<string> strings = bigBuses.inclusions;
        //                    List<string> new_strings = new List<string>();
        //                    for (var r = 0; r < strings.Count; r++)
        //                    {
        //                        string[] tokens = strings[r].Split(',');
        //                        if (tokens.Any())
        //                        {
        //                            new_strings.Add(Base64Encode(tokens[0], EncodeRequired));
        //                        }
        //                    }
        //                    List<string> strings_ex = bigBuses.exclusions;
        //                    List<string> new_strings_ex = new List<string>();
        //                    for (var r = 0; r < strings_ex.Count; r++)
        //                    {
        //                        string[] tokens = strings_ex[r].Split(',');
        //                        if (tokens.Any())
        //                        {
        //                            new_strings_ex.Add(Base64Encode(tokens[0], EncodeRequired));
        //                        }
        //                    }
        //                    List<string> strings_hg = bigBuses.highlights;
        //                    List<string> new_strings_hg = new List<string>();
        //                    for (var r = 0; r < strings_hg.Count; r++)
        //                    {
        //                        string[] tokens = strings_hg[r].Split(',');
        //                        if (tokens.Any())
        //                        {
        //                            new_strings_hg.Add(Base64Encode(tokens[0], EncodeRequired));
        //                        }
        //                    }

        //                    product.included = new_strings;
        //                    product.excluded = new_strings_ex;
        //                    product.highlights = new_strings_hg;
        //                    product.instantConfirmation = Base64Encode(bigBuses.instantConfirmation.ToString(), EncodeRequired);
        //                    product.instantDelivery = Base64Encode(bigBuses.instantDelivery.ToString(), EncodeRequired);
        //                    List<options> _options = new List<options>();
        //                    _options = bigBuses.options;
        //                    foreach (var option in _options)
        //                    {
        //                        if (option.@default == true)
        //                        {
        //                            if (option.duration != null)
        //                            {
        //                                product.duration = Base64Encode(option.duration.ToString(), EncodeRequired);
        //                            }
        //                        }
        //                    }
        //                    List<_units> unitsLst = new List<_units>();
        //                    foreach (var t in _options)
        //                    {
        //                        foreach (var u in t.units)
        //                        {
        //                            _units units = new _units();
        //                            units.id = Base64Encode(u.id.ToString(), EncodeRequired);
        //                            units.internalName = Base64Encode(u.internalName.ToString(), EncodeRequired);
        //                            units.minAge = Base64Encode(u.restrictions.minAge.ToString(), EncodeRequired);
        //                            units.maxAge = Base64Encode(u.restrictions.maxAge.ToString(), EncodeRequired);
        //                            units.paxCount = Base64Encode(u.restrictions.paxCount.ToString(), EncodeRequired);
        //                            if (u.pricingFrom != null)
        //                            {
        //                                foreach (var h in u.pricingFrom)
        //                                {
        //                                    if (pos_grp.Rows.Count > 0 && pos_grp.Rows[0]["crncy_cd"].ToString() == h.currency)
        //                                    {
        //                                        units.Price = Base64Encode(WKG.General.Extensions.LfRoundAmount(((h.retail / Math.Pow(10, h.currencyPrecision)).ToString())), EncodeRequired);
        //                                    }
        //                                }
        //                            }
        //                            unitsLst.Add(units);
        //                        }
        //                        if (t.pickupPoints != null)
        //                        {
        //                            foreach (var p in t.pickupPoints)
        //                            {
        //                                BGpickupPoints pickupPoints = new BGpickupPoints();
        //                                pickupPoints.id = p.id.ToString() == null ? "" : Base64Encode(p.id.ToString(), EncodeRequired);
        //                                pickupPoints.name = p.name.ToString() == null ? "" : Base64Encode(p.name.ToString(), EncodeRequired);
        //                                pickupPoints.address = p.address.ToString() == null ? "" : Base64Encode(p.address.ToString(), EncodeRequired);
        //                                pickupPoints.latitude = p.latitude.ToString() == null ? "" : Base64Encode(p.latitude.ToString(), EncodeRequired);
        //                                pickupPoints.longitude = p.longitude.ToString() == null ? "" : Base64Encode(p.longitude.ToString(), EncodeRequired);
        //                                pickupPoints.street = p.street.ToString() == null ? "" : Base64Encode(p.street.ToString(), EncodeRequired);
        //                                pickupPoints.postalCode = p.postalCode.ToString() == null ? "" : Base64Encode(p.postalCode.ToString(), EncodeRequired);
        //                                pickups.Add(pickupPoints);
        //                            }

        //                        }
        //                    }

        //                    product.pickupPoints = pickups;
        //                    product.latitude = bigBuses.destination.latitude == null ? "" : Base64Encode(bigBuses.destination.latitude.ToString(), EncodeRequired);
        //                    product.longitude = bigBuses.destination.longitude == null ? "" : Base64Encode(bigBuses.destination.longitude.ToString(), EncodeRequired);
        //                    product.prod_featrd = Base64Encode(prd_dt.Rows[j]["prod_featrd"].ToString(), EncodeRequired);
        //                    product.ovrd_sort = prd_dt.Rows[j]["ovrd_sort"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[j]["ovrd_sort"].ToString(), EncodeRequired);
        //                    product.excptn_sort = prd_dt.Rows[j]["excptn_sort"].ToString() == null ? "" : Base64Encode(prd_dt.Rows[j]["excptn_sort"].ToString(), EncodeRequired);
        //                    product.BookingFee = (prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee"].ToString(), EncodeRequired);
        //                    product.BookingFeeType = (prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[j]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
        //                    product.units = unitsLst;
        //                    BGS_ProdDtls_lst.Add(product);
        //                }
        //            }
        //            bgs_product.ProdDtls = BGS_ProdDtls_lst;
        //            Tour.Product = bgs_product;
        //            BGS_Tour_lst.Add(Tour);
        //        }
        //        BGS_BigBus_det.Tour = BGS_Tour_lst;
        //        output = BGS_BigBus_det;
        //        logDets.Logdt = DateTime.Now;
        //        logDets.Log_res = JsonConvert.SerializeObject(output);
        //        logDets.errordtls = "";
        //    }
        //    catch (Exception ex)
        //    {
        //        logDets.Log_res = "";
        //        logDets.Logdt = DateTime.Now;
        //        logDets.errordtls = ex.Message;
        //        output.Errors = new List<BigBusError> { new BigBusError { ErrorText = ex.Message } };
        //        this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()},Input: {SSMId}");
        //    }
        //    finally
        //    {
        //        logDets.Type = "Response";
        //        var tourser = this.GetService<ISSMLogService>();

        //        log.Add(logDets);

        //        /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
        //        await tourser.AddLogDetails(SSMId, Poscd, "GetBigBusDetails", log);
        //    }
        //    return output;
        //}


        //private List<string> RmsFnCommaSplit( string input, char delimiter )
        //{
        //    if (string.IsNullOrEmpty(input))
        //        return new List<string>();

        //    return input.Split(delimiter).Where(x => !string.IsNullOrEmpty(x)).ToList();
        //}

        //public async Task<TUIProductDetails> GetTUIProductDetails_NotInUse(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired)
        //{
        //    var output = new TUIProductDetails();
        //    List<LogDets> log = new List<LogDets>();
        //    LogDets logDets = new LogDets();

        //    try
        //    {
        //        var dbParamters = new DBParameters();
        //        dbParamters.Add("@SSMId", $"{SSMId}");
        //        //string query = $"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_ssm_config POS INNER JOIN wkg_pos_grp_mast GRP ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id = '" + SSMId+ "'), ',')) ;";
        //        //query += $"SELECT api_gtwy_mode,tui_bkng_fee,tui_aval_mnts_for,tui_cncl_plcy,tui_cncl_rfnd,tui_dflt_flds,tui_max_tckts  FROM wkg_cntrl_param_mast ;"; //crncy_cd,crncy_symbl
        //        //query += $"SELECT tui_ctgry_id,tui_ctgry_nam,lang_cd FROM wkg_tui_ctgry where ISNULL(act_inact_ind,0)=1 and ISNULL(tui_ctgry_aval,0)=1 and (ISNULL(ctgry_typ_cds,'') like '%Acti%' or ISNULL(ctgry_typ_cds,'')='');";
        //        //query += $"SELECT tui_ctgry_id,tui_ctgry_nam,lang_cd FROM wkg_tui_ctgry where ISNULL(act_inact_ind,0)=1 and ISNULL(tui_ctgry_aval,0)=1 and (ISNULL(ctgry_typ_cds,'') like '%Tour%' or ISNULL(ctgry_typ_cds,'')='') ;";
        //        //query += $"SELECT tui_prod_id,P.lang_cd," +
        //        //    $"CASE WHEN PEG.prod_nam IS NOT NULL  THEN PEG.prod_nam ELSE  tui_prod_nam END tui_prod_nam,tui_prod_dtls,ISNULL(ovrd.tui_ctgry_ids,'OTH') tui_ctgry_ids," +
        //        //    //$"CASE WHEN (SELECT COUNT(*) FROM [dbo].[wkg_tui_ctgry]" +
        //        //    //$"WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,'OTH'), ',')) and ISNULL(ctgry_typ_cds,'') like '%Tour%')> 0 THEN 1 else 0 END as tour" +
        //        //    //$",CASE WHEN(SELECT COUNT(*) FROM [dbo].[wkg_tui_ctgry]" +
        //        //    //$"WHERE tui_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,'OTH'),',')) and ISNULL(ctgry_typ_cds,'') like '%Acti%')> 0 THEN 1 else 0 END as Acti" +
        //        //    //$"," +
        //        //    $"CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam" +
        //        //    $",ISNULL(PE.wkg_markup,0)wkg_markup,ISNULL(ovrd.prod_featrd,0)prod_featrd,ISNULL(ovrd.latitude,0)latitude,ISNULL(ovrd.longitude,0)longitude,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ," +
        //        //    $" CASE WHEN ISNULL(SO.tui_ctgry_ids,'')='' THEN CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN" +
        //        //    $" 'OTH' else P.tui_ctgry_ids END else" +
        //        //    $"  SO.tui_ctgry_ids END as 'ctgrynam'," +
        //        //    $"CASE WHEN (CASE WHEN ISNULL(SO.tui_ctgry_ids,'')='' THEN CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN" +
        //        //    $"'OTH' else P.tui_ctgry_ids END else SO.tui_ctgry_ids" +
        //        //    $" END)= 'OTH' THEN 1 ELSE" +
        //        //    $" CASE WHEN STUFF((SELECT DISTINCT ',' + ctgry_typ_cds FROM wkg_tui_ctgry WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.RMS_FN_COMMASPLIT((CASE WHEN ISNULL(SO.tui_ctgry_ids, '') = '' THEN" +
        //        //    $" CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN 'OTH' else P.tui_ctgry_ids END else" +
        //        //    $" SO.tui_ctgry_ids END),',')) FOR XML PATH('')), 1, 1, '') LIKE '%Acti%' THEN 1 ELSE 0 END END 'Acticnt'," +
        //        //    $"CASE WHEN(CASE WHEN ISNULL(SO.tui_ctgry_ids,'')= '' THEN" +
        //        //    $" CASE WHEN ISNULL(P.tui_ctgry_ids,'')= '' THEN" +
        //        //    $" 'OTH' else P.tui_ctgry_ids END else" +
        //        //    $"  SO.tui_ctgry_ids END)= 'OTH' THEN 1 ELSE " +
        //        //    $" CASE WHEN STUFF((SELECT DISTINCT ',' + ctgry_typ_cds FROM wkg_tui_ctgry WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.RMS_FN_COMMASPLIT((CASE WHEN ISNULL(SO.tui_ctgry_ids, '') = '' THEN" +
        //        //    $" CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN" +
        //        //    $" 'OTH' else P.tui_ctgry_ids END else SO.tui_ctgry_ids END),',')) FOR XML PATH('')), 1, 1, '') LIKE '%Tour%' THEN 1 ELSE 0 END END 'Tourcnt',ISNULL(pssngr_info_req,0)pssngr_info_req,ISNULL(extra_data_req,0)extra_data_req" +
        //        //    $" FROM [dbo].wkg_tui_prod_dtl P " +
        //        //    $" INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId " +
        //        //    $" LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id" +
        //        //    $" LEFT JOIN wkg_supp_img_dtls I ON P.tui_prod_id = I.prod_id AND I.supp_map_id = 'TUI' and ISNULL(I.act_inact_ind,0)= 1 and ISNULL(i.img_aval,0)= 1" +
        //        //    $" LEFT JOIN wkg_supp_prod_ovrd SO ON SO.prod_id=P.tui_prod_id" +
        //        //    $" LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.tui_prod_id and PEG.supp_map_id='TUI' and  PEG.lang_cd=P.lang_cd" +
        //        //    $" LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.tui_prod_id = PE.Prod_id AND PE.supp_map_id = 'TUI' AND PE.pos_grp_id=ssm.pos_grp_id" +
        //        //    $" LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.tui_prod_id AND ovrd.supp_map_id='TUI'" +
        //        //    $" LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1" +
        //        //    $" where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.tui_prod_aval,0)=1  and ISNULL(PE.act_inact_ind,1)=1 and( P.tui_city_cd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds,''), ',')));";
        //        //query += $"SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='TUI';";

        //        string query = @"SELECT lang_cd FROM wkg_pos_accptd_lang where ISNULL(act_inact_ind,0)=1 and lang_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit((SELECT lang_cds FROM wkg_pos_ssm_config POS INNER JOIN wkg_pos_grp_mast GRP ON POS.pos_grp_id = GRP.pos_grp_id WHERE ssm_id = @SSMId), ',')) ;
        //          SELECT api_gtwy_mode,tui_bkng_fee,tui_aval_mnts_for,tui_cncl_plcy,tui_cncl_rfnd,tui_dflt_flds,tui_max_tckts  FROM wkg_cntrl_param_mast ;
        //          SELECT tui_ctgry_id,tui_ctgry_nam,lang_cd FROM wkg_tui_ctgry where ISNULL(act_inact_ind,0)=1 and ISNULL(tui_ctgry_aval,0)=1 and (ISNULL(ctgry_typ_cds,'') like '%Acti%' or ISNULL(ctgry_typ_cds,'')='');
        //          SELECT tui_ctgry_id,tui_ctgry_nam,lang_cd FROM wkg_tui_ctgry where ISNULL(act_inact_ind,0)=1 and ISNULL(tui_ctgry_aval,0)=1 and (ISNULL(ctgry_typ_cds,'') like '%Tour%' or ISNULL(ctgry_typ_cds,'')='');
        //          SELECT tui_prod_id,P.lang_cd,
        //          CASE WHEN PEG.prod_nam IS NOT NULL  THEN PEG.prod_nam ELSE  tui_prod_nam END tui_prod_nam,tui_prod_dtls,ISNULL(ovrd.tui_ctgry_ids,'OTH') tui_ctgry_ids,

        //            CASE WHEN IM.img_nam IS NOT NULL THEN IM.img_nam ELSE  ISNULL(I.img_nam,'') END img_nam
        //            ,ISNULL(PE.wkg_markup,0)wkg_markup,ISNULL(ovrd.prod_featrd,0)prod_featrd,ISNULL(ovrd.latitude,0)latitude,ISNULL(ovrd.longitude,0)longitude,isnull(ovrd.sort_ordr,9999)ovrd_sort,isnull(PE.sort_ordr,9999)excptn_sort,ssm.bkng_fee as ssm_bkng_fee,ssm.bkng_fee_typ as ssm_bkng_fee_typ,ovrd.bkng_fee as ovrd_bkng_fee,ovrd.bkng_fee_typ as ovrd_bkng_fee_typ,
        //             CASE WHEN ISNULL(SO.tui_ctgry_ids,'')='' THEN CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN
        //             'OTH' else P.tui_ctgry_ids END else
        //              SO.tui_ctgry_ids END as 'ctgrynam',
        //            CASE WHEN (CASE WHEN ISNULL(SO.tui_ctgry_ids,'')='' THEN CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN
        //            'OTH' else P.tui_ctgry_ids END else SO.tui_ctgry_ids
        //             END)= 'OTH' THEN 1 ELSE
        //             CASE WHEN STUFF((SELECT DISTINCT ',' + ctgry_typ_cds FROM wkg_tui_ctgry WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.RMS_FN_COMMASPLIT((CASE WHEN ISNULL(SO.tui_ctgry_ids, '') = '' THEN
        //             CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN 'OTH' else P.tui_ctgry_ids END else
        //             SO.tui_ctgry_ids END),',')) FOR XML PATH('')), 1, 1, '') LIKE '%Acti%' THEN 1 ELSE 0 END END 'Acticnt',
        //            CASE WHEN(CASE WHEN ISNULL(SO.tui_ctgry_ids,'')= '' THEN
        //             CASE WHEN ISNULL(P.tui_ctgry_ids,'')= '' THEN
        //             'OTH' else P.tui_ctgry_ids END else
        //              SO.tui_ctgry_ids END)= 'OTH' THEN 1 ELSE 
        //             CASE WHEN STUFF((SELECT DISTINCT ',' + ctgry_typ_cds FROM wkg_tui_ctgry WHERE tui_ctgry_id IN(SELECT custpricetype FROM dbo.RMS_FN_COMMASPLIT((CASE WHEN ISNULL(SO.tui_ctgry_ids, '') = '' THEN
        //             CASE WHEN ISNULL(P.tui_ctgry_ids, '') = '' THEN
        //             'OTH' else P.tui_ctgry_ids END else SO.tui_ctgry_ids END),',')) FOR XML PATH('')), 1, 1, '') LIKE '%Tour%' THEN 1 ELSE 0 END END 'Tourcnt',ISNULL(pssngr_info_req,0)pssngr_info_req,ISNULL(extra_data_req,0)extra_data_req
        //             FROM [dbo].wkg_tui_prod_dtl P 
        //             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id=@SSMId 
        //             LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id
        //             LEFT JOIN wkg_supp_img_dtls I ON P.tui_prod_id = I.prod_id AND I.supp_map_id = 'TUI' and ISNULL(I.act_inact_ind,0)= 1 and ISNULL(i.img_aval,0)= 1
        //             LEFT JOIN wkg_supp_prod_ovrd SO ON SO.prod_id=P.tui_prod_id
        //             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id= P.tui_prod_id and PEG.supp_map_id='TUI' and  PEG.lang_cd=P.lang_cd
        //             LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.tui_prod_id = PE.Prod_id AND PE.supp_map_id = 'TUI' AND PE.pos_grp_id=ssm.pos_grp_id
        //             LEFT JOIN wkg_supp_prod_ovrd ovrd ON  ovrd.prod_id=P.tui_prod_id AND ovrd.supp_map_id='TUI'
        //             LEFT JOIN wkg_img_dtls IM ON IM.img_srl=ovrd.img_srl and isnull(IM.act_inact_ind,0)=1
        //             where ISNULL(P.act_inact_ind,0)=1 and ISNULL(P.tui_prod_aval,0)=1  and ISNULL(PE.act_inact_ind,1)=1 and( P.tui_city_cd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds,''), ',')));
        //         SELECT ISNULL(email_req,0)email_req,ISNULL(mobile_req,0)mobile_req,bkng_fee,bkng_fee_typ FROM wkg_supp_config where supp_map_id='TUI';";


        //        //OR  P.appl_city_cds IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds,''), ','))

        //        DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
        //        DataTable lng_dt = ds.Tables[0];
        //        DataTable curr_dt = ds.Tables[1];
        //        DataTable act_ctg_typ_dt = ds.Tables[2];
        //        DataTable tour_ctg_typ_dt = ds.Tables[3];
        //        DataTable prd_dt = ds.Tables[4];
        //        DataTable cnf_dt = ds.Tables[5];

        //        string CategoryTypes = "";
        //        List<WKG.GatewaySSM.Model.Tour> Tour_list = new List<WKG.GatewaySSM.Model.Tour>();
        //        TUIProductDetails tUIProductDetails = new TUIProductDetails();
        //        tUIProductDetails.SuppMapId = "TUI";
        //        for (int i = 0; i < lng_dt.Rows.Count; i++)
        //        {
        //            WKG.GatewaySSM.Model.Tour tour = new WKG.GatewaySSM.Model.Tour();
        //            tour.Lang = lng_dt.Rows[i]["lang_cd"].ToString();
        //            TourDtls tourDtls = new TourDtls();
        //            if (cnf_dt.Rows.Count > 0)
        //            {
        //                tourDtls.email_req = Base64Encode(cnf_dt.Rows[0]["email_req"].ToString(), EncodeRequired);
        //                tourDtls.mobile_req = Base64Encode(cnf_dt.Rows[0]["mobile_req"].ToString(), EncodeRequired);
        //            }                    
        //            tourDtls.TuiMaxTckts = curr_dt.Rows[0]["tui_max_tckts"].ToString() == null ? "" : Base64Encode(curr_dt.Rows[0]["tui_max_tckts"].ToString(), EncodeRequired);
        //            tourDtls.TuiDfltFlds = curr_dt.Rows[0]["tui_dflt_flds"].ToString() == null ? "" : Base64Encode(curr_dt.Rows[0]["tui_dflt_flds"].ToString(), EncodeRequired);
        //            //tourDtls.tckt_bkng_fee= curr_dt.Rows[0]["tui_bkng_fee"].ToString()==null?"": Base64Encode(curr_dt.Rows[0]["tui_bkng_fee"].ToString(), EncodeRequired);
        //            tourDtls.tui_aval_mnts_for = curr_dt.Rows[0]["tui_aval_mnts_for"].ToString()==null?"": Base64Encode(curr_dt.Rows[0]["tui_aval_mnts_for"].ToString(), EncodeRequired);
        //            tourDtls.CancellationPolicy = curr_dt.Rows[0]["tui_cncl_plcy"].ToString()==null?"": Base64Encode(curr_dt.Rows[0]["tui_cncl_plcy"].ToString(), EncodeRequired);
        //            tourDtls.CancelRefund = curr_dt.Rows[0]["tui_cncl_rfnd"].ToString()==null?"0": Base64Encode(curr_dt.Rows[0]["tui_cncl_rfnd"].ToString().ToUpper() == "TRUE" ? "1" : "0", EncodeRequired);
        //            TUI_Product product = new TUI_Product();
        //            //List<Currency> Currencylist = new List<Currency>();
        //            List<TourTyp> TourTyplist = new List<TourTyp>();
        //            List<TourTyp> ActTyplist = new List<TourTyp>();
        //            List<TUI_ProdDtls> productLst = new List<TUI_ProdDtls>();
        //            //for (int j = 0; j < curr_dt.Rows.Count; j++)
        //            //{
        //            //    List<Currency> Currencylst = new List<Currency>();
        //            //    Currency Currency = new Currency();
        //            //    Currency.crncy_cd = Base64Encode(curr_dt.Rows[j]["crncy_cd"].ToString(), EncodeRequired);
        //            //    Currency.crncy_symbl = Base64Encode(curr_dt.Rows[j]["crncy_symbl"].ToString(), EncodeRequired);
        //            //    Currencylst.Add(Currency);
        //            //    Currencylist.AddRange(Currencylst);
        //            //}
        //            for (int k = 0; k < tour_ctg_typ_dt.Rows.Count; k++)
        //            {
        //                if (tour_ctg_typ_dt.Rows[k]["lang_cd"].ToString() == lng_dt.Rows[i]["lang_cd"].ToString())
        //                {
        //                    List<TourTyp> TourTyp_l = new List<TourTyp>();
        //                    TourTyp TourTyp = new TourTyp();
        //                    TourTyp.tui_ctgry_id = Base64Encode(tour_ctg_typ_dt.Rows[k]["tui_ctgry_id"].ToString(), EncodeRequired);
        //                    TourTyp.tui_ctgry_nam = Base64Encode(tour_ctg_typ_dt.Rows[k]["tui_ctgry_nam"].ToString(), EncodeRequired);
        //                    TourTyp_l.Add(TourTyp);
        //                    TourTyplist.AddRange(TourTyp_l);
        //                }
        //            }
        //            for (int l = 0; l < act_ctg_typ_dt.Rows.Count; l++)
        //            {
        //                if (act_ctg_typ_dt.Rows[l]["lang_cd"].ToString() == lng_dt.Rows[i]["lang_cd"].ToString())
        //                {
        //                    List<TourTyp> act_typ_lst = new List<TourTyp>();
        //                    TourTyp act_typ = new TourTyp();
        //                    act_typ.tui_ctgry_id = Base64Encode(act_ctg_typ_dt.Rows[l]["tui_ctgry_id"].ToString(), EncodeRequired);
        //                    act_typ.tui_ctgry_nam = Base64Encode(act_ctg_typ_dt.Rows[l]["tui_ctgry_nam"].ToString(), EncodeRequired);
        //                    if(act_ctg_typ_dt.Rows[l]["tui_ctgry_id"].ToString()== "OTH")
        //                    {
        //                        CategoryTypes = act_ctg_typ_dt.Rows[l]["tui_ctgry_id"].ToString();
        //                    }
        //                    act_typ_lst.Add(act_typ);
        //                    ActTyplist.AddRange(act_typ_lst);
        //                }
        //            }
        //            for (int m = 0; m < prd_dt.Rows.Count; m++)
        //            {
        //                if (prd_dt.Rows[m]["lang_cd"].ToString() == lng_dt.Rows[i]["lang_cd"].ToString())
        //                {
        //                    TUI_Activity actv = JsonConvert.DeserializeObject<TUI_Activity>(prd_dt.Rows[m]["tui_prod_dtls"].ToString());
        //                    /*To Allow only CALENDAR-TIMESLOTS and CALENDAR-NO-TIMESLOTS booking product type products*/
        //                    if (actv.max_confirmation_time!="" && actv.max_confirmation_time!=null&& Convert.ToInt32(WKG.General.Extensions.GetDays(actv.max_confirmation_time)==""?0: WKG.General.Extensions.GetDays(actv.max_confirmation_time)) > 0)
        //                    {

        //                    }
        //                    else if (actv.booking_type == "CALENDAR-TIMESLOTS" || actv.booking_type == "CALENDAR-NO-TIMESLOTS")
        //                    {
        //                        string voucherusage = "";
        //                        TUI_ProdDtls prodDtls = new TUI_ProdDtls();
        //                        List<TUI_ProdDtls> productList = new List<TUI_ProdDtls>();
        //                        prodDtls.uuid = Base64Encode(prd_dt.Rows[m]["tui_prod_id"].ToString(), EncodeRequired);
        //                        prodDtls.title = Base64Encode(prd_dt.Rows[m]["tui_prod_nam"].ToString(), EncodeRequired);
        //                        if (actv.voucher_access_usage.ToString() == "MOBILE")
        //                        {
        //                            voucherusage = "Mobile voucher accepted.";
        //                        }
        //                        else if (actv.voucher_access_usage.ToString() == "PRINTED")
        //                        {
        //                            voucherusage = "Vouchers must be printed.";
        //                        }
        //                        else if (actv.voucher_access_usage.ToString() == "MIXED")
        //                        {
        //                            voucherusage = "Vouchers must be printed.";
        //                        }
        //                        prodDtls.booking_type = actv.booking_type == null ? "" : Base64Encode(actv.booking_type.ToString(), EncodeRequired);
        //                        prodDtls.cutoff_time = actv.cutoff_time == null ? "" : Base64Encode(WKG.General.Extensions.GetDateinFormat(actv.cutoff_time.ToString()), EncodeRequired);// actv.cutoff_time.ToString();
        //                        prodDtls.cutoff_Days = actv.cutoff_time == null ? "" : (WKG.General.Extensions.GetDays(actv.cutoff_time.ToString()) != "" ? Base64Encode(WKG.General.Extensions.GetDays(actv.cutoff_time.ToString()), EncodeRequired) : "");
        //                        prodDtls.cutoff_Hours = actv.cutoff_time == null ? "" : (WKG.General.Extensions.GetHours(actv.cutoff_time.ToString()) != "" ? Base64Encode(WKG.General.Extensions.GetHours(actv.cutoff_time.ToString()), EncodeRequired) : "");
        //                        prodDtls.cutoff_Minutes = actv.cutoff_time == null ? "" : (WKG.General.Extensions.GetMinutes(actv.cutoff_time.ToString()) != "" ? Base64Encode(WKG.General.Extensions.GetMinutes(actv.cutoff_time.ToString()), EncodeRequired) : "");
        //                        prodDtls.description = actv.description == null ? "" : Base64Encode(actv.description.ToString(), EncodeRequired);
        //                        //prodDtls.CategoryTypes = (prd_dt.Rows[m]["ctgrynam"].ToString()==null|| prd_dt.Rows[m]["ctgrynam"].ToString() =="")? Base64Encode(CategoryTypes, EncodeRequired) : Base64Encode(prd_dt.Rows[m]["ctgrynam"].ToString(), EncodeRequired);
        //                        //if (curr_dt.Rows[0]["api_gtwy_mode"].ToString() == "T")
        //                        //{
        //                        //    if (m < (prd_dt.Rows.Count / 2))
        //                        //    {
        //                        //        prodDtls.TourTyp = Base64Encode("1", EncodeRequired);
        //                        //        prodDtls.ActvtsTyp = Base64Encode("0", EncodeRequired);
        //                        //    }
        //                        //    else
        //                        //    {
        //                        //        prodDtls.TourTyp = Base64Encode("0", EncodeRequired);
        //                        //        prodDtls.ActvtsTyp = Base64Encode("1", EncodeRequired);
        //                        //    }
        //                        //}
        //                        //else
        //                        //{
        //                            prodDtls.TourTyp = Base64Encode(prd_dt.Rows[m]["Tourcnt"].ToString(), EncodeRequired);
        //                            prodDtls.ActvtsTyp = Base64Encode(prd_dt.Rows[m]["Acticnt"].ToString(), EncodeRequired);
        //                        //}

        //                        prodDtls.retail_price = Base64Encode((actv.retail_price.value + Convert.ToDecimal(prd_dt.Rows[m]["wkg_markup"])).ToString(), EncodeRequired);
        //                        prodDtls.currency = Base64Encode(actv.retail_price.currency.ToString(), EncodeRequired);
        //                        prodDtls.cover_image_url = prd_dt.Rows[m]["img_nam"].ToString()==null?"":Base64Encode("tui/" + prd_dt.Rows[m]["img_nam"].ToString(), EncodeRequired);
        //                        //prodDtls.excptn_sort = prd_dt.Rows[m]["excptn_sort"].ToString()==null?"":Base64Encode(prd_dt.Rows[m]["excptn_sort"].ToString(), EncodeRequired);
        //                        //prodDtls.ovrd_sort = prd_dt.Rows[m]["ovrd_sort"].ToString()==null?"":Base64Encode(prd_dt.Rows[m]["ovrd_sort"].ToString(), EncodeRequired);
        //                        prodDtls.about = Base64Encode(actv.about.ToString(), EncodeRequired);
        //                        prodDtls.about_markdown = Base64Encode(actv.about_markdown.ToString(), EncodeRequired);
        //                        prodDtls.meeting_point = actv.meeting_point == null ? "" : Base64Encode(actv.meeting_point.ToString(), EncodeRequired);
        //                        List<string> strings = actv.included;
        //                        List<string> new_strings = new List<string>();
        //                        for (var r = 0; r < strings.Count; r++)
        //                        {
        //                            string[] tokens = strings[r].Split(',');
        //                            if (tokens.Any())
        //                            {
        //                                new_strings.Add(Base64Encode(tokens[0], EncodeRequired));
        //                            }
        //                        }
        //                        prodDtls.included = new_strings;
        //                        List<string> new_strings_h = new List<string>();
        //                        List<string> hstrings = actv.highlights;
        //                        for (var r = 0; r < hstrings.Count; r++)
        //                        {
        //                            string[] tokens = hstrings[r].Split(',');
        //                            if (tokens.Any())
        //                            {
        //                                new_strings_h.Add(Base64Encode(tokens[0], EncodeRequired));
        //                            }
        //                        }
        //                        prodDtls.highlights = new_strings_h;
        //                        List<string> new_strings_n = new List<string>();
        //                        List<string> nstrings = actv.not_included;
        //                        for (var r = 0; r < nstrings.Count; r++)
        //                        {
        //                            string[] tokens = nstrings[r].Split(',');
        //                            if (tokens.Any())
        //                            {
        //                                new_strings_n.Add(Base64Encode(tokens[0], EncodeRequired));
        //                            }
        //                        }
        //                        prodDtls.not_included = new_strings_n;
        //                        prodDtls.operational_days = actv.operational_days == null ? "" : Base64Encode(actv.operational_days.ToString(), EncodeRequired);
        //                        prodDtls.voucher_access_usage = Base64Encode(voucherusage, EncodeRequired);
        //                        prodDtls.duration_range = actv.duration_range == null ? (actv.validity == null ? "" : Base64Encode(WKG.General.Extensions.GetDateinFormat(actv.validity.ToString()), EncodeRequired)) : Base64Encode(WKG.General.Extensions.GetDateinFormat(actv.duration_range.ToString()), EncodeRequired);
        //                        prodDtls.features = actv.features;
        //                        foreach (var h in prodDtls.features)
        //                        {
        //                            h.code = Base64Encode(h.code, EncodeRequired);
        //                            h.name = Base64Encode(h.name, EncodeRequired);
        //                        }
        //                        prodDtls.latitude = Base64Encode(actv.latitude.ToString(), EncodeRequired);
        //                        prodDtls.longitude = Base64Encode(actv.longitude.ToString(), EncodeRequired);
        //                        prodDtls.BookingFee = (prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee"].ToString() == null || cnf_dt.Rows[0]["bkng_fee"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee"].ToString(), EncodeRequired);
        //                        prodDtls.BookingFeeType = (prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString() == "") ? ((prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == null || prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString() == "") ? ((cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == null || cnf_dt.Rows[0]["bkng_fee_typ"].ToString() == "") ? "" : Base64Encode(cnf_dt.Rows[0]["bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ssm_bkng_fee_typ"].ToString(), EncodeRequired)) : Base64Encode(prd_dt.Rows[m]["ovrd_bkng_fee_typ"].ToString(), EncodeRequired);
        //                        prodDtls.PssngrInfoReq= Base64Encode(prd_dt.Rows[m]["pssngr_info_req"].ToString(), EncodeRequired);
        //                        prodDtls.ExtraDataReq= Base64Encode(prd_dt.Rows[m]["extra_data_req"].ToString(), EncodeRequired);
        //                        List<string> new_strings_o = new List<string>();
        //                        List<string> ostrings = actv.order_box_elements;
        //                        for (var r = 0; r < ostrings.Count; r++)
        //                        {
        //                            string[] tokens = ostrings[r].Split(',');
        //                            if (tokens.Any())
        //                            {
        //                                new_strings_o.Add(Base64Encode(tokens[0], EncodeRequired));
        //                            }
        //                        }
        //                        prodDtls.order_box_elements = new_strings_o;
        //                        prodDtls.free_cancellation = Base64Encode(actv.free_cancellation.ToString(), EncodeRequired);
        //                        productList.Add(prodDtls);
        //                        productLst.AddRange(productList);
        //                    }
        //                }
        //            }
        //            //tourDtls.Currency = Currencylist;
        //            //tourDtls.TourTyp = TourTyplist;
        //            //tourDtls.ActvtsTyp = ActTyplist;
        //            tour.TourDtls = tourDtls;
        //            product.ProdDtls = productLst;
        //            tour.Product = product;
        //            Tour_list.Add(tour);
        //        }
        //        tUIProductDetails.Tour = Tour_list;
        //        output = tUIProductDetails;
        //        logDets.Logdt = DateTime.Now;
        //        logDets.Log_res = JsonConvert.SerializeObject(output);
        //        logDets.errordtls = "";
        //    }
        //    catch (Exception ex)
        //    {
        //        logDets.Log_res = "";
        //        logDets.Logdt = DateTime.Now;
        //        logDets.errordtls =ex.Message;
        //        output.Errors = new List<TUIError> { new TUIError { ErrorText = ex.Message } };
        //        this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input : {Poscd}");
        //    }
        //    finally
        //    {
        //        var tourser = this.GetService<ISSMLogService>();
        //        logDets.Type = "Response";

        //        log.Add(logDets);

        //        /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
        //        await tourser.AddLogDetails(SSMId, Poscd, "GetTUIProductDetails", log);
        //    }
        //    return output;
        //}

        /*Method to validate and process discount codes*/
        //public async Task<WKGPromoOutput> WKGDiscount(SessionInfo sessionInfo, WKGPromoInput input)
        //{
        //    var output = new WKGPromoOutput();
        //    List<LogDets> log = new List<LogDets>();
        //    var prodinfo = new List<TempTable>();
        //    var diffdtls = new List<TempTable>();
        //    var DiscntCd = new List<TempTable>();
        //    var DiscntAncCd = new List<TempTable>();
        //    var AncDis = new List<TempTable>();
        //    var DiscntCdSrl = new List<TempTable>();

        //    var rps_discnt_rule_mast = new List<rps_discnt_rule_mast>();
        //    var rps_discnt_anc_dtls = new List<rps_discnt_anc_dtls>();
        //    var suppCdList = new List<string>();
        //    LogDets logDets = new LogDets();

        //    string status = string.Empty;
        //    string message = string.Empty;
        //    try
        //    {
        //        string discnt_rule_typ = string.Empty;
        //        string querySupp = string.Empty;
        //        var dbParamtersSupp = new DBParameters();
        //        dbParamtersSupp.Add("@bsktId", input.BasketId);
        //        switch (input.SuppMapId)
        //        {
        //            case "BG":
        //                querySupp = @"select '1' itm_qty,tckt_sell_rate itm_price,diff.diffrt_cd  from wkg_bg_bskt_tckt_dtls tckt
        //                  INNER JOIN rps_diffrt_mast diff ON diff.bg_unit=tckt.diff_cd
        //                  where bskt_id=@bsktId";
        //                break;
        //            case "TUI":
        //                querySupp = @"select tckt.tckt_qty itm_qty,tckt_sell_rate itm_price,diff.diffrt_cd  from wkg_tui_bskt_tckt_dtls tckt
        //                  INNER JOIN rps_diffrt_mast diff ON diff.tui_unit=tckt.diff_code
        //                  where bskt_id=@bsktId";
        //                break;
        //            case "LTD":
        //                querySupp = @"select '1' itm_qty,sell_price itm_price,'ART' diffrt_cd  from wkg_ltd_bskt_tckt_dtls tckt
        //                  where bskt_id=@bsktId";
        //                break;
        //        }

        //        DataSet dsSupp = await this.DBUtils(true).GetDataSetAsync(querySupp, dbParamtersSupp);

        //        var tempDiffDtls = new List<PromoDiffDtls>();
        //        foreach (var item in input.DiffDtls)
        //        {
        //            tempDiffDtls.Add(new PromoDiffDtls { });
        //        }


        //        string commaSeparated = string.Join(",", input.DiffDtls.Select(product => product.ProductCd));
        //        bool discount_validity = false;
        //        string cust_cd = string.Empty;

        //        var dbParamters = new DBParameters();
        //        dbParamters.Add("@as_discnt_cd", input.DiscntCd);
        //        string query = $@"
        //                Declare @as_cust_cd Varchar(10);
        //                DECLARE @as_status CHAR(1);
        //                DECLARE @as_msg VARCHAR(200);
        //                Set @as_msg = '';
        //                Set @as_status = '';
        //                select @as_cust_cd = vrtl_cust_cd from wkg_cntrl_param_mast;


        //                IF NOT EXISTS(SELECT * FROM rps_discnt_rule_mast rl WHERE (@as_cust_cd)IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(rl.cust_cds,','))  AND discnt_cd= @as_discnt_cd)  
        //                BEGIN  
        //                     SET @as_status='F'  
        //                     SET @as_msg= 'Invalid Promocode'  
        //                END  
        //                ELSE IF EXISTS(SELECT * FROM rps_discnt_rule_mast rl WHERE (@as_cust_cd)IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(rl.cust_cds,','))  AND discnt_cd= @as_discnt_cd AND act_inact_ind='I')  
        //                BEGIN  
        //                    SET @as_status='F'  
        //                    SET @as_msg= 'Promocode Expired.'  
        //                END  
        //                ELSE IF NOT EXISTS(SELECT * FROM rps_discnt_rule_mast rl WHERE (@as_cust_cd)IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(rl.cust_cds,','))    
        //                AND discnt_cd= @as_discnt_cd AND act_inact_ind='A'  
        //                AND (discnt_frm_dt IS NULL OR (discnt_frm_dt <= REPLACE(CONVERT(VARCHAR,GETDATE(),106),' ','-')  AND discnt_to_dt >= REPLACE(CONVERT(VARCHAR,GETDATE(),106),' ','-'))))  
        //                BEGIN  
        //                    SET @as_status='F'  
        //                    SET @as_msg= 'Promocode Expired.'  
        //                END
        //                Select @as_status status_cd, @as_msg status_msg @as_cust_cd cust_cd;

        //                select * from rps_discnt_rule_mast where discnt_cd=@as_discnt_cd;
        //                select * from rps_discnt_anc_dtls where discnt_cd=@as_discnt_cd;
        //                select supp_cd from rps_supp_srv_mast where anc_id in({commaSeparated});
        //                SELECT discnt_rule_typ FROM rps_discnt_rule_mast rl WHERE (@as_cust_cd)IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(rl.cust_cds,','))  AND discnt_cd= @as_discnt_cd";

        //        DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);

        //        foreach (DataTable table in ds.Tables)
        //        {
        //            foreach (DataRow row in table.Rows)
        //            {
        //                if (table.Columns.Contains("status_cd"))
        //                {
        //                    if ((row["status_cd"]?.ToString() ?? "") == "")
        //                    {
        //                        cust_cd = row["cust_cd"]?.ToString() ?? "";
        //                        discount_validity = true;
        //                    }
        //                    else
        //                    {
        //                        output.Errors.Add(new PromoError { ErrorText = row["status_msg"]?.ToString() ?? "" });
        //                        discount_validity = false;
        //                    }
        //                }
        //                else if (table.Columns.Contains("discnt_cd") && table.Columns.Contains("discnt_desc") && table.Columns.Contains("cust_cds"))
        //                {
        //                    rps_discnt_rule_mast.Add(new rps_discnt_rule_mast
        //                    {
        //                        discnt_cd = row["discnt_cd"]?.ToString() ?? "",
        //                        discnt_desc = row["discnt_desc"]?.ToString() ?? "",
        //                        discnt_frm_dt = row["discnt_frm_dt"]?.ToString() ?? "",
        //                        discnt_to_dt = row["discnt_to_dt"]?.ToString() ?? "",
        //                        discnt_outlt_cds = row["discnt_outlt_cds"]?.ToString() ?? "",
        //                        act_inact_ind = row["act_inact_ind"]?.ToString() ?? "",
        //                        min_bskt_val = row["min_bskt_val"]?.ToString() ?? "",
        //                        discnt_val = row["discnt_val"]?.ToString() ?? "",
        //                        mod_dttm = row["mod_dttm"]?.ToString() ?? "",
        //                        mod_by_usr_cd = row["mod_by_usr_cd"]?.ToString() ?? "",
        //                        discnt_typ = row["discnt_typ"]?.ToString() ?? "",
        //                        mngr_discnt = row["mngr_discnt"]?.ToString() ?? "",
        //                        apply_prtl = row["apply_prtl"]?.ToString() ?? "",
        //                        prtl_prod_min = row["prtl_prod_min"]?.ToString() ?? "",
        //                        discnt_rule_typ = row["discnt_rule_typ"]?.ToString() ?? "",
        //                        discnt_rule_cds = row["discnt_rule_cds"]?.ToString() ?? "",
        //                        min_cmmsn_val = row["min_cmmsn_val"]?.ToString() ?? "",
        //                        cust_cds = row["cust_cds"]?.ToString() ?? "",
        //                        max_dis_prod_val = row["max_dis_prod_val"]?.ToString() ?? "",
        //                    });
        //                }
        //                else if (table.Columns.Contains("adult_pax") && table.Columns.Contains("anc_discnt_val") && table.Columns.Contains("anc_id"))
        //                {
        //                    rps_discnt_anc_dtls.Add(new Model.rps_discnt_anc_dtls
        //                    {
        //                        discnt_cd = row["discnt_cd"]?.ToString() ?? "",
        //                        anc_id = row["anc_id"]?.ToString() ?? "",
        //                        discnt_ind = row["discnt_ind"]?.ToString() ?? "",
        //                        anc_discnt_val = row["anc_discnt_val"]?.ToString() ?? "",
        //                        mod_dttm = row["mod_dttm"]?.ToString() ?? "",
        //                        mod_by_usr_cd = row["mod_by_usr_cd"]?.ToString() ?? "",
        //                        adult_pax = row["adult_pax"]?.ToString() ?? "",
        //                        child_pax = row["child_pax"]?.ToString() ?? "",
        //                    });
        //                }
        //                else if (table.Columns.Count == 1 && table.Columns.Contains("supp_cd"))
        //                {
        //                    suppCdList.Add(row["supp_cd"]?.ToString() ?? "");
        //                }
        //                else if (table.Columns.Count == 1 && table.Columns.Contains("discnt_rule_typ"))
        //                {
        //                    discnt_rule_typ = row["discnt_rule_typ"]?.ToString() ?? "";
        //                }
        //            }
        //        }
        //        if (discount_validity)
        //        {
        //            foreach (var item in tempDiffDtls)
        //            {
        //                prodinfo.Add(new TempTable
        //                {
        //                    prod_indx = int.Parse(item.ProductIndex),
        //                    prod_cd = double.Parse(item.ProductCd),
        //                    itm_qty = int.Parse(item.ItemQty),
        //                    itm_price = double.Parse(item.ItemPrice),
        //                    diffrt_cd = item.DiffrtCd,
        //                });
        //            }

        //            var cte1 = prodinfo
        //                .Where(p => p.itm_qty != null && p.diffrt_cd == null)
        //                .GroupBy(p => new { p.prod_indx, p.prod_cd })
        //                .Select(g => new
        //                {
        //                    prod_indx = g.Key.prod_indx,
        //                    prod_cd = g.Key.prod_cd,
        //                    qty = g.Sum(p => p.itm_qty ?? 0),
        //                    price = g.Sum(p => p.itm_price ?? 0)
        //                });

        //            var cte2 = prodinfo
        //                .Where(p => p.diffrt_cd != null && !new[] { "CRT", "ENF" }.Contains($"{p.diffrt_cd}"))
        //                .GroupBy(p => new { p.prod_indx, p.prod_cd })
        //                .Select(g => new
        //                {
        //                    prod_indx = g.Key.prod_indx,
        //                    prod_cd = g.Key.prod_cd,
        //                    qty = g.Sum(p => p.itm_qty ?? 0),
        //                    price = g.Sum(p => p.itm_price ?? 0)
        //                });

        //            var cte3 = prodinfo
        //                .Where(p => p.diffrt_cd != null && new[] { "CRT", "ENF" }.Contains($"{p.diffrt_cd}"))
        //                .GroupBy(p => new { p.prod_indx, p.prod_cd })
        //                .Select(g => new
        //                {
        //                    prod_indx = g.Key.prod_indx,
        //                    prod_cd = g.Key.prod_cd,
        //                    qty = g.Sum(p => p.itm_qty ?? 0),
        //                    price = g.Sum(p => p.itm_price ?? 0)
        //                });

        //            var cte4 = cte1.Concat(cte2);

        //            var cte5 = cte4
        //                .GroupBy(p => new { p.prod_indx, p.prod_cd })
        //                .Select(g => new
        //                {
        //                    prod_indx = g.Key.prod_indx,
        //                    prod_cd = g.Key.prod_cd,
        //                    qty = g.Sum(p => p.qty),
        //                    price = g.Sum(p => p.price)
        //                });

        //            var result = cte5
        //                .GroupJoin(cte3,
        //                    ct5 => new { ct5.prod_indx },
        //                    ct3 => new { ct3.prod_indx },
        //                    (ct5, ct3Group) => new
        //                    {
        //                        ct5.prod_indx,
        //                        ct5.prod_cd,
        //                        adult_qty = ct5.qty,
        //                        itm_adult_price = ct5.price,
        //                        child_qty = ct3Group.Sum(ct3 => ct3.qty),
        //                        itm_child_price = ct3Group.Sum(ct3 => ct3.price)
        //                    })
        //                .ToList();

        //            double BskSum = 0;
        //            foreach (var item in result)
        //            {
        //                diffdtls.Add(new TempTable
        //                {
        //                    prod_indx = item.prod_indx,
        //                    prod_cd = item.prod_cd,
        //                    itm_adult_price = item.itm_adult_price,
        //                    itm_child_price = item.itm_child_price,
        //                    adult_qty = item.adult_qty,
        //                    child_qty = item.child_qty,
        //                    sale_Amount = item.itm_adult_price + item.itm_child_price
        //                });
        //                BskSum += item.itm_adult_price + item.itm_child_price;
        //            }

        //            TempTable temp = null;
        //            var discntCd = rps_discnt_rule_mast.Join(diffdtls.Join(rps_discnt_rule_mast, dtl => { temp = dtl; return true; },
        //                           mast => RmsFnCommaSplit(mast.discnt_rule_cds, ',').Contains($"{temp.supp_cd}"),
        //                           (dtl, mast) => new { mast, dtl }).Where(joined => joined.mast.discnt_rule_typ == "S" &&
        //                           (joined.mast.min_cmmsn_val == null || double.Parse(joined.mast.min_cmmsn_val) <= (joined.dtl.comm_rate ?? 0)) &&
        //                           joined.mast.act_inact_ind == "A" && double.Parse(joined.mast.min_bskt_val) <= BskSum &&
        //                           (joined.mast.discnt_frm_dt == null || (DateTime.Parse(joined.mast.discnt_frm_dt) <= DateTime.Now && DateTime.Parse(joined.mast.discnt_to_dt) >= DateTime.Now)) &&
        //                           joined.mast.max_dis_prod_val == null &&
        //                           RmsFnCommaSplit(joined.mast.cust_cds, ',').Contains(cust_cd) &&
        //                           joined.mast.discnt_cd == input.DiscntCd).Select(joined => joined.mast.discnt_cd).Distinct(),
        //                           rl => rl.discnt_cd, ij => ij, (rl, ij) => new { rl.discnt_cd, DiscntTyp = "S" }).ToList();

        //            foreach (var item in discntCd)
        //            {
        //                DiscntCd.Add(new TempTable { discnt_cd = item.discnt_cd, discnt_typ = item.DiscntTyp[0] });
        //            }

        //            foreach (var tmp in diffdtls)
        //            {
        //                foreach (var rl in rps_discnt_rule_mast)
        //                {
        //                    if (rl.discnt_rule_typ == discnt_rule_typ && DiscntCd.Select(el => el.discnt_cd).Contains(rl.discnt_cd))
        //                    {
        //                        if (RmsFnCommaSplit(rl.discnt_rule_cds, ',').Contains($"{tmp.supp_cd}"))
        //                        {
        //                            tmp.discnt_cd_applcbl = rl.discnt_cd;
        //                        }
        //                    }
        //                }
        //            }
        //            double min_bskt_val;
        //            if (DiscntCd.Any(item => string.IsNullOrEmpty(item.discnt_cd)) && discnt_rule_typ == "S")
        //            {
        //                TempTable temp1 = null;
        //                bool isFirstConditionMet = !diffdtls
        //                                        .Join(rps_discnt_rule_mast,
        //                                            dtl => { temp1 = dtl; return true; },
        //                                            mast => RmsFnCommaSplit(mast.discnt_rule_cds, ',').Contains($"{temp1.supp_cd}"),
        //                                            (dtl, mast) => mast)
        //                                        .Any(mast => mast.discnt_rule_typ == "S" && mast.discnt_cd == input.DiscntCd);

        //                if (isFirstConditionMet)
        //                {
        //                    status = "F";
        //                    message = "Promocode applicable for certain products only.";
        //                }
        //                else
        //                {
        //                    bool isSecondConditionMet = !diffdtls
        //                        .Join(rps_discnt_rule_mast,
        //                            dtl => { temp = dtl; return true; },
        //                            mast => RmsFnCommaSplit(mast.discnt_rule_cds, ',').Contains($"{temp1.supp_cd}"),
        //                            (dtl, mast) => mast)
        //                        .Any(mast => mast.discnt_rule_typ == "S" && double.Parse(mast.min_bskt_val) <= BskSum && mast.discnt_cd == input.DiscntCd);

        //                    if (isSecondConditionMet)
        //                    {
        //                        min_bskt_val = diffdtls
        //                            .Join(rps_discnt_rule_mast,
        //                                dtl => { temp = dtl; return true; },
        //                                mast => RmsFnCommaSplit(mast.discnt_rule_cds, ',').Contains($"{temp.supp_cd}"),
        //                                (dtl, mast) => mast)
        //                            .Where(mast => mast.discnt_rule_typ == "S" && mast.discnt_cd == input.DiscntCd)
        //                            .Select(mast => double.Parse(mast.min_bskt_val))
        //                            .FirstOrDefault();

        //                        status = "F";
        //                        message = "Promocode applicable for sale above " + min_bskt_val.ToString();
        //                    }
        //                }
        //            }
        //            else if (discnt_rule_typ == "P")
        //            {
        //                var innerQuery = diffdtls.Join(rps_discnt_rule_mast, an => true, mast => true, (an, mast) => new { an, mast })
        //                                 .Where(x => x.mast.discnt_rule_typ == "P" && (x.mast.min_cmmsn_val == null ||
        //                                 (int.Parse(x.mast.min_cmmsn_val)) <= (x.an.comm_rate ?? 0)) && x.mast.act_inact_ind == "A" &&
        //                                 double.Parse(x.mast.min_bskt_val) <= BskSum && (x.mast.discnt_frm_dt == null ||
        //                                 (DateTime.Parse(x.mast.discnt_frm_dt) <= DateTime.Now && DateTime.Parse(x.mast.discnt_to_dt) >= DateTime.Now)) &&
        //                                !DiscntCd.Select(item => item.discnt_cd).Contains(x.mast.discnt_cd) &&
        //                                (x.mast.max_dis_prod_val == null || double.Parse(x.mast.max_dis_prod_val) >= x.an.sale_Amount) &&
        //                                x.mast.discnt_cd == input.DiscntCd).Select(x => x.mast.discnt_cd).Distinct().ToList();

        //                var PTemp = rps_discnt_rule_mast.Where(rl => innerQuery.Contains(rl.discnt_cd)).Select(rl => rl.discnt_cd)
        //                             .ToList();

        //                foreach (var item in PTemp)
        //                {
        //                    diffdtls.Add(new TempTable { discnt_cd = item });
        //                }
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        logDets.Type = "Response";
        //        logDets.errordtls = ex.Message;
        //        logDets.Logdt = DateTime.Now;
        //        var tourser = GetService<ISSMLogService>();
        //        log.Add(logDets);

        //        /*Calling AddLogDetails of SSMLogServices to insert API requests and responses*/
        //        await tourser.AddLogDetails(input.SSMId, input.Poscd, "WKGDiscount", log);

        //        output.Errors.Add(new PromoError { ErrorText = ex.Message });
        //    }
        //    return output;
        //}
        #endregion
    }
}
