using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using WKG.Coach.Core;
using WKG.Coach.Core.Domain;
using WKG.Distribusion.Interfaces;
using WKG.GatewaySSM.Model;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.General.Core.Domain;
using WKG.NationalExp.Interfaces;
using WKG.Theatre.Core.Domain;
using WKG.Tour.Core.Domain;
using WKG.Transfer.Core.Domain;
using WKL.Data;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using static WKG.General.Common;

namespace WKG.GatewaySSM.Services
{
    public class SSMAllCoachServices : WKLServiceManger, ISSMAllCoachServices
    {
        #region elements
        private readonly string enableDbLog;
        private readonly string logDbName;
        #endregion

        #region Constructor

        public SSMAllCoachServices(IServiceProvider serviceProvider, ILogger<SSMAllCoachServices> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
            logDbName = applicationSettings.Value.LogDbName.ToString().ToUpper();
        }

        #endregion

        #region PublicMethods

        public async Task<NationalExpDtls> GetNxDetails(SessionInfo sessionInfo, NationalExpInput input)
        {
            var result = new NationalExpDtls
            {
                NXDtls = new NXDtls(),
                LocationPaxMap = new List<LocationPaxMap>(),
                LocationDiffDtls = new List<LocationDiffDtls>(),
                LocationPaxMax = new List<LocationPaxMax>(),
                JourneyType = new JourneyType(),
                JourneyBy = new JourneyBy(),
                JourneyLeg = new JourneyLeg(),
                DialCode = new List<DialCodeNX>()
            };
            var log = new List<LogDets>();
            try
            {
                var dbParameters = new List<DBParameter>();
                dbParameters.Add(new DBParameter("@SSMID", input.SSMID));
                dbParameters.Add(new DBParameter("@Outlet", input.Outlet));

                string query = $@"WITH base AS ( SELECT DATEADD(minute, ISNULL(bkng_min, 0), GETDATE()) AS adjustedDateTime,aval_mnts_for
                                  FROM wkg_supp_config
                                  WHERE supp_map_id = 'NX')
                                  SELECT CONVERT(varchar, adjustedDateTime, 106) AS [Date],  
                                  FORMAT(adjustedDateTime, 'HH:mm') AS [Time],aval_mnts_for  
                                  FROM base;
                                  SELECT ssm_id from wkg_pos_ssm_config where ssm_id=ISNULL(@SSMID,'WKGSystems');

                                 SELECT orgn_loc_typ_cd, dstn_loc_typ_cd, pax_mpng_loc_typ
                                 FROM wkg_nx_loc_pax_typ_mpng;

                                 SELECT loc_typ_cd, diff_cd, diff_nam, age_frm, age_to 
                                 FROM wkg_nx_loc_typ_diff_dtls;

                                 SELECT loc_typ_cd,max_psngr,max_rtrn_day_diff FROM wkg_nx_loc_typ_mast
                                 SELECT Cntry_cd,Cntry_desc,mj_dial_cd,mj_dial_sort from rps_cntry_mast where Act_inact_ind='A' AND ISNULL(mj_dial_cd,'') <> '' ORDER BY cntry_desc;
  
                                 SELECT loc_cd,Loc_nam,loc_typ FROM wkg_pos_outlt_config O 
                                 INNER JOIN {logDbName}.dbo.wkg_coach_loc_dtls L ON L.loc_cd = O.nx_loc_cd AND L.act_inact_ind = 1 AND L.loc_aval = 1
                                 WHERE Outlt_cd = @Outlet AND L.act_inact_ind = 1 AND loc_for = 'f';";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParameters);

                if (ds != null && ds.Tables.Count >= 3)
                {

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        var row = ds.Tables[0].Rows[0];
                        result.NXDtls.Date = row["Date"].ToString();
                        result.NXDtls.Time = row["Time"].ToString();
                        result.NXDtls.AvalMonths = row["aval_mnts_for"].ToString();
                    }
                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        var row1 = ds.Tables[1].Rows[0];
                        result.NXDtls.SSMID = row1["ssm_id"].ToString();
                    }


                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        result.LocationPaxMap.Add(new LocationPaxMap
                        {
                            OrgnLocTypCd = row["orgn_loc_typ_cd"].ToString(),
                            StnLocTypCd = row["dstn_loc_typ_cd"].ToString(),
                            PaxMpngLocTyp = row["pax_mpng_loc_typ"].ToString()
                        });
                    }


                    foreach (DataRow row in ds.Tables[3].Rows)
                    {
                        result.LocationDiffDtls.Add(new LocationDiffDtls
                        {
                            LocTypCd = row["loc_typ_cd"].ToString(),
                            DiffCd = row["diff_cd"].ToString(),
                            DiffNam = row["diff_nam"].ToString(),
                            AgeFrm = row["age_frm"].ToString(),
                            AgeTo = row["age_to"].ToString()
                        });
                    }

                    foreach (DataRow row in ds.Tables[4].Rows)
                    {
                        result.LocationPaxMax.Add(new LocationPaxMax
                        {
                            LocTypCd = row["loc_typ_cd"].ToString(),
                            MaxPsngr = row["max_psngr"].ToString(),
                            MaxRtrnDayDiff = row["max_rtrn_day_diff"].ToString()
                        }
                        );
                    }
                    foreach (DataRow row in ds.Tables[5].Rows)
                    {
                        result.DialCode.Add(new DialCodeNX
                        {
                            Name = row["Cntry_desc"].ToString(),
                            DialCode = row["mj_dial_cd"].ToString(),
                            Code = row["Cntry_cd"].ToString(),
                            Order = row["mj_dial_sort"].ToString()
                        });

                    }
                    foreach (DataRow row in ds.Tables[6].Rows)
                    {
                        result.DfltLoc = new DfltLoc
                        {
                            LocCd = row["loc_cd"].ToString(),
                            LocNam = row["Loc_nam"].ToString(),
                            LocTyp = row["loc_typ"].ToString()
                        };

                    }
                    result.JourneyType.Single = "S";
                    result.JourneyType.Return = "R";
                    result.JourneyType.OpenReturn = "O";

                    result.JourneyBy.DepartAfter = "D";
                    result.JourneyBy.ArriveBy = "A";

                    result.JourneyLeg.Inbound = "I";
                    result.JourneyLeg.Outbound = "O";

                    result.GuestName = "Weknow";
                    result.GuestReq = "N";

                }

            }
            catch (Exception ex)
            {
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Response",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });

                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
            }

            return result;
        }

        #endregion

        #region Availability
        public async Task<CoachAvalRes> GetCoachAvailAsync(SessionInfo sessionInfo, CoachAvalReq input)
        {
            bool hasError = false;
            var output = new CoachAvalRes();
            var log = new List<LogDets>();
            CoachOutput<NXAvalApiResponse> apiResonse = new CoachOutput<NXAvalApiResponse>();
            try
            {
                var dbParamters = new DBParameters { };
                string query = @"SELECT loc_typ_cd, diff_cd FROM wkg_nx_loc_typ_diff_dtls WHERE act_inact_ind = 1;";
                var dataSet = await DBUtils(true).GetDataSetAsync(query, dbParamters);

                var passHashSet = dataSet.Tables[0].AsEnumerable()
                    .Where(row => row.Field<string>("loc_typ_cd") == input.PsngrLocTypNX)
                    .Select(row => row.Field<string>("diff_cd"))
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToHashSet();

                var selectedDict = input.PsngrSmryNX?.GroupBy(x => x.DiffCd)
                      .ToDictionary(g => g.Key, g => g.First().DiffQty)
                      ?? new Dictionary<string, string>();

                //Prepares the passenger summary data for the National Express (NX) API request.
                //According to the NX API documentation, any differential codes not explicitly provided
                //in the input passenger summary must be sent with a quantity of '0'.
                var passengerSummary = passHashSet
                                         .ToDictionary(
                                             diffCd => diffCd,
                                             diffCd => selectedDict.GetValueOrDefault(diffCd, "0")
                                         )
                                         .ToDictionary(
                                             kvp => char.ToLowerInvariant(kvp.Key[0]) + kvp.Key.Substring(1),  //Ensures all differential codes for the National Express (NX) availability API request are formatted in camelCase.
                                             kvp => kvp.Value
                                         );

                var configureDetails = GetService<ICommonDbConnectServices>();
                Config config = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.NationalExpress);

                if (config != null)
                {
                    var service = GetService<Func<Config, INationalExpService>>()(config);

                    // Call National Express API
                    apiResonse = await service.FindAvailabilityAsync(input, passengerSummary, enableDbLog);

                    if (apiResonse.Status)
                    {
                        output.AvalDtls = ParseAvailResponse(apiResonse.Result);
                    }
                    else
                    {
                        hasError = true;
                        output.Errors.Add(new CoachAvailErrTxt { ErrorText = apiResonse.Error });
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });

                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
                output.Errors.Add(new CoachAvailErrTxt { ErrorText = ex.Message });
            }
            finally
            {
                //Implements conditional logging logic for API requests and responses.
                // Logs are persisted to the database logging table under the following conditions:
                // 1. An API call results in a failure (non-success status code or exception).
                // 2. A global debug logging flag (enableDbLog ) is explicitly enabled ('Y').

                if (enableDbLog == "Y" || hasError)
                {
                    var logDetailsService = this.GetService<ILogDetailsService>();
                    log.AddRange(logDetailsService.AddLogDetailsAll(apiResonse.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));

                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMAllCoachService.{nameof(GetCoachAvailAsync)}", log);
                }
            }
            return output;
        }

        //Processes and transforms the raw National Express (NX) API availability response into a list of structured, internal data model (AvalDtl).
        private List<AvalDtl> ParseAvailResponse(NXAvalApiResponse response)
        {
            var trips = response?.findJourneysResponse?.pricedJourney ?? new List<PricedJourney>();

            List<AvalDtl> result = new List<AvalDtl>();
            int serial = 1;

            var departsFirstSort = trips.OrderBy(c => DateTime.Parse(c.journey.leg.First().departure.departureTime))
                                   .Select((c, i) => new { c.journeyId, Index = i })
                                   .ToDictionary(x => x.journeyId, x => x.Index);

            var arrivesFirstSort = trips.OrderBy(c => DateTime.Parse(c.journey.leg.Last().arrival.arrivalTime))
                                    .Select((c, i) => new { c.journeyId, Index = i })
                                    .ToDictionary(x => x.journeyId, x => x.Index);

            var cheapestFirstSort = trips.OrderBy(c => c.fare.Min(f => f.netPrice))
                                    .Select((c, i) => new { c.journeyId, Index = i })
                                    .ToDictionary(x => x.journeyId, x => x.Index);

            foreach (var trip in trips)
            {
                if (trip.journey?.leg == null || !trip.journey.leg.Any())
                    continue;

                var segments = new List<CoachSegment>();
                var legs = trip.journey.leg;
                var overallDepartureTime = DateTime.Parse(legs.First().departure.departureTime);
                var overallArrivalTime = DateTime.Parse(legs.Last().arrival.arrivalTime);
                var totalDuration = overallArrivalTime - overallDepartureTime;
                //var cheapestFare = trip?.fare?.FirstOrDefault()?.netPrice.ToString("F2");

                for (int i = 0; i < legs.Count; i++)
                {
                    var leg = legs[i];
                    DateTime chckTime = DateTime.Parse(leg.departure.checkinTime);
                    DateTime depTime = DateTime.Parse(leg.departure.departureTime);
                    DateTime arrTime = DateTime.Parse(leg.arrival.arrivalTime);
                    TimeSpan duration = arrTime - depTime;
                    segments.Add(new CoachSegment
                    {
                        SgmntSrl = i + 1,
                        ServiceNo = leg.flight.service,
                        CarrierName = leg.flight.operatorName,
                        CheckinDttm = ConvertIsoDateTime(chckTime),
                        DprtDttm = ConvertIsoDateTime(depTime),
                        ArvlDttm = ConvertIsoDateTime(arrTime),
                        Durtn = new Duration
                        {
                            Hrs = duration.Hours.ToString("D2"),
                            Mnts = duration.Minutes.ToString("D2")
                        },
                        DprtLoc = leg.departure.location?.name,
                        ArvlLoc = leg.arrival.location?.name,
                        DprtStop = leg.departure.location?.stop?.name ?? "",
                        ArvlStop = leg.arrival.location?.stop?.name ?? "",
                        DprtLocCd = leg?.departure?.location?.code,
                        ArvlLocCd = leg.arrival.location.code,
                        WtTm = CalculateWaitTimeForAvail(legs, i)
                    });
                }

                result.Add(new AvalDtl
                {
                    Srl = serial++,
                    DprtDttm = ConvertIsoDateTime(overallDepartureTime),
                    ArvlDttm = ConvertIsoDateTime(overallArrivalTime),
                    Durtn = new Duration
                    {
                        Hrs = totalDuration.Hours.ToString("D2"),
                        Mnts = totalDuration.Minutes.ToString("D2")
                    },
                    DprtLoc = $"{legs.First().departure.location.name}",
                    ArvlLoc = $"{legs.Last().arrival.location.name}",
                    Sgmnts = segments,
                    ArvsFrst = arrivesFirstSort[trip.journeyId],
                    DprtsFrst = departsFirstSort[trip.journeyId],
                    Chpst = cheapestFirstSort[trip.journeyId],
                    TcktsLft = trip.journey.availableSeat,
                    NetPrice = trip?.fare?.FirstOrDefault()?.netPrice.ToString("F2"),
                    GrossPrice = trip?.fare?.FirstOrDefault()?.grossPrice.ToString("F2"),
                    DprtStnCd = legs.First().departure.location.code,
                    ArvlStnCd = legs.Last().arrival.location.code,
                    JourneyId = trip.journeyId
                });
            }

            return result;
        }

        //Calculates the layover duration(wait time) between consecutive journey segments.
        //This calculation applies to multi-leg journeys where passengers might have to wait at an intermediate stop.
        //It uses the arrival time of the current segment and the departure time of the next segment.
        private Duration CalculateWaitTimeForAvail(IList<Leg> legs, int currentIndex)
        {
            if (currentIndex >= legs.Count - 1)
            {
                return new Duration { Hrs = "00", Mnts = "00" };
            }

            var currentArrival = DateTime.Parse(legs[currentIndex].arrival.arrivalTime);
            var nextDeparture = DateTime.Parse(legs[currentIndex + 1].departure.departureTime);
            var waitTime = nextDeparture - currentArrival;

            return new Duration
            {
                Hrs = waitTime.Hours.ToString("D2"),
                Mnts = waitTime.Minutes.ToString("D2")
            };
        }

        #endregion

        #region Get Fares
        public async Task<CoachFareOutput> GetCoachFareAsync(SessionInfo sessionInfo, FareReq input)
        {
            bool hasError = false;
            var output = new CoachFareOutput();
            var log = new List<LogDets>();
            CoachOutput<NXFareAPIResponse> apiResponse = new CoachOutput<NXFareAPIResponse>();
            try
            {
                var dbParams = new DBParameters { { "@supp_map_id", SupplierMapId.NationalExpress } };

                string mainQuery = @"SELECT loc_typ_cd, diff_cd FROM wkg_nx_loc_typ_diff_dtls WHERE act_inact_ind = 1;
                                     SELECT ex_sku_cd, ex_nam, ex_rtn_typ, ex_dtls FROM wkg_nx_extra_prod_dtls;
                                     SELECT loc_typ_cd, diff_nam, extras_mpng_cd FROM wkg_nx_extras_diff_mpng;";

                string fareQuery = @"SELECT fare_cd, fare_nam, fare_dtls FROM wkg_coach_fare_dtls 
                                     WHERE supp_map_id = @supp_map_id AND act_inact_ind = 1 AND fare_aval = 1;";

                var mainDataTask = DBUtils(true).GetDataSetAsync(mainQuery, dbParams);
                var fareDataTask = DBUtils(false).GetDataSetAsync(fareQuery, dbParams);

                // Await both together
                await Task.WhenAll(mainDataTask, fareDataTask);

                // Get results
                var mainDataSet = await mainDataTask;
                var fareDataSet = await fareDataTask;

                var passengerHashSet = mainDataSet.Tables[0].AsEnumerable()
                                  .Where(row => row.Field<string>("loc_typ_cd") == input.PsngrLocTypNX)
                                  .Select(row => row.Field<string>("diff_cd"))
                                  .Where(s => !string.IsNullOrEmpty(s))
                                  .ToHashSet();

                var extraList = mainDataSet.Tables[1].AsEnumerable()
                                .Select(row =>
                                {
                                    return new
                                    {
                                        ExCode = row.Field<string>("ex_sku_cd"),
                                        ExName = row.Field<string>("ex_nam"),
                                        ExType = row.Field<bool>("ex_rtn_typ"),
                                        Details = JsonConvert.DeserializeObject<ExtrasDescription>(row.Field<string>("ex_dtls") ?? "{}")
                                    };
                                })
                                .ToList();

                var extraMetadata = extraList.ToDictionary(item => item.ExCode,
                                    item => new ExtrasMeta
                                    {
                                        code = item.ExCode,
                                        grpName = item.ExName,
                                        type = item.ExType,
                                        name = item.Details?.ProductDescription,
                                        desc = item.Details?.ProductDetails,
                                        price = item.Details?.Price ?? "0",
                                        PassengerPricing = item.Details?.PassengerPricing
                                    });

                var extrasMapping = mainDataSet.Tables[2].AsEnumerable()
                                    .ToDictionary(
                                        row => $"{row.Field<string>("loc_typ_cd")}|{row.Field<string>("diff_nam")}",
                                        row => row.Field<string>("extras_mpng_cd"));

                var fareMap = fareDataSet.Tables[0].AsEnumerable()
                                .ToDictionary(
                                    row => row.Field<string>("fare_cd"),
                                    row =>
                                    {
                                        return JsonConvert.DeserializeObject<FareMeta>(row.Field<string>("fare_dtls") ?? "{}");
                                    });

                var selectedDict = input.PsngrSmryNX?.GroupBy(x => x.DiffCd)
                                    .ToDictionary(g => g.Key, g => g.First().DiffQty)
                                    ?? new Dictionary<string, string>();

                //Prepares the passenger summary data for the National Express (NX) API request.
                //According to the NX API documentation, any differential codes not explicitly provided
                //in the input passenger summary must be sent with a quantity of '0'.
                var passengerSummary = passengerHashSet
                                         .ToDictionary(
                                             diffCd => diffCd,
                                             diffCd => selectedDict.GetValueOrDefault(diffCd, "0")
                                         );

                var configureDetails = GetService<ICommonDbConnectServices>();
                Config config = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.NationalExpress);

                if (config != null)
                {
                    var service = GetService<Func<Config, INationalExpService>>()(config);

                    // Call National Express API
                    apiResponse = await service.FindFareAsync(input, passengerSummary, enableDbLog);

                    if (apiResponse.Status)
                    {
                        output.FareDtls = ParseFareResponse(apiResponse.Result, fareMap);
                        output.Extras = ParseExtrasDetials(extraMetadata, selectedDict, extrasMapping, input);
                    }
                    else
                    {
                        hasError = true;
                        output.Errors.Add(new CoachFareErrTxt { ErrorText = apiResponse.Error });
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });

                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
                output.Errors.Add(new CoachFareErrTxt { ErrorText = ex.Message });
            }
            finally
            {
                //Implements conditional logging logic for API requests and responses.
                // Logs are persisted to the database logging table under the following conditions:
                // 1. An API call results in a failure (non-success status code or exception).
                // 2. A global debug logging flag (enableDbLog ) is explicitly enabled ('Y').

                if (enableDbLog == "Y" || hasError)
                {
                    var logDetailsService = this.GetService<ILogDetailsService>();
                    log.AddRange(logDetailsService.AddLogDetailsAll(apiResponse.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));

                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMAllCoachService.{nameof(GetCoachFareAsync)}", log);
                }
            }
            return output;
        }

        private FareDtls ParseFareResponse(NXFareAPIResponse response, Dictionary<string, FareMeta> fareMap)
        {

            if (response?.Fare == null)
            {
                return new FareDtls { FareId = response?.FareOfferID, Fares = new List<Fare>() };
            }

            var fares = response.Fare.Select((fare, index) =>
            {
                fareMap.TryGetValue(fare.FareCode, out var meta);

                return new Fare
                {
                    Srl = index,
                    Code = fare.FareCode,
                    Name = meta?.name,
                    ShortDesc = meta?.shortDescription,
                    Desc = meta?.text,
                    Discount = decimal.TryParse(fare.Discount, out decimal discount) ? discount.ToString("F2") : discount.ToString(),
                    GrossPrice = decimal.TryParse(fare.GrossPrice, out decimal gross) ? gross.ToString("F2") : gross.ToString(),
                    NetPrice = decimal.TryParse(fare.NetPrice, out decimal net) ? net.ToString("F2") : net.ToString(),
                };
            }).ToList();

            return new FareDtls
            {
                FareId = response.FareOfferID,
                Fares = fares
            };
        }

        private Dictionary<string, List<ExtraGroupItem>> ParseExtrasDetials(Dictionary<string, ExtrasMeta> extrasList,
                Dictionary<string, string> passengerList, Dictionary<string, string> extrasMapList, FareReq input)
        {
            var extras = new Dictionary<string, List<ExtraGroupItem>>();
            if (extrasList == null || passengerList == null || extrasMapList == null || input == null)
            {
                return extras;
            }

            var extraGroups = new List<ExtraGroupItem>();
            var passengerKey = passengerList.ToDictionary(
                g => $"{input.PsngrLocTypNX}|{g.Key}",
                g => g.Value);


            var extrasMappedList = passengerKey.Select(r => new
            {
                PassengerMapCode = extrasMapList.GetValueOrDefault(r.Key, string.Empty),
                PassengerQuantity = r.Value
            }).ToList();

            var maxLuggage = CalculateMaxLuggage(passengerKey.Values);

            foreach (var item in extrasList.Values)
            {

                if ((item.code == APIConfig.NXConfig.ExtraCodes["OutboundChangeAndGo"] && input.JrnyTypNX?.ToString().ToUpper() != "O") ||
                    (item.code == APIConfig.NXConfig.ExtraCodes["InboundChangeAndGo"] && input.JrnyTypNX?.ToString().ToUpper() == "R"))
                {
                    var passengerPriceList = extrasList.GetValueOrDefault(item.code)?.PassengerPricing
                        ?.ToDictionary(g => g.PaxTypeCode, g => g.Price) ?? new Dictionary<string, string>();

                    var totalPrice = extrasMappedList
                        .Select(r =>
                        {
                            var perPriceStr = passengerPriceList.GetValueOrDefault(r.PassengerMapCode, "0");
                            var perPrice = decimal.TryParse(perPriceStr, out decimal val) ? val : 0;
                            var quantity = int.TryParse(r.PassengerQuantity, out int qty) ? qty : 0;
                            return perPrice * quantity;
                        })
                        .Sum();

                    extraGroups.Add(new ExtraGroupItem
                    {
                        GroupName = item.grpName,
                        SelType = APIConfig.NXConfig.ExtraInputTypes["ChangeAndGoSelectType"],
                        Code = item.code,
                        Name = item.name,
                        Desc = item.desc,
                        ReturnTyp = item.type ? "I" : "O",
                        Price = totalPrice.ToString("F2"),
                        MaxQty = null
                    });
                }
                else if (item.code == APIConfig.NXConfig.ExtraCodes["OutboundExcessLuggage"] ||
                    (item.code == APIConfig.NXConfig.ExtraCodes["InboundExcessLuggage"] && input.JrnyTypNX?.ToString().ToUpper() == "R"))
                {
                    var priceStr = extrasList.GetValueOrDefault(item.code)?.price ?? "0";
                    var priceFormatted = decimal.TryParse(priceStr, out var val) ? val.ToString("F2") : priceStr.ToString();

                    extraGroups.Add(new ExtraGroupItem
                    {
                        GroupName = item.grpName,
                        SelType = APIConfig.NXConfig.ExtraInputTypes["LuggageSelectType"],
                        Code = item.code,
                        Name = item.name,
                        Desc = item.desc,
                        ReturnTyp = item.type ? "I" : "O",
                        Price = priceFormatted,
                        MaxQty = maxLuggage
                    });
                }
            }
            if (extraGroups.Count > 0)
            {
                extras = extraGroups
                        .GroupBy(r => r.GroupName)
                        .Select((group, index) => new { Key = $"Group{index}", Value = group.ToList() })
                        .ToDictionary(x => x.Key, x => x.Value);
            }

            return extras;
        }

        // Calculates maximum luggage allowed based on passenger quantities
        private static int CalculateMaxLuggage(IEnumerable<string> passengerQuantities)
        {
            var totalPassengers = passengerQuantities.Sum(qty => int.TryParse(qty, out var parsedQty) ? parsedQty : 0);
            return totalPassengers * APIConfig.NXConfig.PerPassengerLuggage;
        }
        #endregion

        #region Booking
        public async Task<SuppOutput> BookCoachTicketAsync(SessionInfo sessionInfo, BookingInput input, CoachBookingDtls coachDtls, string OthSrvReqNo)
        {
            bool hasError = false;
            var output = new SuppOutput();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            CoachOutput<NXAPIBookingResponse> apiResponse = new CoachOutput<NXAPIBookingResponse>();
            try
            {
                var apiInput = new Dictionary<string, object>
                {
                     { "FirstName", input.GstFname },
                     { "LastName", input.GstLname },
                     { "Email", input.GstEmail },
                     { "Phone", input.GstMobile },
                };

                // Builds extras (e.g., luggage, Change&Go) to include within the journey.
                var Extras = coachDtls.Extra.Select(i => new
                {
                    SKU = i.ExtraCd,
                    Quantity = i.ExtraQty,
                }).ToList();

                apiInput.Add("AdditionalProduct", Extras);

                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.NationalExpress);
                if (provider != null)
                {
                    var service = GetService<Func<Config, INationalExpService>>()(provider);
                    apiResponse = await service.BookNXAsync(coachDtls, apiInput, enableDbLog);

                    NXAPIBookingResponse bookingPayload = apiResponse.Result;

                    if (apiResponse.Status && !string.IsNullOrEmpty(bookingPayload?.TravelTicket?.TicketNumber))
                    {
                        // Updates the ticket number and QR code in the 'rps_oth_srv_sales_coach_dtls' table using the 'OthSrvReqNo'
                        await UpdateBookingDetails(bookingPayload, OthSrvReqNo);
                        output.TicketNo = bookingPayload.TravelTicket.TicketNumber;
                    }
                    else
                    {
                        hasError = true;
                        output.bkng_stat = "FAILED";
                        output.TicketNo = "";
                        output.Errors = apiResponse.Error;
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
                output.Errors = ex.Message;
            }
            finally
            {
                //Implements conditional logging logic for API requests and responses.
                // Logs are persisted to the database logging table under the following conditions:
                // 1. An API call results in a failure (non-success status code or exception).
                // 2. A global debug logging flag (enableDbLog ) is explicitly enabled ('Y').

                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetailsAll(apiResponse.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));

                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMAllCoachService.{nameof(BookCoachTicketAsync)}", log);
                }
            }
            output.js_req = apiResponse.ApiRequest;
            output.js_res = apiResponse.ApiResponse;
            output.SuppMapId = SupplierMapId.NationalExpress;
            return output;
        }

        private async Task<string> UpdateBookingDetails(NXAPIBookingResponse result, string OthSrvReqNo)
        {
            var outwardStopDetailsList = new List<NXStopDtls>();
            var inwardStopDetailsList = new List<NXStopDtls>();
            var outwardJrnyLegs = result.TravelTicket.OutwardJourney?.Leg ?? new List<BookLeg>();
            var inwardJrnyLegs = result.TravelTicket.ReturnJourney?.Leg ?? new List<BookLeg>();

            var dbParameter = new DBParameters { { "@Oth_srv_rqst_num", OthSrvReqNo }, { "@oth_srl_num", "1" } };

            string query = @"SELECT jrny_typ, jdtls, stop_srl FROM rps_oth_srv_sales_coach_stop_dtls 
                             WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";

            var dataSet = await DBUtils(true).GetDataSetAsync(query, dbParameter);

            var allStopDetails = dataSet.Tables[0]?.AsEnumerable()
                                .Select(row => new NXStopDtls
                                {
                                    JrnyDtls = JsonConvert.DeserializeObject<jdtls>(row["jdtls"].ToString()),
                                    jrnyTyp = row.Field<string>("jrny_typ"),
                                    stop_srl = (Int16)row["stop_srl"]
                                }).ToList() ?? new List<NXStopDtls>();

            outwardStopDetailsList = allStopDetails.Where(r => r.jrnyTyp == "O").ToList();
            inwardStopDetailsList = allStopDetails.Where(r => r.jrnyTyp == "I").ToList();

            foreach (var stop in outwardStopDetailsList)
            {
                int stopIndex = stop.stop_srl - 1; // Convert index from 0
                if (stopIndex >= 0 && stopIndex < outwardJrnyLegs.Count)
                {
                    stop.JrnyDtls.JourneyRef = outwardJrnyLegs[stopIndex]?.Flight?.BookingReference;
                }
            }

            foreach (var stop in inwardStopDetailsList)
            {
                int stopIndex = stop.stop_srl - 1; // Convert index from 0
                if (stopIndex >= 0 && stopIndex < inwardJrnyLegs.Count)
                {
                    stop.JrnyDtls.JourneyRef = inwardJrnyLegs[stopIndex]?.Flight?.BookingReference;
                }
            }

            string bookingId = result.TravelTicket.TicketNumber;
            string qr_cd = result.QRCodeText;
            var updateSql = new StringBuilder();

            dbParameter.Add("@bkng_id", bookingId);
            dbParameter.Add("@qr_cd", qr_cd);

            updateSql.Append(@"UPDATE rps_oth_srv_sales_coach_dtls SET tckt_no = @bkng_id,qr_cd = @qr_cd,mod_dttm = GETDATE() 
                               WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;");

            int paramCounter = 1;

            foreach (var stopDetail in outwardStopDetailsList.Concat(inwardStopDetailsList))
            {
                string stopJdtlsJson = string.Empty;
                if (stopDetail.JrnyDtls != null)
                    stopJdtlsJson = JsonConvert.SerializeObject(stopDetail.JrnyDtls);

                dbParameter.Add($"@stop_srl{paramCounter}", stopDetail.stop_srl);
                dbParameter.Add($"@jdtls{paramCounter}", string.IsNullOrEmpty(stopJdtlsJson) ? DBNull.Value : stopJdtlsJson);
                dbParameter.Add($"@jrny_typ{paramCounter}", stopDetail.jrnyTyp);

                updateSql.Append($@"UPDATE rps_oth_srv_sales_coach_stop_dtls SET jdtls = @jdtls{paramCounter}
                                WHERE stop_srl = @stop_srl{paramCounter} AND jrny_typ = @jrny_typ{paramCounter} 
                                AND Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;");

                paramCounter++;
            }

            using (var dbService = GetDBService(true))
            {
                using (var dbTran = dbService.BeginTransaction())
                {
                    try
                    {
                        await dbService.ExecuteSqlCommandAsync(updateSql.ToString(), dbParameter);
                        dbTran.Commit();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            dbTran.Rollback();
                        }
                        catch (Exception ex1)
                        {
                            return ex1.Message;
                        }
                        return ex.Message;
                    }
                }
            }
            return string.Empty;
        }


        #endregion

        #region Cancel Booking
        public async Task<SupplierCancelOutput> CancelAndRefundAsync(SessionInfo sessionInfo, CancelInput input)
        {
            bool hasError = false;
            var output = new SupplierCancelOutput();
            output.LogDetails = new List<LogDetails>();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            CoachOutput<NXCancelAndRefundOutput> apiResponse = new CoachOutput<NXCancelAndRefundOutput>();
            output.OthSrvRqstNo = input.OthSrvRqstNo;
            output.OthSrlNo = input.OthSrlNo;
            try
            {
                string? refundAmtInPounds;
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.NationalExpress);
                if (provider != null)
                {
                    var dbParamters = new DBParameters { { "@oth_srl_num", input.OthSrlNo }, { "@Oth_srv_rqst_num", input.OthSrvRqstNo } };
                    string query = @"SELECT tckt_no FROM rps_oth_srv_sales_coach_dtls 
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";

                    // pulling tckt_no
                    string ticketNo = await DBUtils(true).GetEntityDataAsync(query, dbParamters, r => r.GetValue<string>("tckt_no"));

                    var service = GetService<Func<Config, INationalExpService>>()(provider);

                    if (!string.IsNullOrEmpty(input.TicketReference) && !string.IsNullOrEmpty(input.CancelRefundAmt))
                    {
                        refundAmtInPounds = input.CancelRefundAmt;
                        string refundAmountInPence = (double.Parse(input.CancelRefundAmt) * 100).ToString();

                        // Direct cancellation with provided ticket reference and refund amount
                        apiResponse = await service.CancelAndRefundNXAsync(ticketNo, refundAmountInPence, input.TicketReference);
                    }
                    else
                    {
                        // Fetch ticket details and proceed with refund
                        CoachOutput<NXTicketResponse> ticketResponse = await service.GetTravelTicketNXAsync(ticketNo);
                        NXTicketResponse ticket = ticketResponse.Result;

                        refundAmtInPounds = (ticket?.FullTicket?.StandardRefundAmountInPence != null) ? (ticket.FullTicket.StandardRefundAmountInPence / 100.0).ToString("F2") : "0.00";
                        string refundAmount = ticket?.FullTicket?.StandardRefundAmountInPence.ToString();
                        string ticketHash = ticket?.TicketHash?.ToString();

                        if (!string.IsNullOrEmpty(ticketHash) && !string.IsNullOrEmpty(refundAmount))
                        {
                            apiResponse = await service.CancelAndRefundNXAsync(ticketNo, refundAmount, ticketHash);
                        }
                        else
                        {
                            apiResponse.Error = ticketResponse.Error;
                            apiResponse.Log = ticketResponse.Log;
                            apiResponse.ApiResponse = ticketResponse.ApiResponse;
                            apiResponse.ApiRequest = ticketResponse.ApiRequest;
                        }
                    }

                    output.LogDetails.Add(new LogDetails { Request = $"Request: {apiResponse.ApiRequest}, Ticket: {ticketNo}", Response = apiResponse.ApiResponse });

                    var cancelResponse = apiResponse.Result;

                    if (apiResponse.Status && cancelResponse?.cancelAndRefundTravelResponse?.cancellationReference != null)
                    {
                        output.Status = "C";
                        output.CancelReference = cancelResponse.cancelAndRefundTravelResponse.cancellationReference;
                        output.RefundAmount = refundAmtInPounds?.ToString();
                    }
                    else
                    {
                        hasError = true;
                        output.Error = apiResponse.Error;
                    }
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
                output.Error = ex.Message;
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetailsAll(apiResponse.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));

                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMAllCoachService.{nameof(CancelAndRefundAsync)}", log);
                }
            }
            return output;
        }

        #endregion

        #region Get Refund Policy
        public async Task<CommonApiResult<RefundOutputAll>> GetRefundPolicyAsync(SessionInfo sessionInfo, CancelInput input)
        {
            bool hasError = false;
            var output = new RefundOutputAll();
            var finalOutput = new CommonApiResult<RefundOutputAll>();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            CoachOutput<NXTicketResponse> apiResponse = new CoachOutput<NXTicketResponse>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.NationalExpress);
                if (provider != null)
                {
                    var dbParamters = new DBParameters
                                    {
                                        { "@oth_srl_num", input.OthSrlNo },
                                        { "@Oth_srv_rqst_num", input.OthSrvRqstNo }
                                    };

                    string query = @"SELECT tckt_no, tot_amt FROM rps_oth_srv_sales_coach_dtls 
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";

                    // Pulling ticket number and total amount
                    var bookingInfo = await DBUtils(true).GetEntityDataAsync(query, dbParamters,
                        r => (
                            TicketNo: r.GetValue<string>("tckt_no"),
                            TotalAmt: r.GetValue<decimal>("tot_amt")
                        ));

                    var service = GetService<Func<Config, INationalExpService>>()(provider);
                    apiResponse = await service.GetTravelTicketNXAsync(bookingInfo.TicketNo);

                    if (apiResponse.Status && apiResponse.Result != null)
                    {
                        var ticket = apiResponse.Result;
                        bool isRefundable = ticket.FullTicket.TicketRefundable;
                        bool isAmendable = ticket.FullTicket.TicketAmendable;

                        // Converts the StandardRefundAmountInPence from pence to its equivalent value in pounds.
                        double? refundAmtInPounds = ticket.FullTicket?.StandardRefundAmountInPence / 100.0;
                        string totalRefundAmt = refundAmtInPounds?.ToString("F2");

                        string ticketHash = ticket.TicketHash?.ToString();

                        // Calculate cancel charge: total sale - refund
                        double totalAmount = Convert.ToDouble(bookingInfo.TotalAmt);
                        double cancelAmount = totalAmount - (refundAmtInPounds ?? 0.0);

                        finalOutput.Status = true;
                        output.TicketReference = ticketHash;
                        output.isRefundable = isRefundable;
                        output.isAmendable = isAmendable;
                        output.cancelRefund = totalRefundAmt;
                        output.cancelCharge = cancelAmount.ToString("F2");

                        finalOutput.Result = output;
                    }
                    else
                    {
                        hasError = true;
                        output.Error = apiResponse.Error;
                        finalOutput.Status = false;
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
                output.Error = ex.Message;
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetailsAll(apiResponse.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));

                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMAllCoachService.{nameof(GetRefundPolicyAsync)}", log);
                }
            }
            finalOutput.Result = output;
            return finalOutput;
        }

        #endregion

        #region Ticket Qrcode Retry

        public async Task<TicketRetryOutput> CoachTicketRetry(SessionInfo sessionInfo, TicketRetryInput input, string supp_map_id)
        {
            bool hasError = false;
            var output = new TicketRetryOutput { Status = true };
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();

            try
            {
                var dbParameter = new DBParameters { { "@Oth_srv_rqst_num", input.OthSrvReqNo }, { "@oth_srl_num", input.OthSrlNo } };
                string query = @"SELECT tckt_no FROM rps_oth_srv_sales_coach_dtls 
                                 WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";

                // pulling tckt_no
                string ticketNo = await DBUtils(true).GetEntityDataAsync(query, dbParameter, r => r.GetValue<string>("tckt_no"));

                if (!string.IsNullOrEmpty(ticketNo))
                {
                    var configureDetails = GetService<ICommonDbConnectServices>();
                    Config provider = await configureDetails.GetConfigureDetails(input.Poscd, supp_map_id);

                    if (provider != null)
                    {
                        string error = string.Empty;

                        if (supp_map_id == SupplierMapId.NationalExpress)
                        {
                            var service = GetService<Func<Config, INationalExpService>>()(provider);

                            CoachOutput<NXTicketResponse> apiResponse = await service.GetTravelTicketNXAsync(ticketNo);
                            apiLog.AddRange(apiResponse?.Log);

                            if (apiResponse.Status)
                            {
                                error = await UpdateTicketRetryDetails(ticketNo, input.OthSrvReqNo, apiResponse, supp_map_id);
                            }
                            else
                            {
                                hasError = true;
                                output.Status = false;
                                output.Error = !string.IsNullOrEmpty(apiResponse?.Error) ? apiResponse.Error : "Booking details failed to fetch";
                            }
                        }

                        if (string.IsNullOrEmpty(error))
                        {
                            output.Status = true;
                        }
                        else
                        {
                            hasError = true;
                            output.Status = false;
                            output.Error = error;
                        }
                    }

                }
                else
                {
                    hasError = true;
                    output.Status = false;
                    output.Error = "Booking Failed - Ticket number not found";
                    log.Add(new LogDets
                    {
                        Log_res = "",
                        Type = "Error",
                        errordtls = output.Error,
                        Logdt = DateTime.Now
                    });
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Exception",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetailsAll(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(CoachTicketRetry)}", log);
                }
            }
            return output;
        }

        private async Task<string> UpdateTicketRetryDetails<T>(string ticketNo, string OthSrvReqNo, CoachOutput<T> apiResponse, string supp_map_id)
        {
            var dbParameter = new DBParameters { { "@Oth_srv_rqst_num", OthSrvReqNo }, { "@oth_srl_num", "1" } };
            var updateSql = new StringBuilder();
            string tckt_no = ticketNo;
            string qr_cd = string.Empty;


            if (supp_map_id == SupplierMapId.NationalExpress)
            {
                if (apiResponse.Result is NXTicketResponse nxTicketResponse)
                {
                    qr_cd = nxTicketResponse?.QRCode ?? string.Empty;
                }
            }

            dbParameter.Add("@tckt_no", tckt_no);
            dbParameter.Add("@qr_cd", qr_cd);
            dbParameter.Add("@tckt_rtry_req", apiResponse.ApiRequest ?? string.Empty);
            dbParameter.Add("@tckt_rtry_res", apiResponse.ApiResponse ?? string.Empty);

            updateSql.Append(@"UPDATE rps_oth_srv_sales_coach_dtls SET tckt_no = @tckt_no,qr_cd = @qr_cd,mod_dttm = GETDATE() 
                               WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;");

            updateSql.Append(@"UPDATE rps_oth_srv_sales_chnl_dtls SET tckt_rtry_req = @tckt_rtry_req, tckt_rtry_res = @tckt_rtry_res
                               WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;");

            using (var dbService = GetDBService(true))
            {
                using (var dbTran = dbService.BeginTransaction())
                {
                    try
                    {
                        await dbService.ExecuteSqlCommandAsync(updateSql.ToString(), dbParameter);
                        dbTran.Commit();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            dbTran.Rollback();
                        }
                        catch (Exception ex1)
                        {
                            return ex1.Message;
                        }
                        Logger.LogError(ex, $"SQL : {updateSql.ToString()}");
                        return ex.Message;
                    }
                }
            }
            return string.Empty;
        }


        #endregion

        #region Common Methods

        private string ConvertIsoDateTime(DateTime dateTime)
        {
            return dateTime.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
