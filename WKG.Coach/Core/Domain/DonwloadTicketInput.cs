namespace WKG.Coach.Core.Domain;

public class DonwloadTicketInput
{
    public string Poscd { get; set; }
    public string SSMId { get; set; }
    public string bookingId { get; set; }
    public string filePath { get; set; }
    public string[] Directories { get; set; }
    public string OthSrvReqNo { get; set; }
    public string OthSrlNo { get; set; }
}
