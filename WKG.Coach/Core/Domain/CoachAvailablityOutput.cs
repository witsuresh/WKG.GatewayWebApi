namespace WKG.Coach.Core.Domain;

#region Response

public class CoachAvalRes
{
    public List<AvalDtl> AvalDtls { get; set; } = new List<AvalDtl>();
    public List<CoachAvailErrTxt> Errors { get; set; } = new List<CoachAvailErrTxt>();
}

public class CoachAvailErrTxt
{
    public string ErrorText { get; set; }
}

public class AvalDtl
{
    public int Srl { get; set; }
    public string DprtDttm { get; set; }
    public string ArvlDttm { get; set; }
    public Duration Durtn { get; set; }
    public string DprtLoc { get; set; }
    public string ArvlLoc { get; set; }
    public List<CoachSegment> Sgmnts { get; set; }
    public int ArvsFrst { get; set; }
    public int DprtsFrst { get; set; }
    public int Chpst { get; set; }
    public int TcktsLft { get; set; }
    public string GrossPrice { get; set; }
    public string NetPrice { get; set; }
    public string DprtStnCd { get; set; }
    public string ArvlStnCd { get; set; }
    public string JourneyId { get; set; }
}

public class Duration
{
    public string Hrs { get; set; }
    public string Mnts { get; set; }
}

public class CoachSegment
{
    public int SgmntSrl { get; set; }
    public string? ServiceNo { get; set; }
    public string? CarrierName { get; set; }
    public string? CheckinDttm { get; set; }
    public string DprtDttm { get; set; }
    public string ArvlDttm { get; set; }
    public Duration Durtn { get; set; }
    public string DprtLoc { get; set; }
    public string ArvlLoc { get; set; }
    public string DprtLocCd { get; set; }
    public string ArvlLocCd { get; set; }
    public string DprtStop { get; set; }
    public string ArvlStop { get; set; }
    public Duration WtTm { get; set; }
}

#endregion

#region ApiResponse

public class NXAvalApiResponse
{
    public findJourneysResponse findJourneysResponse { get; set; }
}

public class findJourneysResponse
{
    public List<PricedJourney> pricedJourney { get; set; }
}

public class PricedJourney
{
    public Journey journey { get; set; }
    public List<Fare> fare { get; set; }
    public string journeyId { get; set; }
}

public class Journey
{
    public List<Leg> leg { get; set; }
    public int availableSeat { get; set; }
    public int maxCapacity { get; set; }
}

public class Leg
{
    public Departure departure { get; set; }
    public Arrival arrival { get; set; }
    public Flight flight { get; set; }
}

public class Departure
{
    public string checkinTime { get; set; }
    public string departureTime { get; set; }
    public Location location { get; set; }
}

public class Arrival
{
    public string arrivalTime { get; set; }
    public Location location { get; set; }
}

public class Location
{
    public string code { get; set; }
    public string name { get; set; }
    public Stop stop { get; set; }
}

public class Stop
{
    public string code { get; set; }
    public string name { get; set; }
}

public class Flight
{
    public string flightCode { get; set; }
    public string departureTime { get; set; }
    public string brand { get; set; }
    public string service { get; set; }
    public string operatorName { get; set; }
    public bool outbound { get; set; }
    public string bookingReference { get; set; }
    public string brandDescription { get; set; }
}

public class Fare
{
    public string fareCode { get; set; }
    public decimal grossPrice { get; set; }
    public decimal discount { get; set; }
    public decimal netPrice { get; set; }
}

public class BookingErrorObj
{
    public string Code { get; set; }
    public string Message { get; set; }
}

#endregion
