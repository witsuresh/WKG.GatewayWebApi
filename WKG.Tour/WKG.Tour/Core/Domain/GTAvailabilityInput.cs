using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class GTAvailabilityInput
    {
        public string Poscd { get; set; }
        public string SuppMapId { get; set; }
        public string SSMId { get; set; }
        public string ProductId { get; set; }
        public ProductType ProductType { get; set; }
        public string OptionId { get; set; }
        public string Date { get; set; }

    }
    public enum ProductType
    {
        START_TIME = 0,
        OPENING_HOURS = 1
    }

    
    public class ApiGTInput
    {
        public string productId { get; set; }
        public string optionId { get; set; }
        public string localDate { get; set; }


    }



}
