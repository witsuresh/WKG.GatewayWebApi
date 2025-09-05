using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class MajentaBookingResponse
    {
        public bool success { get; set; }
        public List<errors> errors { get; set; }
        public List<string> warnings { get; set; }
        public List<string> info { get; set; }
        public List<MB_rows> rows { get; set; }
        public int? total { get; set; }
    }


    public class MB_rows
    {
        public float id { get; set; }
        public string secondNumber { get; set; }
        public int optLock { get; set; }
        public string bookingDate { get; set; }
        public string bookingDateType { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string customerAccountNumber { get; set; }
        public List<stopRecordList> stopRecordList { get; set; }
        public string bookingNotes { get; set; }
        public string controllerNotes { get; set; }
        public string deadlineDate { get; set; }
        public string arrivalDate { get; set; }
        public bool isAdjustPUTimeFlightTime { get; set; }
        public bool isCheckedIn { get; set; }
        public List<passengerRecordList> passengerRecordList { get; set; }
        public int? additionalPassengerCount { get; set; }
        public List<referenceRecordList> referenceRecordList { get; set; }
        public List<extrasRecordList> extrasRecordList { get; set; }
        public string gratuitiesPercentage { get; set; }
        public bool directed { get; set; }
        public string hoursForDirectedJob { get; set; }
        public bool destinationUnknown { get; set; }
        public string paymentStatus { get; set; }
        public string mop { get; set; }
        public string creditCard { get; set; }
        public string modifiedDate { get; set; }
        public string status { get; set; }
        public bookerRecord bookerRecord { get; set; }
        public serviceRecord serviceRecord { get; set; }
        public float? totalPrice { get; set; }
        public float? meteredPriceEstimate { get; set; }
        public float? netPrice { get; set; }
        public float? VAT { get; set; }
        public string vehicleRecord { get; set; }
        public string driverRecord { get; set; }
        public string priceCurrency { get; set; }
        public bool handedBack { get; set; }
    }

    public class referenceRecordList
    {
        public string type { get; set; }
        public string value { get; set; }
        public string code { get; set; }
    }

    public class stopRecordList
    {
        public string type { get; set; }
        public string address { get; set; }
        public string alias { get; set; }
        public string country { get; set; }
        public string countryCode { get; set; }
        public string cityName { get; set; }
        public string postcode { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }
        public string specialPlaceId { get; set; }
        public string specialPlaceType { get; set; }
        public string flightNumber { get; set; }
        public string scheduledLandingDate { get; set; }
        public string flightDelay { get; set; }
        public string holdOffTimeInMinutes { get; set; }
        public string airportMeetingType { get; set; }
        public string notes { get; set; }
        public string airportCode { get; set; }
        public string oppositeAirport { get; set; }
        public string terminal { get; set; }
        public string trackFlight { get; set; }
    }

    public class passengerRecordList
    {
        public string defaultPhoneNumber { get; set; }
        public string id { get; set; }
        public float? jobPassengerId { get; set; }
        public string fullName { get; set; }
        public string email { get; set; }
        public string mobilePhone { get; set; }
        public string landlinePhone { get; set; }
        public string uniqueRef { get; set; }
        public string grade { get; set; }
        public bool vip { get; set; }
    }

    public class extrasRecordList
    {
        public int? id { get; set;}
        public string name { get; set;}
        public string value { get; set;}
        public string type { get; set;}
        public string maxValue { get; set;}
    }

    public class bookerRecord
    {
        public string defaultPhoneNumber { get; set; }
        public int? id { get; set; }
        public string firstName { get; set; }
        public string surname { get; set; }
        public string customerAccountNumber { get; set; }
        public string email { get; set; }
        public string mobilePhone { get; set; }
        public string landlinePhone { get; set; }
        public string uniqueRef { get; set; }
        public string grade { get; set; }
    }

    public class serviceRecord
    {
        public int? id { get; set;}
        public string  name { get; set;}
        public int? seats { get; set;}
    }
}
