namespace WKG.Coach.Core.Domain;

public class DbReservationCancelOuput
{
    public DbReservationCancelObj Onward { get; set; }
    public DbReservationCancelObj? Return { get; set; }
    public List<DbReservationError> Errors { get; set; } = new List<DbReservationError>();
}

public class DbReservationCancelObj
{
    public bool CancellationStatus { get; set; }
    public string CancellationError { get; set; }
}
