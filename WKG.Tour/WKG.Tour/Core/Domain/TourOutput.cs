using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;

namespace WKG.Tour.Core.Domain
{
    public class TourOutput<T>
    {
        public List<ApiLogItem> Log { get; set; }

        public bool Status { get; set; }
        public T Result { get; set; }
        public string ApiRequest {  get; set; }
        public string OriginalApiResponse {  get; set; }
    }
}
