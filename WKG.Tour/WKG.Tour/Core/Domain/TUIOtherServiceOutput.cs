using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Tour.Core.Domain
{
    public class TUIOtherServiceOutput
    {
        public List<Result> Result { get; set; }
        public List<Errors> Errors { get; set; }
    }

    public class Errors
    {
        public string ErrorText { get; set; }
    }


    public class Result
    {
        public string Pickupid { get; set; }  
        public string type { get; set; }  
        public string name { get; set; }  
        public string latitude { get; set; }  
        public string longitude { get; set; }  
    }
}