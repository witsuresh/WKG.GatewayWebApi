using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;

namespace WKG.GatewaySSM.Services
{

    public class SSMLogServices : WKLServiceManger, ISSMLogService
    {
        public SSMLogServices(IServiceProvider serviceProvider, ILogger<WKLServiceManger> logger) : base(serviceProvider, logger)
        {
        }

        /*Method to insert Api requests and responses to database*/
        public async Task<string> AddLogDetails(string ssm_id, string pos_cd, string log_nam,List<LogDets> logDets )
        {

            try
            {
                if (logDets.Count > 0)
                {
                    var dbParamters = new DBParameters();
                    string query = $" Insert into wkg_error_log(ssm_id,pos_cd,log_nam,log_dtls,err_dtls,mod_dttm) values";
                    int cnt = 1;
                    foreach (var item in logDets)
                    {
                        var logdt= DateTime.Now.AddSeconds(cnt).ToString("yyyy-MMM-dd HH:mm:ss.FFF");
                        if (item.Logdt!=null)
                        {

                            logdt= Convert.ToDateTime(item.Logdt).ToString("yyyy-MMM-dd HH:mm:ss.FFF");
                        }                        
                        query += "('" + ssm_id.ToString() + "'," + "'" + pos_cd.ToString() + "'," + "'"+ log_nam.ToString()+" - "+ Convert.ToString(item.Type)+ "'," + "'" + item.Log_res.ToString().Replace("'", "''") + "'," + "'" + item.errordtls.ToString().Replace("'", "''") + "','"+ logdt + "'),";
                        cnt++;
                    }
                    
                    query = query.Remove(query.Length - 1, 1);
                    await DBUtils(false).ExecuteSqlCommandAsync(query, dbParamters);
                }
                
                return "Success";

            }
            catch (Exception ex)
            {
                return "Fail";
            }
        }
    }
}