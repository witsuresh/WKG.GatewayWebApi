using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using WKL.Data;
using System.Reflection;
using WKG.Tour.Core.Domain;
using System.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;

namespace WKG.GatewaySSM.Services
{
    public class AIService : WKLServiceManger, IAIService
    {


        public AIService(IServiceProvider serviceProvider, ILogger<SSMService> logger)
            : base(serviceProvider, logger)
        {
        }

        public async Task<AIProductsDetails> GetProductsDetails(SessionInfo sessionInfo, string SSMId, string EncodeRequired = "True")
        {
            var output = new AIProductsDetails();
            List<LogDets> log = new List<LogDets>();
            LogDets logDets = new LogDets();
            try
            {
                var baseParams = new DBParameters();
                baseParams.Add("@SSMId", $"{SSMId}");

                string query1 = @"SELECT  ssm.dflt_loc_desc,ssm.dflt_loc_lat, ssm.dflt_loc_lon, ssm.dflt_loc_post_cd,ssm.pos_grp_id,grp.apis_enbld
                                  FROM wkg_pos_ssm_config ssm
                                  INNER JOIN wkg_pos_grp_mast grp ON ssm.pos_grp_id = grp.pos_grp_id
                                  WHERE ssm.ssm_id = @SSMId";

                DataSet configDS = await this.DBUtils(true).GetDataSetAsync(query1, baseParams);
                if (configDS.Tables.Count == 0 || configDS.Tables[0].Rows.Count == 0)
                {
                    throw new Exception("No configuration data found for given SSMId.");
                }

                DataTable configTable = configDS.Tables[0];

                if (configTable.Rows.Count > 0)
                {
                    DataRow row = configTable.Rows[0];
                    string apis = row["apis_enbld"].ToString();

                    output.Location = new Location
                    {
                        Name = row["dflt_loc_desc"] != DBNull.Value ? row["dflt_loc_desc"].ToString() : string.Empty,
                        Latitude = row["dflt_loc_lat"] != DBNull.Value ? row["dflt_loc_lat"].ToString() : string.Empty,
                        Longitude = row["dflt_loc_lon"] != DBNull.Value ? row["dflt_loc_lon"].ToString() : string.Empty,
                        Postcd = row["dflt_loc_post_cd"] != DBNull.Value ? row["dflt_loc_post_cd"].ToString() : string.Empty,

                    };
                    var fetchTasks = new List<Task<List<Products>>>();


                    apis = configTable.Rows[0]["apis_enbld"].ToString();
                    DBParameters CreateParams(string supplierId)
                    {
                        var newParams = new DBParameters();
                        newParams.Add("@SSMId", SSMId);
                        newParams.Add("@supp_map_id", supplierId);
                        return newParams;
                    }

                    if (apis.Contains("LTD"))
                        fetchTasks.Add(FetchLTDProducts(CreateParams(General.Common.SupplierMapId.LondonTheatreDirect), EncodeRequired));

                    if (apis.Contains("LP"))
                        fetchTasks.Add(FetchLpProducts(CreateParams(General.Common.SupplierMapId.LondonPass), EncodeRequired));

                    if (apis.Contains("LP"))
                        fetchTasks.Add(FetchEpProducts(CreateParams(General.Common.SupplierMapId.LondonPass), EncodeRequired));

                    if (apis.Contains("DB"))
                        fetchTasks.Add(FetchDBProducts(CreateParams(General.Common.SupplierMapId.Distribusion), EncodeRequired));

                    if (apis.Contains("TUI"))
                        fetchTasks.Add(FetchTUIProducts(CreateParams(General.Common.SupplierMapId.TUI), EncodeRequired));

                    if (apis.Contains("BG"))
                        fetchTasks.Add(FetchBGProducts(CreateParams(General.Common.SupplierMapId.Bigbus), EncodeRequired));

                    if (apis.Contains("GT2"))
                        fetchTasks.Add(FetchGTProducts(CreateParams(General.Common.SupplierMapId.GoldenTours), EncodeRequired));

                    if (apis.Contains("TB"))
                        fetchTasks.Add(FetchTBProducts(CreateParams(General.Common.SupplierMapId.ToothBus), EncodeRequired));


                    var results = await Task.WhenAll(fetchTasks);
                    output.Products = results.SelectMany(r => r).ToList();
                }

            }
            catch (Exception ex)
            {
                logDets.Log_res = "";
                logDets.Logdt = DateTime.Now;
                logDets.errordtls = ex.Message;

            }
            finally
            {
                logDets.Type = "Response";
                var tourser = this.GetService<ISSMLogService>();
                log.Add(logDets);
            }
            return output;
        }

        #region Private Methods

        /* LondonPass Product Details */
        private async Task<List<Products>> FetchLTDProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {
           
            string query = @"SELECT p.ltd_evnt_nam,p.ltd_prod_id,E.evnt_typ_nam,p.evnt_dtls,latitude,longitude,pckp_addr
                             FROM wkg_ltd_prod_dtl P LEFT JOIN wkg_ltd_evnt_typ_mast E ON P.evnt_typ_id = E.evnt_typ_id
                             LEFT JOIN wkg_supp_img_dtls I ON P.ltd_prod_id = I.prod_id AND I.supp_map_id = @supp_map_id and ISNULL(I.act_inact_ind,0)= 1 and ISNULL(i.img_aval,0)= 1
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = P.ltd_prod_id and PEG.supp_map_id = @supp_map_id and PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON P.ltd_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = P.ltd_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT JOIN wkg_img_dtls IM ON IM.img_srl = ovrd.img_srl and isnull(IM.act_inact_ind,0)= 1
                             where ISNULL(P.act_inact_ind,0)= 1 and ISNULL(P.ltd_prod_aval,0)= 1  and ISNULL(PE.act_inact_ind,1)= 1  and CAST(end_dt as date) >= CAST(getdate() as date)";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();

            if (ProductDtls.Rows.Count > 0)
            {

                foreach (DataRow rw in ProductDtls.Rows)
                {
                    Event evn = JsonConvert.DeserializeObject<Event>(rw["evnt_dtls"].ToString());
                    //Venue venue = null;
                    //if (!string.IsNullOrWhiteSpace(rw["venue_dtls"]?.ToString()))
                    //{
                    //    var venueObj = JsonConvert.DeserializeObject<JObject>(rw["venue_dtls"].ToString());
                    //    venue = venueObj["Venue"]?.ToObject<Venue>();
                    //}
                    result.Add(new Products
                    {
                        Id = rw["ltd_prod_id"] != DBNull.Value ? Base64Encode(rw["ltd_prod_id"].ToString(), EncodeRequired) : string.Empty,
                        SupplierId = General.Common.SupplierMapId.LondonTheatreDirect,
                        Name = rw["ltd_evnt_nam"] != DBNull.Value ? Base64Encode(rw["ltd_evnt_nam"].ToString(), EncodeRequired) : string.Empty,
                        Type = rw["evnt_typ_nam"] != DBNull.Value ? Base64Encode(rw["evnt_typ_nam"].ToString(), EncodeRequired) : string.Empty,
                        Address = rw["pckp_addr"] != DBNull.Value ? Base64Encode(rw["pckp_addr"].ToString(), EncodeRequired) : string.Empty,
                        Longitude = rw["latitude"] != DBNull.Value ? Base64Encode(rw["latitude"].ToString(), EncodeRequired) : string.Empty,
                        Latitude = rw["longitude"] != DBNull.Value ? Base64Encode(rw["longitude"].ToString(), EncodeRequired) : string.Empty,
                        Description = (evn != null && evn.Description != null) ? Base64Encode(evn.Description.ToString(), EncodeRequired) : string.Empty,
                        Price = (evn != null && evn.CurrentPrice != null) ? Base64Encode(evn.CurrentPrice.ToString(), EncodeRequired) : string.Empty,

                    });
                }

            }
            return result;

        }

        /* LondonPass Product Details */
        private async Task<List<Products>> FetchLpProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {
          
            string query = @"SELECT L.lp_prod_id,ISNULL(PEG.prod_nam,L.lp_prod_nam) AS lp_prod_nam,ovrd.latitude,ovrd.longitude,L.adult_price,INF.lp_info_desc
                             FROM wkg_lp_prod_dtl L
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = L.lp_prod_id and PEG.supp_map_id = @supp_map_id and PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON L.lp_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = L.lp_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT JOIN wkg_lp_prod_info INF ON INF.lp_prod_typ='Lndnps' AND INF.lang_cd = 'en-GB'
                             WHERE ISNULL(L.act_inact_ind,0)= 1 AND ISNULL(PE.act_inact_ind,1)= 1 AND L.lp_prod_typ = 'Lndnps'";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>(); 
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                result.Add(new Products
                {
                    Id = rw["lp_prod_id"] != DBNull.Value ? Base64Encode(rw["lp_prod_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.LondonPass,
                    Name = rw["lp_prod_nam"] != DBNull.Value ? Base64Encode(rw["lp_prod_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type =  string.Empty,
                    Address = string.Empty,
                    Longitude = rw["latitude"] != DBNull.Value ? Base64Encode(rw["latitude"].ToString(), EncodeRequired) : string.Empty,
                    Latitude = rw["longitude"] != DBNull.Value ? Base64Encode(rw["longitude"].ToString(), EncodeRequired) : string.Empty,
                    Description = rw["lp_info_desc"] != DBNull.Value ? Base64Encode(rw["lp_info_desc"].ToString(), EncodeRequired) : string.Empty,
                    Price = rw["adult_price"] != DBNull.Value ? Base64Encode(rw["adult_price"].ToString(), EncodeRequired) : string.Empty,

                });

            }
            return result;
            }

        /*  EXPLORER PASS Product Details */
        private async Task<List<Products>> FetchEpProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {

            string query = @"SELECT L.lp_prod_id,ISNULL(PEG.prod_nam,L.lp_prod_nam) AS lp_prod_nam,ovrd.latitude,ovrd.longitude,L.adult_price,INF.lp_info_desc,INF.lp_prod_nam [title]
                             FROM wkg_lp_prod_dtl L
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = L.lp_prod_id and PEG.supp_map_id = @supp_map_id and PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON L.lp_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = L.lp_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT JOIN wkg_lp_prod_info INF ON INF.lp_prod_typ='Explrps' AND INF.lang_cd = 'en-GB'
                             WHERE ISNULL(L.act_inact_ind,0)= 1 AND ISNULL(PE.act_inact_ind,1)= 1 AND L.lp_prod_typ = 'Explrps';";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                result.Add(new Products
                {
                    Id = rw["lp_prod_id"] != DBNull.Value ? Base64Encode(rw["lp_prod_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.LondonPass,
                    Name = rw["lp_prod_nam"] != DBNull.Value ? Base64Encode(rw["lp_prod_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type = string.Empty,
                    Address = string.Empty,
                    Longitude = rw["latitude"] != DBNull.Value ? Base64Encode(rw["latitude"].ToString(), EncodeRequired) : string.Empty,
                    Latitude = rw["longitude"] != DBNull.Value ? Base64Encode(rw["longitude"].ToString(), EncodeRequired) : string.Empty,
                    Description = rw["lp_info_desc"] != DBNull.Value ? Base64Encode(rw["lp_info_desc"].ToString(), EncodeRequired) : string.Empty,
                    Price = rw["adult_price"] != DBNull.Value ? Base64Encode(rw["adult_price"].ToString(), EncodeRequired) : string.Empty,

                });

            }
            return result;
        }


        /* Distribusion Product Details */
        private async Task<List<Products>> FetchDBProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {
           
            string query = @"SELECT D.crrg_id,ISNULL(PEG.prod_nam,D.crrg_nam) AS crrg_nam,D.crrg_dtls,ovrd.latitude,ovrd.longitude,D.crrg_vhcl_typs
                             FROM wkg_dstrbsn_carriage_dtls D
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = D.crrg_id and PEG.supp_map_id = @supp_map_id and PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON D.crrg_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = D.crrg_id AND ovrd.supp_map_id = @supp_map_id
                             WHERE ISNULL(D.act_inact_ind,0)= 1 AND ISNULL(PE.act_inact_ind,1)= 1 AND ISNULL(D.crrg_prod_aval,0) = 1 AND D.lang_cd = 'en-GB'";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                 DistribusionAiResponse  evn = JsonConvert.DeserializeObject<DistribusionAiResponse>(rw["crrg_dtls"].ToString());
                result.Add(new Products
                {
                    Id = rw["crrg_id"] != DBNull.Value ? Base64Encode(rw["crrg_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.Distribusion,
                    Name = rw["crrg_nam"] != DBNull.Value ? Base64Encode(rw["crrg_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type = rw["crrg_vhcl_typs"] != DBNull.Value ? Base64Encode(rw["crrg_vhcl_typs"].ToString(), EncodeRequired) : string.Empty,
                    Address = (evn != null && evn.Data.Attributes.Address != null) ? Base64Encode(evn.Data.Attributes.Address.ToString(), EncodeRequired) : string.Empty,
                    Longitude = rw["latitude"] != DBNull.Value ? Base64Encode(rw["latitude"].ToString(), EncodeRequired) : string.Empty,
                    Latitude = rw["longitude"] != DBNull.Value ? Base64Encode(rw["longitude"].ToString(), EncodeRequired) : string.Empty,
                    Description =  string.Empty,
                    Price =  string.Empty,

                });

            }
            return result;
        }

        /* TUI Product Details */
        private async Task<List<Products>> FetchTUIProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {
            
            string query = @"SELECT T.tui_prod_id,ISNULL(PEG.prod_nam,T.tui_prod_nam) AS tui_prod_nam,ovrd.latitude,ovrd.longitude,T.tui_prod_dtls,  --ISNULL(ovrd.tui_ctgry_ids,'OTH') tui_ctgry_ids,
                             STUFF((SELECT DISTINCT N', ' + ISNULL(langdata.en_GB, '')
                             FROM wkg_tui_ctgry ctgry LEFT OUTER JOIN wkg_tour_ctgry tourctgry ON tourctgry.tour_ctgry_id IN
                             (SELECT custpricetype FROM dbo.rms_fn_commasplit(ctgry.wkg_ctgry_ids, ','))
                             INNER JOIN wkg_lang_data langdata ON langdata.data_srl = tourctgry.lang_data_srl
                             WHERE ctgry.tui_ctgry_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,'OTH'), ',')) --ISNULL(ovrd.tui_ctgry_ids,T.tui_ctgry_ids), ',')
                             FOR XML PATH(''), TYPE).value('text()[1]', 'nvarchar(max)'), 1, 2, '') AS ctgry_typ_nam
                             FROM wkg_tui_prod_dtl T
                             INNER JOIN wkg_tui_city tcty ON tcty.tui_city_cd=T.tui_city_cd
                             LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd=tcty.wkg_city_cd
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id=ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = T.tui_prod_id and PEG.supp_map_id = @supp_map_id and PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON T.tui_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = T.tui_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.wkg_city_cd=tcty.wkg_city_cd AND pcty.supp_map_id=@supp_map_id AND pcty.prod_id=T.tui_prod_id
                             WHERE ISNULL(T.act_inact_ind,0)= 1 AND ISNULL(T.tui_prod_aval,0)= 1  and ISNULL(PE.act_inact_ind,1)= 1 AND T.lang_cd = 'en-GB'
                             AND (rcty.City_cd IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds,''), ','))) AND ISNULL(pcty.act_inact_ind,T.act_inact_ind)=1";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                TUI_Activity evn = JsonConvert.DeserializeObject<TUI_Activity>(rw["tui_prod_dtls"].ToString());
                result.Add(new Products
                {
                    Id = rw["tui_prod_id"] != DBNull.Value ? Base64Encode(rw["tui_prod_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.TUI,
                    Name = rw["tui_prod_nam"] != DBNull.Value ? Base64Encode(rw["tui_prod_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type = rw["ctgry_typ_nam"] != DBNull.Value ? Base64Encode(rw["ctgry_typ_nam"].ToString(), EncodeRequired) : string.Empty,
                    Address = string.Empty,
                    Longitude = (evn != null && evn.longitude != null) ? Base64Encode(evn.longitude.ToString(), EncodeRequired) : string.Empty,
                    Latitude = (evn != null && evn.latitude != null) ? Base64Encode(evn.latitude.ToString(), EncodeRequired) : string.Empty,
                    Description = (evn != null && evn.description != null) ? Base64Encode(evn.description.ToString(), EncodeRequired) : string.Empty,
                    Price =  string.Empty,

                });

            }
            return result;
        }


        /* Bigbus Product Details */
        private async Task<List<Products>> FetchBGProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {

            string query = @"SELECT B.vntrt_prod_id,ISNULL(PEG.prod_nam,B.vntrt_prod_nam) AS bg_prod_nam,ovrd.latitude,ovrd.longitude,B.vntrt_prod_dtls,
                             ISNULL((SELECT DISTINCT STRING_AGG(lang.en_GB, ', ') FROM wkg_supp_prod_ovrd ovrd
                             INNER JOIN wkg_tour_ctgry tctgry ON tctgry.tour_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,''), ','))
                             INNER JOIN wkg_lang_data lang ON lang.data_srl = tctgry.lang_data_srl
                             WHERE ovrd.supp_map_id =@supp_map_id AND ovrd.prod_id=B.vntrt_prod_id),(SELECT DISTINCT STRING_AGG(lang.en_GB, ', ') FROM wkg_vntrt_prod_ctgry pctrgy
                             INNER JOIN wkg_vntrt_ctgry ctgry ON ctgry.vntrt_ctgry_id=pctrgy.prod_ctgry_id
                             INNER JOIN wkg_tour_ctgry tctgry ON tctgry.tour_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ctgry.wkg_ctgry_ids,''), ','))
                             INNER JOIN wkg_lang_data lang ON lang.data_srl = tctgry.lang_data_srl
                             WHERE pctrgy.vntrt_ctgry_aval=1 AND pctrgy.supp_map_id =@supp_map_id AND pctrgy.vntrt_prod_id=B.vntrt_prod_id))  AS tour_ctgry_nam
                             FROM wkg_vntrt_prod_dtl B
                             INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd = B.vntrt_prod_cty_cd AND tcty.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd = tcty.wkg_city_cd
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = B.vntrt_prod_id AND PEG.supp_map_id = @supp_map_id AND PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON B.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = B.vntrt_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.supp_map_id = @supp_map_id AND pcty.prod_id = B.vntrt_prod_id
                             AND ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                             AND (PGM.tui_city_cds IS NULL OR ISNULL(pcty.wkg_city_cd, tcty.wkg_city_cd) IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ','))
                             OR EXISTS (SELECT 1 FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',') AS split_cd
                             WHERE split_cd.custpricetype IN (
                             SELECT custpricetype  FROM dbo.rms_fn_commasplit(ISNULL(pcty.wkg_city_cds, ''), ',')))))
                             WHERE ISNULL(B.act_inact_ind, 0) = 1 AND ISNULL(B.vntrt_prod_aval, 0) = 1 AND ISNULL(PE.act_inact_ind, 1) = 1
                             AND ISNULL(pcty.act_inact_ind, B.act_inact_ind) = 1 AND B.supp_map_id = @supp_map_id
                             AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',')
                             ))OR (pcty.wkg_city_cds IS NOT NULL OR
                             EXISTS (SELECT 1 FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',') AS split_cd
                             WHERE split_cd.custpricetype IN (SELECT custpricetype
                             FROM dbo.rms_fn_commasplit(ISNULL(pcty.wkg_city_cds, ''), ',')))))
                             ";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                Ventrata evn = JsonConvert.DeserializeObject<Ventrata>(rw["vntrt_prod_dtls"].ToString());
                result.Add(new Products
                {
                    Id = rw["vntrt_prod_id"] != DBNull.Value ? Base64Encode(rw["vntrt_prod_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.Bigbus,
                    Name = rw["bg_prod_nam"] != DBNull.Value ? Base64Encode(rw["bg_prod_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type = rw["tour_ctgry_nam"] != DBNull.Value ? Base64Encode(rw["tour_ctgry_nam"].ToString(), EncodeRequired) : string.Empty,
                    Address = (evn != null && evn.destination.contact.address != null) ? Base64Encode(evn.destination.contact.address.ToString(), EncodeRequired) : string.Empty,
                    Longitude = (evn != null && evn.destination.longitude != null) ? Base64Encode(evn.destination.longitude.ToString(), EncodeRequired) : string.Empty,
                    Latitude = (evn != null && evn.destination.latitude != null) ? Base64Encode(evn.destination.latitude.ToString(), EncodeRequired) : string.Empty,
                    Description = (evn != null && evn.description != null) ? Base64Encode(evn.description.ToString(), EncodeRequired) : string.Empty,
                    Price = string.Empty,

                });

            }
            return result;
        }

        /* GoldenTours Product Details */
        private async Task<List<Products>> FetchGTProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {
            
            string query = @"SELECT V.vntrt_prod_id,ISNULL(PEG.prod_nam,V.vntrt_prod_nam) AS gt_prod_nam,ovrd.latitude,ovrd.longitude,V.vntrt_prod_dtls,
                             ISNULL((SELECT DISTINCT STRING_AGG(lang.en_GB, ', ') FROM wkg_supp_prod_ovrd ovrd
                             INNER JOIN wkg_tour_ctgry tctgry ON tctgry.tour_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,''), ','))
                             INNER JOIN wkg_lang_data lang ON lang.data_srl = tctgry.lang_data_srl
                             WHERE ovrd.supp_map_id =@supp_map_id AND ovrd.prod_id=V.vntrt_prod_id),(SELECT DISTINCT STRING_AGG(lang.en_GB, ', ') FROM wkg_vntrt_prod_ctgry pctrgy
                             INNER JOIN wkg_vntrt_ctgry ctgry ON ctgry.vntrt_ctgry_id=pctrgy.prod_ctgry_id
                             INNER JOIN wkg_tour_ctgry tctgry ON tctgry.tour_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ctgry.wkg_ctgry_ids,''), ','))
                             INNER JOIN wkg_lang_data lang ON lang.data_srl = tctgry.lang_data_srl
                             WHERE pctrgy.vntrt_ctgry_aval=1 AND pctrgy.supp_map_id =@supp_map_id AND pctrgy.vntrt_prod_id=V.vntrt_prod_id))  AS tour_ctgry_nam
                             FROM wkg_vntrt_prod_dtl V
                             INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd = V.vntrt_prod_cty_cd AND tcty.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd = tcty.wkg_city_cd
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = V.vntrt_prod_id AND PEG.supp_map_id = @supp_map_id AND PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON V.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = V.vntrt_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.supp_map_id = @supp_map_id AND pcty.prod_id = V.vntrt_prod_id
                             AND ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                             AND (PGM.tui_city_cds IS NULL OR ISNULL(pcty.wkg_city_cd, tcty.wkg_city_cd) IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ','))
                             OR EXISTS (SELECT 1 FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',') AS split_cd
                             WHERE split_cd.custpricetype IN (
                             SELECT custpricetype  FROM dbo.rms_fn_commasplit(ISNULL(pcty.wkg_city_cds, ''), ',')))))
                             WHERE ISNULL(V.act_inact_ind, 0) = 1 AND ISNULL(V.vntrt_prod_aval, 0) = 1 AND ISNULL(PE.act_inact_ind, 1) = 1
                             AND ISNULL(pcty.act_inact_ind, V.act_inact_ind) = 1 AND V.supp_map_id = @supp_map_id
                             AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',')
                             ))OR (pcty.wkg_city_cds IS NOT NULL OR
                             EXISTS (SELECT 1 FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',') AS split_cd
                             WHERE split_cd.custpricetype IN (SELECT custpricetype
                             FROM dbo.rms_fn_commasplit(ISNULL(pcty.wkg_city_cds, ''), ','))))) ";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                Ventrata evn = JsonConvert.DeserializeObject<Ventrata>(rw["vntrt_prod_dtls"].ToString());
                result.Add(new Products
                {
                    Id = rw["vntrt_prod_id"] != DBNull.Value ? Base64Encode(rw["vntrt_prod_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.GoldenTours,
                    Name = rw["gt_prod_nam"] != DBNull.Value ? Base64Encode(rw["gt_prod_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type = rw["tour_ctgry_nam"] != DBNull.Value ? Base64Encode(rw["tour_ctgry_nam"].ToString(), EncodeRequired) : string.Empty,
                    Address = (evn != null && evn.destination.contact.address != null) ? Base64Encode(evn.destination.contact.address.ToString(), EncodeRequired) : string.Empty,
                    Longitude = (evn != null && evn.destination.longitude != null) ? Base64Encode(evn.destination.longitude.ToString(), EncodeRequired) : string.Empty,
                    Latitude = (evn != null && evn.destination.latitude != null) ? Base64Encode(evn.destination.latitude.ToString(), EncodeRequired) : string.Empty,
                    Description = (evn != null && evn.description != null) ? Base64Encode(evn.description.ToString(), EncodeRequired) : string.Empty,
                    Price =  string.Empty,

                });

            }
            return result;
        }


        /* ToothBus Product Details */
        private async Task<List<Products>> FetchTBProducts(DBParameters dbParamters, string EncodeRequired = "True")
        {
            
            string query = @"SELECT V.vntrt_prod_id, ISNULL(PEG.prod_nam,V.vntrt_prod_nam) AS tb_prod_nam,ovrd.latitude,ovrd.longitude,V.vntrt_prod_dtls,
                             (SELECT DISTINCT STRING_AGG(lang.en_GB, ', ') FROM wkg_supp_prod_ovrd ovrd
                             INNER JOIN wkg_tour_ctgry tctgry ON tctgry.tour_ctgry_id IN(SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(ovrd.tui_ctgry_ids,''), ','))
                             INNER JOIN wkg_lang_data lang ON lang.data_srl = tctgry.lang_data_srl
                             WHERE ovrd.supp_map_id =@supp_map_id AND ovrd.prod_id=V.vntrt_prod_id)  AS tour_ctgry_nam
                             FROM wkg_vntrt_prod_dtl V
                             INNER JOIN wkg_vntrt_city tcty ON tcty.vntrt_city_cd = V.vntrt_prod_cty_cd AND tcty.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN rps_city_mast rcty ON rcty.City_cd = tcty.wkg_city_cd
                             INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @SSMId
                             LEFT JOIN wkg_pos_grp_mast PGM ON PGM.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_grp_excptn_lang PEG ON PEG.prod_id = V.vntrt_prod_id AND PEG.supp_map_id = @supp_map_id AND PEG.lang_cd = 'en-GB'
                             LEFT JOIN wkg_supp_prod_grp_excptn PE ON V.vntrt_prod_id = PE.Prod_id AND PE.supp_map_id = @supp_map_id AND PE.pos_grp_id = ssm.pos_grp_id
                             LEFT JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id = V.vntrt_prod_id AND ovrd.supp_map_id = @supp_map_id
                             LEFT OUTER JOIN wkg_tour_prod_cty_dtls pcty ON pcty.supp_map_id = @supp_map_id AND pcty.prod_id = V.vntrt_prod_id
                             AND ((ISNULL(CONVERT(VARCHAR,pcty.wkg_city_cd),'') = '' OR pcty.wkg_city_cd=tcty.wkg_city_cd)
                             AND (PGM.tui_city_cds IS NULL OR ISNULL(pcty.wkg_city_cd, tcty.wkg_city_cd) IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ','))
                             OR EXISTS (SELECT 1 FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',') AS split_cd
                             WHERE split_cd.custpricetype IN (
                             SELECT custpricetype  FROM dbo.rms_fn_commasplit(ISNULL(pcty.wkg_city_cds, ''), ',')))))
                             WHERE ISNULL(V.act_inact_ind, 0) = 1 AND ISNULL(V.vntrt_prod_aval, 0) = 1 AND ISNULL(PE.act_inact_ind, 1) = 1
                             AND ISNULL(pcty.act_inact_ind, V.act_inact_ind) = 1 AND V.supp_map_id = @supp_map_id
                             AND ((rcty.City_cd IS NOT NULL AND rcty.City_cd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',')
                             ))OR (pcty.wkg_city_cds IS NOT NULL OR
                             EXISTS (SELECT 1 FROM dbo.rms_fn_commasplit(ISNULL(PGM.tui_city_cds, ''), ',') AS split_cd
                             WHERE split_cd.custpricetype IN (SELECT custpricetype
                             FROM dbo.rms_fn_commasplit(ISNULL(pcty.wkg_city_cds, ''), ',')))))";
            DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParamters);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return new List<Products>();
            }

            DataTable ProductDtls = ds.Tables[0];
            var result = new List<Products>();
            foreach (DataRow rw in ProductDtls.Rows)
            {
                Ventrata evn = JsonConvert.DeserializeObject<Ventrata>(rw["vntrt_prod_dtls"].ToString());
                result.Add(new Products
                {
                    Id = rw["vntrt_prod_id"] != DBNull.Value ? Base64Encode(rw["vntrt_prod_id"].ToString(), EncodeRequired) : string.Empty,
                    SupplierId = General.Common.SupplierMapId.ToothBus,
                    Name = rw["tb_prod_nam"] != DBNull.Value ? Base64Encode(rw["tb_prod_nam"].ToString(), EncodeRequired) : string.Empty,
                    Type = rw["tour_ctgry_nam"] != DBNull.Value ? Base64Encode(rw["tour_ctgry_nam"].ToString(), EncodeRequired) : string.Empty,
                    Address = (evn != null && evn.destination.contact.address != null) ? Base64Encode(evn.destination.contact.address.ToString(), EncodeRequired) : string.Empty,
                    Longitude = (evn != null && evn.destination.longitude != null) ? Base64Encode(evn.destination.longitude.ToString(), EncodeRequired) : string.Empty,
                    Latitude = (evn != null && evn.destination.latitude != null) ? Base64Encode(evn.destination.latitude.ToString(), EncodeRequired) : string.Empty,
                    Description = (evn != null && evn.description != null) ? Base64Encode(evn.description.ToString(), EncodeRequired) : string.Empty,
                    Price = string.Empty,

                });

            }
            return result;
        }


        private static string Base64Encode(string plainText, string EncodeRequired)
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
        #endregion
    }
}
