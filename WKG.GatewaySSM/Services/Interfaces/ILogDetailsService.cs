using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using WKG.General.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ILogDetailsService
    {
        List<LogDets> AddLogDetails(List<ApiLogItem> apiLogItems, string input, string output);
        List<LogDets> AddLogDetailsAll(List<ApiLogItem> apiLogItems, string input, string output);
    }
}
