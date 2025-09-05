using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class FlightDetails
    {
        public List<FlightInfo> FlightInfo { get; set; }
        public List<FlightError> Errors { get; set; }
    }

    public class FlightError
    {
        public string ErrorText { get; set; }
    }

    public class FlightInfo
    {
        public string IATA { get; set; }
        public List<FlightDtls> FlightDtls { get; set; }
    }

    public class FlightDtls
    {
        public TodayDtls TodayDtls { get; set; }
        public TomorrowDtls TomorrowDtls { get; set; }
    }

    public class TodayDtls
    {
        public string flght_dt { get; set; }
        public string CheckInBeforeHrs { get; set; }
        public Today Today { get; set; }
    }

    public class TomorrowDtls
    {
        public string flght_dt { get; set; }
        public string CheckInBeforeHrs { get; set; }
        public Tomorrow Tomorrow { get; set; }
    }


    public class Today
    {
        public List<Departure> Departure { get; set; }
        public List<Arrival> Arrival { get; set; }
    }

    public class Tomorrow
    {
        public List<Departure> Departure { get; set; }
        public List<Arrival> Arrival { get; set; }
    }
    public class Departure
    {
        public string flght_sts { get; set; }
        public string arln_nam { get; set; }
        public string arln_iata { get; set; }
        public string flght_iata { get; set; }
        public string dep_arprt { get; set; }
        public string dep_iata { get; set; }
        public string dep_trmnl { get; set; }
        public string dep_gate { get; set; }
        public string dep_time { get; set; }
        public string dep_city_nam { get; set; }
        public string arr_arprt { get; set; }
        public string arr_iata { get; set; }
        public string arr_trmnl { get; set; }
        public string arr_gate { get; set; }
        public string arr_time { get; set; }
        public string arr_city_nam { get; set; }
        public string code_share_iatas { get; set; }
        public string check_in_from { get; set; }
        public string dep_dt { get; set; }
        public string arr_dt { get; set; }
    }

    public class Arrival
    {
        public string flght_sts { get; set; }
        public string arln_nam { get; set; }
        public string arln_iata { get; set; }
        public string flght_iata { get; set; }
        public string dep_arprt { get; set; }
        public string dep_iata { get; set; }
        public string dep_trmnl { get; set; }
        public string dep_gate { get; set; }
        public string dep_time { get; set; }
        public string dep_city_nam { get; set; }
        public string arr_arprt { get; set; }
        public string arr_iata { get; set; }
        public string arr_trmnl { get; set; }
        public string arr_gate { get; set; }
        public string arr_time { get; set; }
        public string arr_city_nam { get; set; }
        public string code_share_iatas { get; set; }
        public string dep_dt { get; set; }
        public string arr_dt { get; set; }
    }
}
