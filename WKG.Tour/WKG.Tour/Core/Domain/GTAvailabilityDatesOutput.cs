using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{

    public class GTAvailabilityDatesOutput
    {
        public string ProductId { get; set; }
        public string OptionId { get; set; } 
        public List<Month> Month { get; set; }
        public List<GTAD_Error> Errors { get; set; }
    }

    public class Month
    {
        public string MonthName { get; set; }
        public List<string> Dates { get; set; }
    }

    public class GTAD_Error
    {
        public string ErrorText { get; set; }
    }

    public class GTMonthDate
    {
        public string GTMonth { get; set; }
        public string GTDay { get; set; }
    }


    public class GTDateApi
    {
        public string LocalDate { get; set; }
        public bool Available { get; set; }
        public string Status { get; set; }
        public int? Vacancies { get; set; }
        public int? Capacity { get; set; }
        public int? PaxCount { get; set; }
        public string UtcCutoffAt { get; set; }
        public List<string> AvailabilityLocalStartTimes { get; set; } = new List<string>();
        public List<GTDateOpeningHour> OpeningHours { get; set; } = new List<GTDateOpeningHour>();
        public List<GTDateUnitPricing> UnitPricingFrom { get; set; } = new List<GTDateUnitPricing>();
        public List<GTDateOffer> Offers { get; set; } = new List<GTDateOffer>();
        public GTDatePricing PricingFrom { get; set; }
        public GTDateOfferDiscount OfferDiscount { get; set; }
        public string Currency { get; set; }
        public int CurrencyPrecision { get; set; }
    }
    public class GTDateOpeningHour
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Frequency { get; set; }
        public int? FrequencyAmount { get; set; }
        public string FrequencyUnit { get; set; }
    }

    public class GTDateUnitPricing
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


    public class GTDateOffer
    {
        public string OfferCode { get; set; }
        public string OfferTitle { get; set; }
        public string OfferDescription { get; set; }
    }

    public class GTDatePricing
    {
        public decimal Original { get; set; }
        public decimal Retail { get; set; }
        public decimal Net { get; set; }
        public List<string> IncludedTaxes { get; set; } = new List<string>();
    }

    public class GTDateOfferDiscount
    {
        public decimal Retail { get; set; }
        public decimal Net { get; set; }
        public List<string> IncludedTaxes { get; set; } = new List<string>();
    }


}
