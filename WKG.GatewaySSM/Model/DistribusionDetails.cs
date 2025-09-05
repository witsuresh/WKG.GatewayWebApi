using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.GatewaySSM.Model
{
    
    public class DistribusionDetails
    {
        public string? SuppMapId { get; set; }
        public CoachDtls CoachDtls { get; set; }        
        public List<GstDtlIds> GstDtlId { get; set; } = new List<GstDtlIds>();
        public List<DiffRate> DiffRates { get; set; } = new List<DiffRate>();
        public List<CarrierDtls> CarrierDtls { get; set; } = new List<CarrierDtls>();
        public List<FacilityImgDtls> FacilityImgDtls { get; set; } = new List<FacilityImgDtls>();
        public List<ErrorDb> Errors { get; set; } = new List<ErrorDb>();
        public List<Coach> Coach { get; set; } = new List<Coach>();
    }

    public class CoachDtls
    {
        public string ProdId { get; set; }
        public string EmailReq { get; set; }
        public string MobileReq { get; set; }
        public string CancellationPolicy { get; set; }
        public string CancelRefund { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
        public string BookingMin { get; set; }
        public string SuppFtpImgDir { get; set; }
        public string RsrvExpryMin { get; set; }
        public string DbCnctdStn { get; set; }
        public string DbCarrierIds { get; set; }
    }

    public class DBDfltLocation
    {        
        public List<DBLoc> DBLoc { get; set; }
        //public List<DBLoc> DBStn { get; set; } = new List<DBLoc>();
    }
    //public class City
    //{
    //    public List<DBLoc> DBStn { get; set; } = new List<DBLoc>();
    //    public string CityCode { get; set; }
    //    public string CityName { get; set; }
    //    public string TmToStopMnts { get; set; }
    //    public string SSMDfltStn { get; set; }
    //    public string ImgNam { get; set; }
    //    public string LocTyp { get; set; }
    //}
    public class DBLoc
    {
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public string StationCode { get; set; }
        public string StationName { get; set; }
        public string StationType { get; set; }
        public string TmToStopMnts { get; set; }
        public string ImgNam { get; set; }
        public string SSMDfltStn { get; set; }
        public string LocTyp { get; set; }

    }

    public class DiffRate
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string MaxQty { get; set; }
        public string Qty { get; set; }
    }
    public class GstDtlIds
    {
        public string WKGId { get; set; }
        public string DbId { get; set; }        
    }


    public class CarrierDtls
    {
        public string CarrierId { get; set; }
        public string CarrierName { get; set; }
        public string ImgNam { get; set; }
        public string CrrgTrmsUrl { get; set; }
        public string BookingFee { get; set; }
        public string BookingFeeType { get; set; }
    }
    public class FacilityImgDtls
    {
        public string FacilityCode { get; set; }
        public string ImgName { get; set; }
    }
    public class ErrorDb
    {
        public string ErrorText { get; set; }
    }
    public class Coach
    {
        public string Lang { get; set; }
        public List<ExtraDescription> ExtrasDesc { get; set; } = new List<ExtraDescription>();
        public List<InfoDetail> Info { get; set; } = new List<InfoDetail>();
        public DBDfltLocation DBDfltLocation { get; set; } = new DBDfltLocation();
    }
    public class ExtraDescription
    {
        public string Cd { get; set; }
        public string DataCd { get; set; }
        public string Desc { get; set; }
    }

    public class InfoDetail
    {
        public string Cd { get; set; }
        public string Desc { get; set; }
    }
}
