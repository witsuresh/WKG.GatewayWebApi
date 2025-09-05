using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Tour.Core.Domain;

namespace WKG.GatewaySSM.Model
{
    public class TourCategoryDetails
    {
        public List<TourCategoryProduct> Products { get; set; } = new List<TourCategoryProduct>();
        public List<TourCategory> Categories { get; set; } = new List<TourCategory>();
        public Dictionary<string,OtherLangProduct> OtherLangProducts = new Dictionary<string,OtherLangProduct>();
        public List<TourCategoryError> Errors { get; set; } = new List<TourCategoryError>();
    }
    public class TourCategoryProduct
    {
        public string Id { get; set; } // Uuid
        public string SId { get; set; } //SuppMapId
        public string N { get; set; } //Title
        public string D { get; set; } //Description
        public string I { get; set; } //CoverImage
        public string P { get; set; } //RetailPrice
        public string F { get; set; } //ProductFeatured
        public string ES { get; set; } //ExceptionSort
        public string OS { get; set; } //OverrideSort
        public string CIds { get; set; } //CategoryIds
    }
    public class TourCategory
    {
        public string CId { get; set; } // CategoryId
        public string N { get; set; } // CategoryName
    }
    public class TourCategoryError
    {
        public string ErrorText { get; set; }
    }

    public class ProductDetailResponse
    {
        public RetailPrice retail_price { get; set; }
        public string description { get; set; }
    }
    public class RetailPrice
    {
        public string currency { get; set; }
        public string formatted_iso_value { get; set; }
        public string formatted_value { get; set; }
        public decimal value { get; set; }
    }
    public class OtherLangProduct
    {
        public string N { get; set; } //Title
        public string D { get; set; } //Description
    }

    public class TourCategoryProductModel
    {
            public string id { get; set; }
            public string SuppMapId { get; set; }
            public string prod_nam { get; set; }
            public string prod_dtls { get; set; }
            public string img_nam { get; set; }
            public string prod_featrd { get; set; }
            public string excptn_sort { get; set; }
            public string ovrd_sort { get; set; }
            public string wkg_markup { get; set; }
            public string wkg_markup_typ { get; set; }
            public string ctgry_ids { get; set; }
            public string price { get; set; }
            public string description { get; set; }
    }
}
