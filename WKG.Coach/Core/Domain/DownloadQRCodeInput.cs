namespace WKG.Coach.Core.Domain;

public class DownloadQRCodeInput
{
    public string Poscd { get; set; }
    public string SSMId { get; set; }
    public string bookingId { get; set; }
    public string OthSrvReqNo { get; set; }
    public string OthSrlNo { get; set; }
}
