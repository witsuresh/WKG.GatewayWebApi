using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TBAvailabilityDatesOutput
    {
        public string ProductId { get; set; }
        public string OptionId { get; set; }
        public List<TBMonth> Month { get; set; }
        public List<TBAD_Error> Errors { get; set; }

    }

   

    public class TBMonth
    {
        public string MonthName { get; set; }
        public List<string> Dates { get; set; }
    }

    public class TBAD_Error
    {
        public string ErrorText { get; set; }
    }

    public class TBMonthDate
    {
        public string TBMonth { get; set; }
        public string TBDay { get; set; }
    }


    public class TBDateApi
    {
        public string LocalDate { get; set; }
        public bool Available { get; set; }
        public string Status { get; set; }
        public int? Vacancies { get; set; }
        public int? Capacity { get; set; }
        public int? PaxCount { get; set; }
        public string UtcCutoffAt { get; set; }
        public List<string> AvailabilityLocalStartTimes { get; set; } = new List<string>();
        public List<TBDateOpeningHour> OpeningHours { get; set; } = new List<TBDateOpeningHour>();
        public List<TBDateUnitPricing> UnitPricingFrom { get; set; } = new List<TBDateUnitPricing>();
        public List<TBDateOffer> Offers { get; set; } = new List<TBDateOffer>();
        public TBDatePricing PricingFrom { get; set; }
        public TBDateOfferDiscount OfferDiscount { get; set; }
        public string Currency { get; set; }
        public int CurrencyPrecision { get; set; }
    }
    public class TBDateOpeningHour
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Frequency { get; set; }
        public int? FrequencyAmount { get; set; }
        public string FrequencyUnit { get; set; }
    }

    public class TBDateUnitPricing
    {
        public string UnitId { get; set; }
        public string UnitType { get; set; }
        public decimal Original { get; set; }
        public decimal Retail { get; set; }
        public decimal Net { get; set; }
        public string Currency { get; set; }
        public int CurrencyPrecision { get; set; }
        public List<string> IncludedTaxes { get; set; } = new List<string>();
        public OfferDiscount OfferDiscount { get; set; }
    }


    public class TBDateOffer
    {
        public string OfferCode { get; set; }
        public string OfferTitle { get; set; }
        public string OfferDescription { get; set; }
    }

    public class TBDatePricing
    {
        public decimal Original { get; set; }
        public decimal Retail { get; set; }
        public decimal Net { get; set; }
        public List<string> IncludedTaxes { get; set; } = new List<string>();
    }

    public class TBDateOfferDiscount
    {
        public decimal Retail { get; set; }
        public decimal Net { get; set; }
        public List<string> IncludedTaxes { get; set; } = new List<string>();
    }
}
