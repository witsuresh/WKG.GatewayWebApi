using System.Text.Json.Serialization;

namespace WKG.Coach.Core.Domain;

public class DownloadQRCodeOutput
{
    public List<TicketData> data { get; set; }
    public JsonApi jsonapi { get; set; }
}

public class TicketData
{
    public string id { get; set; }
    public string type { get; set; }
    public TicketAttributes attributes { get; set; }
}

public class TicketAttributes
{
    public int? connection_index { get; set; }
    public int? segment_index { get; set; }
    public string passenger_name { get; set; }
    public string qr_code_png { get; set; }
}

public class JsonApi
{
    public string version { get; set; }
}