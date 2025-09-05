namespace WKG.Coach.Core.Domain;

public class wkg_dstrbsn_rsvn_dtls
{
    public string rsvn_id { get; set; }
    public string crrg_id { get; set; }
    public string dprt_stn { get; set; }
    public string arvl_stn { get; set; }
    public string dprt_dttm { get; set; }
    public string arvl_dttm { get; set; }
    public string rtrn_dprt_dttm { get; set; }
    public string rtrn_arvl_dttm { get; set; }
    public string fare_cd { get; set; }
    public string rsvn_tot { get; set; }
}