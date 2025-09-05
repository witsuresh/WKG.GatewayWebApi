using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WKG.Tour.Core.Domain
{
    public class ExtraParticipantInfoOutput
    {
        public EPIResult Result { get; set; }
    }

    public class EPIResult
    {
        public string ProductId { get; set; }
        public string BasketId { get; set; }
        public List<GuestInfo> GuestInfo { get; set; }
        public List<ExtraInfo> ExtraInfo { get; set; }
        public List<PrtcpntInfo> PrtcpntInfo { get; set; }
    }
    public class GuestInfo
    {
        public string ExtraId { get; set; }
        public string ExtraTitle { get; set; }
        public string DataType { get; set; }
        public string Format { get; set; }
        public string Placeholder {get; set;}
        public string Pattern {get; set;}
        public List<SelectBox> Select {get; set;}
    }
    public class ExtraInfo
    {
        public string ExtraId { get; set; }
        public string ExtraTitle { get; set; }
        public string DataType { get; set; }
        public string Format { get; set; }
        public string Placeholder {get; set; }
        public string Pattern {get; set; }
        public List<SelectBox> Select {get; set; }
    }

    public class PrtcpntInfo
    {
        public string BasketItemId { get; set;}
        public List<PrtcpntItemInfo> PrtcpntItemInfo { get; set; }
    }
    public class PrtcpntItemInfo
    {
        public string PrtcpntId { get; set; }
        public string PrtcpntTitle { get; set; }
        public string DataType { get; set; }
        public string Format { get; set; }
        public string Placeholder { get; set; }
        public string Pattern { get; set; }
        public List<SelectBox> Select { get; set; }
    }

    public class BasketDetails
    {
        public string BasketId { get; set;}
        public string BasketItemId { get; set;}
    }

    public class ExtraParticipantInfo
    {
        public ExtraParticipantInfoOutput ExtraParticipantInfoOutput { get; set; }
        public List<BsktInfo> BsktInfo { get; set; }
    }
    public class BsktInfo
    {
        public string BasketId { get; set;}
        public string BasketItemId { get; set;}
        public string Response { get; set;}

    }
    public class ExtraFieldExcldLst
    {
        public string excld_id { get; set;}
        public string excld_dflt_cd { get; set;}

    }
    public class SelectBox
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
