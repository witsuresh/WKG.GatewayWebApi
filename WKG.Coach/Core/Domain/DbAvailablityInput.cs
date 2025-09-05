namespace WKG.Coach.Core.Domain;

public class DbAvailablityInput
{
    public string DepStncd { get; set; }
    public string DepType { get; set; }
    public string DepDttm { get; set; }
    public string ArrStncd { get; set; }
    public string ArrType { get; set; }
    public string? RtnDttm { get; set; }
    public string Pax { get; set; }
    public string LangCd { get; set; }
    public string CrncyCd { get; set; }
    public string WlkngTmMin { get; set; }
    public string SSMId { get; set; }
    public string Poscd { get; set; }
    public string? DepStnMultiCd { get; set; }
    public string? ArrStnMultiCd { get; set; }



}
