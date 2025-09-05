namespace WKG.Coach.Core.Domain;

public class DbBookingDetails
{
    public DbBookingDetailsData data { get; set; }
    public List<dynamic> included { get; set; }
}

public class DbBookingDetailsData : BaseData
{
    public DbBookingDetailsDataAttributes attributes { get; set; }
}

public class DbBookingDetailsDataAttributes
{
    public string departure_time { get; set; }
    public string arrival_time { get; set; }
    public double duration { get; set; }
    public string title { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    public string city { get; set; }
    public string zip_code { get; set; }
    public string street_and_number { get; set; }
    public bool execute_payment { get; set; }
    public string payment_method { get; set; }
    public string payment_token { get; set; }
    public string payer_id { get; set; }
    public string tax_id { get; set; }
    public string vat_number { get; set; }
    public string business_name { get; set; }
    public string total_price { get; set; }
    public string original_price { get; set; }
    public string marketing_carrier_booking_number { get; set; }
    public string pax { get; set; }
    public string flight_number { get; set; }
    public string distribusion_booking_number { get; set; }
    public string retailer_booking_number { get; set; }
    public string terms_accepted { get; set; }
    public string send_customer_email { get; set; }
    public string send_marketing_emails { get; set; }
    public string retailer_partner_number { get; set; }
    public string connection_reference { get; set; }
    public string serial_code { get; set; }
    public string status { get; set; }
    public string agent_id { get; set; }
    public string created_at { get; set; }
}

public class DbBookingDetailsInp
{
    public string Poscd { get; set; }
    public string SSMId { get; set; }
    public string OthSrvReqNo { get; set; }
    public string OthSrvSrlNo { get; set; }
}

public class DbBookingDetailsOutput
{
    public bool Status { get; set; }
    public string Error { get; set; }
}