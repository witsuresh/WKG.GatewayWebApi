using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public  class TUIParticipantInfoSchema
    {
        public string title { get; set; }
        public string type { get; set; }
        public TUIParticipantInfoprop properties { get; set; }
        public List<string> required { get; set; }
    }

    public class TUIParticipantInfoprop
    {
        public participants participants { get; set; }

    }
    public class participants
    {
        public string type { get; set; }
        public string title { get; set; }
        public prcpitems items { get; set; }
        public int? minItems { get; set; }
        public int? maxItems { get; set; }
        public int? propertyOrder { get; set; }
    }
    public class prcpitems
    {
        public string title { get; set; }
        public string type { get; set; }
        public prcpproperties properties { get; set; }
        public List<string> required { get; set; }
    }

    public class prcpproperties
    {
        public property nationality { get; set; }
    }
}
