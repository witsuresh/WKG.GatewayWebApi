using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Coach.Core.Domain
{
    public class DbConnectedStationInput
    {
        public string Poscd { get; set; }
        public string SSMId { get; set; }
        public string StnCd { get; set; }
    }
}
