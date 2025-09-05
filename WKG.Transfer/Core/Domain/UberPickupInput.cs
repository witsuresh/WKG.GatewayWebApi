using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class UberPickupInput
    {
        public string Poscd{get; set;}
        public string SuppMapId { get; set;}
        public string SSMId { get; set;}
        public string ProductId { get; set;}
        public string Latitude { get; set;}
        public string Longitude { get; set;}
        public string? Language { get; set; }
        public string? Currency { get; set; }
        public bool UberPin { get; set; }
        public string? SubZoneNam { get; set; }
        public string? AccssPntNam { get; set; }
    }
}
