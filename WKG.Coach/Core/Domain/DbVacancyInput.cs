namespace WKG.Coach.Core.Domain;

public class DbVacancyInput
{
    public string DepStncd { get; set; }
    public string DepDttm { get; set; }
    public string ArrStncd { get; set; }
    public string ArrDttm { get; set; }
    public string? RtnDepDttm { get; set; }
    public string? RtnArrDttm { get; set; }
    public string Pax { get; set; }
    public string FareCd { get; set; }
    public string LangCd { get; set; }
    public string CrncyCd { get; set; }
    public string CarrierId { get; set; }
    public string DfltPaxCd { get; set; }
    public string SSMId { get; set; }
    public string Poscd { get; set; }
}

public class DbVacancyApiInput
{
    public string marketing_carrier { get; set; }
    public string departure_station { get; set; }
    public string arrival_station { get; set; }
    public string currency { get; set; }
    public string pax { get; set; }
    public string fare_class { get; set; }
    public string departure_time { get; set; }
    public string arrival_time { get; set; }
    public string pax_type { get; set; }
    public string locale { get; set; }
}