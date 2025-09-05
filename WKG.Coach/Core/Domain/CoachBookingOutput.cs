namespace WKG.Coach.Core.Domain;

#region NX API Booking Response 

public class NXAPIBookingResponse
{
    public TravelTicket TravelTicket { get; set; }
    public List<InformationText> InformationText { get; set; }
    public string QRCodeText { get; set; }
}

public class TravelTicket
{
    public OutwardJourney OutwardJourney { get; set; }
    public ReturnJourney ReturnJourney { get; set; }
    public string JourneyType { get; set; }
    public TicketPassengers TicketPassengers { get; set; }
    public LeadPassenger LeadPassenger { get; set; }
    public string TicketNumber { get; set; }
    public DateTime PurchaseTime { get; set; }
    public BookFare Fare { get; set; }
    public List<AdditionalProduct> AdditionalProduct { get; set; }
    public List<TicketPaymentSummary> TicketPaymentSummary { get; set; }
}

public class OutwardJourney
{
    public List<BookLeg> Leg { get; set; }
}

public class ReturnJourney
{
    public List<BookLeg> Leg { get; set; }
}

public class BookLeg
{
    public BookDeparture Departure { get; set; }
    public BookArrival Arrival { get; set; }
    public BookFlight Flight { get; set; }
}

public class BookDeparture
{
    public DateTime CheckinTime { get; set; }
    public DateTime DepartureTime { get; set; }
    public BookLocation Location { get; set; }
}

public class BookArrival
{
    public DateTime ArrivalTime { get; set; }
    public BookLocation Location { get; set; }
}

public class BookLocation
{
    public string Code { get; set; }
    public string Name { get; set; }
    public BookStop Stop { get; set; }
}

public class BookStop
{
    public string Code { get; set; }
    public string Body { get; set; }
}

public class BookFlight
{
    public string FlightCode { get; set; }
    public DateTime DepartureTime { get; set; }
    public string Brand { get; set; }
    public string Service { get; set; }
    public string Outbound { get; set; }
    public string BookingReference { get; set; }
    public string BrandDescription { get; set; }
    public string OperatorName { get; set; }
}

public class TicketPassengers
{
    public string Adults { get; set; }
    public string YoungPersons { get; set; }
    public string Concessionary { get; set; }
    public string Seniors { get; set; }
    public string Children { get; set; }
    public string Infants { get; set; }
}

public class LeadPassenger
{
    public string Phone { get; set; }
    public Email Email { get; set; }
    public Address Address { get; set; }
    public Name Name { get; set; }
    public string Gender { get; set; }
    public string DateOfBirth { get; set; }
}

public class Email
{
    public string EmailAddress { get; set; }
    public string MarketingAllowed { get; set; }
}

public class Address
{
    public string Line1 { get; set; }
    public string Line2 { get; set; }
    public string Line3 { get; set; }
    public string Town { get; set; }
    public string County { get; set; }
    public string Country { get; set; }
    public string Postcode { get; set; }
    public string MarketingAllowed { get; set; }
}

public class Name
{
    public string Title { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

public class BookFare
{
    public string FareCode { get; set; }
    public string GrossPrice { get; set; }
    public string Discount { get; set; }
    public string NetPrice { get; set; }
}

public class AdditionalProduct
{
    public string SKU { get; set; }
    public string ProductDescription { get; set; }
    public string UnitPrice { get; set; }
    public string Quantity { get; set; }
    public string TotalPrice { get; set; }
}

public class TicketPaymentSummary
{
    public string Amount { get; set; }
}

public class InformationText
{
    public string Title { get; set; }
    public string Text { get; set; }
}

#endregion

#region National Express journey update


public class NXStopDtls
{
    public jdtls JrnyDtls { get; set; }
    public string jrnyTyp { get; set; }
    public int stop_srl { get; set; }
}

public class jdtls
{
    public string CheckinDttm { get; set; }
    public string ArvlDttm { get; set; }
    public string DprtBoardingPnt { get; set; }
    public string ArvlBoardingPnt { get; set; }
    public string ServiceNo { get; set; }
    public string CarrierName { get; set; }
    public dynamic? WtTm { get; set; }
    public string? JourneyRef { get; set; }
}

#endregion