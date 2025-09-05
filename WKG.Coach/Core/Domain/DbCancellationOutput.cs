namespace WKG.Coach.Core.Domain;

public class DbCancellationOutput
{

}

public class DbCancellationConditionOutput
{
    public string BookingId { get; set; }
    public bool Cancelable { get; set; }
    public string CancellationCharge { get; set; }
    public string MonetaryRefund { get; set; }
    public string Error { get; set; }
}

#region CancelationApi

public class DbCancellationApiOutput
{
    public DbCancellationApiOutputData data { get; set; }
}

public class DbCancellationApiOutputData : BaseData
{
    public DbCancellationApiOutputDataAttributes attributes { get; set; }
}

public class DbCancellationApiOutputDataAttributes
{
    public string state { get; set; }
    public string reason { get; set; }
    public double? total_price { get; set; }
    public double? fee { get; set; }
    public double? total_refund { get; set; }
    public double? monetary_refund { get; set; }
    public double? voucher_refund { get; set; }
    public string created_at { get; set; }
    public string confirmation_expected_at { get; set; }
}

#endregion

#region CancelationConditionApi

public class DbCancellationConditionApiOutput
{
    public DbCancellationConditionApiOutputData data { get; set; }
}

public class DbCancellationConditionApiOutputData : BaseData
{
    public DbCancellationConditionApiOutputDataAttributes attributes { get; set; }
}

public class DbCancellationConditionApiOutputDataAttributes
{
    public bool allowed { get; set; }
    public double? fee { get; set; }
    public double? monetary_refund { get; set; }
    public double? voucher_refund { get; set; }
    public string? reason { get; set; }
    public string? cutoff { get; set; }
}

#endregion