namespace WKG.Coach.Core.Domain;

public class CoachAvalReq
{
    public string DprtLocCd { get; set; }
    public string ArvlLocCd { get; set; }
    public string DprtDttm { get; set; }
    public string? DprtArvlIndctrNX { get; set; }
    public string? DirectionNX { get; set; }
    public string? JrnyTypNX { get; set; }
    public string? OutbndJrnyIdNX { get; set; }
    public string? PsngrLocTypNX { get; set; }
    public List<PsngrSmry> PsngrSmryNX { get; set; }
    public string? SSMId { get; set; }
    public string? Empcd { get; set; }
    public string? Custcd { get; set; }
    public string? Outlet { get; set; }
    public string? Poscd { get; set; }
}

public class PsngrSmry
{
    public string DiffCd { get; set; }
    public string DiffQty { get; set; }
}

