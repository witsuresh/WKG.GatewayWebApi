using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUICustomerInfoSchema
    {
        public string title { get; set; }
        public string type { get; set; }
        public properties properties { get; set; }
        public List<string> required { get; set;}
    }

    public class properties
    {
        public property firstname { get; set; }
        public property lastname { get; set; }
        public propertyemail email { get; set; }
        public property musement_newsletter { get; set; }
        public property allow_profiling { get; set; }
        public property thirdparty_newsletter { get; set; }
        public property events_related_newsletter { get; set; }
        public property city { get; set; }
        public property address { get; set; }
        public property zipcode { get; set; }
        public property tax_id { get; set; }
        public dynamic extra_customer_data { get; set; }
    }
    public class property
    {
        public string type { get; set; }
        public string title { get; set; }
        public int? propertyOrder { get; set; }
    }
    public class propertyemail
    {
        public string type { get; set; }
        public string title { get; set; }
        public string format { get; set; }
        public int? propertyOrder { get; set; }
    }
    public class extra_customer_data
    {
        public string type { get; set; }
        public string title { get; set; }
        public string format { get; set; }
        public int? propertyOrder { get; set; }
    }
}
