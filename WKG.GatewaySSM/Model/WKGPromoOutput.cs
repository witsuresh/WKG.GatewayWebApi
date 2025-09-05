using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class WKGPromoOutput
    {
        public List<PromoDiscountDtls> DiscountDtls { get; set; }
        public List<PromoError> Errors { get; set; }
    }

    public class PromoError
    {
        public string ErrorText { get; set; }
    }

    public class PromoDiscountDtls
    {
        public string Message { get; set; }
        public string Status { get; set; }
        public string ProductIndex { get; set; }
        public string ProductCd { get; set; }
        public string DiscountCd { get; set; }
        public string DiscountDesc { get; set; }
        public string DiscountValue { get; set; }
        public string DiscountType { get; set; }
        public string TotalDiscount { get; set; }
        public string BasketId { get; set; }

    }
    public class rps_discnt_rule_mast
    {
        public string discnt_cd { get; set; }
        public string discnt_desc { get; set; }
        public string? discnt_frm_dt { get; set; }
        public string? discnt_to_dt { get; set; }
        public string discnt_outlt_cds { get; set; }
        public string act_inact_ind { get; set; }
        public string min_bskt_val { get; set; }
        public string discnt_val { get; set; }
        public string mod_dttm { get; set; }
        public string mod_by_usr_cd { get; set; }
        public string discnt_typ { get; set; }
        public string mngr_discnt { get; set; }
        public string apply_prtl { get; set; }
        public string prtl_prod_min { get; set; }
        public string discnt_rule_typ { get; set; }
        public string discnt_rule_cds { get; set; }
        public string min_cmmsn_val { get; set; }
        public string cust_cds { get; set; }
        public string max_dis_prod_val { get; set; }
    }

    public class rps_discnt_anc_dtls
    {
        public string discnt_cd { get; set; }
        public string anc_id { get; set; }
        public string discnt_ind { get; set; }
        public string anc_discnt_val { get; set; }
        public string mod_dttm { get; set; }
        public string mod_by_usr_cd { get; set; }
        public string adult_pax { get; set; }
        public string child_pax { get; set; }
    }

    public class TempTable
    {
        public int? prod_indx { get; set; }
        public double? prod_cd { get; set; }
        public int? itm_qty { get; set; }
        public double? itm_price { get; set; }
        public string? diffrt_cd { get; set; }

        public double itm_adult_price { get; set; }

        public double itm_child_price { get; set; }

        public int adult_qty { get; set; }
        public int? child_qty { get; set; }
        public double supp_cd { get; set; }
        public string ctgry_cd { get; set; }
        public double? comm_rate { get; set; }
        public double sale_Amount { get; set; }
        public string discnt_cd_applcbl { get; set; }

        public string discnt_cd { get; set; }
        public string discnt_rule_typ { get; set; }
        public char dis_item { get; set; }
        public int? discnt_anc_cnt { get; set; }
        public char discnt_typ { get; set; }
    }
    public class PromoDiffDtlsTemp
    {
        public string ProductIndex { get; set; }
        public string ProductCd { get; set; }
        public string ItemQty { get; set; }
        public string ItemPrice { get; set; }
        public string DiffrtCd { get; set; }
        public string SuppMapId { get; set; }
        public string BasketId { get; set; }
        public string AncId { get; set; }
    }
}
