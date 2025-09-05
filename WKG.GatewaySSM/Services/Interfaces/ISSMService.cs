using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.GatewaySSM.Model;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMService:IDisposable
    {
        Task<LTDProductDetails> GetLTDProductDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<TUIProductDetails> GetTUIProductDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<HomeDetails> GetHomeDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<FlightDetails> GetFlightDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string? ArptIata, string EncodeRequired);
        Task<BGS_BigBus> GetBigBusDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<UberDetails> GetUberDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<MajentaDetails> GetMajentaDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<LondonPassDetails> GetLondonPassDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<LondonPassDetails> GetExplorerPassDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<FindBookingOutput> FindBookings(SessionInfo sessionInfo, FindBookingInput input);
        Task<BookingReceiptOutput> BookingReceipt(SessionInfo sessionInfo, BookingReceiptInput input);
        Task<Dictionary<string, object>> GetLabelDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<List<DialCode>> GetDialCode(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);
        Task<List<TransferFilter>> TransferHybridFilter(SessionInfo sessionInfo, string Poscd, string SSMId);
        Task<List<TransferFilter>> TransferEshuttleFilter(SessionInfo sessionInfo, string Poscd, string SSMId);
        Task ReceiveMessageAsync(SessionInfo sessionInfo, string SSMId, string MessageType,bool Status);
        Task<WKGPromoOutput> WKGDiscount(SessionInfo sessionInfo, WKGPromoInput input);
        Task<GoldenToursDetails> GetGoldenToursDetails( SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired );
        Task<ToothBusDetails> GetToothBusDetails( SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired );
        Task<TourCategoryDetails> TourCategories( SessionInfo sessionInfo, string Poscd, string SSMId, string Langcd, string EncodeRequired );

        Task<DynamicConfig> GetDynamicConfigDetails(SessionInfo sessionInfo, string Poscd, string SSMId);

        Task<DistribusionDetails> GetDistribusionDetails(SessionInfo sessionInfo, string Poscd, string SSMId, string EncodeRequired);

        Task<TermsAndCondition> GetTermsAndCondition(SessionInfo sessionInfo, string Poscd, string SSMId, string SuppMapId);

    }
}
