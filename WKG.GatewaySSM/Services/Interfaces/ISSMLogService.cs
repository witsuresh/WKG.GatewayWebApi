using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;
using static WKG.GatewaySSM.Model.WKGLogDetails;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMLogService
    {
        Task<string> AddLogDetails(string ssm_id, string pos_cd, string log_nam, List<LogDets> logDets);

    }
}
