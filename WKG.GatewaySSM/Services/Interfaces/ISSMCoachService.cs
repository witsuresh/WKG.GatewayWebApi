using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;
using WKG.Transfer.Core.Domain;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface ISSMCoachService
    {
        Task<DbConnectedStationOutput> GetConnectedStationDtlsAsync(SessionInfo sessionInfo, DbConnectedStationInput input);
        Task<DbAvailablityOutput> DBAvailablity( SessionInfo sessionInfo, DbAvailablityInput input );
        Task<DbVacancyOutput> DbTripVacancy( SessionInfo sessionInfo, DbVacancyInput input );
        Task<DbReservationOutput> DbTripReservation( SessionInfo sessionInfo, DbReservationInput input );
        Task<DbReservationCancelOuput> DBReservationCancel( SessionInfo sessionInfo, DbReservationCancelInput input );
        Task<SuppOutput> DBBooking( SessionInfo sessionInfo, DbBookingDtls input, string Poscd, string SSMId, string Language, string Currency );
        Task<string> DbBookingStatusUpdateAsync( SessionInfo sessionInfo, string reservationId, string Poscd, string SSMId, string othSrvReqNo, string departureTime, bool isRecursion);
        Task<CommonApiResult<List<DbCancellationConditionOutput>>> DbCancelationCondition( SessionInfo sessionInfo, DbCancellationConditionInput input );
        Task<SupplierCancelOutput> CancelCartAsync( SessionInfo sessionInfo, CancelInput input );
        Task<DbBookingDetailsOutput> DbBookingStatusRefresh( SessionInfo sessionInfo, DbBookingDetailsInp input );
        Task<DbVoucherDetailsOutput> DbVoucherDetails( SessionInfo sessionInfo, DbVoucherDetailsInput input );
        Task DonwloadTicket( SessionInfo sessionInfo, DonwloadTicketInput input );
        Task DonwloadDbQRCode( SessionInfo sessionInfo, DownloadQRCodeInput input );
    }
}
