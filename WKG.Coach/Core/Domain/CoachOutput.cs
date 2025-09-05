using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;

namespace WKG.Coach.Core.Domain
{
    public class CoachOutput<T>
    {
        public List<ApiLogItem> Log { get; set; }

        public bool Status { get; set; }
        public string Error { get; set; }
        public string ApiRequest { get; set; }
        public string ApiResponse { get; set; }
        public T Result { get; set; }
    }
}
