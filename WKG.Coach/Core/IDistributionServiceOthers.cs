using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Coach.Core.Domain;

namespace WKG.Coach.Core
{
    public interface IDistribusionServiceOthers
    {
       Task<CoachOutput<DbConnectedStnApi>> GetConnectedStationDtlsAsync(DbConnectedStationInput input);
        Task<CoachOutput<DbFindResponse>> FindTripsAsync(DbAvailablityInput input, string locale);
        Task<CoachOutput<DbVacancyApiOutput>> TripVacancyAsync(DbVacancyApiInput input);
        Task<CoachOutput<DbBookingSchema>> BookingSchemaAsync(string carrierId);
        Task<CoachOutput<DbReservationApiOutput>> TripReservationAsync(DbReservationApiInput input);
        Task<CoachOutput<DbReservationApiOutput>> TripReservationCancelationAsync(string reservationId);
        Task<CoachOutput<DbReservationApiOutput>> TripReservationConfirmationAsync(Dictionary<string, object> input);
        Task<CoachOutput<DbReservationApiOutput>> TripBookingStatus(string reservationId, bool isRecursion);
        Task<CoachOutput<DbCancellationConditionApiOutput>> BookingCancellationCondition(string bookingId);
        Task<CoachOutput<DbCancellationApiOutput>> BookingCancellation(string bookingId);
        Task<CoachOutput<DbReservationApiOutput>> TripReservationStatus(string reservationId);
        Task<CoachOutput<DbBookingDetails>> BookingDetails(string bookingId);
        Task<CoachOutput<byte[]>> PdfTicketDownload(string bookingId);
        Task<CoachOutput<DownloadQRCodeOutput>> DBQRCodeDownload(string bookingId);
    }
}
