namespace WKG.Coach.Core.Domain;



#region NX API Response 

public class NXCancelAndRefundOutput
{
    public cancelAndRefundTravelResponse cancelAndRefundTravelResponse { get; set; }
}

public class cancelAndRefundTravelResponse
{
    public string cancellationReference { get; set; }
}

public class NXCancelOutput
{
    public cancelTravelResponse cancelTravelResponse { get; set; }
}

public class cancelTravelResponse
{
    public string cancellationReference { get; set; }
}


public class NXCancelError
{
    public CancelErrorObj error { get; set; }
}

public class CancelErrorObj
{
    public string code { get; set; }
    public string message { get; set; }
}

#endregion
