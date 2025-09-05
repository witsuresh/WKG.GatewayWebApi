namespace WKG.Coach.Core.Domain;

public class DbError
{
    public List<DbErrorObj> errors { get; set; }
}

public class DbErrorObj
{
    public string code { get; set; }
    public string title { get; set; }
}
