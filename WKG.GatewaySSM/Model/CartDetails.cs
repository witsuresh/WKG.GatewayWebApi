using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class CartDetails
    {
        public class rps_oth_srv_sales_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string Ancillary_id { get; set; }
            public string sell_rate { get; set; }
            public string Emp_Cmmsn { get; set; }
            public string sale_qty { get; set; }
            public string sale_Amount { get; set; }
            public string Gst_lname { get; set; }
            public string Gst_fname { get; set; }
            public string Status { get; set; }
            public string sale_cmmsn { get; set; }
            public string gst_email { get; set; }
            public string gst_title { get; set; }
            public string gst_id { get; set; }
            public string gst_mobile { get; set; }
            public string gst_gndr { get; set; }
            public string gst_day_brth { get; set; }
            public string gst_mnth_brth { get; set; }
            public string gst_cntry { get; set; }
            public string map_id1 { get; set; }
            public string map_id2 { get; set; }
            public string supp_pckup_id { get; set; }
            public string supp_prod_ref { get; set; }
            public string supp_rate_id { get; set; }
            public string Mod_dttm { get; set; }
            public string bkd_date { get; set; }
            public string batch_id { get; set; }
            public string prnt_srl_num { get; set; }
            public string Outlt_cd { get; set; }
            public string Emp_cd { get; set; }
            public string cust_cd { get; set; }
            public string proj_cd { get; set; }
            public string trvl_dt { get; set; }
            public string Crtd_by_usr_cd { get; set; }
            public string gst_year_brth { get; set; }
            public string bhrc_nwsltr { get; set; }
            public string tot_Amount { get; set; }
            public string discnt_cd { get; set; }
            public string src_id { get; set; }
            public string mobile_bkng { get; set; }
            public string bkng_fee { get; set; }
            public string discnt_for_amt { get; set; }
            public string discnt_for_qty { get; set; }
            public string discnt_val { get; set; }
            public string discnt_ind { get; set; }
            public string lc_Amount { get; set; }
            public string lc_Crncy_cd { get; set; }
            public string lc_Conv_factor { get; set; }

        }                                       

        public class rps_room_anc_lnk
        {
            public string sale_ref { get; set; }
            public string ref_num { get; set; }
            public string ref_typ { get; set; }
            public string dttm   { get; set; }
        }

        public class rps_oth_srv_sales_taxi_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string pick_up_dt { get; set; }
            public string pick_up_tm { get; set; }
            public string vhcl_id { get; set; }
            public string cntct_accpt { get; set; }
            public string cntct_arrv { get; set; }
            public string crtd_dttm { get; set; }
            public string mod_dttm { get; set; }
            public string mod_by_usr_cd { get; set; }
            public string sale_price { get; set; }
            public string wait_rtrn { get; set; }
            public string spcl_ins { get; set; }
            public string despatch_ins { get; set; }
            public string job_notes { get; set; }
            public string cntct_ALLO { get; set; }
            public string job_markup { get; set; }
            public string extras { get; set; }
            public string offln_rt { get; set; }
            public string prvdr_id { get; set; }
        }

        public class rps_oth_srv_sales_taxi_uber_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string prod_id { get; set; }
            public string bkng_typ { get; set; }
            public string rsrv_enbld { get; set; }
            public string rsrv_cnfm_thrshld_min { get; set; }
            public string free_cncl_thrshld_min { get; set; }
            public string dist_unit { get; set; }
            public string dist_estmt { get; set; }
            public string durtn_estmt_sec { get; set; }
            public string price_typ { get; set; }
            public string fare_id { get; set; }
            public string fare_expr_tm { get; set; }
            public string pickup_mast_id { get; set; }
            public string pickup_sub_zone_id { get; set; }
            public string pickup_accs_pnt_id { get; set; }
            public string pickup_accs_pnt_nam { get; set; }
            public string pickup_accs_pnt_lat { get; set; }
            public string pickup_accs_pnt_long { get; set; }
            public string pickup_accs_pnt_note { get; set; }
            public string crtd_dttm { get; set; }
            public string rsrv_bkng { get; set; }
            public bool UberPin { get; set; }
        }

        public class rps_oth_srv_sales_taxi_stop_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string stop_no { get; set; }
            public string stop_Addr { get; set; }
            public string stop_lat { get; set; }
            public string stop_long { get; set; }
            public string stop_post { get; set; }
            public string gst_title { get; set; }
            public string Gst_fname { get; set; }
            public string Gst_lname { get; set; }
            public string gst_email { get; set; }
            public string gst_mobile { get; set; }
            public string flight_no { get; set; }
            public string mod_dttm { get; set; }
            public string mod_by_usr_cd { get; set; }
            public string stop_note { get; set; }
        }

        public class rps_api_bkr_email_log
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string tmpl_id { get; set; }
            public string email_id { get; set; }
            public string sndr_email { get; set; }
            public string mail_bcc { get; set; }
            public string mail_cc { get; set; }
            public string crtd_by_usr_cd { get; set; }
            public string ctrd_dttm { get; set; }
            public string email_typ { get; set; }
            public string sale_ref { get; set; }
            public string jrny_typ { get; set; }
        }

        public class rps_pay_dtls 
        {
            public string sale_ref { get; set; }
            public string pay_mod_cd { get; set; }
            public string Amount { get; set; }
            public string emp_cd { get; set; }
            public string outlt_cd { get; set; }
            public string crncy_cd { get; set; }
            public string vchr_num { get; set; }
            public string rmrks { get; set; }
            public string eft_auth_ref { get; set; }
            public string Crdt_crd_num { get; set; }
            public string pdq_trn { get; set; }
            public string pdq_trn_refno { get; set; }
            public string pdq_auth_cd { get; set; }
            public string pdq_mrchnt_no { get; set; }
            public string pdq_trmnl_id { get; set; }
            public string pdq_crdt_cd_typ { get; set; }
            public string pdq_cshbck_amt { get; set; }
            public string pdq_crncy_cd { get; set; }
            public string Crdt_crd_typ_cd { get; set; }
            public string pdq_data_entry { get; set; }
            public string pos_pay_res { get; set; }
            public string PaymentProvider { get; set; }
            public string PriorRef { get; set; }
        }

        public class rps_oth_srv_sales_ltd_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string tot_tckt_price { get; set; }
            public string tot_cncl_chrg { get; set; }
            public string dlvry_chrg { get; set; }
            public string dlvry_id { get; set; }
            public string bskt_id { get; set; }
            public string ltd_evnt_id { get; set; }
            public string ltd_vnue_id { get; set; }
            public string ltd_evnt_dt { get; set; }
            public string ltd_evnt_tm { get; set; }
            public string ltd_Prfrm_id { get; set; }
            public string ltd_dscnt_tckt { get; set; }
            public string ltd_nofee_tckt { get; set; }
        }

        public class rps_oth_srv_sales_ltd_tckt_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public int tckt_srl { get; set; }
            public string bskt_itm_id { get; set; }
            public string seat_area_nam { get; set; }
            public string seat_id { get; set; }
            public string seat_part1 { get; set; }
            public string seat_part2 { get; set; }
            public string seat_restrct_vw { get; set; }
            public string seat_restrct_desc { get; set; }
            public string tckt_price { get; set; }
            public string face_value { get; set; }
        }

        public class rps_oth_srv_diffrt_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string diffrt_cd { get; set; }
            public string prod_qty { get; set; }
            public string prod_rt { get; set; }
            public string SuppMapId { get; set; }
        }

        public class rps_oth_srv_sales_notes
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string Notes { get; set; }
            public string Notes_typ { get; set; }
            public string Notes_desc { get; set; }
        }

        public class rps_oth_srv_sales_bg_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string bskt_id { get; set; }
            public string bskt_aval_id { get; set; }
            public string bskt_supp_ref { get; set; }
            public string bskt_sts { get; set; }
            public string prod_id { get; set; }
            public string bskt_amt { get; set; }
            public string pckp_id{ get; set; }
            public string pckp_loc_nam{ get; set; }
            public string pckp_loc_addr { get; set; }
            public string pckp_lat { get; set; }
            public string pckp_lon { get; set; }
            public string offln_cncl_plcy { get; set; }
            public string offln_cncl_rfnd { get; set; }
            public string onln_cncl_plcy { get; set; }

            public string supp_map_id { get; set; }
            public string vntrt_optn_id { get; set; }
            public string tckt_dt { get; set; }
            public string tckt_tm { get; set; }
            public string onln_cncl_ind { get; set; }
            public string onln_cncl_hr_day { get; set; }
            public string onln_cncl_tm { get; set; }
            public string mtng_pnt { get; set; }
            public string bskt_exp_dttm { get; set; }
        }

        public class rps_oth_srv_sales_bg_tckt_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string tckt_srl { get; set; }
            public string bskt_itm_id { get; set; }
            public string bskt_itm_supp_ref { get; set; }
            public string bskt_itm_sts { get; set; }
            public string diff_cd { get; set; }
            public string diff_id { get; set; }
            public string tckt_sell_rate { get; set; }
        }

        public class rps_oth_srv_sales_tui_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string tot_tckt_price { get; set; }
            public string rsrv_bskt_id { get; set; }
            public string prod_id { get; set; }
            public string tour_dt { get; set; }
            public string tour_tm { get; set; }
            public string cnfm_bskt_uuid { get; set; }
            public string cnfm_bskt_ref { get; set; }
            public string cnfm_bskt_status { get; set; }
            public string pckp_id { get; set; }
            public string pckp_loc_nam { get; set; }
            public string pckp_loc_addr { get; set; }
            public string pckp_lat { get; set; }
            public string pckp_lon { get; set; }
            public string tckt_typ_cd { get; set; }
            public string tckt_typ_nam { get; set; }
            public string slot_tm { get; set; }
        }

        public class rps_oth_srv_sales_tui_tckt_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string tckt_srl { get; set; }
            public string cnfm_itm_uuid { get; set; }
            public string cnfm_ref { get; set; }
            public string cnfm_status { get; set; }
            public string tckt_qty { get; set; }
            public string tckt_sell_rate { get; set; }
            public string tckt_sale_amt { get; set; }
            public string tckt_typ { get; set; }
            public string diff_code { get; set; }
            public string diff_id { get; set; }
            public string tckt_url { get; set; }
            public string OfflnCnclPlcy { get; set; }
            public string OfflnCnclRfnd { get; set; }
            public string OnlnCnclPlcy { get; set; }
            public string rsrv_itm_id { get; set; }
        }

        public class rps_oth_srv_sales_lp_dtls
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string prod_id { get; set; }
            public string offln_cncl_plcy { get; set; }
            public string offln_cncl_rfnd { get; set; }
        }

        public class rps_oth_srv_sales_tui_extra_info
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string extra_fld { get; set; }
            public string extra_fld_id { get; set; }
            public string extra_fld_val { get; set; }
            public string extra_title { get; set; }
            public string extra_fld_nam { get; set; }
            public string extra_fld_ptrn { get; set; }
        }

        public class rps_oth_srv_sales_tui_prtcpnt_info
        {
            public string Oth_srv_rqst_num { get; set; }
            public string oth_srl_num { get; set; }
            public string cnfm_itm_uuid { get; set; }
            public string tckt_srl { get; set; }
            public string prtcpnt_fld_id { get; set; }
            public string prtcpnt_fld_val { get; set; }
            public string prtcpnt_title { get; set; }
            public string prtcpnt_fld_nam { get; set; }
            public string prtcpnt_fld_ptrn { get; set; }
        }
    }

    public class RpsDiffrtMast
    {
        public string diffrt_cd { get; set; }
        public string gt_unit { get; set; }
        public string tui_unit { get; set; }
        public string bg_unit { get; set; }
    }

}