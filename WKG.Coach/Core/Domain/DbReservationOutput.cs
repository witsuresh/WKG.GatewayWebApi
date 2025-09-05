namespace WKG.Coach.Core.Domain;

public class DbReservationOutput
{
    public DbTripReservation Onward { get; set; }
    public DbTripReservation Return { get; set; }
    public List<DbReservationError> Errors { get; set; } = new List<DbReservationError>();
}

public class DbTripReservation
{
    public string RsrvId { get; set; } = string.Empty;
    public string TotalPrice { get; set; } = string.Empty;
    public bool RsrvSts { get; set; }
    public string RsrvError { get; set; } = string.Empty;
}

public class DbReservationError
{
    public string ErrorText { get; set; }
}


#region Api Output

public class DbReservationApiOutput
{
    public DbReservationApiOutputData data { get; set; }
}

public class DbReservationApiOutputData : BaseData
{
    public DbReservationApiOutputAttribute attributes { get; set; }
    public DbReservationApiOutputDataBooking relationships { get; set; }
}

public class DbReservationApiOutputAttribute
{
    public decimal total_price { get; set; }
    public decimal original_price { get; set; }
    public string state { get; set; }
    public string marketing_carrier_booking_number { get; set; }
    public string distribusion_booking_number { get; set; }
    public string bookingDtls { get; set; }
    public Dictionary<string,string> passengers { get; set; } = new Dictionary<string, string>();
    public Dictionary<string,string> segments { get; set; } = new Dictionary<string, string>();
}

public class DbReservationApiOutputDataBooking
{
    public BaseDataObj booking { get; set; }
}

public class DbReservationApiOutputAttributePassengers
{
    public string passengerId { get; set; }
    public string serial_code { get; set; }
}

#endregion
