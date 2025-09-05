namespace WKG.Coach.Core.Domain;

#region Input

public class DbReservationInput
{
    public string DepStncd { get; set; }
    public string DepDttm { get; set; }
    public string ArrStncd { get; set; }
    public string ArrDttm { get; set; }
    public string? RtnDepDttm { get; set; }
    public string? RtnArrDttm { get; set; }
    public string LangCd { get; set; }
    public string CrncyCd { get; set; }
    public string CarrierId { get; set; }
    public string CarrierTyp { get; set; }
    public string FareCd { get; set; }
    public string FareNam { get; set; }
    public string SSMId { get; set; }
    public string Poscd { get; set; }
    public bool? OnwardAmendable { get; set; }
    public bool? ReturnAmendable { get; set; }
    public int? OnwardTicketsLeft { get; set; }
    public int? ReturnTicketsLeft { get; set; }
    public List<DbReservationPassengerObj> Psngers { get; set; }
    public List<DbReservationPassengerFields> BkngDtls { get; set; }
    public List<DbReservationPassengerExtra>? OnwardExtras { get; set; }
    public List<DbReservationPassengerExtra>? ReturnExtras { get; set; }
    public List<Segment> OnwardSgmnts { get; set; }
    public List<Segment>? ReturnSgmnts { get; set; }
    public List<FareFeatures>? OnwardFrClsFtrs { get; set; }
    public List<FareFeatures>? ReturnFrClsFtrs { get; set; }
}

public class DbReservationPassengerExtra
{
    public string FldId { get; set; }
    public string FldTxt { get; set; }
    public int FldQnty { get; set; }
    public string FldPrcPerQnty { get; set; }
}

public class DbReservationPassengerObj
{
    public int PsngrSrl { get; set; }
    public List<DbReservationPassengerFields> Flds { get; set; } = new List<DbReservationPassengerFields>();
}

public class DbReservationPassengerFields
{
    public string FldId { get; set; }
    public string FldTxt { get; set; }
    public string FldVal { get; set; }
}

#endregion

#region Api Input

public class DbReservationApiInput
{
    public string marketing_carrier { get; set; }
    public string departure_station { get; set; }
    public string arrival_station { get; set; }
    public string departure_time { get; set; }
    public string arrival_time { get; set; }
    public string currency { get; set; }
    public string locale { get; set; }
    public string fare_class { get; set; }
    public List<DbReservationApiInputPassenger> passengers { get; set; } = new List<DbReservationApiInputPassenger>();
}

public class DbReservationApiInputPassenger
{
    public string type { get; set; }
    public List<DbReservationApiInputPassengerAncillary> ancillaries = new List<DbReservationApiInputPassengerAncillary>();
}

public class DbReservationApiInputPassengerAncillary
{
    public string code { get; set; }
    public int quantity { get; set; }
    public int price { get; set; }
}

#endregion