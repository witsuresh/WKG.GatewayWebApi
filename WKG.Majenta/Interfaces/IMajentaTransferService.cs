using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Transfer.Core;
using WKG.Transfer.Core.Domain;

namespace WKG.Majenta.Interfaces
{
    public interface IMajentaTransferService : ITransferService, IMajentaServiceOthers
    {
        Task<TransferOutput<string>> AddBookerDetails(string jsn_req);
    }
}
