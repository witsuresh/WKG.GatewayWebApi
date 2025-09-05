using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.Coach.Core.Domain
{
    public class NationalExpDtls
    {
        public NXDtls NXDtls { get; set; }
        public string GuestName { get; set; }
        public string GuestReq { get; set; }
        public List<LocationPaxMap> LocationPaxMap { get; set; }
        public List<LocationDiffDtls> LocationDiffDtls { get; set; }
        public List<LocationPaxMax> LocationPaxMax { get; set; }
        public JourneyType JourneyType { get; set; }
        public JourneyBy JourneyBy{ get; set; }
        public JourneyLeg JourneyLeg{ get; set; }
        public List<DialCodeNX> DialCode { get; set; }    
        public DfltLoc DfltLoc { get; set; }    


    }
    public class NXDtls
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public string SSMID { get; set; }
        public string AvalMonths { get; set; }

    }
    public class JourneyType
    {
        public string Single { get; set; }
        public string Return { get; set; }
        public string OpenReturn { get; set; }

    }
    public class JourneyBy
    {
        public string DepartAfter { get; set; }
        public string ArriveBy  { get; set; }
    }
    public class JourneyLeg
    {
        public string Inbound { get; set; }
        public string Outbound { get; set; }
    }
    public class DialCodeNX
    {
        public string Name { get; set; }
        public string DialCode { get; set; }
        public string Code { get; set; }
        public string Order { get; set; }
    }

    public class LocationPaxMap
    {
        public string OrgnLocTypCd { get; set; }
        public string StnLocTypCd { get; set; }
        public string PaxMpngLocTyp { get; set; }
    }

    public class LocationPaxMax
    {
        public string LocTypCd { get; set; }
        public string MaxPsngr { get; set; }
        public string MaxRtrnDayDiff { get; set; }
        
    }

    public class DfltLoc
    {
        public string LocTyp { get; set; }
        public string LocNam { get; set; }
        public string LocCd { get; set; }

    }

    public class LocationDiffDtls
    {
        public string LocTypCd { get; set; }
        public string DiffCd { get; set; }
        public string DiffNam { get; set; }
        public string AgeFrm { get; set; }
        public string AgeTo { get; set; }
    }
}
