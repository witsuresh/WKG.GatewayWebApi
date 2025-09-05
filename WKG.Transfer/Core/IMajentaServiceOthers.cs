using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Transfer.Core.Domain;

namespace WKG.Transfer.Core
{
    public interface IMajentaServiceOthers
    {
        Task<TransferOutput<MajentaApiResponse>> FetchStatusMajenta(string jobId);
    }
}
