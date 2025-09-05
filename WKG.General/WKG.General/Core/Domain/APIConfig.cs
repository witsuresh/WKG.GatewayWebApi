using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.General.Core.Domain
{
    public static class APIConfig
    {

        public static class NXConfig
        {
            public static readonly Dictionary<string, string> JrnyTyp = new Dictionary<string, string>()
            {
                {"S", "single" },
                {"R", "return" },
                {"O", "openreturn" },
            };

            public static readonly Dictionary<string, string> JrnyDirection = new Dictionary<string, string>()
            {
                {"O", "outbound" },
                {"I", "inbound" },
            };

            public static readonly Dictionary<string, string> DprtArvlIndctr = new Dictionary<string, string>()
            {
                {"D", "DepartAfter" },
                {"A", "ArriveBefore" },
            };

            public static int AvalJrnyListSize { get; } = 100;

            public static int PerPassengerLuggage { get; } = 3;

            public static readonly Dictionary<string, string> ExtraCodes = new Dictionary<string, string>()
            {
                {"OutboundChangeAndGo", "H05H019" },
                {"InboundChangeAndGo", "H05H020" },
                {"OutboundExcessLuggage", "H05H050" },
                {"InboundExcessLuggage", "H05H051" },
            };

            public static readonly Dictionary<string, string> ExtraInputTypes = new Dictionary<string, string>()
            {
                {"ChangeAndGoSelectType", "RADIO" },
                {"LuggageSelectType", "INCREMENT" },
            };
        }

        public static class UberConfig
        {
            public static readonly Dictionary<string, string> UberProviders = new Dictionary<string, string>()
            {
                {"G", "uber_geofences" },
            };
        }
    }
}
