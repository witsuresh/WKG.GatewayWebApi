using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Coach.Core.Domain
{
    public class DbConnectedStationOutput
    {
        public List<ConnectedStationDtls> ConnectedStationDtls { get; set; }
        public List<ConnectedStationError> Errors { get; set; }

    }
    public class ConnectedStationDtls
    {
        public string StationCode { get; set; }
        public string StationType { get; set; }
        public string StationName { get; set; }

    }
    public class ConnectedStationError
    {
        public string ErrorText { get; set; }
    }

    
}
