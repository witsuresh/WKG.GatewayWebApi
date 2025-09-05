namespace WKG.Coach.Core.Domain;

public class DbCancellationConditionInput
{
    public string Poscd { get; set; }
    public string SSMId { get; set; }
    public List<string> BookingIds { get; set; }
    public Dictionary<string,(string,decimal)> WkgRefs { get; set; }
}
