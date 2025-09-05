using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class UberAvailabilityResponse
    {
        public List<product_estimates> product_estimates { get; set; }
        public bool fares_unavailable { get; set; }
        public bool etas_unavailable { get; set; }        
    }
    
    public class product_estimates
    {
        public product product { get; set; }
        public estimate_info estimate_info { get; set; }

        public fulfillment_indicators fulfillment_indicators { get; set; }
    }
    public class fulfillment_indicators
    {
        public request_blocker request_blocker { get; set; }
    }
    public class request_blocker
    {
        public string block_type { get; set; }
    }
    public class product
    {
        public string product_id { get; set; }  
        public string display_name { get; set; }  
        public string description { get; set; }  
        public string short_description { get; set; }  
        public string product_group { get; set; }  
        public string image { get; set; }  
        public bool upfront_fare_enabled { get; set; }  
        public bool shared { get; set; }  
        public int? capacity { get; set; }  
        public bool scheduling_enabled { get; set; }
        public string background_image { get; set; }
        public float? vehicle_view_id { get; set; }
        public string parent_product_type_id { get; set; }
        public reserve_info reserve_info { get; set; }
        public string advance_booking_type { get; set; }
        public cancellation cancellation { get; set; }
    }
    public class reserve_info
    {
        public bool enabled { get; set; }
        public int? scheduled_threshold_minutes { get; set; }
        public int? free_cancellation_threshold_minutes { get; set; }
        public List<string> add_ons { get; set; }
    }
    public class cancellation
    {
        public float? min_cancellation_fee { get; set; }
        public int? cancellation_grace_period_threshold_sec { get; set; }
    }
    public class estimate_info
    {
        public string? fare_id { get; set; }
        public float? pickup_estimate { get; set; }
        public bool no_cars_available { get; set; }
        public fare fare { get; set; }
        public estimate estimate { get; set; }
        public trip trip { get; set; }
    }

    public class fare
    {
        public string fare_id { get; set; }
        public float? value { get; set; }
        public string currency_code { get; set; }
        public string display { get; set; }
        public int? expires_at { get; set; }
        public List<fare_breakdown> fare_breakdown { get; set; }

    }

    public class estimate
    {
        public string display { get; set; }
        public float? low_estimate { get; set; }
        public float? high_estimate { get; set; }
        public string currency_code { get; set; }
    }
    public class fare_breakdown
    {
        public string type { get; set; }
        public float? value { get; set; }
        public string name { get; set; }

    }
    public class trip
    {
        public string distance_unit { get; set; }
        public float? distance_estimate { get; set; }
        public float? duration_estimate { get; set; }
        public float? travel_distance_estimate { get; set; }

    }
}
