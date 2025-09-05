namespace WKG.Coach.Core.Domain;

#region Response

public class DbAvailablityOutput
{
    public List<Trip> OnwardCoach { get; set; } = new List<Trip>();
    public List<Trip> ReturnCoach { get; set; } = new List<Trip>();
    public List<Trip> OnwardTrain { get; set; } = new List<Trip>();
    public List<Trip> ReturnTrain { get; set; } = new List<Trip>();
    public List<DbAvailablityErrorText> Errors { get; set; } = new List<DbAvailablityErrorText>();
}

public class DbAvailablityErrorText
{
    public string ErrorText { get; set; }
}

public class Trip
{
    public int Srl { get; set; }
    public string DprtDttm { get; set; } // departure date time
    public string ArvlDttm { get; set; } // arrival date time
    public TripDuration Durtn { get; set; } // trip duration
    public string DprtCtyArea { get; set; } // departure area name or city name
    public string DprtLoc { get; set; } // departure station name
    public string ArvlCtyArea { get; set; } // arrival area name or city name
    public string ArvlLoc { get; set; } // arrival station name
    public string CarrierId { get; set; } // carrier id
    public List<Segment> Sgmnts { get; set; } // list of segments
    public bool Amndbl { get; set; } // amendable
    public bool RcmndTrp { get; set; } // recommended trip
    public int ArvsFrst { get; set; } // arrives first sort
    public int DprtsFrst { get; set; } // departs first sort
    public int Chpst { get; set; } // cheapest fare class code
    public int? TcktsLft { get; set; } // total tickets left
    public string TtlPrc { get; set; } // total price
    public List<FareFeatures> Ftrs { get; set; } = new List<FareFeatures>(); // fare class features (all fare class included)
    public List<FareClass> FrClses { get; set; } = new List<FareClass>(); // fare classes
    public string DfltPaxCd { get; set; } // default differential code
    public string DprtStnCd { get; set; } // departure station code
    public string ArvlStnCd { get; set; } // arrival station code
}

public class TripDuration
{
    public string Hrs { get; set; }
    public string Mnts { get; set; }
}

public class Segment
{
    public int SgmntSrl { get; set; }
    public string CarrierId { get; set; }
    public string CarrierTyp { get; set; }
    public string DprtDttm { get; set; }
    public string ArvlDttm { get; set; }
    public TripDuration Durtn { get; set; }
    public string DprtLoc { get; set; }
    public string ArvlLoc { get; set; }
    public string DprtStnCd { get; set; }
    public string ArvlStnCd { get; set; }
    public List<FareFeatures> Ftrs { get; set; } = new List<FareFeatures>();
    public TripDuration? WtTm { get; set; }
}

public class FareClass
{
    public string Id { get; set; }
    public string Cd { get; set; }
    public string Nam { get; set; }
    public string Price { get; set; }
    public List<FareFeatures> Ftrs { get; set; } = new List<FareFeatures>();
    public List<FareFeatures> FrClsFtrs { get; set; } = new List<FareFeatures>();
}

public class FareFeatures
{
    public string Id { get; set; }
    public string Cd { get; set; }
    public string Nam { get; set; }
    public string Desc { get; set; }
}

#endregion

#region ApiResponse

public class BaseData
{
    public string id { get; set; }
    public string type { get; set; }
}

public class BaseDataObj
{
    public BaseData data { get; set; }
}

public class BaseDataList
{
    public List<BaseData> data { get; set; }
}

public class DbFindResponse
{
    public List<DbFindResponseData> data { get; set; }
    public List<dynamic> included { get; set; }
}

public class DbFindResponseData : BaseData
{
    public DbFindResponseDataAttributes attributes { get; set; }
    public DbFindResponseDataRelationships relationships { get; set; }
}

public class DbFindResponseDataAttributes
{
    public string arrival_time { get; set; }
    public bool booked_out { get; set; }
    public string cheapest_fare_class_code { get; set; }
    public double cheapest_total_adult_price { get; set; }
    public string departure_time { get; set; }
    public double duration { get; set; }
    public bool electronic_ticket_available { get; set; }
    public string leg_type { get; set; }
    public object offer_bundle { get; set; }
    public object offer_id { get; set; }
    public int? total_seats_left { get; set; }
}

public class DbFindResponseDataRelationships
{
    public BaseDataObj arrival_station { get; set; }
    public BaseDataObj departure_station { get; set; }
    public DbFindResponseDataRelationshipsFares fares { get; set; }
    public BaseDataObj marketing_carrier { get; set; }
    public BaseDataList segments { get; set; }
}

public class DbFindResponseDataRelationshipsFares
{
    public List<DbFindResponseDataRelationshipsFaresData> data { get; set; }
}

public class DbFindResponseDataRelationshipsFaresData : BaseData
{
    public DbFindResponseDataRelationshipsFaresDataFareClass fare_class { get; set; }
    public double original_price { get; set; }
    public double price { get; set; }
}

public class DbFindResponseDataRelationshipsFaresDataFareClass : BaseData
{
    public string code { get; set; }
}

#endregion
