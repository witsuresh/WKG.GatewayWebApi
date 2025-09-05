using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIPickup
    {
        public string uuid { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }
        public List<string> tags { get; set; }
    }
}
