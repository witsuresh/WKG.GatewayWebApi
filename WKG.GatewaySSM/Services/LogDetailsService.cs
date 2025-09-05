using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using static WKG.GatewaySSM.Model.WKGLogDetails;

namespace WKG.GatewaySSM.Services
{
    public class LogDetailsService : WKLServiceManger, ILogDetailsService
    {
        public LogDetailsService(IServiceProvider serviceProvider, ILogger<WKLServiceManger> logger) : base(serviceProvider, logger)
        {
        }

        public List<LogDets> AddLogDetails(List<ApiLogItem> apiLogItems, string input, string output)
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

        public List<LogDets> AddLogDetailsAll(List<ApiLogItem> apiLogItems, string input, string output)
        {
            List<LogDets> logDetsList = new List<LogDets>();

            if (apiLogItems?.Any() == true)
            {
                foreach (var item in apiLogItems)
                {
                    if (item.Request != null)
                    {
                        logDetsList.Add(new LogDets
                        {
                            Log_res = item.Request.RequestStr,
                            Type = "APIRequest",
                            errordtls = "",
                            Logdt = item.Request.Logdt ?? DateTime.Now
                        });
                    }

                    if (item.Response != null)
                    {
                        logDetsList.Add(new LogDets
                        {
                            Log_res = item.Response.ResponseStr,
                            Type = "APIResponse",
                            errordtls = "",
                            Logdt = item.Response.Logdt ?? DateTime.Now
                        });
                    }

                    if (item.Error != null)
                    {
                        logDetsList.Add(new LogDets
                        {
                            Log_res = $"{item.Error.ErrorMessage}",
                            Type = item.Error.ErrorType.ToString(),
                            errordtls = item.Error.ErrorDetail,
                            Logdt = item.Error.Logdt ?? DateTime.Now
                        });
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                logDetsList.Add(new LogDets
                {
                    Log_res = input,
                    Type = "Request",
                    errordtls = "",
                    Logdt = DateTime.Now
                });
            }

            if (!string.IsNullOrWhiteSpace(output))
            {
                logDetsList.Add(new LogDets
                {
                    Log_res = output,
                    Type = "Response",
                    errordtls = "",
                    Logdt = DateTime.Now
                });
            }

            return logDetsList;
        }

    }
}
