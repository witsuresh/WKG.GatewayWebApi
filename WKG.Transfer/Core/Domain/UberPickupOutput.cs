using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Transfer.Core.Domain
{
    public class UberPickupOutput
    {
        public UberPickupResult Result { get; set; }
        public List<UberPickupError> Errors { get; set; }
    }

    public class UberPickupError
    {
        public string ErrorText { get; set; }
    }
    public class UberPickupResult
    {
        public string MastId { get; set; }
        public List<Subzone> Subzone { get; set; }
        public List<AccessPnt> AccessPnt { get; set; }
    }

    public class Subzone
    {
        public string SubZoneName { get; set; }
        public string SubZoneId { get; set; }
        public List<AccessPnt> AccessPnt { get; set; }
    }
    public class AccessPnt
    {
        public string ApntId { get;set; }
        public string ApntLabel { get;set; }
        public string ApntLatitude { get;set; }
        public string ApntLongitude { get;set; }
        public string ApntNote { get;set; }
    }
}
