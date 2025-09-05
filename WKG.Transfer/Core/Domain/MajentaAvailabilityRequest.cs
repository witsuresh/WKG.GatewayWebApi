using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class MajentaAvailabilityRequest
    {
        public string bookingDateType { get; set; }
        public string secondNumber { get; set; }
        public string bookingDate { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string customerAccountNumber { get; set; }
        public List<_stopRecordList> stopRecordList { get; set; }
        public ArrayList services { get; set; }
        public List<_extrasRecordList> extrasRecordList { get; set; }
        public List<_passengerRecordList> passengerRecordList { get; set; }

        private string _bookingNotes = String.Empty;
        public string bookingNotes
        {
            get { return _bookingNotes; }
            set { _bookingNotes = value; }
        }

    }
    public class MajentaBookingRequest
    {
        public string id { get; set; }
        public string secondNumber { get; set; }
        public string optLock { get; set; }
        public string bookingDate { get; set; }
        public string bookingDateType { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string customerAccountNumber { get; set; }
        public List<_stopRecordList> stopRecordList { get; set; }
        public string bookerId { get; set; }
        public string serviceId { get; set; }
        public string additionalPassengerCount { get; set; }
        public List<_passengerRecordList> passengerRecordList { get; set; }
        public List<_referenceRecordRsvnList> referenceRecordList { get; set; }
        public List<_extrasRecordList> extrasRecordList { get; set; }
        public string bookingNotes { get; set; }
    }

    public class _stopRecordList
    {
        public string type { get; set; }
        public string address { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string postcode { get; set; }
    }

    public class _passengerRecordList
    {
        public string id { get; set; }
        public string fullName { get; set; }
        public string email { get; set; }
        public string mobilePhone { get; set; }
        public string landlinePhone { get; set; }
    }

    public class _extrasRecordList
    {
        private string _id;
        public string id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _value;
        public string value
        {
            get { return _value; }
            set { _value = value; }
        }
    }

    public class _referenceRecordRsvnList
    {
        public string type { get; set; }
        public string value { get; set; }

    }

    public class MajentaContactRs
    {
        public string success { get; set; }
        public List<_Error> errors { get; set; }
        public List<_ResponseContactRows> rows { get; set; }
        public string total { get; set; }
    }

    public class _Error
    {
        public string message { get; set; }
        public string type { get; set; }
        public string stack { get; set; }
    }

    public class _ResponseContactRows
    {
        public string id { get; set; }
        public string firstName { get; set; }
        public string surname { get; set; }
        public string customerAccountNumber { get; set; }
        public string email { get; set; }
        public string mobilePhone { get; set; }
        public string landlinePhone { get; set; }
    }

    public class MajentaContactRq
    {
        public string id { get; set; }
        public string firstName { get; set; }
        public string surname { get; set; }
        public string customerAccountNumber { get; set; }
        public string email { get; set; }
        public string mobilePhone { get; set; }
        public string landlinePhone { get; set; }

    }
}
