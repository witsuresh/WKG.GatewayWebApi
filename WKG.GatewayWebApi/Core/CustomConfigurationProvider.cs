//using ePOS.WebApi.Core.Model;
//using ePOS.WebApi.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;


//using WKG.Transaction.Model;
//using WKG.Transaction.Services;
//using WKG.Transaction.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using WKL.Data;
using WKG.GatewayWebApi.Model;
using System.Diagnostics.Metrics;

namespace ePOS.WebApi.Core
{
    public class CustomConfigurationSource : IConfigurationSource
    {
        DBConfiguration _dBConfiguration;
        public CustomConfigurationSource(DBConfiguration dBConfiguration)
        {
            _dBConfiguration = dBConfiguration;
        }
        public IConfigurationProvider Build(IConfigurationBuilder builder)
        {
            return new CustomConfigurationProvider(_dBConfiguration);
        }

    }
    public class CustomConfigurationProvider :
    Microsoft.Extensions.Configuration.ConfigurationProvider
    {
        //static int counter = 0;
        DBConfiguration _dBConfiguration;
        public CustomConfigurationProvider(DBConfiguration dBConfiguration)
        {
            _dBConfiguration = dBConfiguration;
        }
        private async Task<List<SecurityMetadata>> GetUserAsync()
        {
            var output = new List<SecurityMetadata>();
            try
            {
                string query = $"select ssm_id,ssm_pwd from wkg_pos_ssm_config where ssm_status=1 and ssm_pwd is not null;";
                using (var dbService = new DBService(_dBConfiguration.ReadConnectionString, _dBConfiguration.ProviderName))
                {
                    output = await dbService.GetEntityDataListAsync<SecurityMetadata>(query, null, r =>
                    {
                        return new SecurityMetadata
                        {
                            ApiKey = r.GetValue<string>("ssm_pwd"),
                            UserID = r.GetValue<string>("ssm_id")
                        };
                    });
                }

                //using (SqlConnection con1 = new SqlConnection("Server=10.130.1.6;Database=WKG_GS;User Id=sa;Password=Th3T0ughC$v1dY34r!1902;Connection Timeout=500;"))
                //{
                //    string query = $"select pos_id,pos_pwd from wkg_gs_pos_config;";
                //    using (SqlCommand cmd1 = new SqlCommand(query))
                //    {
                //        cmd1.CommandType = CommandType.Text;
                //        cmd1.Connection = con1;
                //        con1.Open();
                //        SqlDataAdapter adp = new SqlDataAdapter(cmd1);
                //        adp.Fill(ds);

                //    }
                //}
            }
            catch { }

            return output; //_service.GetUserAsync(input);
        }
        public override async void Load() //async
        {
            var data = new Dictionary<string, string>();
            //data.Add(AppConstants.API_KEY_NAME, new List<SecurityMetadata> { new SecurityMetadata { ApiKey = "QUxB}2&-=8tY9,kJ", UserID = "ADMIN" } }.ToJsonText());

            var lclobj = await this.GetUserAsync();
            if (lclobj.Count > 0)
            {
                lclobj.Add(new SecurityMetadata { ApiKey = "QUxB}2&-=8tY9,kJ", UserID = "ADMIN" });
                data.Add(AppConstants.API_KEY_NAME, lclobj.ToJsonText());
            }
            else
            {
                data.Add(AppConstants.API_KEY_NAME, new List<SecurityMetadata> { new SecurityMetadata { ApiKey = "QUxB}2&-=8tY9,kJ", UserID = "ADMIN" } }.ToJsonText());
            }

            //counter++;
            //if(counter == 2)
            //data.Add("NAME", "RELOADED");

            this.Data.Clear();
            this.Data = data;
        }


    }
    public static class CustomConfigurationExtensions
    {
        public static IConfigurationBuilder AddSecurityConfiguration
        (this IConfigurationBuilder builder, DBConfiguration connection)
        {
            return builder.Add(new CustomConfigurationSource(connection));
        }
    }
}
