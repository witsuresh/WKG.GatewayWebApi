namespace WKG.Coach.Core.Domain;

public class FareReq
{
    public string? JrnyTypNX { get; set; }
    public string? OutbndJrnyIdNX { get; set; }
    public string? InboundJrnyIdNX { get; set; }
    public string? PsngrLocTypNX { get; set; }
    public List<PsngrSmryNX> PsngrSmryNX { get; set; }
    public string? SSMId { get; set; }
    public string? Empcd { get; set; }
    public string? Custcd { get; set; }
    public string? Outlet { get; set; }
    public string? Poscd { get; set; }
}

public class PsngrSmryNX
{
    public string DiffCd { get; set; }
    public string DiffQty { get; set; }
}

