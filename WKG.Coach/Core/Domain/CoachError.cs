namespace WKG.Coach.Core.Domain;
public class CoachError
{
    public CoachErrorObj error { get; set; }
}

public class CoachErrorObj
{
    public string code { get; set; }
    public string message { get; set; }
} 
