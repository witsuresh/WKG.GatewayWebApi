using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.TourPass.Core.Domain
{
    public class LondonPassBkgRes
    {
        public orderDetails orderDetails { get; set; }
        public passDetails passDetails { get; set; }
        public bool successStatus { get; set; }
    }
    public class orderDetails
    {
        public string orderNumber { get; set; }
        public string externalOrderNumber { get; set; }
        public string status { get; set; }
        public string travelDate { get; set; }
        public double? purchaseDate { get; set; }
        public string deliveryMethod { get; set; }
        public List<LPItems> Items { get; set; }
        public string locale { get; set; }
        public string currency { get; set; }
    }

    public class LPItems
    {
        public string itemCode { get; set; }
        public LPskuOptions skuOptions { get; set; }
    }
    public class LPskuOptions
    {
        public int? adult { get; set; }
        public string adultPrice { get; set; }
        public int? child { get; set; }
        public string childPrice { get; set; }
    }

    public class passDetails
    {
        public string orderNumber { get;set; }
        public List<passList> passList { get; set; }
        public string getPassUrl { get; set; }
        public string printPassesUrl { get; set; }
        public string passWebpageUrl { get; set; }
        public string mobilePassesUrl { get; set; }
    }
    public class passList
    {
        public string skuCode { get;set; }
        public double? expDate { get;set; }
        public double? createdDate { get;set; }
        public string confirmationCode { get;set; }
        public string purseValue { get;set; }
    }
}
