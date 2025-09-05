using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    public class HomeDetails
    {
        public ConfigDtls ConfigDtls { get; set; }
        public List<Home> Home { get; set; }
        public List<HomeError> Errors { get; set; }

        public List<MultiLangCombo> MultiLangComboDtls { get; set; }

        public List<BannerDtls> BannerDtls { get; set; }
        
    }

    public class HomeError
    {
        public string ErrorText { get; set; }
    }

    public class Home
    {
        public string Lang { get; set; }
        public LangDtls LangDtls { get; set; }
        public List<Section> Section { get; set; }
        public SSMLoc SSMLoc { get; set; }
        public List<PoplrDestn> PoplrDestn { get;set; }
        public ArptDtls ArptDtls { get; set; }
        public SldDtls SldDtls { get; set; }
        public ToDoDtls ToDoDtls { get; set; }
        public ArenaDtls ArenaDtls { get; set; }

    }

    public class ConfigDtls
    {
        public string hmpg_car_typ { get; set; }
        public string hmpg_todo { get; set; }
        public string hmpg_slide { get; set; }
        public string hmpg_concier_hlp { get; set; }
        public string hmpg_concier_flght { get; set; }
        public string hmpg_concier_cncl { get; set; }
        public string arpt_jrny_typ { get; set; }
        public string def_arpt_iata { get; set; }
        public string crncy_cd { get; set; }
        public string crncy_symbl { get; set; }
        public string PosCntryCd { get; set; }
        public string PosPymntTyp { get; set; }
        public string lang_cds { get; set; }
        public string dflt_lang_cd { get; set; }
        public string HomePageType { get; set; }
        public string version { get; set; }
        public string HandPointSerialNumber { get; set; }
        public string HandPointTerminalType { get; set; }
        public string FrdmStrId { get; set; }
        public string FrdmTrmnlId { get; set; }
        public string FrdmDccReq { get; set; }

    }

    public class LangDtls
    {
        public string tui_terms_rfnd { get; set; }
        public string tui_terms_non_rfnd { get; set; }
        public string ltd_terms_rfnd { get; set; }
        public string ltd_terms_non_rfnd { get; set; }
        public string bg_terms_rfnd { get; set; }
        public string bg_terms_non_rfnd { get; set; }
        public string lp_terms_rfnd { get; set; }
        public string lp_terms_non_rfnd { get; set; }

    }
    public class MultiLangCombo
    {
        public string LangCd { get; set; }
        public string LangNam { get; set; }
        public string CntryCd { get; set; }
        public string CntryNam { get; set; }

    }
    public class BannerDtls
    {
        public string ImgDir { get; set; }
        public string ImgNam { get; set; }
        public string SortOrdr { get; set; }
        public string IsVideo { get; set; }
        public string ImgPlaySecond { get; set; }

    }
    public class ArenaDtls
    {
        public string LangCd { get; set; }
        public string PickupImageDir { get; set; }
        public string PickupImage { get; set; }
        public string PickupDetail { get; set; }

    }
    public class Section
    {
        public string sctn_cd { get; set; }
        public string head_data { get; set; }
        public string cptn_data { get; set; }
        public string cptn_bg_clr { get; set; }
        public string bg_img { get; set; }
        public string head_img { get; set; }
        public string form_id { get; set; }
        public string prod_id { get; set; }
        public string supp_map_id { get; set; } = string.Empty;
        public string wkg_ctgry_id { get; set; } = string.Empty;
    }

    public class SSMLoc
    {
        public string loc_desc { get; set; }
        public string loc_lat { get; set; }
        public string loc_lon { get; set; }
        public string loc_post_cd { get; set; }
        public string loc_shrt_nam { get; set; }
        public string SubZoneNam { get; set; }
        public string AccssPntNam { get; set; }
    }

    public class ArptDtls
    {
        public List<DfltArptDtls> Arpt { get; set; }
    }
    public class DfltArptDtls
    {
        public string arpt_iata { get; set; }
        public string loc_desc { get; set; }
        public string loc_lat { get; set; }
        public string loc_lon { get; set; }
        public string loc_post_cd { get; set; }
        public string loc_shrt_nam { get; set; }
    }
    public class PoplrDestn
    {
        public string loc_desc { get; set; }
        public string loc_lat { get; set; }
        public string loc_lon { get; set; }
        public string loc_post_cd { get; set; }
        public string loc_shrt_nam { get; set; }
    }
    public class SldDtls
    {
        public List<Sld> Sld { get; set; }
    }
    public class Sld
    {
        public string slide_img { get; set; }
        public string form_id { get; set; }
        public string prod_id { get; set; }
        public string supp_map_id { get; set; }
        public string wkg_ctgry_id { get; set; }
    }
    public class ToDoDtls
    {
        public List<ToDo> ToDo { get; set; }
    }
    public class ToDo
    {
        public string todo_nam { get; set; }
        public string todo_bg_clr { get; set; }
        public string todo_grdnt_clr { get; set; }
        public string todo_img { get; set; }
        public string form_id { get; set; }
        public string prod_id { get; set; }
        public string wkg_ctgry_id { get; set; }
        public string supp_map_id { get; set; }
        public string tot_aval_txt { get; set; }
        public string aval_typ_data { get; set; }
        public string sec_typ { get; set; }
    }
}