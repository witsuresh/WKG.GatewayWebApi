using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class WKGLogDetails
    {
        public class LogDets
        {
            public string Log_res { get; set; }
            public string errordtls { get; set; }
            public string Type { get; set; }
            public DateTime? Logdt { get; set; }
        }
    }
}
