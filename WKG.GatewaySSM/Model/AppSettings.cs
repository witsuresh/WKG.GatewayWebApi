using WKL.Data;

namespace WKG.GatewaySSM.Model
{
    public class AppSettings
    {
        public List<string> CorsIPs { get; set; }
        public DBConfiguration DBConfiguration { get; set; }
        public string SqliteConnection { get; set; }
        public WklConfig WklConfig { get; set; }
        public string FtpPathLocal { get; set; }
        public string FtpUsrLocal { get; set; }
        public string FtpPswrdLocal { get; set; }
        public string DbAllLog { get; set; }
        public string LogDbName { get; set; }
    }

    public class WklConfig
    {
        public bool ValidateUberBlockType { get; set; }
    }

}
