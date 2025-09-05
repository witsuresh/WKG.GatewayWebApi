using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface IAIService
    {
        Task<AIProductsDetails> GetProductsDetails(SessionInfo sessionInfo, string SSMId,string EncodeRequired);

    }
}
