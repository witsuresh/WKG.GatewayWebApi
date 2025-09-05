using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.General.Core.Domain;

namespace WKG.Transfer.Core.Domain
{
    public class TransferOutput<T>
    {
        public List<ApiLogItem> Log { get; set; }

        public bool Status { get; set; }
        public T Result { get; set; }
    }
}