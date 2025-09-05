namespace WKG.Coach.Core.Domain;

#region Response

public class DbVacancyOutput
{
    public DbVacancyPerTrip Onward { get; set; }
    public DbVacancyPerTrip Return { get; set; }
    public DbBookingSchemaResponse BkngSchma { get; set; } = new DbBookingSchemaResponse();
    public List<DbVacancyErrorText> Errors { get; set; } = new List<DbVacancyErrorText>();
}

public class DbVacancyErrorText
{
    public string ErrorText { get; set; }
}

public class DbVacancyPerTrip
{
    public bool Vacant { get; set; }
    public string TtlPrice { get; set; } = string.Empty;
    public List<DbVacancyPerTripAncillaries> Extras { get; set; } = new List<DbVacancyPerTripAncillaries>();
}

public class DbVacancyPerTripAncillaries
{
    public string Cd { get; set; } = string.Empty;
    public string Nam { get; set; } = string.Empty;
    public string Desc { get; set; } = string.Empty;
    public bool MndtryFrAdmsn { get; set; }
    public bool IncldInPrice { get; set; }
    public string SgmntRltn { get; set; }
    public int PaxRltn { get; set; }
    public bool Rfundbl { get; set; }
    public string Price { get; set; } = string.Empty;
    public List<DbVacancyAncillariesRules> Rules { get; set; }
}

public class DbVacancyAncillariesRules
{
    public string RuleId { get; set; } = string.Empty;
    public string RuleDesc { get; set; } = string.Empty;
}

public class DbVacancySchema
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string MinAge { get; set; } = string.Empty;
    public string MaxAge { get; set; } = string.Empty;
}

public class DbBookingSchemaT
{
    public string Key { get; set; } = string.Empty;
    public string KeyName { get; set; } = string.Empty;
    public List<DbVacancySchema> Values { get; set; }
}
public class DbBookingSchemaResponse
{
    public List<DbBookingSchemaT> BkngDtls { get; set; } = new List<DbBookingSchemaT>();
    public List<DbBookingSchemaT> PsngrDtls { get; set; } = new List<DbBookingSchemaT>();
}

#endregion

#region Apiresponse

public class DbVacancyApiOutput
{
    public DbVacancyApiOutputData data { get; set; }
    public List<dynamic> included { get; set; }
}

public class DbVacancyApiOutputData : BaseData
{
    public DbVacancyApiOutputDataAttributes attributes { get; set; }
    public DbVacancyApiOutputDataRelationship relationships { get; set; }
}

public class DbVacancyApiOutputDataAttributes
{
    public bool vacant { get; set; }
    public double total_price { get; set; }
    public double original_price { get; set; }
}

public class DbVacancyApiOutputDataRelationship
{
    public BaseDataList applied_cards { get; set; }
    public BaseDataList fees { get; set; }
    public BaseDataList ancillary_options { get; set; }
}

public class DbBookingSchema
{
    public DbBookingSchemaData data { get; set; }
}

public class DbBookingSchemaData : BaseData
{
    public DbBookingSchemaDataAttribute attributes { get; set; }
}

public class DbBookingSchemaDataAttribute
{
    public List<string> mandatory { get; set; }
    public List<string> optional { get; set; }
}

#endregion
