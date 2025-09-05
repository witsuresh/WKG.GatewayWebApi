using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Coach.Core.Domain
{
    public class DbConnectedStnApi
    {
        public List<ConnectedStationData> Data { get; set; } = new List<ConnectedStationData>();
        public JsonApiInfo Jsonapi { get; set; }
        public Links Links { get; set; }
        public List<IncludedStation> Included { get; set; }
    }
    public class ConnectedStationData
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public Relationships Relationships { get; set; }
    }

    public class Relationships
    {
        public StationReference Departure_Station { get; set; }
        public StationReference Arrival_Station { get; set; }
    }

    public class StationReference
    {
        public StationData Data { get; set; }
    }

    public class StationData
    {
        public string Id { get; set; }
        public string Type { get; set; }
    }

    public class JsonApiInfo
    {
        public string Version { get; set; }
    }

    public class Links
    {
        public string Next { get; set; }
    }

    public class IncludedStation
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public StationAttributes Attributes { get; set; }
    }

    public class StationAttributes
    {
        public string Code { get; set; }
    }

}
