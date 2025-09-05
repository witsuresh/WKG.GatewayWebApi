using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class UberPickupResponse
    {
        public class UberPickupResponseAccs
        {
            public bounding_box bounding_box { get; set; }
            public List<access_points> access_points { get; set; }
        }
        
        public class UberPickupResponseSubzns
        {
            public bounding_box bounding_box { get; set; }
            public master_zone master_zone { get; set; }
            public string access_points { get; set; }
        }

        public class bounding_box
        {
            public string northeast_lat { get; set; }   
            public string northeast_lng { get; set; }   
            public string southwest_lat { get; set; }   
            public string southwest_lng { get; set; }   
        }

        public class access_points
        {
            public string id { get; set; }   
            public string latitude { get; set; }   
            public string longitude { get; set; }   
            public string label { get; set; }   
            public string rider_wayfinding_note { get; set; }   
            public string invalid_product_ids { get; set; }   
        }

        public class master_zone
        {
            public string id { get; set;}
            public string name { get; set;}
            public string address_line1 { get; set;}
            public List<string> categories { get;set; }
            public string polygon { get;set; }
            public List<access_points> access_points { get;set; }
            public List<sub_zones_> sub_zones { get;set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
        }

        public class sub_zones_
        {
            public string id { get; set; }
            public string name { get; set; }
            public string address_line1 { get; set; }
            public List<string> categories { get; set; }
            public string polygon { get; set; }
            public List<access_points> access_points { get; set; }
            public string sub_zones { get; set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
        }
    }
}
