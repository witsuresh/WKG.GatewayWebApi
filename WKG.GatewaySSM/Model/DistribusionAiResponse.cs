using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class DistribusionAiResponse
    {
        public Data Data { get; set; }
        public List<IncludedItem> Included { get; set; }
    }

    public class Data
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public Attributes Attributes { get; set; }
        public Relationships Relationships { get; set; }
    }

    public class Attributes
    {
        public string Code { get; set; }
        public string TradeName { get; set; }
        public string LegalName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string CustomerServicePhone { get; set; }
        public string CustomerServiceEmail { get; set; }
        public string Email { get; set; }
        public string CommercialRegister { get; set; }
        public string CommercialRegisterNumber { get; set; }
        public string VatNo { get; set; }
        public string AuthorisedRepresentative { get; set; }
        public string WhiteLabelDomain { get; set; }
        public string WhiteLabelLogo { get; set; }
        public string WhiteLabelColourCode { get; set; }
        public string Terms { get; set; }
        public string? PrivacyPolicy { get; set; }
        public bool FlightNumberRequired { get; set; }
        public bool HasMobileTickets { get; set; }
        public int? TicketsValidityInHours { get; set; }
        public string TicketsValidityInfo { get; set; }
        public string CancellationType { get; set; }
        public bool SupportsSeats { get; set; }
        public bool TicketPrintingRequired { get; set; }
        public string Status { get; set; }
        public bool CancellationApiExposed { get; set; }
        public bool PassengerDataAmendmentApiExposed { get; set; }
        public bool AmendmentApiExposed { get; set; }
        public bool LiveBookingConditionsSupported { get; set; }
        public string AmendmentRefundType { get; set; }
        public string CancellationRefundType { get; set; }
        public int BookingFee { get; set; }
        public int CancellationFee { get; set; }
        public int CancellationCutoff { get; set; }
    }

    public class Relationships
    {
        public DefaultPassengerType DefaultPassengerType { get; set; }
        public PassengerTypes PassengerTypes { get; set; }
        public VehicleTypes VehicleTypes { get; set; }
        public FareClasses FareClasses { get; set; }
    }

    public class DefaultPassengerType
    {
        public DataReference Data { get; set; }
    }

    public class PassengerTypes
    {
        public List<DataReference> Data { get; set; }
    }

    public class VehicleTypes
    {
        public List<DataReference> Data { get; set; }
    }

    public class FareClasses
    {
        public List<DataReference> Data { get; set; }
    }

    public class DataReference
    {
        public string Id { get; set; }
        public string Type { get; set; }
    }

    public class IncludedItem
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public IncludedAttributes Attributes { get; set; }
        public IncludedRelationships Relationships { get; set; }
    }

    public class IncludedAttributes
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public string JourneyType { get; set; }
        public string IataCategory { get; set; }
        public bool? Default { get; set; }
    }

    public class IncludedRelationships
    {
        public PostBookingCondition PostBookingCondition { get; set; }
        public FareFeature FareFeatures { get; set; }
        public TicketValidityRules TicketValidityRules { get; set; }
        public PassengerGroupRules PassengerGroupRules { get; set; }
    }

    public class PostBookingCondition
    {
        public object Data { get; set; } 
    }

    public class FareFeature
    {
        public List<DataReference> Data { get; set; }
    }

    public class TicketValidityRules
    {
        public List<DataReference> Data { get; set; }
    }

    public class PassengerGroupRules
    {
        public List<DataReference> Data { get; set; }
    }

}
