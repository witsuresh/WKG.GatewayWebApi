namespace WKG.General.Core.Domain;

public class DbRefundInput
{
    public string Poscd { get; set; }
    public string SSMId { get; set; }
    public List<DbRefundInputOthSrv> WkgRefs { get; set; }
}

public class DbRefundOutput
{
    public List<DbRefundOpt> Rfnds { get; set; }
    public string Error { get; set; }
}

public class DbRefundOpt
{
    public string OthSrvRqstNo { get; set; }
    public string OthSrlNo { get; set; }
    public string CnclChrgs { get; set; }
    public string MontryRfnds { get; set; }
}

public class DbRefundInputOthSrv
{
    public string OthSrvRqstNo { get; set; }
    public string OthSrlNo { get; set; }
}