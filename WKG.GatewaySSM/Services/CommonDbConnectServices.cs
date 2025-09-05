using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKL.Data;

namespace WKG.GatewaySSM.Services
{
    public class CommonDbConnectServices :  WKLServiceManger , ICommonDbConnectServices
    {
        public CommonDbConnectServices(IServiceProvider serviceProvider, ILogger<WKLServiceManger> logger) : base(serviceProvider, logger)
        {
        }

        public async Task<List<Config>> GetConfigureDetailsList(string Poscd, string SSMId = null, string supplierMapId = null)
        {
            var dbParamters = new DBParameters();
            dbParamters.Add("@pos_cd", $"{Poscd}");
            dbParamters.Add("@SSMId", $"{SSMId}");
            dbParamters.Add("@SupplierMapId", $"{supplierMapId}");

            string query = @"SELECT *,CASE WHEN supp_map_id=@SupplierMapId THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts
                             INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt = 'S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt',supp.supp_map_id,pos.pos_actv_end_pnt,CASE WHEN ISNULL(ssm.ubr_org_uuid, '') <> '' THEN ssm.ubr_org_uuid ELSE pos.ubr_org_uuid END AS ubr_org_uuid FROM wkg_supp_pos_config pos
                             INNER JOIN wkg_supp_config supp ON supp.supp_map_id = pos.supp_map_id
                             LEFT OUTER JOIN wkg_pos_ssm_config ssm ON ssm_id = @SSMId
                             WHERE pos.pos_cd = @pos_cd) a
                             ON pnts.end_pnt_nam = a.end_pnt";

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

        public async Task<Config> GetConfigureDetails( string Poscd, string supplierMapId )
        {
            var dbParamters = new DBParameters
            {
                {"@supp_map_id", $"{supplierMapId}"},
                {"@pos_cd", $"{Poscd}"}
            };

            string query = @"SELECT *,CASE WHEN @supp_map_id='TUI' THEN CASE WHEN DATEADD(mi, ISNULL(tkn_expry_min,0),tkn_crtd_dttm)<GETDATE() THEN '' ELSE end_pnt_tkn END ELSE end_pnt_tkn END as end_pnt_tkn_new FROM wkg_supp_end_pnts pnts
                             INNER JOIN(SELECT CASE WHEN pos_actv_end_pnt='S' THEN sndbx_end_pnt_nam ELSE prod_end_pnt_nam END AS 'end_pnt',pos_actv_end_pnt FROM wkg_supp_pos_config pos
                             INNER JOIN wkg_supp_config supp ON supp.supp_map_id=pos.supp_map_id
                             WHERE pos.pos_cd=@pos_cd AND pos.supp_map_id=@supp_map_id) a 
                             ON pnts.end_pnt_nam=a.end_pnt;";

            var provider = await DBUtils(true).GetEntityDataAsync(query, dbParamters, r =>
            {
                return new Config
                {
                    supp_map_id = supplierMapId,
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
                };
            });
            return provider;
        }
    }
}
