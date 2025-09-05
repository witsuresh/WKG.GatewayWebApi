using Newtonsoft.Json;
using System.Transactions;

namespace WKG.Coach.Core.Domain;

public class NXTicketResponse
{
    public FullTicketWrapper FullTicket { get; set; }
    public string QRCode { get; set; }
    public string TicketHash { get; set; }

    public class FullTicketWrapper
    {
        public string TicketNumber { get; set; }
        public DateTime PurchaseTime { get; set; }
        public LeadPassenger LeadPassenger { get; set; }
        public TicketPassengerSummary TicketPassengerSummary { get; set; }
        public string JourneyType { get; set; }
        public Journey OutboundJourney { get; set; }
        public Journey InboundJourney { get; set; }
        public List<Transaction> Transaction { get; set; }
        public bool IsOpenReturn { get; set; }
        public bool ExcessFarePayable { get; set; }
        public bool TicketAmendableOnline { get; set; }
        public int HighestFarePaidToDate { get; set; }
        public bool TicketAmendable { get; set; }
        public bool TicketRefundable { get; set; }
        public int StandardRefundAmountInPence { get; set; }
        public int FullRefundAmountInPence { get; set; }
        public string PurchasedUsing { get; set; }
        public string PayPalEmail { get; set; }
        public PaymentDetail PaymentDetail { get; set; }
    }

    public class LeadPassenger
    {
        public Name Name { get; set; }
        public Address Address { get; set; }
        public EmailWrapper Email { get; set; }
        public string Phone { get; set; }
        public PassengerName PassengerName { get; set; }
    }

    public class Name
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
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

    public class EmailWrapper
    {
        public string Email { get; set; }
        public string MarketingAllowed { get; set; }
    }

    public class PassengerName
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class TicketPassengerSummary
    {
        public string Adults { get; set; }
        public string YoungPersons { get; set; }
        public string Concessionary { get; set; }
        public string Seniors { get; set; }
        public string Children { get; set; }
        public string Infants { get; set; }
    }

    public class Journey
    {
        public List<Leg> Legs { get; set; }
    }

    public class Leg
    {
        public JourneyPoint Departure { get; set; }
        public JourneyPoint Arrival { get; set; }
        public Flight Flight { get; set; }
    }

    public class JourneyPoint
    {
        public string LocationId { get; set; }
        public string LocationName { get; set; }
        public DateTime CheckinTime { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string StopId { get; set; }
        public string StopDescription { get; set; }
    }

    public class Flight
    {
        public string FlightCode { get; set; }
        public DateTime DepartureTime { get; set; }
        public string Brand { get; set; }
        public string Service { get; set; }
        public string Outbound { get; set; }
        public string BookingReference { get; set; }
        public string BrandDescription { get; set; }
    }

    public class Transaction
    {
        public DateTime Timestamp { get; set; }
        public List<AdditionalProduct> AdditionalProduct { get; set; }
        public TicketPaymentSummary TicketPaymentSummary { get; set; }
        public List<MultiPaymentTypeSummary> MultiPaymentTypeSummary { get; set; }
        public Fare Fare { get; set; }
    }

    public class AdditionalProduct
    {
        public string TransactionSequenceNo { get; set; }
        public string SKU { get; set; }
        public string ProductDescription { get; set; }
        public string UnitPrice { get; set; }
        public string Quantity { get; set; }
        public string TotalPrice { get; set; }
        public List<Product> Product { get; set; }
    }

    public class Product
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
        public string TransactionSequenceNo { get; set; }
    }

    public class MultiPaymentTypeSummary
    {
        public string Amount { get; set; }
        public string PaymentType { get; set; }
    }

    public class Fare
    {
        public string FareCode { get; set; }
        public string SKU { get; set; }
        public string GrossPrice { get; set; }
        public string NetPrice { get; set; }
        public string TransactionSequenceNo { get; set; }
    }

    public class PaymentDetail
    {
        public string PaymentProviderTransactionId { get; set; }
        public string PaymentMethod { get; set; }
        public double Amount { get; set; }
        public string Merchant { get; set; }
        public string Agent { get; set; }
        public DateTime Date { get; set; }
        public string CardType { get; set; }
    }
}
