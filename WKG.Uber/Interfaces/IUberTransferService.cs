using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Transfer.Core;
using WKG.Transfer.Core.Domain;

namespace WKG.Uber.Interfaces
{
    public interface IUberTransferService: ITransferService
    {
        Task<TransferOutput<UberPickupOutput>>GetUberPickupAsync(UberPickupInput input);
        Task<string> GetAvailabilityRetryAsync(string input, string Language, string Currency);
        Task<string> SetUberAccessToken(string SuppMapId, string Poscd);
        Task<TransferOutput<UberApiRespone>> FetchStatusUber( string TargetJobId );
    }
}
