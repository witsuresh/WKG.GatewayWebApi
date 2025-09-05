using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class DynamicConfig
    {
        public string session_timeout { get; set; } = string.Empty;
        public string auto_close_timout { get; set; } = string.Empty;
        public string online_timeout { get; set; } = string.Empty;
        public string online_check_interval { get; set; } = string.Empty;
        public string payment_wait_minutes { get; set; } = string.Empty;
        public string payment_device_location { get; set; } = string.Empty;
        public string GmapKey { get; set; } = string.Empty;
        public string GmapStyleId { get; set; } = string.Empty;
        public string Theme { get; set; } = string.Empty;
        public string GmapCountryCode { get; set; } = string.Empty;
        public string ApisEnabled { get; set; } = string.Empty;
        public string ftp_url { get; set; } = string.Empty;
        public string ftp_uid { get; set; } = string.Empty;
        public string ftp_pwd { get; set; } = string.Empty;
        public string LanguageEnabled { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string CityCount { get; set; } = string.Empty;
        public string LocUpdDttm { get; set; } = string.Empty;
        public string BarcdRtry { get; set; } = string.Empty;        
        public List<ErrorConfig> Errors { get; set; } = new List<ErrorConfig>();
    }
    public class ErrorConfig
    {
        public string ErrorText { get; set; }
    }
}
