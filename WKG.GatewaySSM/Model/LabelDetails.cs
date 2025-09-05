using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class LabelDetails
    {
        public List<Label> Label { get; set; }
    }

    public class Label
    {
        public string Lang { get; set; }
        public List<string> Lbl { get; set; }
        public List<string> Msg { get; set; }
        public List<string> Info { get; set; }
    }
    public class Lbl
    {
    }
    public class Msg
    {
        public List<string> val { get; set; }
    }
    public class Info
    {
        public string val { get; set; }
        public string res { get; set; }
    }
}
