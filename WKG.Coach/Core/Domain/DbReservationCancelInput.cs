namespace WKG.Coach.Core.Domain;

public class DbReservationCancelInput
{
    public string OnwardRsrvId { get; set; }
    public string? ReturnRsrvId { get; set; }
    public string Poscd { get; set; }
    public string SSMId { get; set; }
    public string Reason { get; set; }
}
