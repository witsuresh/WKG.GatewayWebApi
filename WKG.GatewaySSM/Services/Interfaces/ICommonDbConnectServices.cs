using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ICommonDbConnectServices
    {
        Task<List<Config>> GetConfigureDetailsList(string Poscd, string SSMId = null, string supplierMapId = null);
        Task<Config> GetConfigureDetails(string Poscd, string supplierMapId);

    }
}
