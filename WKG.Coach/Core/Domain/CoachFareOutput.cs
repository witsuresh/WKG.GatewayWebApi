using WKG.Coach.Core.Domain;


#region Response
public class CoachFareOutput
{
    public FareDtls FareDtls { get; set; }
    public Dictionary<string, List<ExtraGroupItem>> Extras { get; set; }
    public List<CoachFareErrTxt> Errors { get; set; } = new List<CoachFareErrTxt>();
}

public class CoachFareErrTxt
{
    public string ErrorText { get; set; }
}
public class FareDtls
{
    public string FareId { get; set; }
    public List<Fare> Fares { get; set; } = new List<Fare>();
}

public class Fare
{
    public int Srl { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string ShortDesc { get; set; }
    public string Desc { get; set; }
    public string GrossPrice { get; set; }
    public string Discount { get; set; }
    public string NetPrice { get; set; }
}

public class ExtraGroupItem
{
    public string GroupName { get; set; }
    public string SelType { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Desc { get; set; }
    public string ReturnTyp { get; set; }
    public string Price { get; set; }
    public int? MaxQty { get; set; }
}


#endregion

#region ApiResponse

public class NXFareAPIResponse
{
    public string FareOfferID { get; set; }
    public List<FareDetail> Fare { get; set; }
}

public class FareDetail
{
    public string FareCode { get; set; }
    public string GrossPrice { get; set; }
    public string Discount { get; set; }
    public string NetPrice { get; set; }
}

#endregion

#region class for deserialize from table
public class FareMeta
{
    public string code { get; set; }
    public string name { get; set; }
    public string shortDescription { get; set; }
    public string text { get; set; }
}

public class ExtrasMeta
{
    public string grpName { get; set; }
    public bool type { get; set; }
    public string code { get; set; }
    public string name { get; set; }
    public string desc { get; set; }
    public string price { get; set; }
    public List<PassengerPricing> PassengerPricing { get; set; }

}

public class ExtrasDescription
{
    public string ProductId { get; set; }
    public string PricingStrategy { get; set; }
    public string ProductDescription { get; set; }
    public string ProductDetails { get; set; }
    public string ProductCategoryDescription { get; set; }
    public string Price { get; set; }
    public string ProductRoleId { get; set; }
    public string ProductClass { get; set; }
    public string sku { get; set; }
    public List<PassengerPricing> PassengerPricing { get; set; }
}

public class PassengerPricing
{
    public bool Available { get; set; }
    public string PaxTypeCode { get; set; }
    public string Price { get; set; }
}

public class FareErrorObj
{
    public string Code { get; set; }
    public string Message { get; set; }
}

#endregion