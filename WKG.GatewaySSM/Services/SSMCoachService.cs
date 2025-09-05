using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;
using WKG.GatewaySSM.Services.Interfaces;
using WKG.Coach.Core.Domain;
using WKG.GatewaySSM.Model;
using WKG.General.Core.Domain;
using WKG.Distribusion.Interfaces;
using WKG.Coach.Core;
using static WKG.GatewaySSM.Model.WKGLogDetails;
using System.Data;
using WKL.Data;
using static WKG.General.Common;
using System.Globalization;
using System.Linq.Dynamic;
using WKG.Tour.Core.Domain;
using Microsoft.Extensions.Options;


namespace WKG.GatewaySSM.Services
{
    public class SSMCoachService : WKLServiceManger, ISSMCoachService
    {
        #region elements
            private readonly string enableDbLog;
        #endregion

        #region Constructor

        public SSMCoachService( IServiceProvider serviceProvider, ILogger<SSMCoachService> logger, IOptions<AppSettings> applicationSettings)
            : base(serviceProvider, logger)
        {
            enableDbLog = applicationSettings.Value.DbAllLog.ToString().ToUpper();
        }
        #endregion

        #region PublicMethods
        public async Task<DbConnectedStationOutput> GetConnectedStationDtlsAsync( SessionInfo sessionInfo, DbConnectedStationInput input )
        {
            bool hasError = false;
            var output = new DbConnectedStationOutput();

            var tasks = new CoachOutput<DbConnectedStnApi>();
            var log = new List<LogDets>();

            try
            {
                var dbParameters = new List<DBParameter>();
                string query = @"SELECT dstrbsn_cnctd_rfrsh_min FROM wkg_cntrl_param_mast; 
                                 SELECT MIN(mod_dttm), GETDATE() FROM wkg_dstrbsn_cnctd_stn_dtls;
                                 SELECT DISTINCT crrg_id FROM wkg_dstrbsn_carriage_dtls 
                                 WHERE act_inact_ind = 1 AND crrg_prod_aval = 1;";

                DataSet ds = await this.DBUtils(true).GetDataSetAsync(query, dbParameters);

                // Extracting refreshMinutes
                int refreshMinutes = ds.Tables[0].Rows.Count > 0 ? Convert.ToInt32(ds.Tables[0].Rows[0][0]) : 0;

                // Extracting lastModifiedDate and currentDate
                DateTime? lastModifiedDate = ds.Tables[1].Rows.Count > 0 ? ds.Tables[1].Rows[0][0] as DateTime? : null;
                string currentDate = ds.Tables[1].Rows.Count > 0 ? ds.Tables[1].Rows[0][1].ToString() : DateTime.UtcNow.ToString("yyyy-MM-dd");

                // Extracting distinct crrg_id values
                List<string> carriageIds = new List<string>();
                if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        if (!DBNull.Value.Equals(row["crrg_id"]))
                        {
                            var crrgIdValue = row["crrg_id"].ToString();
                            carriageIds.Add(crrgIdValue);
                        }
                    }
                }

                // Check if API call is needed
                if (lastModifiedDate == null || (DateTime.Parse(currentDate) - lastModifiedDate.Value).TotalMinutes > refreshMinutes)
                {
                    // var provider = new List<Config>();
                    var configureDetails = this.GetService<ICommonDbConnectServices>();

                    Config providers = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                    var service = this.GetService<Func<Config, IDistribusionCoachService>>()(providers);

                    if (service is ICoachService)
                        tasks = await (service as IDistribusionCoachService).GetConnectedStationDtlsAsync(input);
                    //   output.Errors = tasks.Result?. ?? new List<ConnectedStationError>();
                    var logDetails = this.GetService<ILogDetailsService>();
                    log.AddRange(logDetails.AddLogDetails(tasks?.Log, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));

                    // Truncate table and insert new data if API response exists
                    if (tasks?.Result.Data?.Any() == true)
                    {
                        await this.DBUtils(true).ExecuteSqlCommandAsync("TRUNCATE TABLE wkg_dstrbsn_cnctd_stn_dtls", dbParameters);
                        var insertValueClause = new StringBuilder();
                        var insertParams = new List<DBParameter>();
                        int i = 0;
                        foreach (var station in tasks.Result.Data)
                        {
                            insertValueClause.Append($"(@dprt_stn{i}, @arvl_stn{i},GETDATE()),");
                            insertParams.Add(new DBParameter($"@dprt_stn{i}", station.Relationships.Departure_Station.Data.Id));
                            insertParams.Add(new DBParameter($"@arvl_stn{i}", station.Relationships.Arrival_Station.Data.Id));

                            i++;
                            if (insertParams.Count >= 2000)
                            {
                                insertValueClause.Remove(insertValueClause.Length - 1, 1);
                                string sql = $@"INSERT INTO wkg_dstrbsn_cnctd_stn_dtls (dprt_stn, arvl_stn,mod_dttm) VALUES
                                                {insertValueClause};";
                                await this.DBUtils(true).ExecuteSqlCommandAsync(sql, insertParams);
                                insertValueClause = new StringBuilder();
                                insertParams = new List<DBParameter>();
                                i = 0;
                            }
                        }
                        if (insertParams.Count > 0)
                        {
                            insertValueClause.Remove(insertValueClause.Length - 1, 1);
                            string sql = $@"INSERT INTO wkg_dstrbsn_cnctd_stn_dtls (dprt_stn, arvl_stn,mod_dttm) VALUES
                                                {insertValueClause};";
                            await this.DBUtils(true).ExecuteSqlCommandAsync(sql, insertParams);
                        }
                    }
                }
                dbParameters.Add(new DBParameter("@DepartureStation", input.StnCd));
                var finalQuery = @"SELECT stn.stn_cd, stn.stn_typ, stn.stn_nam 
                                   FROM wkg_dstrbsn_cnctd_stn_dtls cnctd 
                                   INNER JOIN wkg_dstrbsn_loc_stn_dtls stn 
                                   ON stn.stn_cd = cnctd.arvl_stn 
                                   WHERE stn.lang_cd = 'en-gb' AND cnctd.dprt_stn = @DepartureStation
                                   ORDER BY stn.stn_nam";

                DataSet data = await this.DBUtils(true).GetDataSetAsync(finalQuery, dbParameters);

                output.ConnectedStationDtls = new List<ConnectedStationDtls>();
                if (data != null && data.Tables.Count > 0)
                {
                    foreach (DataRow row in data.Tables[0].Rows)
                    {
                        output.ConnectedStationDtls.Add(new ConnectedStationDtls
                        {
                            StationCode = row["stn_cd"] != DBNull.Value ? row["stn_cd"].ToString() : string.Empty,
                            StationType = row["stn_typ"] != DBNull.Value ? row["stn_typ"].ToString() : string.Empty,
                            StationName = row["stn_nam"] != DBNull.Value ? row["stn_nam"].ToString() : string.Empty
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                hasError = true;
                log.Add(new LogDets
                {
                    Log_res = "",
                    Type = "Response",
                    errordtls = ex.Message,
                    Logdt = DateTime.Now
                });

                this.Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Input: {input.ToJsonText()}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    // Insert API request/response logs
                    var logService = this.GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, "SSMCoachService.GetConnectedStationDtlsAsync", log);
                }
            }

            return output;
        }

        // finding trips
        public async Task<DbAvailablityOutput> DBAvailablity( SessionInfo sessionInfo, DbAvailablityInput input )
        {
            bool hasError = false;
            var output = new DbAvailablityOutput();
            var log = new List<LogDets>();
            //var logDetails = GetService<ILogDetailsService>();
            string selector = input.LangCd.Replace('-', '_');
            bool CoachTrainSegregation = true; // if made false then all the trips irrespective of vehicle type will be combined
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                //carrier,facilities,language based on ssm
                var dbParamters = new DBParameters {
                    { "@ssm_id", input.SSMId },
                    { "@lang_cd", input.LangCd },
                    { "@DepStncd", input.DepStncd}, 
                    { "@ArrStncd", input.ArrStncd}};

                StringBuilder query = new StringBuilder();
                query.Append($@"DECLARE @dstrbsn_crrg_ids VARCHAR(MAX);
                                  SELECT @dstrbsn_crrg_ids = STUFF((SELECT ',' + crg.crrg_id FROM wkg_pos_grp_mast grp 
                                  INNER JOIN wkg_pos_ssm_config ssm ON ssm.pos_grp_id = grp.pos_grp_id
                                  INNER JOIN wkg_dstrbsn_carriage_dtls crg ON crg.crrg_id IN (SELECT custpricetype FROM 
                                  dbo.rms_fn_commasplit(ISNULL((SELECT dstrbsn_crrg_ids FROM wkg_pos_grp_mast WHERE pos_grp_id = grp.pos_grp_id),''), ','))
                                  AND crg.lang_cd = 'en-GB' AND crg.crrg_prod_aval = 1 AND crg.act_inact_ind = 1 WHERE ssm.ssm_id = @ssm_id
                                  FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '');
                                  SELECT ISNULL(@dstrbsn_crrg_ids,'') AS dstrbsn_crrg_ids;

                                  SELECT fclt.fclty_id,fclt.fclty_cd,fclt.crrg_id,lang1.{selector} AS nam,lang2.{selector} AS dsc FROM wkg_dstrbsn_carriage_fclty_dtls fclt
                                  INNER JOIN wkg_lang_data lang1 ON fclt.fclty_nam_srl = lang1.data_srl
                                  INNER JOIN wkg_lang_data lang2 ON fclt.fclty_desc_srl = lang2.data_srl
                                  WHERE fclt.crrg_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(@dstrbsn_crrg_ids,''), ','));

                                  SELECT lang.lang_cd AS lang_cd, ISNULL(lang.db_lang_cd,en.db_lang_cd) AS db_lang_cd
                                  FROM (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = @lang_cd) lang 
                                  CROSS JOIN (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = 'en-GB') en;");

                // Based on the combination table, this condition takes multiple departure and arrival codes for a journey,
                // where either the departure or arrival type is 'station'.
                if ((input.DepType.ToUpper() != "CITY" && input.DepType.ToUpper() != "AREA") ||
                    (input.ArrType.ToUpper() != "CITY" && input.ArrType.ToUpper() != "AREA"))
                {
                    query.Append(@$"SELECT TOP 1 LocationTemp.* FROM (
                                  SELECT loc.dprt_stn_cds,loc.arvl_stn_cds, 1 as Sort FROM wkg_dstrbsn_loc_stn_combi_srch_dtls loc
                                  INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @ssm_id
                                  WHERE loc.act_inact_ind = 1 
                                  AND ssm.pos_grp_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.pos_grp_ids, ''), ','))
                                  AND (@DepStncd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.dprt_stn_cds, ''), ','))
                                  AND @ArrStncd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.arvl_stn_cds, ''), ',')))

                                  UNION ALL
                                  SELECT loc.dprt_stn_cds,loc.arvl_stn_cds, 2 as Sort FROM wkg_dstrbsn_loc_stn_combi_srch_dtls loc
                                  INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @ssm_id
                                  WHERE loc.act_inact_ind = 1 
                                  AND ssm.pos_grp_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.pos_grp_ids, ''), ','))
                                  AND @DepStncd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.dprt_stn_cds, ''), ','))
                                  AND loc.arvl_stn_cds IS NULL

                                  UNION ALL
                                  SELECT loc.dprt_stn_cds,loc.arvl_stn_cds, 3 as Sort FROM wkg_dstrbsn_loc_stn_combi_srch_dtls loc
                                  INNER JOIN wkg_pos_ssm_config ssm ON ssm.ssm_id = @ssm_id
                                  WHERE loc.act_inact_ind = 1 
                                  AND ssm.pos_grp_id IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.pos_grp_ids, ''), ','))
                                  AND @ArrStncd IN (SELECT custpricetype FROM dbo.rms_fn_commasplit(ISNULL(loc.arvl_stn_cds, ''), ','))
                                  AND loc.dprt_stn_cds IS NULL) AS LocationTemp ORDER BY LocationTemp.Sort;");
                }

                var dataSet = await DBUtils(true).GetDataSetAsync(query.ToString(), dbParamters);
                // pulling enabled carriers for specified SSMID
                HashSet<string> carriers = dataSet.Tables[0].Rows[0]["dstrbsn_crrg_ids"].ToString().Split(',', StringSplitOptions.RemoveEmptyEntries)
                                           .Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToHashSet();
                // pulling fare features names for multiple language
                var features = dataSet.Tables[1].AsEnumerable().GroupBy(row => row.Field<string>("crrg_id"))
                               .ToDictionary(
                                            g => g.Key,
                                            g => g.Select(row => new FareFeatures
                                            {
                                                Id = row.Field<string>("fclty_id"),
                                                Cd = row.Field<string>("fclty_cd"),
                                                Nam = row.Field<string>("nam"),
                                                Desc = row.Field<string>("dsc")
                                            }).ToList()
                               );
                // pulling locale which is used for Distribusion api call
                string locale = dataSet.Tables[2].Rows[0]["db_lang_cd"].ToString();

                //setting the mutiple departure and arrival station code from the combination table
                if (dataSet?.Tables.Count > 3 && dataSet?.Tables[3]?.Rows?.Count > 0)
                {
                    input.DepStnMultiCd = dataSet.Tables[3].Rows[0]["dprt_stn_cds"].ToString();
                    input.ArrStnMultiCd = dataSet.Tables[3].Rows[0]["arvl_stn_cds"].ToString();
                }

                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);

                    //Availability Api call for distribusion
                    var apiResonse = await service.FindTripsAsync(input, locale);

                    var coachTrips = new List<DbFindResponseData>();
                    var trainTrips = new List<DbFindResponseData>();
                    var coachOnwardTrip = new List<DbFindResponseData>();
                    var coachReturnTrip = new List<DbFindResponseData>();
                    var trainOnwardTrip = new List<DbFindResponseData>();
                    var trainReturnTrip = new List<DbFindResponseData>();
                    if (apiResonse.Status)
                    {
                        DateTime returnDateTime = !string.IsNullOrEmpty(input.RtnDttm) ? DateTime.Parse(input.RtnDttm) : DateTime.Now;
                        var stationsKvp = new Dictionary<string, (string name, string cityCode, string areaCode)>();
                        var cityKvp = new Dictionary<string, string>();
                        var areaKvp = new Dictionary<string, string>();
                        var faresKvp = new Dictionary<string, List<FareClass>>();
                        var segmentsKvp = new Dictionary<string, Segment>();
                        var defaultPaxKvp = new Dictionary<string, string>();
                        var fareClassFeatures = new Dictionary<string, List<string>>();
                        var vehicleTypeFilter = new HashSet<string> { "BUS", "TRAM", "FERRY" }; // this collection allows to collect mulitple vehicle types into coachtrips
                        DbAvailablityProcessIncluded(apiResonse.Result.included, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp, defaultPaxKvp, fareClassFeatures); //include list

                        // filteredTrips contains trip operated by carriers that are configured for the SSMId
                        var filteredTrips = apiResonse.Result.data
                            .Where(trip => carriers.Contains(trip.relationships.marketing_carrier.data.id))
                            .ToList();

                        if (CoachTrainSegregation)
                        {
                            // Group trips by type (coach or train)
                            coachTrips = filteredTrips.Where(trip =>
                                {
                                    var firstSegmentId = trip.relationships.segments.data[0].id;
                                    return vehicleTypeFilter.Contains(segmentsKvp[firstSegmentId].CarrierTyp.ToUpper());
                                }).ToList();

                            trainTrips = filteredTrips.Where(trip =>
                                {
                                    var firstSegmentId = trip.relationships.segments.data[0].id;
                                    return !vehicleTypeFilter.Contains(segmentsKvp[firstSegmentId].CarrierTyp.ToUpper());
                                }).ToList();

                            // Sort coach trips by leg type
                            coachOnwardTrip.AddRange(coachTrips.Where(trip => trip.attributes.leg_type.ToUpper() == "OUTBOUND"));
                            coachReturnTrip.AddRange(coachTrips.Where(trip => trip.attributes.leg_type.ToUpper() != "OUTBOUND" && DateTime.Parse(trip.attributes.departure_time) >= returnDateTime)); //Return date future trips

                            // Sort train trips by leg type
                            trainOnwardTrip.AddRange(trainTrips.Where(trip => trip.attributes.leg_type.ToUpper() == "OUTBOUND"));
                            trainReturnTrip.AddRange(trainTrips.Where(trip => trip.attributes.leg_type.ToUpper() != "OUTBOUND" && DateTime.Parse(trip.attributes.departure_time) >= returnDateTime)); //Return date future trips

                            // Process and add the sorted trips to output
                            if (coachOnwardTrip.Count > 0)
                                output.OnwardCoach = ProcessAndPopulate(coachOnwardTrip, input, isReturn: false, isCoach: true, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp,
                                                 defaultPaxKvp, fareClassFeatures, features);
                            if (coachReturnTrip.Count > 0)
                                output.ReturnCoach = ProcessAndPopulate(coachReturnTrip, input, isReturn: true, isCoach: true, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp,
                                                 defaultPaxKvp, fareClassFeatures, features);

                            if (trainOnwardTrip.Count > 0)
                                output.OnwardTrain = ProcessAndPopulate(trainOnwardTrip, input, isReturn: false, isCoach: false, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp,
                                                 defaultPaxKvp, fareClassFeatures, features);
                            if (trainReturnTrip.Count > 0)
                                output.ReturnTrain = ProcessAndPopulate(trainReturnTrip, input, isReturn: true, isCoach: false, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp,
                                                 defaultPaxKvp, fareClassFeatures, features);
                        }
                        else
                        {
                            // CoachTrainSegregation is false then there is no sorting trips to coach and trains separately, records are moved to OnwardCoach and ReturnCoach
                            coachTrips = filteredTrips;
                            coachOnwardTrip.AddRange(coachTrips.Where(trip => trip.attributes.leg_type.ToUpper() == "OUTBOUND"));
                            coachReturnTrip.AddRange(coachTrips.Where(trip => trip.attributes.leg_type.ToUpper() != "OUTBOUND" && DateTime.Parse(trip.attributes.departure_time) >= returnDateTime));

                            if (coachOnwardTrip.Count > 0)
                                output.OnwardCoach = ProcessAndPopulate(coachOnwardTrip, input, isReturn: false, isCoach: true, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp,
                                                 defaultPaxKvp, fareClassFeatures, features);
                            if (coachReturnTrip.Count > 0)
                                output.ReturnCoach = ProcessAndPopulate(coachReturnTrip, input, isReturn: true, isCoach: true, stationsKvp, cityKvp, areaKvp, faresKvp, segmentsKvp,
                                                 defaultPaxKvp, fareClassFeatures, features);
                        }
                    }
                    else
                    {
                        hasError = true;
                    }
                    apiLog = apiResonse.Log;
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
                output.Errors.Add(new DbAvailablityErrorText { ErrorText = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var logDetails = this.GetService<ILogDetailsService>();
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DBAvailablity)}", log);
                }
            }
            return output;
        }

        // checking for trips vacancy and booking schema
        public async Task<DbVacancyOutput> DbTripVacancy( SessionInfo sessionInfo, DbVacancyInput input )
        {
            bool hasError = false;
            var output = new DbVacancyOutput();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            string selector = input.LangCd.Replace('-', '_');
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var dbParamters = new DBParameters { { "@lang_cd", input.LangCd }, { "@crrg_id", input.CarrierId } };
                string query = $@"SELECT lang.lang_cd AS lang_cd, ISNULL(lang.db_lang_cd,en.db_lang_cd) AS db_lang_cd
                                  FROM (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = @lang_cd) lang 
                                  CROSS JOIN (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = 'en-GB') en;

                                  SELECT excld_id FROM wkg_dstrbsn_extra_fld_excld_lst;

                                  SELECT dif.diffrt_cd,lang.{selector},dif.diffrt_min_age,dif.diffrt_max_age FROM wkg_dstrbsn_carriage_diff_dtls dif
                                  INNER JOIN rps_diffrt_mast mast ON mast.diffrt_cd = dif.wkg_diffrt_cd
                                  INNER JOIN wkg_lang_data lang ON dif.diffrt_nam_srl = lang.data_srl
                                  WHERE dif.crrg_id = @crrg_id AND dif.act_inact_ind = 1 AND dif.diffrt_aval = 1
                                  ORDER BY dif.sort_ordr;";
                var dataSet = await DBUtils(true).GetDataSetAsync(query, dbParamters);
                // locale for distribusion api
                string locale = dataSet.Tables[0].Rows[0].Field<string>("db_lang_cd");
                // booking schema exclude list
                var preConfiguredBookingSchema = dataSet.Tables[1].AsEnumerable().Select(r => r.Field<string>("excld_id")).ToHashSet();
                // differential details for the specified carrier and language
                var differentialDetails = dataSet.Tables[2].AsEnumerable().Select(r => new DbVacancySchema
                {
                    Key = r.Field<string>("diffrt_cd"),
                    Value = r.Field<string>(selector),
                    MinAge = $"{r.Field<byte>("diffrt_min_age")}",
                    MaxAge = $"{r.Field<byte>("diffrt_max_age")}"
                }).ToList();
                // default details that is required per passenger for booking, Values is for fields that is select box
                var passengerDefaultSchema = new List<DbBookingSchemaT> {
                    new DbBookingSchemaT { Key = "first_name", KeyName = "First Name", Values = null },
                    new DbBookingSchemaT { Key = "last_name", KeyName = "Last Name", Values = null },
                    new DbBookingSchemaT { Key = "type", KeyName = "Type", Values = differentialDetails },
                };
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);

                    var onwardInput = new DbVacancyApiInput
                    {
                        marketing_carrier = input.CarrierId,
                        departure_station = input.DepStncd,
                        arrival_station = input.ArrStncd,
                        currency = input.CrncyCd,
                        pax = input.Pax,
                        fare_class = input.FareCd,
                        departure_time = input.DepDttm,
                        arrival_time = input.ArrDttm,
                        pax_type = input.DfltPaxCd,
                        locale = locale
                    };

                    // Determine if return trip is needed
                    bool hasReturnTrip = !string.IsNullOrEmpty(input.RtnDepDttm) && !string.IsNullOrEmpty(input.RtnArrDttm);

                    DbVacancyApiInput returnInput = null;
                    if (hasReturnTrip)
                    {
                        returnInput = new DbVacancyApiInput
                        {
                            marketing_carrier = input.CarrierId,
                            departure_station = input.ArrStncd,
                            arrival_station = input.DepStncd,
                            currency = input.CrncyCd,
                            pax = input.Pax,
                            fare_class = input.FareCd,
                            departure_time = input.RtnDepDttm,
                            arrival_time = input.RtnArrDttm,
                            pax_type = input.DfltPaxCd,
                            locale = locale
                        };
                    }

                    // Start all tasks concurrently
                    var bookingSchemaTask = service.BookingSchemaAsync(input.CarrierId);
                    var onwardTask = service.TripVacancyAsync(onwardInput);
                    var returnTask = hasReturnTrip ? service.TripVacancyAsync(returnInput) : null;

                    // Await all tasks concurrently
                    if (hasReturnTrip)
                        await Task.WhenAll(bookingSchemaTask, onwardTask, returnTask).ConfigureAwait(false);
                    else
                        await Task.WhenAll(bookingSchemaTask, onwardTask).ConfigureAwait(false);

                    // Process results
                    if (onwardTask.Result.Status && onwardTask.Result.Result.data.attributes.vacant)
                    {
                        // Add booking schema only once
                        var mandatoryAttributes = bookingSchemaTask.Result.Result.data.attributes.mandatory;

                        // populating booking schema for root retrieved from api but skipping those that are in exclude list and known fields
                        var rootEntries = mandatoryAttributes
                            .Where(r => !r.Contains("passengers[].") &&
                                        !preConfiguredBookingSchema.Contains(r) &&
                                        !General.DistribusionBookingSchema.KnownFields.Contains(r))
                            .Select(r => new DbBookingSchemaT { Key = r, KeyName = string.Join(' ', r.Split('_').Select(CapitalizeFirstLetter)), Values = null });

                        // populating booking schema for passengers retrieved from api but skipping those that are in exclude list
                        var passengerEntries = mandatoryAttributes
                            .Where(r => r.Contains("passengers[].") && !preConfiguredBookingSchema.Contains(r))
                            .Select(r =>
                            {
                                var cleanedKey = r.Replace("passengers[].", "");
                                return new DbBookingSchemaT
                                {
                                    Key = cleanedKey,
                                    KeyName = string.Join(' ', cleanedKey.Split('_').Select(CapitalizeFirstLetter)),
                                    Values = null
                                };
                            });

                        output.BkngSchma.BkngDtls.AddRange(rootEntries);
                        output.BkngSchma.PsngrDtls = passengerDefaultSchema;
                        output.BkngSchma.PsngrDtls.AddRange(passengerEntries);

                        // Process onward trip
                        output.Onward = new DbVacancyPerTrip
                        {
                            Vacant = onwardTask.Result.Result.data.attributes.vacant,
                            TtlPrice = (onwardTask.Result.Result.data.attributes.total_price / 100).ToString("F2"),
                            // "ProcessVancancyAncillaries" is written just to make output processing reusable for return trip
                            Extras = ProcessVancancyAncillaries(
                                onwardTask.Result.Result.included,
                                onwardTask.Result.Result.data.relationships.ancillary_options.data)
                        };

                        // Add onward vacancy Api logs
                        apiLog.AddRange(onwardTask.Result.Log);

                        // Process return trip if it exists and was successful
                        if (hasReturnTrip && returnTask.Result.Status && returnTask.Result.Result.data.attributes.vacant)
                        {
                            output.Return = new DbVacancyPerTrip
                            {
                                Vacant = returnTask.Result.Result.data.attributes.vacant,
                                TtlPrice = (returnTask.Result.Result.data.attributes.total_price / 100).ToString("F2"),
                                Extras = ProcessVancancyAncillaries(
                                    returnTask.Result.Result.included,
                                    returnTask.Result.Result.data.relationships.ancillary_options.data)
                            };

                            // Add return vacancy Api logs
                            apiLog.AddRange(returnTask.Result.Log);
                        }
                        else if (hasReturnTrip)
                        {
                            // in case of api error for return trip ot return trip not vacant when onward trip is vacant
                            output.Onward = null;
                            output.BkngSchma = null;
                            output.Errors.Add(new DbVacancyErrorText { ErrorText = string.IsNullOrEmpty(returnTask.Result.Error) ? "Inbound Trip Unavailable" : returnTask.Result.Error });
                            hasError = true;
                        }
                    }
                    else
                    {
                        // in case of api error for onward trip or onward trip not vacant irrespective of return trip being vacant
                        output.BkngSchma = null;
                        output.Errors.Add(new DbVacancyErrorText { ErrorText = string.IsNullOrEmpty(onwardTask.Result.Error) ? "Outbound Trip Unavailable" : onwardTask.Result.Error });
                        hasError = true;
                    }

                    // Always add booking schema logs
                    apiLog.AddRange(bookingSchemaTask.Result.Log);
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
                output.Errors.Add(new DbVacancyErrorText { ErrorText = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DbTripVacancy)}", log);
                }
            }
            return output;
        }

        // trips reservation and storing users data for booking
        public async Task<DbReservationOutput> DbTripReservation( SessionInfo sessionInfo, DbReservationInput input )
        {
            bool hasError = false;
            var output = new DbReservationOutput();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var dbParamters = new DBParameters { { "@lang_cd", input.LangCd } };
                string query = $@"SELECT lang.lang_cd AS lang_cd, ISNULL(lang.db_lang_cd,en.db_lang_cd) AS db_lang_cd
                                  FROM (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = @lang_cd) lang 
                                  CROSS JOIN (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = 'en-GB') en;";
                // pulling distribusion locale code from respective language code
                string locale = await DBUtils(true).GetEntityDataAsync(query, dbParamters, r => r.GetValue<string>("db_lang_cd"));
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                    bool hasReturnTrip = !string.IsNullOrEmpty(input.RtnDepDttm) && !string.IsNullOrEmpty(input.RtnArrDttm);
                    DbReservationApiInput returnReservationInput = null;
                    bool isError = false;
                    // reservation api input
                    var onwardReservationInput = new DbReservationApiInput
                    {
                        marketing_carrier = input.CarrierId,
                        departure_station = input.DepStncd,
                        arrival_station = input.ArrStncd,
                        departure_time = input.DepDttm,
                        arrival_time = input.ArrDttm,
                        currency = input.CrncyCd,
                        locale = locale,
                        fare_class = input.FareCd,
                        passengers = input.Psngers.SelectMany(p => p.Flds).Where(f => f.FldId.Equals("TYPE", StringComparison.OrdinalIgnoreCase))
                                     .Select(f => new DbReservationApiInputPassenger
                                     {
                                         type = f.FldVal
                                     })
                                     .ToList()
                    };
                    // the extras selected by user should be per passenger, round robin distribusion for distributing extras to passengers
                    if (input.OnwardExtras != null && input.OnwardExtras.Count > 0)
                    {
                        var extrasQueue = new Queue<DbReservationApiInputPassengerAncillary>(
                            input.OnwardExtras.SelectMany(extra => Enumerable.Repeat(new DbReservationApiInputPassengerAncillary
                            {
                                code = extra.FldId,
                                quantity = 1,
                                price = (int)(decimal.Parse(extra.FldPrcPerQnty) * 100)
                            }, extra.FldQnty))
                        );

                        int passengerIndex = 0;
                        while (extrasQueue.Count > 0 && passengerIndex < onwardReservationInput.passengers.Count)
                        {
                            onwardReservationInput.passengers[passengerIndex].ancillaries.Add(extrasQueue.Dequeue());
                            passengerIndex = (passengerIndex + 1) % onwardReservationInput.passengers.Count;
                        }
                    }

                    if (hasReturnTrip)
                    {
                        // if RtnDepDttm and RtnArrDttm from input is null or empty
                        returnReservationInput = new DbReservationApiInput
                        {
                            marketing_carrier = input.CarrierId,
                            departure_station = input.ArrStncd,
                            arrival_station = input.DepStncd,
                            departure_time = input.RtnDepDttm,
                            arrival_time = input.RtnArrDttm,
                            currency = input.CrncyCd,
                            locale = locale,
                            fare_class = input.FareCd,
                            passengers = input.Psngers.SelectMany(p => p.Flds).Where(f => f.FldId.Equals("TYPE", StringComparison.OrdinalIgnoreCase))
                                     .Select(f => new DbReservationApiInputPassenger
                                     {
                                         type = f.FldVal
                                     })
                                     .ToList()
                        };
                        // same round robin distribusion
                        if (input.ReturnExtras != null && input.ReturnExtras.Count > 0)
                        {
                            var extrasQueue = new Queue<DbReservationApiInputPassengerAncillary>(
                                input.ReturnExtras.SelectMany(extra => Enumerable.Repeat(new DbReservationApiInputPassengerAncillary
                                {
                                    code = extra.FldId,
                                    quantity = 1,
                                    price = (int)(decimal.Parse(extra.FldPrcPerQnty) * 100)
                                }, extra.FldQnty))
                            );

                            int passengerIndex = 0;
                            while (extrasQueue.Count > 0 && passengerIndex < returnReservationInput.passengers.Count)
                            {
                                returnReservationInput.passengers[passengerIndex].ancillaries.Add(extrasQueue.Dequeue());
                                passengerIndex = (passengerIndex + 1) % returnReservationInput.passengers.Count;
                            }
                        }
                    }
                    // starting reservation for onward and return concurrently
                    var onwardReservationTask = service.TripReservationAsync(onwardReservationInput);
                    var returnReservationTask = hasReturnTrip ? service.TripReservationAsync(returnReservationInput) : null;

                    // awaiting tasks concurrently
                    if (hasReturnTrip)
                        await Task.WhenAll(onwardReservationTask, returnReservationTask).ConfigureAwait(false);
                    else
                        await onwardReservationTask.ConfigureAwait(false);

                    var onwardReservation = new DbReservationApiOutput();
                    var returnReservation = new DbReservationApiOutput();

                    if (onwardReservationTask.Result.Status)
                    {
                        onwardReservation = onwardReservationTask.Result.Result;

                        output.Onward = new DbTripReservation
                        {
                            RsrvId = onwardReservation.data.id,
                            TotalPrice = (onwardReservation.data.attributes.total_price / 100).ToString("F2"),
                            RsrvSts = true,
                        };

                        if (hasReturnTrip && returnReservationTask.Result.Status)
                        {
                            returnReservation = returnReservationTask.Result.Result;
                            output.Return = new DbTripReservation
                            {
                                RsrvId = returnReservation.data.id,
                                TotalPrice = (returnReservation.data.attributes.total_price / 100).ToString("F2"),
                                RsrvSts = true,
                            };
                            apiLog.AddRange(returnReservationTask.Result.Log);
                        }
                        else if (hasReturnTrip)
                        {
                            hasError = true;
                            output.Onward = new DbTripReservation { RsrvSts = false, RsrvError = string.Empty };
                            output.Return = new DbTripReservation { RsrvSts = false, RsrvError = returnReservationTask.Result.Error };
                            /* reservation for onward is success but reservation for return has failed, in that case
                             * reservation for onward is canceled so that user can immediatly book the same availablity
                             * else reservation takes 10 mins to expire, the reservation cancelation is fired and forgot
                             * so the response is returned without waiting for cancelation to be resolved
                             */
                            _ = service.TripReservationCancelationAsync(onwardReservationTask.Result.Result.data.id);
                            apiLog.AddRange(returnReservationTask.Result.Log);
                            isError = true;
                        }

                    }
                    else
                    {
                        hasError = true;
                        output.Onward = new DbTripReservation { RsrvSts = false, RsrvError = onwardReservationTask.Result.Error };
                        output.Return = new DbTripReservation { RsrvSts = false, RsrvError = string.Empty };
                        /* reservation for onward is failed but reservation for return has succeeded, in that case
                         * reservation for return is canceled so that user can immediatly book the same availablity
                         * else reservation takes 10 mins to expire, the reservation cancelation is fired and forgot
                         * so the response is returned without waiting for cancelation to be resolved
                         */
                        if (returnReservationTask != null && returnReservationTask.Result.Status)
                            _ = service.TripReservationCancelationAsync(returnReservationTask.Result.Result.data.id);
                        isError = true;
                    }
                    apiLog.AddRange(onwardReservationTask.Result.Log);

                    if (!isError)
                    {
                        // if reservation is succeeded for both onward and return(if exists)
                        decimal extraSum = input.OnwardExtras.Sum(r => decimal.Parse(r.FldPrcPerQnty) * r.FldQnty);
                        decimal reservationPrice = onwardReservation.data.attributes.total_price / 100;
                        int paxCount = input.Psngers.Count();
                        var reservationDbParams = new DBParameters();
                        reservationDbParams.Add("@rsvn_id", onwardReservation.data.id);
                        reservationDbParams.Add("@rsvn_stat", onwardReservation.data.attributes.state.ToUpper());
                        reservationDbParams.Add("@crrg_id", input.CarrierId);
                        reservationDbParams.Add("@crrg_vhcl_typ", input.CarrierTyp);
                        reservationDbParams.Add("@dprt_stn", input.DepStncd);
                        reservationDbParams.Add("@arvl_stn", input.ArrStncd);
                        reservationDbParams.Add("@dprt_dttm", input.DepDttm);
                        reservationDbParams.Add("@arvl_dttm", input.ArrDttm);
                        reservationDbParams.Add("@fare_cd", input.FareCd);
                        reservationDbParams.Add("@fare_nam", input.FareNam);
                        reservationDbParams.Add("@rsvn_tot", reservationPrice);
                        reservationDbParams.Add("@rsvn_psngr_tot", reservationPrice - extraSum);
                        reservationDbParams.Add("@rsvn_psngr_pax", paxCount);
                        reservationDbParams.Add("@rsvn_extra_tot", extraSum);
                        reservationDbParams.Add("@bkng_amndbl", input.OnwardAmendable ?? false);
                        reservationDbParams.Add("@tckt_avlbl", input.OnwardTicketsLeft ?? 0);
                        var reservationValueClause = new StringBuilder(@"(@rsvn_id,@rsvn_stat,GETDATE(),@crrg_id,@crrg_vhcl_typ,@dprt_stn,@arvl_stn,
                                                                          @dprt_dttm,@arvl_dttm,NULL,NULL,@fare_cd,@fare_nam,@bkng_amndbl,@tckt_avlbl,
                                                                          @rsvn_tot,@rsvn_psngr_tot,@rsvn_psngr_pax,@rsvn_extra_tot)");
                        var passengerValueClause = new StringBuilder();
                        int i = 0;
                        foreach (var passenger in input.Psngers)
                        {
                            int j = 0;
                            foreach (var fields in passenger.Flds)
                            {
                                reservationDbParams.Add($"@psngr_no{i}{j}", passenger.PsngrSrl);
                                reservationDbParams.Add($"@fld_id{i}{j}", fields.FldId);
                                reservationDbParams.Add($"@fld_val{i}{j}", fields.FldVal);
                                reservationDbParams.Add($"@fld_txt{i}{j}", fields.FldTxt);
                                passengerValueClause.Append($"(@rsvn_id,@psngr_no{i}{j},@fld_id{i}{j},@fld_val{i}{j},@fld_txt{i}{j}),");
                                j++;
                            }
                            i++;
                        }
                        var bookingDetailsValueClause = new StringBuilder();
                        foreach (var bkngDtl in input.BkngDtls)
                        {
                            reservationDbParams.Add($"@bkng_fld_id{i}", bkngDtl.FldId);
                            reservationDbParams.Add($"@bkng_fld_val{i}", bkngDtl.FldVal);
                            reservationDbParams.Add($"@bkng_fld_txt{i}", bkngDtl.FldTxt);
                            bookingDetailsValueClause.Append($"(@rsvn_id,@bkng_fld_id{i},@bkng_fld_val{i},@bkng_fld_txt{i}),");
                            i++;
                        }
                        var onwardExtrasValueClause = new StringBuilder();
                        if (input.OnwardExtras != null)
                        {
                            foreach (var extra in input.OnwardExtras)
                            {
                                reservationDbParams.Add($"@extra_fld_id{i}", extra.FldId);
                                reservationDbParams.Add($"@extra_fld_qty{i}", extra.FldQnty);
                                reservationDbParams.Add($"@extra_fld_txt{i}", extra.FldTxt);
                                reservationDbParams.Add($"@extra_fld_prc_per_qty{i}", extra.FldPrcPerQnty);
                                onwardExtrasValueClause.Append($"(@rsvn_id,@extra_fld_id{i},@extra_fld_qty{i},@extra_fld_txt{i},@extra_fld_prc_per_qty{i}),");
                                i++;
                            }
                            if (onwardExtrasValueClause.Length > 0) onwardExtrasValueClause.Remove(onwardExtrasValueClause.Length - 1, 1);
                        }
                        var segmentValueClause = new StringBuilder();
                        foreach (var segment in input.OnwardSgmnts)
                        {
                            reservationDbParams.Add($"@sgmnt_srl{i}", segment.SgmntSrl);
                            reservationDbParams.Add($"@crrg_id{i}", segment.CarrierId);
                            reservationDbParams.Add($"@crrg_vhcl_typ{i}", segment.CarrierTyp);
                            reservationDbParams.Add($"@dprt_stn{i}", segment.DprtStnCd);
                            reservationDbParams.Add($"@arvl_stn{i}", segment.ArvlStnCd);
                            reservationDbParams.Add($"@dprt_dttm{i}", segment.DprtDttm);
                            reservationDbParams.Add($"@arvl_dttm{i}", segment.ArvlDttm);
                            reservationDbParams.Add($"@wait_tm_hr{i}", segment?.WtTm?.Hrs);
                            reservationDbParams.Add($"@wait_tm_min{i}", segment?.WtTm?.Mnts);
                            segmentValueClause.Append($@"(@rsvn_id,@sgmnt_srl{i},@crrg_id{i},@crrg_vhcl_typ{i},@dprt_stn{i},@arvl_stn{i},@dprt_dttm{i},
                                                              @arvl_dttm{i},@wait_tm_hr{i},@wait_tm_min{i}),");
                            i++;
                        }
                        var featuresValueClause = new StringBuilder();
                        int t = 1;
                        if (input.OnwardFrClsFtrs != null)
                        {
                            foreach (var feature in input.OnwardFrClsFtrs)
                            {
                                reservationDbParams.Add($"@sgmnt_srl{i}", t);
                                reservationDbParams.Add($"@ftrs_id{i}", feature.Id);
                                reservationDbParams.Add($"@ftrs_cd{i}", feature.Cd);
                                reservationDbParams.Add($"@ftrs_nam{i}", feature.Nam);
                                reservationDbParams.Add($"@ftrs_desc{i}", feature.Desc);
                                featuresValueClause.Append($@"(@rsvn_id,@sgmnt_srl{i},@ftrs_id{i},@ftrs_cd{i},@ftrs_nam{i},@ftrs_desc{i}),");
                                t++;
                                i++;
                            }
                        }
                        if (output.Return != null)
                        {
                            decimal extraSumRtn = input.ReturnExtras.Sum(r => decimal.Parse(r.FldPrcPerQnty) * r.FldQnty);
                            decimal reservationPriceRtn = returnReservation.data.attributes.total_price / 100;
                            reservationDbParams.Add("@rsvn_id_rtn", returnReservation.data.id);
                            reservationDbParams.Add("@rsvn_stat_rtn", returnReservation.data.attributes.state.ToUpper());
                            reservationDbParams.Add("@crrg_id_rtn", input.CarrierId);
                            reservationDbParams.Add("@crrg_vhcl_typ_rtn", input.CarrierTyp);
                            reservationDbParams.Add("@dprt_stn_rtn", input.ArrStncd);
                            reservationDbParams.Add("@arvl_stn_rtn", input.DepStncd);
                            reservationDbParams.Add("@rtrn_dprt_dttm", input.RtnDepDttm);
                            reservationDbParams.Add("@rtrn_arvl_dttm", input.RtnArrDttm);
                            reservationDbParams.Add("@fare_cd_rtn", input.FareCd);
                            reservationDbParams.Add("@fare_nam_rtn", input.FareNam);
                            reservationDbParams.Add("@rsvn_tot_rtn", reservationPriceRtn);
                            reservationDbParams.Add("@rsvn_psngr_tot_rtn", reservationPriceRtn - extraSumRtn);
                            reservationDbParams.Add("@rsvn_psngr_pax_rtn", paxCount);
                            reservationDbParams.Add("@rsvn_extra_tot_rtn", extraSumRtn);
                            reservationDbParams.Add("@bkng_amndbl_rtn", input.ReturnAmendable ?? false);
                            reservationDbParams.Add("@tckt_avlbl_rtn", input.ReturnTicketsLeft ?? 0);
                            reservationValueClause.Append(@",(@rsvn_id_rtn,@rsvn_stat_rtn,GETDATE(),@crrg_id_rtn,@crrg_vhcl_typ_rtn,@dprt_stn_rtn,@arvl_stn_rtn,
                                                             NULL,NULL,@rtrn_dprt_dttm,@rtrn_arvl_dttm,@fare_cd_rtn,@fare_nam_rtn,@bkng_amndbl_rtn,@tckt_avlbl_rtn,
                                                             @rsvn_tot_rtn,@rsvn_psngr_tot_rtn,@rsvn_psngr_pax_rtn,@rsvn_extra_tot_rtn)");

                            foreach (var passenger in input.Psngers)
                            {
                                int j = 0;
                                foreach (var fields in passenger.Flds)
                                {
                                    reservationDbParams.Add($"@psngr_no_rtn{i}{j}", passenger.PsngrSrl);
                                    reservationDbParams.Add($"@fld_id_rtn{i}{j}", fields.FldId);
                                    reservationDbParams.Add($"@fld_val_rtn{i}{j}", fields.FldVal);
                                    reservationDbParams.Add($"@fld_txt_rtn{i}{j}", fields.FldTxt);
                                    passengerValueClause.Append($"(@rsvn_id_rtn,@psngr_no_rtn{i}{j},@fld_id_rtn{i}{j},@fld_val_rtn{i}{j},@fld_txt_rtn{i}{j}),");
                                    j++;
                                }
                                i++;
                            }
                            foreach (var bkngDtl in input.BkngDtls)
                            {
                                reservationDbParams.Add($"@bkng_fld_id_rtn{i}", bkngDtl.FldId);
                                reservationDbParams.Add($"@bkng_fld_val_rtn{i}", bkngDtl.FldVal);
                                reservationDbParams.Add($"@bkng_fld_txt_rtn{i}", bkngDtl.FldTxt);
                                bookingDetailsValueClause.Append($"(@rsvn_id_rtn,@bkng_fld_id_rtn{i},@bkng_fld_val_rtn{i},@bkng_fld_txt_rtn{i}),");
                                i++;
                            }
                            var returnExtrasValueClause = new StringBuilder();
                            if (input.ReturnExtras != null)
                            {
                                foreach (var extra in input.ReturnExtras)
                                {
                                    reservationDbParams.Add($"@extra_fld_id_rtn{i}", extra.FldId);
                                    reservationDbParams.Add($"@extra_fld_qty_rtn{i}", extra.FldQnty);
                                    reservationDbParams.Add($"@extra_fld_txt_rtn{i}", extra.FldTxt);
                                    reservationDbParams.Add($"@extra_fld_prc_per_qty_rtn{i}", extra.FldPrcPerQnty);
                                    returnExtrasValueClause.Append($"(@rsvn_id_rtn,@extra_fld_id_rtn{i},@extra_fld_qty_rtn{i},@extra_fld_txt_rtn{i},@extra_fld_prc_per_qty_rtn{i}),");
                                    i++;
                                }
                                if (returnExtrasValueClause.Length > 0) returnExtrasValueClause.Remove(returnExtrasValueClause.Length - 1, 1);
                            }
                            if (returnExtrasValueClause.Length > 0)
                                onwardExtrasValueClause.Append($",{returnExtrasValueClause}");

                            foreach (var segment in input.ReturnSgmnts)
                            {
                                reservationDbParams.Add($"@sgmnt_srl_rtn{i}", segment.SgmntSrl);
                                reservationDbParams.Add($"@crrg_id_rtn{i}", segment.CarrierId);
                                reservationDbParams.Add($"@crrg_vhcl_typ_rtn{i}", segment.CarrierTyp);
                                reservationDbParams.Add($"@dprt_stn_rtn{i}", segment.DprtStnCd);
                                reservationDbParams.Add($"@arvl_stn_rtn{i}", segment.ArvlStnCd);
                                reservationDbParams.Add($"@dprt_dttm_rtn{i}", segment.DprtDttm);
                                reservationDbParams.Add($"@arvl_dttm_rtn{i}", segment.ArvlDttm);
                                reservationDbParams.Add($"@wait_tm_hr_rtn{i}", segment?.WtTm?.Hrs);
                                reservationDbParams.Add($"@wait_tm_min_rtn{i}", segment?.WtTm?.Mnts);
                                segmentValueClause.Append($@"(@rsvn_id_rtn,@sgmnt_srl_rtn{i},@crrg_id_rtn{i},@crrg_vhcl_typ_rtn{i},@dprt_stn_rtn{i},@arvl_stn_rtn{i},@dprt_dttm_rtn{i},
                                                              @arvl_dttm_rtn{i},@wait_tm_hr_rtn{i},@wait_tm_min_rtn{i}),");
                                i++;
                            }
                            if (input.ReturnFrClsFtrs != null)
                            {
                                t = 1;
                                foreach (var feature in input.ReturnFrClsFtrs)
                                {
                                    reservationDbParams.Add($"@sgmnt_srl_rtn{i}", t);
                                    reservationDbParams.Add($"@ftrs_id_rtn{i}", feature.Id);
                                    reservationDbParams.Add($"@ftrs_cd_rtn{i}", feature.Cd);
                                    reservationDbParams.Add($"@ftrs_nam_rtn{i}", feature.Nam);
                                    reservationDbParams.Add($"@ftrs_desc_rtn{i}", feature.Desc);
                                    featuresValueClause.Append($@"(@rsvn_id_rtn,@sgmnt_srl_rtn{i},@ftrs_id_rtn{i},@ftrs_cd_rtn{i},@ftrs_nam_rtn{i},@ftrs_desc_rtn{i}),");
                                    t++;
                                    i++;
                                }
                            }
                        }
                        if (passengerValueClause.Length > 0) passengerValueClause.Remove(passengerValueClause.Length - 1, 1);
                        if (bookingDetailsValueClause.Length > 0) bookingDetailsValueClause.Remove(bookingDetailsValueClause.Length - 1, 1);
                        if (segmentValueClause.Length > 0) segmentValueClause.Remove(segmentValueClause.Length - 1, 1);
                        if (featuresValueClause.Length > 0) featuresValueClause.Remove(featuresValueClause.Length - 1, 1);
                        string finalQuery = $@"INSERT INTO wkg_dstrbsn_rsvn_dtls (rsvn_id,rsvn_stat,rsvn_crtd_dttm,crrg_id,crrg_vhcl_typ,dprt_stn,arvl_stn,dprt_dttm,arvl_dttm,rtrn_dprt_dttm,rtrn_arvl_dttm,fare_cd,fare_nam,bkng_amndbl,tckt_avlbl,
                                              rsvn_tot,rsvn_psngr_tot,rsvn_psngr_pax,rsvn_extra_tot) VALUES {reservationValueClause};

                                              INSERT INTO wkg_dstrbsn_rsvn_psngr_dtls (rsvn_id,psngr_no,fld_id,fld_val,fld_txt) VALUES {passengerValueClause};

                                              {(bookingDetailsValueClause.Length > 0 ?
                                              $"INSERT INTO wkg_dstrbsn_rsvn_bkng_dtls (rsvn_id,fld_id,fld_val,fld_txt) VALUES {bookingDetailsValueClause};"
                                              : string.Empty)}

                                              {(onwardExtrasValueClause.Length > 0 ?
                                              $"INSERT INTO wkg_dstrbsn_rsvn_extra_dtls (rsvn_id,fld_id,fld_qty,fld_txt,fld_prc_per_qty) VALUES {onwardExtrasValueClause};"
                                              : string.Empty)}

                                              {(segmentValueClause.Length > 0 ?
                                              $@"INSERT INTO wkg_dstrbsn_rsvn_sgmnt_dtls (rsvn_id,sgmnt_srl,crrg_id,crrg_vhcl_typ,dprt_stn,arvl_stn,dprt_dttm,
                                                 arvl_dttm,wait_tm_hr,wait_tm_min) VALUES {segmentValueClause};"
                                              : string.Empty)}

                                              {(featuresValueClause.Length > 0 ?
                                              $@"INSERT INTO wkg_dstrbsn_rsvn_ftrs (rsvn_id,ftrs_srl,ftrs_id,ftrs_cd,ftrs_nam,ftrs_desc)
                                                 VALUES {featuresValueClause};"
                                              : string.Empty)}

                                              ";

                        using (var dbService = GetDBService(true))
                        {
                            using (var dbTran = dbService.BeginTransaction())
                            {
                                try
                                {
                                    await dbService.ExecuteSqlCommandAsync(finalQuery, reservationDbParams);
                                    dbTran.Commit();
                                }
                                catch (Exception ex)
                                {
                                    try
                                    {
                                        if (output.Onward != null && !string.IsNullOrEmpty(output.Onward.RsrvId))
                                            _ = service.TripReservationCancelationAsync(output.Onward.RsrvId);
                                        if (output.Return != null && !string.IsNullOrEmpty(output.Return.RsrvId))
                                            _ = service.TripReservationCancelationAsync(output.Return.RsrvId);
                                        dbTran.Rollback();
                                    }
                                    catch (Exception ex1)
                                    {
                                        Logger.LogError(ex1, $"Method: {nameof(DbTripReservation)}. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                                    }
                                    hasError = true;
                                    output.Onward = null;
                                    output.Return = null;
                                    output.Errors.Add(new DbReservationError { ErrorText = $"Internal Server Error: {ex.Message}" });
                                    Logger.LogError(ex, $"Method: {nameof(DbTripReservation)}. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                                }
                            }
                        }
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
                output.Errors.Add(new DbReservationError { ErrorText = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DbTripReservation)}", log);
                }
            }

            return output;
        }

        // trip reservation cancellation when user deliberatly wants to goes to previous step
        public async Task<DbReservationCancelOuput> DBReservationCancel( SessionInfo sessionInfo, DbReservationCancelInput input )
        {
            bool hasError = false;
            var output = new DbReservationCancelOuput();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                    // starting reservation cancellation for onward and return concurrently
                    var onwardTask = service.TripReservationCancelationAsync(input.OnwardRsrvId);
                    var returnTask = string.IsNullOrEmpty(input.ReturnRsrvId) ? null : service.TripReservationCancelationAsync(input.ReturnRsrvId);
                    // awaiting tasks concurrently
                    if (returnTask == null)
                        await onwardTask.ConfigureAwait(false);
                    else
                        await Task.WhenAll(onwardTask, returnTask).ConfigureAwait(false);

                    if (onwardTask.Result.Status && onwardTask.Result.Result.data.attributes.state.ToUpper() == "CANCELLED")
                    {
                        output.Onward = new DbReservationCancelObj
                        {
                            CancellationStatus = true,
                            CancellationError = string.Empty
                        };
                    }
                    else
                    {
                        hasError = true;
                        output.Onward = new DbReservationCancelObj
                        {
                            CancellationStatus = false,
                            CancellationError = string.IsNullOrEmpty(onwardTask.Result.Error) ? "Reservation Expired" : onwardTask.Result.Error
                        };
                    }
                    if (!string.IsNullOrEmpty(input.ReturnRsrvId) && returnTask.Result.Status && returnTask.Result.Result.data.attributes.state.ToUpper() == "CANCELLED")
                    {
                        output.Return = new DbReservationCancelObj
                        {
                            CancellationStatus = true,
                            CancellationError = string.Empty
                        };
                        apiLog.AddRange(returnTask.Result.Log);
                    }
                    else if (!string.IsNullOrEmpty(input.ReturnRsrvId))
                    {
                        hasError = true;
                        output.Return = new DbReservationCancelObj
                        {
                            CancellationStatus = false,
                            CancellationError = string.IsNullOrEmpty(returnTask.Result.Error) ? "Reservation Expired" : returnTask.Result.Error
                        };
                        apiLog.AddRange(returnTask.Result.Log);
                    }
                    // updating table
                    var dbParamters = new DBParameters { { "@rsvn_cncl_rsn", input.Reason } };
                    var query = new StringBuilder();
                    if (output.Onward.CancellationStatus)
                    {
                        dbParamters.Add("@rsvn_id", input.OnwardRsrvId);
                        query.Append(@"UPDATE wkg_dstrbsn_rsvn_dtls SET rsvn_cncl_dttm = GETDATE(), rsvn_cncl_rsn = @rsvn_cncl_rsn WHERE rsvn_id = @rsvn_id;");
                    }
                    if (output?.Return?.CancellationStatus ?? false)
                    {
                        dbParamters.Add("@rsvn_id_rtn", input.ReturnRsrvId);
                        query.Append(@"UPDATE wkg_dstrbsn_rsvn_dtls SET rsvn_cncl_dttm = GETDATE(), rsvn_cncl_rsn = @rsvn_cncl_rsn WHERE rsvn_id = @rsvn_id_rtn;");
                    }

                    using (var dbService = GetDBService(true))
                    {
                        using (var dbTran = dbService.BeginTransaction())
                        {
                            try
                            {
                                await dbService.ExecuteSqlCommandAsync(query.ToString(), dbParamters);
                                dbTran.Commit();
                            }
                            catch (Exception ex)
                            {
                                try
                                {
                                    output.Errors.Add(new DbReservationError { ErrorText = ex.Message });
                                    dbTran.Rollback();
                                }
                                catch (Exception ex1)
                                {
                                    output.Errors.Add(new DbReservationError { ErrorText = ex1.Message });
                                    Logger.LogError(ex1, $"Method: {nameof(DbTripReservation)}. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                                }
                                hasError = true;
                                Logger.LogError(ex, $"Method: {nameof(DbTripReservation)}. Session: {sessionInfo?.ToJsonText()}. Input: {input?.ToJsonText()}");
                            }
                        }
                    }
                    apiLog.AddRange(onwardTask.Result.Log);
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
                output.Errors.Add(new DbReservationError { ErrorText = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DBReservationCancel)}", log);
                }
            }
            return output;
        }

        // trip booking after reservation and payment
        public async Task<SuppOutput> DBBooking( SessionInfo sessionInfo, DbBookingDtls input, string Poscd, string SSMId, string Language, string Currency )
        {
            bool hasError = false;
            var output = new SuppOutput();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                    var dbParamters = new DBParameters { { "@lang_cd", Language }, { "@rsvn_id", input.RsvnId } };
                    string query = $@"SELECT lang.lang_cd AS lang_cd, ISNULL(lang.db_lang_cd,en.db_lang_cd) AS db_lang_cd
                                  FROM (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = @lang_cd) lang 
                                  CROSS JOIN (SELECT * FROM wkg_pos_accptd_lang WHERE lang_cd = 'en-GB') en;

                                  SELECT rsvn_id, crrg_id, dprt_stn,arvl_stn,dprt_dttm,arvl_dttm,rtrn_dprt_dttm,rtrn_arvl_dttm,fare_cd,rsvn_tot 
                                  FROM wkg_dstrbsn_rsvn_dtls WHERE rsvn_id = @rsvn_id;

                                  SELECT rsvn_id,fld_id,fld_val FROM wkg_dstrbsn_rsvn_psngr_dtls WHERE rsvn_id = @rsvn_id ORDER BY psngr_no;

                                  SELECT rsvn_id,fld_id,fld_val FROM wkg_dstrbsn_rsvn_bkng_dtls WHERE rsvn_id = @rsvn_id;

                                  SELECT excld_id,excld_dflt_val FROM wkg_dstrbsn_extra_fld_excld_lst;";

                    var dataSet = await DBUtils(true).GetDataSetAsync(query, dbParamters);
                    string locale = dataSet.Tables[0].Rows[0].Field<string>("db_lang_cd");
                    // pulling trip details saved during reservation step
                    var reservationDtlsKvp = dataSet.Tables[1].AsEnumerable().ToDictionary
                        (
                            r => r.Field<string>("rsvn_id"),
                            r => new wkg_dstrbsn_rsvn_dtls
                            {
                                crrg_id = r.Field<string>("crrg_id"),
                                dprt_stn = r.Field<string>("dprt_stn"),
                                arvl_stn = r.Field<string>("arvl_stn"),
                                dprt_dttm = r.Field<string>("dprt_dttm"),
                                arvl_dttm = r.Field<string>("arvl_dttm"),
                                rtrn_dprt_dttm = r.Field<string>("rtrn_dprt_dttm"),
                                rtrn_arvl_dttm = r.Field<string>("rtrn_arvl_dttm"),
                                fare_cd = r.Field<string>("fare_cd"),
                                rsvn_tot = $"{r.Field<decimal>("rsvn_tot")}",
                            }
                        );
                    // pulling passenger details saved during reservation step
                    var passengerDtlsListKvp = dataSet.Tables[2].AsEnumerable().GroupBy(r => r.Field<string>("rsvn_id"))
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(r => new DbReservationPassengerFields
                            {
                                FldId = r.Field<string>("fld_id"),
                                FldVal = r.Field<string>("fld_val")
                            }).ToList()
                        );
                    // pulling booking details saved during reservattion step
                    var bookingDtlsListKvp = dataSet.Tables[3].AsEnumerable().GroupBy(r => r.Field<string>("rsvn_id"))
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(r => new DbReservationPassengerFields
                            {
                                FldId = r.Field<string>("fld_id"),
                                FldVal = r.Field<string>("fld_val")
                            }).ToList()
                        );
                    // exclude list for satisfying booking schema
                    var excludeList = dataSet.Tables[4];
                    string dprtDttm = !string.IsNullOrEmpty(reservationDtlsKvp[input.RsvnId].dprt_dttm) ? reservationDtlsKvp[input.RsvnId].dprt_dttm : reservationDtlsKvp[input.RsvnId].rtrn_dprt_dttm;
                    var apiInput = new Dictionary<string, object>
                        {
                            { "reservation_id", input.RsvnId },
                            { "departure_station", reservationDtlsKvp[input.RsvnId].dprt_stn},
                            { "arrival_station", reservationDtlsKvp[input.RsvnId].arvl_stn},
                            { "departure_time", dprtDttm },
                            { "arrival_time", !string.IsNullOrEmpty(reservationDtlsKvp[input.RsvnId].arvl_dttm) ? reservationDtlsKvp[input.RsvnId].arvl_dttm : reservationDtlsKvp[input.RsvnId].rtrn_arvl_dttm},
                            { "retailer_partner_number", provider.end_pnt_key2},
                            { "locale", locale},
                            { "currency", Currency},
                            { "total_price", (int)(decimal.Parse(reservationDtlsKvp[input.RsvnId].rsvn_tot)*100)},
                            { "first_name", passengerDtlsListKvp[input.RsvnId].Find(r=>r.FldId.ToUpper() == "FIRST_NAME").FldVal},
                            { "last_name", passengerDtlsListKvp[input.RsvnId].Find(r=>r.FldId.ToUpper() == "LAST_NAME").FldVal},
                        };
                    foreach (var bkngDtl in bookingDtlsListKvp[input.RsvnId])
                    {
                        apiInput.Add(bkngDtl.FldId, bkngDtl.FldVal);
                    }
                    foreach (DataRow row in excludeList.Rows)
                    {
                        string id = row.Field<string>("excld_id");
                        if (id.Contains("passengers[].")) continue;
                        apiInput.Add(id, row.Field<string>("excld_dflt_val"));
                    }
                    var passengers = new List<Dictionary<string, object>>();
                    var temp = new Dictionary<string, object>();
                    var seenHash = new HashSet<string>();
                    foreach (var psng in passengerDtlsListKvp[input.RsvnId])
                    {
                        if (seenHash.Contains(psng.FldId))
                        {
                            foreach (DataRow row in excludeList.Rows)
                            {
                                string id = row.Field<string>("excld_id");
                                if (!id.Contains("passengers[].")) continue;
                                string tempVal = row.Field<string>("excld_dflt_val");
                                if (General.DistribusionBookingSchema.DateFields.Contains(id))
                                {
                                    FormatDate(tempVal, out string date);
                                    temp.Add(id, tempVal);
                                }
                                else
                                {
                                    temp.Add(id, tempVal);
                                }
                            }
                            passengers.Add(temp);
                            temp = new Dictionary<string, object>();
                            seenHash = new HashSet<string>();
                        }
                        if (General.DistribusionBookingSchema.DateFields.Contains(psng.FldId))
                        {
                            try
                            {
                                FormatDate(psng.FldVal, out string date);
                                temp.Add(psng.FldId, date);
                            }
                            catch
                            {
                                temp.Add(psng.FldId, psng.FldVal);
                            }
                        }
                        else
                        {
                            temp.Add(psng.FldId, psng.FldVal);
                        }
                        seenHash.Add(psng.FldId);
                    }
                    foreach (DataRow row in excludeList.Rows)
                    {
                        string id = row.Field<string>("excld_id");
                        if (!id.Contains("passengers[].")) continue;
                        string tempVal = row.Field<string>("excld_dflt_val");
                        if (General.DistribusionBookingSchema.DateFields.Contains(id))
                        {
                            FormatDate(tempVal, out string date);
                            temp.Add(id, tempVal);
                        }
                        else
                        {
                            temp.Add(id, tempVal);
                        }
                    }
                    passengers.Add(temp);
                    apiInput.Add("passengers", passengers);

                    var result = await service.TripReservationConfirmationAsync(apiInput);
                    apiLog.AddRange(result.Log);

                    if (result?.Result?.data?.attributes?.state?.ToUpper() == "PROCESSING")
                        output.bkng_stat = result.Result.data.attributes.state.ToUpper();

                    if (result.Status)
                    {
                        //if (result.Result.data.attributes.state.ToUpper() == "PROCESSING")
                        //    output.bkng_stat = result.Result.data.attributes.state.ToUpper();
                    }
                    else
                    {
                        hasError = true;
                        output.Errors = result.Error;
                    }
                    output.js_req = apiInput.ToJsonText();
                    output.js_res = result.ApiResponse;
                    output.dprtDttm = dprtDttm;
                    output.SuppMapId = SupplierMapId.Distribusion;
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
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(SSMId, Poscd, $"SSMCoachService.{nameof(DBBooking)}", log);
                }
            }
            return output;
        }

        // this method is called from SSMCartService.BookAsync to update the booking status, this happens in the separate thread meaning the
        // booking response is returned as booking confirmed before the booking is confirmed from distribusion side
        public async Task<string> DbBookingStatusUpdateAsync( SessionInfo sessionInfo, string reservationId, string Poscd, string SSMId, string othSrvReqNo, string departureTime,bool isRecursion)
        {
            bool hasError = false;
            string output = "";
            var log = new List<LogDets>();
            try
            {
                var result = await DbBookingStatus(reservationId, Poscd, isRecursion);
                Logger.LogInformation("DbBookingStatusUpdateAsync:DbBookingStatus", $"Session Info: {sessionInfo.ToJsonText()}, DbBookingStatus: {result.ToJsonText()}");
                if (result != null)
                {
                    if (!string.IsNullOrEmpty(result.Errors))
                    {
                        hasError = true;
                    }

                    output = result.bkng_stat.ToUpper();
                    if ((output == "CONFIRMED" || output == "FAILED"))
                    {
                        var temp = DateTime.Parse(departureTime);
                        string year = temp.Year.ToString();
                        string month = temp.ToString("MMM");
                        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        string fileName = $"{result.crrg_bkng_no}_{timestamp}.pdf";
                        var directories = new string[] { "DbPdf", year, month };
                        string filePath = $"{string.Join("/", directories)}/{fileName}";

                        var dbParameter = new DBParameters
                        {
                            { "@Oth_srv_rqst_num", othSrvReqNo },
                            { "@bkng_id", result.bkng_id },
                            { "@crrg_bkng_no", result.crrg_bkng_no },
                            { "@dstrbsn_bkng_no", result.dstrbsn_bkng_no },
                            { "@bkng_stat",result.bkng_stat },
                            { "@bkng_xml_req",result.js_req_stp2 },
                            { "@bkng_xml",result.js_res_stp2 },
                            { "@tckt_rtry_req",result.js_req },
                            { "@tckt_rtry_res",result.js_res },
                        };
                        var query = new StringBuilder(@"UPDATE rps_oth_srv_sales_db_dtls SET bkng_id = @bkng_id,crrg_bkng_no = @crrg_bkng_no,dstrbsn_bkng_no = @dstrbsn_bkng_no,bkng_stat = @bkng_stat,stat_mod_dttm = GETDATE() 
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = 1;

                                     UPDATE rps_oth_srv_sales_chnl_dtls SET bkng_xml_req = @bkng_xml_req, bkng_xml = @bkng_xml,
                                     tckt_rtry_req=@tckt_rtry_req,mdfy_xml=@tckt_rtry_res
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = 1;");
                        if (result.bkng_stat.ToUpper() != "FAILED")
                        {
                            query.Append($@"UPDATE rps_oth_srv_sales_dtls SET supp_tckt_num =@bkng_id, Status ='S', supp_ref_num =@bkng_id WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = 1;");
                        }
                        if (result.passengers != null)
                        {
                            int i = 0;
                            foreach (var item in result.passengers)
                            {
                                dbParameter.Add($"@psngr_no{i}", item.Key);
                                dbParameter.Add($"@qr_cd{i}", item.Value);
                                query.Append($@"IF EXISTS (SELECT 1 FROM rps_oth_srv_sales_db_tckt_dtls WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = 1 AND psngr_no = @psngr_no{i})
                                            BEGIN
                                            UPDATE rps_oth_srv_sales_db_tckt_dtls SET qr_cd = @qr_cd{i}
                                            WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = 1 AND psngr_no = @psngr_no{i};
                                            END
                                            ELSE
                                            BEGIN
                                            INSERT INTO rps_oth_srv_sales_db_tckt_dtls (Oth_srv_rqst_num,oth_srl_num,psngr_no,qr_cd) VALUES 
                                            (@Oth_srv_rqst_num,1,@psngr_no{i},@qr_cd{i});
                                            END;");
                                i++;
                            }
                        }
                        if (result.segments != null)
                        {
                            int i = 0;
                            foreach (var item in result.segments)
                            {
                                dbParameter.Add($"@sgmnt_srl{i}", item.Key);
                                dbParameter.Add($"@crrg_vchl_no{i}", item.Value);
                                query.Append($@"UPDATE rps_oth_srv_sales_db_sgmnt_dtls SET crrg_vchl_no = @crrg_vchl_no{i} WHERE sgmnt_srl = @sgmnt_srl{i}
                                        AND Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = 1;");
                                i++;
                            }
                        }
                        bool bDownload = false;
                        using (var dbService = GetDBService(true))
                        {
                            using (var dbTran = dbService.BeginTransaction())
                            {
                                try
                                {
                                    await dbService.ExecuteSqlCommandAsync(query.ToString(), dbParameter);
                                    dbTran.Commit();
                                    bDownload = true;

                                }
                                catch (Exception ex)
                                {
                                    try
                                    {
                                        Logger.LogInformation("DbBookingStatusUpdateAsync:ExecuteSqlCommandAsync", $"Session Info: {sessionInfo.ToJsonText()}, Query: {query.ToString()},dbparams:{dbParameter.ToJsonText()}");
                                        dbTran.Rollback();
                                    }
                                    catch (Exception ex1)
                                    {
                                        log.Add(new LogDets
                                        {
                                            Log_res = "",
                                            Type = "Exception",
                                            errordtls = ex1.Message,
                                            Logdt = DateTime.Now
                                        });
                                        Logger.LogError(ex1, $"Session Info: {sessionInfo.ToJsonText()}, Reservation: {reservationId}");
                                    }
                                    log.Add(new LogDets
                                    {
                                        Log_res = "",
                                        Type = "Exception",
                                        errordtls = ex.Message,
                                        Logdt = DateTime.Now
                                    });
                                    hasError = true;
                                    Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Reservation: {reservationId}");
                                }
                            }
                        }
                    
                        if (bDownload && !string.IsNullOrEmpty(result.bkng_id))
                        {
                            var qrInput = new DownloadQRCodeInput
                            {
                                Poscd = Poscd,
                                SSMId = SSMId,
                                bookingId = result.bkng_id,
                                OthSrvReqNo = othSrvReqNo,
                                OthSrlNo = "1",
                            };
                            _ = DownloadDbQRCodeThread(sessionInfo, qrInput);
                            var input = new DonwloadTicketInput
                            {
                                Poscd = Poscd,
                                SSMId = SSMId,
                                bookingId = result.bkng_id,
                                filePath = filePath,
                                Directories = directories,
                                OthSrvReqNo = othSrvReqNo,
                                OthSrlNo = "1",
                            };
                            _ = DownloadPdfThread(sessionInfo, input);

                            await Task.Delay(1000);
                        }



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
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Reservation: {reservationId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(SSMId, Poscd, $"SSMCoachService.{nameof(DbBookingStatusUpdateAsync)}", log);
                }
            }
            return output;
        }

        // booking cancellation condition
        public async Task<CommonApiResult<List<DbCancellationConditionOutput>>> DbCancelationCondition( SessionInfo sessionInfo, DbCancellationConditionInput input )
        {
            bool hasError = false;
            var output = new List<DbCancellationConditionOutput>();
            var finalOutput = new CommonApiResult<List<DbCancellationConditionOutput>>();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                    var tasks = new List<Task<CoachOutput<DbCancellationConditionApiOutput>>>();
                    var logUpdateSql = new StringBuilder();
                    var dbParameter = new DBParameters();
                    foreach (var bookingId in input.BookingIds)
                    {
                        // calling cancellation condition for multiple bookings concurrently
                        tasks.Add(service.BookingCancellationCondition(bookingId));
                    }
                    await Task.WhenAll(tasks);
                    int i = 0;
                    // even if one of the bookings is not allowed to be cancelled then error property is filled and returned
                    foreach (var task in tasks)
                    {
                        apiLog.AddRange(task.Result.Log);
                        var apiResponse = task.Result;
                        finalOutput.Status = apiResponse.Status;
                        if (apiResponse.Status)
                        {
                            dbParameter.Add($"@Oth_srv_rqst_num{i}", input.WkgRefs[apiResponse.Result.data.id].Item1);
                            dbParameter.Add($"@oth_srl_num{i}", input.WkgRefs[apiResponse.Result.data.id].Item2);
                            dbParameter.Add($"@bkng_stp2_xml_req{i}", $"{provider.end_pnt_url}cancellations/conditions?booking={apiResponse.Result.data.id}");
                            dbParameter.Add($"@bkng_stp2_xml_res{i}", apiResponse.Result.ToJsonText());
                            logUpdateSql.Append($@"UPDATE rps_oth_srv_sales_chnl_dtls SET bkng_stp2_xml_req = @bkng_stp2_xml_req{i}, bkng_stp2_xml_res = @bkng_stp2_xml_res{i}
                                               WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num{i} AND oth_srl_num = @oth_srl_num{i};");

                            if (!apiResponse.Result.data.attributes.allowed)
                            {
                                // cancellation for specified booking not allowed
                                output.Add(new DbCancellationConditionOutput { Error = Messages.CannotBeCancelled });
                                break;
                            }

                            output.Add(new DbCancellationConditionOutput
                            {
                                BookingId = apiResponse.Result.data.id,
                                Cancelable = apiResponse.Result.data.attributes.allowed,
                                CancellationCharge = ((apiResponse.Result.data.attributes.fee ?? 0) / 100).ToString("F2"),
                                MonetaryRefund = ((apiResponse.Result.data.attributes.monetary_refund ?? 0) / 100).ToString("F2")
                            });
                            i++;
                        }
                        else
                        {
                            hasError = true;
                            // api error
                            output.Add(new DbCancellationConditionOutput { Error = apiResponse.Error });
                            break;
                        }

                    }
                    if (logUpdateSql.Length > 0)
                    {
                        await DBUtils(true).ExecuteSqlCommandAsync(logUpdateSql.ToString(), dbParameter);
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
                output.Add(new DbCancellationConditionOutput { Error = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DbCancelationCondition)}", log);
                }
            }
            finalOutput.Result = output;
            return finalOutput;
        }

        // booking cancellation after user accepts the cancellation condition
        public async Task<SupplierCancelOutput> CancelCartAsync( SessionInfo sessionInfo, CancelInput input )
        {
            bool hasError = false;
            var output = new SupplierCancelOutput();
            output.LogDetails = new List<LogDetails>();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var dbParamters = new DBParameters { { "@oth_srl_num", input.OthSrlNo }, { "@Oth_srv_rqst_num", input.OthSrvRqstNo } };
                    string query = @"SELECT bkng_id FROM rps_oth_srv_sales_db_dtls 
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num AND bkng_id IS NOT NULL;";
                    // pulling booking id
                    string bookingId = await DBUtils(true).GetEntityDataAsync(query, dbParamters, r => r.GetValue<string>("bkng_id"));
                    if (!string.IsNullOrEmpty(bookingId))
                    {
                        var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                        var result = await service.BookingCancellation(bookingId);
                        apiLog.AddRange(result.Log);
                        output.LogDetails.Add(new LogDetails { Request = $"Request Url: {provider.end_pnt_url}cancellations/create, BookingId: {bookingId}", Response = result.Result.ToJsonText() });
                        if (result.Status && result.Result.data.attributes.state.ToUpper() == "CONFIRMED")
                        {
                            // updating cancellation status in db sales table
                            output.Status = "C";
                            string updateSql = @"UPDATE rps_oth_srv_sales_db_dtls SET bkng_stat = 'CANCELLED', stat_mod_dttm = GETDATE(), 
                                                 mod_dttm = GETDATE() WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";

                            await DBUtils(true).ExecuteSqlCommandAsync(updateSql, dbParamters);
                        }
                        else
                        {
                            hasError = true;
                            output.Error = !string.IsNullOrEmpty(result.Error) ? result.Error : Messages.CannotBeCancelled;
                        }
                    }
                    else
                    {
                        // when booking status update takes time and before booking is confirmed from distribusion api or booking failed
                        output.Error = "Booking Not Found";
                        hasError = true;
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
                if (enableDbLog == "Y"|| hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(CancelCartAsync)}", log);
                }
            }
            return output;
        }

        // this method is just to check if booking status got updated, called from rps
        public async Task<DbBookingDetailsOutput> DbBookingStatusRefresh( SessionInfo sessionInfo, DbBookingDetailsInp input )
        {
            bool hasError = false;
            var output = new DbBookingDetailsOutput { Status = true };
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider != null)
                {
                    var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                    var dbParameter = new DBParameters { { "@Oth_srv_rqst_num", input.OthSrvReqNo }, { "@oth_srl_num", input.OthSrvSrlNo } };
                    string query = @"SELECT rsvn_id,bkng_id,crrg_bkng_no,bkng_stat,dprt_dttm,ISNULL(tckt_url, '') AS tckt_url,
                                     CASE 
                                     WHEN EXISTS (SELECT 1 FROM rps_oth_srv_sales_db_tckt_dtls 
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num AND tckt_base64 IS NOT NULL) 
                                     THEN 'Y' ELSE 'N' END AS tckt_base64 
                                     FROM rps_oth_srv_sales_db_dtls 
                                     WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";
                    var resultTuple = await DBUtils(true).GetEntityDataAsync(query, dbParameter,
                                     r => (reservationId: r.GetValue<string>("rsvn_id"),
                                         bookingId: r.GetValue<string>("bkng_id"),
                                         carrierBookingId: r.GetValue<string>("crrg_bkng_no"),
                                         status: r.GetValue<string>("bkng_stat"),
                                         departureDttm: r.GetValue<string>("dprt_dttm"),
                                         ticketUrl: r.GetValue<string>("tckt_url"),
                                         hasBase64Ticket: r.GetValue<string>("tckt_base64")));
                    string bookingId = resultTuple.bookingId;
                    string carrierBookingId = resultTuple.carrierBookingId;
                    if (string.IsNullOrEmpty(resultTuple.bookingId) && !string.IsNullOrEmpty(resultTuple.reservationId))
                    {
                        var result1 = await service.TripReservationStatus(resultTuple.reservationId);
                        apiLog.AddRange(result1.Log);
                        if (result1.Status && result1.Result.data.attributes.state.ToUpper() == "CONFIRMED")
                        {
                            bookingId = result1.Result.data.relationships.booking.data.id;
                            var result2 = await service.BookingDetails(bookingId);
                            apiLog.AddRange(result2.Log);
                            if (result2.Status)
                            {
                                var error = await UpdateBookingDetails(result2.Result, input.OthSrvReqNo, input.OthSrvSrlNo, provider.end_pnt_url, result1.ApiResponse);
                                if (string.IsNullOrEmpty(error))
                                    output.Status = true;
                                output.Error = error;
                                carrierBookingId = result2.Result.data.attributes.marketing_carrier_booking_number;
                            }
                            else
                            {
                                hasError = true;
                                output.Status = false;
                                output.Error = !string.IsNullOrEmpty(result1.Error) ? result2.Error : "Booking details failed to fetch";
                            }
                        }
                        else
                        {
                            hasError = true;
                            output.Status = false;
                            output.Error = !string.IsNullOrEmpty(result1.Error) ? result1.Error : "Booking Failed";
                        }
                    }
                    else if(!string.IsNullOrEmpty(resultTuple.bookingId) && resultTuple.status != "CONFIRMED" && resultTuple.status != "CANCELLED")
                    {
                        var result3 = await service.BookingDetails(resultTuple.bookingId);
                        apiLog.AddRange(result3.Log);
                        if (result3.Status)
                        {
                            bookingId = resultTuple.bookingId;
                            carrierBookingId = result3.Result.data.attributes.marketing_carrier_booking_number;
                            var error = await UpdateBookingDetails(result3.Result, input.OthSrvReqNo, input.OthSrvSrlNo, provider.end_pnt_url);
                            if (string.IsNullOrEmpty(error))
                                output.Status = true;
                            output.Error = error;
                        }
                        else
                        {
                            hasError = true;
                            output.Status = false;
                            output.Error = !string.IsNullOrEmpty(result3.Error) ? result3.Error : "Booking details failed to fetch";
                        }
                    }
                    if (!string.IsNullOrEmpty(bookingId) && !string.IsNullOrEmpty(carrierBookingId) && string.IsNullOrEmpty(resultTuple.ticketUrl))
                    {
                        var temp = DateTime.Parse(resultTuple.departureDttm);
                        string year = temp.Year.ToString();
                        string month = temp.ToString("MMM");
                        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        string fileName = $"{carrierBookingId}_{timestamp}.pdf";
                        var directories = new string[] { "DbPdf", year, month };
                        string filePath = $"{string.Join("/", directories)}/{fileName}";
                        var inp = new DonwloadTicketInput
                        {
                            Poscd = input.Poscd,
                            SSMId = input.SSMId,
                            bookingId = bookingId,
                            filePath = filePath,
                            Directories = directories,
                            OthSrvReqNo = input.OthSrvReqNo,
                            OthSrlNo = input.OthSrvSrlNo
                        };
                        await DonwloadTicket(sessionInfo, inp);
                    }
                    if (!string.IsNullOrEmpty(bookingId) && !string.IsNullOrEmpty(carrierBookingId) && resultTuple.hasBase64Ticket == "N")
                    {
                        var qrInput = new DownloadQRCodeInput
                        {
                            Poscd = input.Poscd,
                            SSMId = input.SSMId,
                            bookingId = bookingId,
                            OthSrvReqNo = input.OthSrvReqNo,
                            OthSrlNo = input.OthSrvSrlNo
                        };
                        await DonwloadDbQRCode(sessionInfo, qrInput);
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
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DbBookingStatusRefresh)}", log);
                }
            }
            return output;
        }

        public async Task<DbVoucherDetailsOutput> DbVoucherDetails( SessionInfo sessionInfo, DbVoucherDetailsInput input )
        {
            bool hasError = false;
            var output = new DbVoucherDetailsOutput();
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();

            try
            {
                var psngrCount = new DbVoucherDetailsPassengerCount();
                output = await ProcessVoucherDetails(input.SaleRef, psngrCount,input.SSMId);
                if (input.Retry && output.Tickets.Count != psngrCount.Count)
                {
                    await RetryBookingStatus(sessionInfo, input);
                    output = await ProcessVoucherDetails(input.SaleRef, psngrCount, input.SSMId);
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
                output.Errors.Add(new DbReservationError { ErrorText = ex.Message });
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    log.AddRange(logDetails.AddLogDetails(apiLog, JsonConvert.SerializeObject(input), JsonConvert.SerializeObject(output)));
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DbVoucherDetails)}", log);
                }
            }
            return output;
        }

        public async Task DonwloadTicket( SessionInfo sessionInfo, DonwloadTicketInput input )
        {
            bool hasError = false;
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider == null) return;

                var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                var response = await service.PdfTicketDownload(input.bookingId);
                apiLog.AddRange(response.Log);
                if (response.Status)
                {
                    var ftpService = GetService<FtpService>();
                    await ftpService.SaveFileAsync(response.Result, input.filePath, input.Directories);
                    var dbParameter = new DBParameters
                    {
                        { "@Oth_srv_rqst_num", input.OthSrvReqNo },
                        { "@oth_srl_num", input.OthSrlNo },
                        { "@tckt_url", input.filePath },
                    };
                    string sql = @"UPDATE rps_oth_srv_sales_db_dtls SET tckt_url = @tckt_url
                                   WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;";
                    await DBUtils(true).ExecuteSqlCommandAsync(sql, dbParameter);
                }
                else
                {
                    hasError = true;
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
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Booking_Id: {input.bookingId}, File_Path: {input.filePath}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DonwloadTicket)}", log);
                }
            }
        }

        public async Task DonwloadDbQRCode(SessionInfo sessionInfo, DownloadQRCodeInput input)
        {   
            bool hasError = false;
            var log = new List<LogDets>();
            var logDetails = GetService<ILogDetailsService>();
            List<ApiLogItem> apiLog = new List<ApiLogItem>();
            try
            {
                var configureDetails = GetService<ICommonDbConnectServices>();
                Config provider = await configureDetails.GetConfigureDetails(input.Poscd, SupplierMapId.Distribusion);
                if (provider == null) return;

                var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                var response = await service.DBQRCodeDownload(input.bookingId);
                apiLog.AddRange(response.Log);
                if (response.Status)
                {
                    var dbParameter = new DBParameters();
                    int i = 1;
                    var sql = new StringBuilder();
                    foreach (var item in response.Result?.data)
                    {
                        dbParameter.Add($"@Oth_srv_rqst_num{i}", input.OthSrvReqNo);
                        dbParameter.Add($"@oth_srl_num{i}", input.OthSrlNo);
                        dbParameter.Add($"@tckt_base64{i}", item.attributes.qr_code_png);
                        dbParameter.Add($"@psngr_no{i}", i);

                        sql.Append($@"UPDATE rps_oth_srv_sales_db_tckt_dtls SET tckt_base64 = @tckt_base64{i}
                                   WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num{i} AND oth_srl_num = @oth_srl_num{i} AND psngr_no=@psngr_no{i};");
                        i++;
                    }
                    await DBUtils(true).ExecuteSqlCommandAsync(sql.ToString(), dbParameter);
                }
                else
                {
                    hasError = true;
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
                Logger.LogError(ex, $"Session Info: {sessionInfo.ToJsonText()}, Booking_Id: {input.bookingId}");
            }
            finally
            {
                if (enableDbLog == "Y" || hasError)
                {
                    var logService = GetService<ISSMLogService>();
                    await logService.AddLogDetails(input.SSMId, input.Poscd, $"SSMCoachService.{nameof(DonwloadDbQRCode)}", log);
                }
            }
        }

        #endregion

        #region PrivateMethod
        // method to isolate processing included section of availablity response
        private void DbAvailablityProcessIncluded( List<dynamic> included, Dictionary<string, (string name, string cityCode, string areaCode)> stationsKvp,
        Dictionary<string, string> cityKvp, Dictionary<string, string> areaKvp, Dictionary<string, List<FareClass>> faresKvp, Dictionary<string, Segment> segmentsKvp,
        Dictionary<string, string> defaultPaxKvp, Dictionary<string, List<string>> fareClassFeatures )
        {
            // processing included section of the response using type and id to match to appropriate entities
            foreach (dynamic item in included)
            {
                string type = item.type.ToString();
                if (type == "stations")
                {
                    string stationCode = item.attributes.code.ToString();
                    string stationName = item.attributes.name.ToString();
                    string cityCode = item.relationships.city.data.id.ToString();
                    string areaCode = string.Empty;
                    if (item.relationships.area.data != null)
                        areaCode = item.relationships.area.data.id.ToString();
                    if (!stationsKvp.ContainsKey(stationCode))
                    {
                        stationsKvp.Add(stationCode, (stationName, cityCode, areaCode));
                    }                    
                }
                if (type == "cities")
                {
                    string cityCode = item.attributes.code.ToString();
                    string cityName = item.attributes.name.ToString();                  
                    if (!cityKvp.ContainsKey(cityCode))
                    {
                        cityKvp.Add(cityCode, cityName);
                    }
                }
                if (type == "areas")
                {
                    string areaCode = item.attributes.code.ToString();
                    string areaName = item.attributes.name.ToString();
                    if (!areaKvp.ContainsKey(areaCode))
                    {
                        areaKvp.Add(areaCode, areaName);
                    }
                }
                if (type == "fare_classes")
                {
                    string carrierId = item.id.ToString().Split('-')[0];
                    string fareId = item.id.ToString();
                    string fareCd = item.attributes.code.ToString();
                    string fareName = item.attributes.name.ToString();
                    foreach (var feature in item.relationships.fare_features.data)
                    {
                        if (fareClassFeatures.ContainsKey(fareId))
                            fareClassFeatures[fareId].Add(feature.id.ToString());
                        else
                            fareClassFeatures.Add(fareId, new List<string> { feature.id.ToString() });
                    }
                    var temp = new FareClass
                    {
                        Id = fareId,
                        Cd = fareCd,
                        Nam = fareName,
                    };

                    if (faresKvp.ContainsKey(carrierId)) faresKvp[carrierId].Add(temp);
                    else faresKvp[carrierId] = new List<FareClass> { temp };
                }
                if (type == "segments")
                {
                    string segmentId = item.id.ToString();
                    string dprtTime = item.attributes.departure_time.ToString();
                    string arvlTime = item.attributes.arrival_time.ToString();
                    var temp = new Segment
                    {
                        SgmntSrl = int.Parse(item.attributes.index.ToString()),
                        CarrierId = item.relationships.marketing_carrier.data.id.ToString(),
                        CarrierTyp = item.relationships.vehicle.data.id.ToString().Split('-')[0],
                        DprtDttm = ConvertIsoDateTime(dprtTime),
                        ArvlDttm = ConvertIsoDateTime(arvlTime),
                        Durtn = ConvertToTripDuration(arvlTime, dprtTime),
                        DprtStnCd = item.relationships.departure_station.data.id,
                        ArvlStnCd = item.relationships.arrival_station.data.id,
                        Ftrs = new List<FareFeatures>(),
                        WtTm = null,
                    };
                    if (!segmentsKvp.ContainsKey(segmentId))
                    {
                        segmentsKvp.Add(segmentId, temp);
                    }
                }
                if (type == "marketing_carriers")
                {
                    var paxType = item.relationships.passenger_types.data.ToObject<List<BaseData>>()[0].id;
                    if (!defaultPaxKvp.ContainsKey(item.id.ToString()))
                    {
                        defaultPaxKvp.Add(item.id.ToString(), paxType);
                    }
                }
            }
        }

        // method to provide sort searial, recommended trip and so for DBAvailablity response, this is just for isolating and reusing
        private List<Trip> ProcessAndPopulate( List<DbFindResponseData> trips, DbAvailablityInput input, bool isReturn, bool isCoach,
        Dictionary<string, (string name, string cityCode, string areaCode)> stationsKvp, Dictionary<string, string> cityKvp,
        Dictionary<string, string> areaKvp, Dictionary<string, List<FareClass>> faresKvp, Dictionary<string, Segment> segmentsKvp,
        Dictionary<string, string> defaultPaxKvp, Dictionary<string, List<string>> fareClassFeatures, Dictionary<string, List<FareFeatures>> features )
        {
            var output = new List<Trip>();
            /*
             * "AMEN" : "Amendable",
             * "NAME" : "Non-Amendable",
             * "NREF" : "Non-Refundable",
             * "REFU" : "Refundable",
             * "PREF" : "Partially Refundable"
             */
            var featureOmit = new HashSet<string> { "AMEN", "NAME", "NREF", "REFU", "PREF" };

            //Get unique trips from the API response and remove duplicates.
            trips = trips.DistinctBy(trip => trip.id).ToList();

            int i = 0;
            // key value pair for providing sorting serial for departs first trip, key: trip id, value: sort serial
            var departsFirstSort = trips.OrderBy(c => DateTime.Parse(c.attributes.departure_time))
                                   .ToDictionary(c => c.id, c => i++);
            i = 0;
            // key value pair for providing sorting serial for arrives first trip, key: trip id, value: sort serial
            var arrivesFirstSort = trips.OrderBy(c => DateTime.Parse(c.attributes.arrival_time))
                                   .ToDictionary(c => c.id, c => i++);
            i = 0;
            // key value pair for providing sorting serial for cheapest trip, key: trip id, value: sort serial
            var cheapestFirstSort = trips.OrderBy(c => c.attributes.cheapest_total_adult_price)
                                   .ToDictionary(c => c.id, c => i++);
            // recommended trip is decided by trip that departs first and also arrives first, departs first being prioritized 1st
            string recommendedTripId = string.Empty;
            if (string.IsNullOrEmpty(input.WlkngTmMin) || isReturn)
            {
                recommendedTripId = trips
                                    .OrderBy(trip => DateTime.Parse(trip.attributes.departure_time))
                                    .ThenBy(trip => DateTime.Parse(trip.attributes.arrival_time))
                                    .Select(trip => trip.id)
                                    .FirstOrDefault();
            }
            else
            {
                // when "WlkngTmMin" property in input is not empty then the WlkngTmMin is added to departure time of input parameter
                // which would be recommendedtrip time, trips which departs at recommended or after recommended trips are then ordered by
                // departs first and also arrives first, departs first being prioritized 1st
                var recommendedTripTime = DateTime.Parse(input.DepDttm).AddMinutes(double.Parse(input.WlkngTmMin));
                recommendedTripId = trips.Select(trip =>
                                    new
                                    {
                                        Trip = trip,
                                        DepartureTime = DateTime.Parse(trip.attributes.departure_time),
                                        ArrivalTime = DateTime.Parse(trip.attributes.arrival_time)
                                    }).Where(t => t.DepartureTime >= recommendedTripTime)
                                      .OrderBy(t => t.DepartureTime).ThenBy(t => t.ArrivalTime)
                                      .Select(t => t.Trip.id).FirstOrDefault();
            }
            int srl = 0;
            foreach (var trip in trips)
            {
                string carrierId = trip.relationships.marketing_carrier.data.id;
                int hours = (int)(trip.attributes.duration / 3600);
                int minutes = (int)((trip.attributes.duration % 3600) / 60);
                var duration = new TripDuration { Hrs = hours.ToString(), Mnts = minutes.ToString() };
                var departureTuple = stationsKvp[trip.relationships.departure_station.data.id];
                var arrivalTuple = stationsKvp[trip.relationships.arrival_station.data.id];
                var tripFeatures = features[carrierId];
                var tripSegments = new List<Segment>();
                var tripFares = new List<FareClass>();
                string departureAreaCityName = string.Empty;
                string arrivalAreaCityName = string.Empty;

                if (!string.IsNullOrEmpty(departureTuple.areaCode))
                    departureAreaCityName = areaKvp[departureTuple.areaCode];
                else
                    departureAreaCityName = cityKvp[departureTuple.cityCode];

                if (!string.IsNullOrEmpty(arrivalTuple.areaCode))
                    arrivalAreaCityName = areaKvp[arrivalTuple.areaCode];
                else
                    arrivalAreaCityName = cityKvp[arrivalTuple.cityCode];

                foreach (var fare in trip.relationships.fares.data)
                {
                    if (faresKvp.TryGetValue(carrierId, out var temp))
                    {
                        var matchingFare = temp.FirstOrDefault(t1 => t1.Cd == fare.fare_class.code);
                        if (matchingFare != null)
                        {
                            var fareF = tripFeatures.Where(feature => fareClassFeatures[matchingFare.Id].Contains(feature.Id)).ToList();
                            var t = fareF.Where(f => featureOmit.Contains(f.Cd)).ToHashSet();
                            var ticketConditions = new List<FareFeatures>(t);

                            if (t.Count == 1)
                            {
                                bool hasAmen = t.Any(r => r.Cd == "AMEN");
                                bool hasName = t.Any(r => r.Cd == "NAME");

                                ticketConditions.Add(new FareFeatures
                                {
                                    Id = hasAmen && hasName ? "NREF" : "NAME",
                                    Cd = hasAmen && hasName ? "NREF" : "NAME",
                                    Nam = hasAmen && hasName ? "Non-Refundable" : "Non-amendable",
                                    Desc = hasAmen && hasName ? Messages.NonRefundable : Messages.NonAmendable,
                                });
                            }
                            else if (t.Count == 0)
                            {
                                ticketConditions.AddRange(new[]
                                {
                                    new FareFeatures { Id = "NREF", Cd = "NREF", Nam = "Non-Refundable", Desc = Messages.NonRefundable },
                                    new FareFeatures { Id = "NAME", Cd = "NAME", Nam = "Non-amendable", Desc = Messages.NonAmendable }
                                });
                            }
                            tripFares.Add(new FareClass
                            {
                                Id = matchingFare.Id,
                                Cd = matchingFare.Cd,
                                Nam = matchingFare.Nam,
                                Price = (fare.price / 100).ToString("F2"),
                                Ftrs = fareF.Where(f => !featureOmit.Contains(f.Cd)).Select(f => { f.Desc = string.Empty; return f; }).ToList(),
                                FrClsFtrs = ticketConditions, // fare features that are omitted from "featureOmitList" collection
                            });
                        }
                    }
                }
                i = 0;
                // finds if segments is operated by more than one carrier
                bool isUnique = trip.relationships.segments.data.Select(segment => segmentsKvp[segment.id].CarrierId).Distinct().Count() == 1;
                foreach (var segment in trip.relationships.segments.data)
                {
                    var temp = segmentsKvp[segment.id];
                    temp.DprtLoc = stationsKvp[temp.DprtStnCd].name;
                    temp.ArvlLoc = stationsKvp[temp.ArvlStnCd].name;
                    // if the trip has connections
                    if (trip.relationships.segments.data.Count > 1 && trip.relationships.segments.data.Count > i + 1)
                    {
                        var nextSegment = segmentsKvp[trip.relationships.segments.data[i + 1].id];
                        temp.WtTm = ConvertToTripDuration(nextSegment.DprtDttm, temp.ArvlDttm);
                    }
                    // features are provides per segment only when multiple carrier operate segments
                    if (!isUnique)
                    {
                        temp.Ftrs = tripFeatures.Where(f => !featureOmit.Contains(f.Cd)).Select(f => { f.Desc = string.Empty; return f; }).ToList();
                    }
                    tripSegments.Add(temp);
                    i++;
                }

                var Trip = new Trip
                {
                    Srl = srl++,
                    DprtDttm = ConvertIsoDateTime(trip.attributes.departure_time),
                    ArvlDttm = ConvertIsoDateTime(trip.attributes.arrival_time),
                    Durtn = duration,
                    DprtCtyArea = departureAreaCityName,
                    DprtLoc = departureTuple.name,
                    ArvlCtyArea = arrivalAreaCityName,
                    ArvlLoc = arrivalTuple.name,
                    CarrierId = carrierId,
                    Sgmnts = tripSegments,
                    Amndbl = tripFeatures.Any(f => f.Cd == "AMEN"), // if amendable fare feature is preasent for the trip
                    RcmndTrp = recommendedTripId == trip.id,
                    ArvsFrst = arrivesFirstSort[trip.id],
                    DprtsFrst = departsFirstSort[trip.id],
                    Chpst = cheapestFirstSort[trip.id],
                    TcktsLft = trip.attributes.total_seats_left ?? (isCoach ? 30 : 30),
                    TtlPrc = (trip.attributes.cheapest_total_adult_price / 100).ToString("F2"),
                    Ftrs = tripFeatures.Where(ftr => !featureOmit.Contains(ftr.Cd)).Select(ftr => { ftr.Desc = string.Empty; return ftr; }).ToList(), // making description of fare features empty to make json light weight
                    FrClses = tripFares,
                    DfltPaxCd = defaultPaxKvp[carrierId],
                    DprtStnCd = trip.relationships.departure_station.data.id,
                    ArvlStnCd = trip.relationships.arrival_station.data.id,
                };
                output.Add(Trip);
            }
            return output;
        }

        // util method to find the difference in times and return it as TripDuration type
        private TripDuration ConvertToTripDuration( string time1, string time2 )
        {
            string[] formats = { "yyyy-MM-dd HH:mm", "dd-MMM-yyyy HH:mm", "yyyy-MM-ddTHH:mm", "dd-MMM-yyyy HH:mm" };
            DateTime Time1, Time2;

            if (!DateTime.TryParseExact(time1, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out Time1) ||
                !DateTime.TryParseExact(time2, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out Time2))
            {
                throw new FormatException("Invalid date format.");
            }

            TimeSpan duration = Time1 - Time2;
            return new TripDuration { Hrs = duration.Hours.ToString(), Mnts = duration.Minutes.ToString() };
        }

        // util method to convert distribusion time format to rps time format
        private string ConvertIsoDateTime( string input )
        {
            DateTime dateTime = DateTime.ParseExact(input, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
            return dateTime.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
        }

        // method to isolate processiong included section of vacancy response
        private List<DbVacancyPerTripAncillaries> ProcessVancancyAncillaries( List<dynamic> included, List<BaseData> ancillaryOptions )
        {
            var output = new List<DbVacancyPerTripAncillaries>();
            var ancillariesKvp = new Dictionary<string, DbVacancyPerTripAncillaries>();
            var anciRulesKvp = new Dictionary<string, (string key, string value)>();
            var temp = new Dictionary<string, List<string>>();
            foreach (var item in included)
            {
                string type = item.type.ToString();
                if (type == "ancillary_options")
                {
                    string code = item.id.ToString();
                    ancillariesKvp.Add(code, new DbVacancyPerTripAncillaries
                    {
                        Cd = code,
                        Nam = item.attributes.name.ToString(),
                        Desc = item.attributes.description.ToString(),
                        MndtryFrAdmsn = bool.Parse(item.attributes.mandatory_for_admission.ToString()),
                        IncldInPrice = bool.Parse(item.attributes.included_in_price.ToString()),
                        SgmntRltn = item.attributes.segment_relation.ToString(),
                        PaxRltn = int.Parse(item.attributes.pax_relation.ToString()),
                        Rfundbl = bool.Parse(item.attributes.refundable.ToString()),
                        Price = (decimal.Parse(item.attributes.price.ToString()) / 100).ToString("F2"),
                    });
                    foreach (var anc in item.relationships.custom_attributes.data)
                    {
                        string id = anc.id.ToString();
                        if (temp.ContainsKey(code))
                        {
                            temp[code].Add(id);
                        }
                        else
                        {
                            temp.Add(code, new List<string> { id });
                        }
                    }
                }
                if (type == "custom_attributes")
                {
                    var tuple = ($"{item.attributes.key.ToString()}", $"{item.attributes.value.ToString()}");
                    anciRulesKvp.Add(item.id.ToString(), tuple);
                }
            }

            foreach (var data in ancillaryOptions)
            {
                var buffer = ancillariesKvp[data.id];
                buffer.Rules = temp[data.id].Select(r => new DbVacancyAncillariesRules { RuleId = anciRulesKvp[r].key, RuleDesc = anciRulesKvp[r].value }).ToList();
                output.Add(buffer);
            }
            return output;
        }

        private string CapitalizeFirstLetter( string input )
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1);
        }

        // method to isolate update booking details when refresh endpoint is called
        private async Task<string> UpdateBookingDetails( DbBookingDetails result, string OthSrvReqNo ,string OthSrvSrlNo, string url, string? TcktRtryApiRes = null)
        {
            var dbParameter = new DBParameters { { "@Oth_srv_rqst_num", OthSrvReqNo }, { "@oth_srl_num", OthSrvSrlNo } };
            var passengersKvp = new Dictionary<string, string>();
            var segmentsKvp = new Dictionary<string, string>();
            string bookingId = result.data.id;
            var updateSql = new StringBuilder();
            int psngrSrl = 1;
            foreach (var item in result.included)
            {
                string type = item.type.ToString();
                if (type == "passengers")
                {
                    string qrCd = item.attributes.serial_code.ToString();
                    passengersKvp.Add($"{psngrSrl++}", qrCd);
                }
                if (type == "segments")
                {
                    string segmentIndex = item.attributes.index.ToString();
                    string vehicleNumber = item.attributes.vehicle_number.ToString();
                    if (!string.IsNullOrEmpty(vehicleNumber))
                        segmentsKvp.Add(segmentIndex, vehicleNumber);
                }
            }

            dbParameter.Add("@bkng_id", bookingId);
            dbParameter.Add("@crrg_bkng_no", result.data.attributes.marketing_carrier_booking_number);
            dbParameter.Add("@dstrbsn_bkng_no", result.data.attributes.distribusion_booking_number);
            dbParameter.Add("@bkng_stat", result.data.attributes.status);
            dbParameter.Add("@bkng_xml_req", $"{url}bookings/{bookingId}");
            dbParameter.Add("@bkng_xml", result.ToJsonText());
            dbParameter.Add("@tckt_rtry_res", TcktRtryApiRes);
            updateSql.Append(@"UPDATE rps_oth_srv_sales_db_dtls SET bkng_id = @bkng_id,crrg_bkng_no = @crrg_bkng_no,dstrbsn_bkng_no = @dstrbsn_bkng_no,bkng_stat = @bkng_stat,stat_mod_dttm = GETDATE() 
                               WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;

                               UPDATE rps_oth_srv_sales_chnl_dtls SET bkng_xml_req = @bkng_xml_req, bkng_xml = @bkng_xml, 
                               mdfy_xml = CASE 
                                  WHEN @tckt_rtry_res IS NOT NULL THEN @tckt_rtry_res
                                  ELSE mdfy_xml
                               END
                               WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;

                               UPDATE rps_oth_srv_sales_dtls SET supp_tckt_num = @bkng_id, Status = 'S',supp_ref_num = @bkng_id WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;");

            int i = 0;
            foreach (var item in passengersKvp)
            {
                dbParameter.Add($"@psngr_no{i}", item.Key);
                dbParameter.Add($"@qr_cd{i}", item.Value);
                updateSql.Append($@"IF EXISTS (SELECT 1 FROM rps_oth_srv_sales_db_tckt_dtls WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num AND psngr_no = @psngr_no{i})
                                    BEGIN
                                    UPDATE rps_oth_srv_sales_db_tckt_dtls SET qr_cd = @qr_cd{i}
                                    WHERE Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num AND psngr_no = @psngr_no{i};
                                    END
                                    ELSE
                                    BEGIN
                                    INSERT INTO rps_oth_srv_sales_db_tckt_dtls (Oth_srv_rqst_num,oth_srl_num,psngr_no,qr_cd) VALUES 
                                    (@Oth_srv_rqst_num,@oth_srl_num,@psngr_no{i},@qr_cd{i});
                                    END;");
                i++;
            }
            i = 0;
            foreach (var item in segmentsKvp)
            {
                dbParameter.Add($"@sgmnt_srl{i}", item.Key);
                dbParameter.Add($"@crrg_vchl_no{i}", item.Value);
                updateSql.Append($@"UPDATE rps_oth_srv_sales_db_sgmnt_dtls SET crrg_vchl_no = @crrg_vchl_no{i} WHERE sgmnt_srl = @sgmnt_srl{i}
                                    AND Oth_srv_rqst_num = @Oth_srv_rqst_num AND oth_srl_num = @oth_srl_num;");
                i++;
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

        private async Task<SuppOutput> DbBookingStatus( string reservationId, string Poscd,bool isRecursion)
        {
            var output = new SuppOutput();
            var configureDetails = GetService<ICommonDbConnectServices>();
            Config provider = await configureDetails.GetConfigureDetails(Poscd, SupplierMapId.Distribusion);
            if (provider != null)
            {
                var service = GetService<Func<Config, IDistribusionCoachService>>()(provider);
                var result = await service.TripBookingStatus(reservationId, isRecursion);
                if (result.Status)
                {
                    output.bkng_stat = result.Result.data.attributes.state.ToUpper();
                    output.bkng_id = result.Result?.data?.relationships?.booking?.data?.id ?? string.Empty;
                    output.passengers = result.Result?.data?.attributes?.passengers;
                    output.segments = result.Result?.data?.attributes?.segments;
                    output.crrg_bkng_no = result.Result?.data?.attributes?.marketing_carrier_booking_number;
                    output.dstrbsn_bkng_no = result.Result?.data?.attributes?.distribusion_booking_number;
                    output.js_req_stp2 = $"{provider.end_pnt_url}bookings/{output.bkng_id}";
                    output.js_res_stp2 = result.Result.data.attributes.bookingDtls;
                    output.js_req = result.ApiRequest;
                    output.js_res = result.ApiResponse;
                }
                else
                {
                    output.bkng_stat = result.Result.data.attributes.state.ToUpper();
                    output.Errors = result.Error;
                    output.js_req_stp2 = $"{provider.end_pnt_url}reservations/{reservationId}";
                    output.js_res_stp2 = result.Result.data.attributes.bookingDtls;
                    output.js_req = result.ApiRequest;
                    output.js_res = result.ApiResponse;

                }
            }
            return output;
        }

        private async Task<DataSet> VoucherDetails( string saleRef )
        {
            var dbParamters = new DBParameters { { "@sale_ref", saleRef } };
            string query = @"DECLARE @tab TABLE(ref_no VARCHAR(50))
                             INSERT INTO @tab(ref_no)
                             SELECT ref_num FROM rps_room_anc_lnk WHERE sale_ref=@sale_ref AND ref_typ='A'
                                                                                           
                             SELECT (Amount * -1) Amount,sale_ref,crncy_cd                             
			                ,(SELECT ISNULL(cntry_cd,'') FROM wkg_cntrl_param_mast) cntry_cd
			                ,(SELECT ISNULL(cmpny_nam,'') FROM wkg_cmpny_dtls_mast) cmpny_nam
			                ,(SELECT ISNULL(cmpny_addr1,'') FROM wkg_cmpny_dtls_mast) cmpny_addr1
			                ,(SELECT ISNULL(cmpny_addr2,'') FROM wkg_cmpny_dtls_mast) cmpny_addr2
			                ,(SELECT ISNULL(cmpny_vat_dtls,'') FROM wkg_cmpny_dtls_mast) cmpny_vat_dtls
			                ,(SELECT ISNULL(custsrvc_email,'') FROM wkg_cmpny_dtls_mast) custsrvc_email
			                ,(SELECT ISNULL(custsrvc_tel,'') FROM wkg_cmpny_dtls_mast)    custsrvc_tel
			                ,(SELECT ISNULL(cmpny_rcpt_note,'') FROM wkg_cmpny_dtls_mast) cmpny_rcpt_note
			                ,(SELECT ISNULL(cmpny_rcpt_info,'') FROM wkg_cmpny_dtls_mast) cmpny_rcpt_info
			                ,(SELECT ISNULL(cmpny_rcpt_nam,'') FROM wkg_cmpny_dtls_mast) cmpny_rcpt_nam
			                ,(SELECT ISNULL(custsrvc_dmn,'') FROM wkg_cmpny_dtls_mast) custsrvc_dmn
                            ,(SELECT ISNULL(custsrvc_cntrlr_tel,'') FROM wkg_cmpny_dtls_mast) custsrvc_cntrlr_tel
                             FROM rps_pay_dtls WHERE vchr_stat='SET' AND sale_ref=@sale_ref;
                                                                                           
                             SELECT lnk.sale_ref,dtls.crrg_nam [crrg_nam]
                            ,img.img_nam,tckt.qr_cd,db.crrg_bkng_no,db.dstrbsn_bkng_no,CASE WHEN ISNULL(rtrn_dprt_dttm,'') =''  THEN 'Outbound' ELSE 'Return' END leg_typ,
                            (SELECT TOP 1 stn.stn_nam 
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.dprt_stn
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl) [dprt_stn_nam],
                            (SELECT TOP 1 stn.stn_addr+', '+ISNULL(stn_post,'')+', '+ISNULL(cty.en_GB,'')
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.dprt_stn
                            LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls cty ON cty.cty_cd=stn.cty_cd
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl) [dprt_stn_address],
                            (SELECT TOP 1 REPLACE(CONVERT(VARCHAR,CONVERT(DATETIME,dprt_dttm),106),' ',' ')
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl) [dprt_stn_dt],
                            (SELECT TOP 1 CASE WHEN ISNULL(ovrd.dstrbsn_srvc_untl,'') <> '' THEN ovrd.dstrbsn_srvc_untl ELSE
                            CONVERT(VARCHAR(5),CONVERT(DATETIME,dprt_dttm),108) END
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id=sgmnt.crrg_id AND ovrd.supp_map_id='DB'
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl) [dprt_stn_tm],
                            (SELECT TOP 1 CASE WHEN ISNULL(ovrd.dstrbsn_srvc_untl,'') <> '' THEN 'OVRDTM' ELSE
                            'GSTTM' END
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id=sgmnt.crrg_id AND ovrd.supp_map_id='DB'
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl) [dprt_stn_tm_typ],
                            (SELECT TOP 1 stn.stn_nam FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.arvl_stn
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl DESC) [arvl_stn_nam],
                            (SELECT TOP 1 stn.stn_addr+', '+ISNULL(stn_post,'')+', '+ISNULL(cty.en_GB,'') FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.arvl_stn
                            LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls cty ON cty.cty_cd=stn.cty_cd
                            WHERE sgmnt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND sgmnt.oth_srl_num=db.oth_srl_num
                            ORDER BY sgmnt_srl DESC) [arvl_stn_address],
                            sale.Outlt_cd,REPLACE(CONVERT(VARCHAR,getdate(),106),' ','-')+' '+CONVERT(VARCHAR(5),getdate(),108) dt,
                            db.fare_nam,
                            (SELECT CASE WHEN ISNULL(psngr.fld_txt,'') <> '' THEN '1x '+psngr.fld_txt
                            ELSE '' END FROM rps_oth_srv_sales_db_psngr_dtls psngr WHERE psngr.Oth_srv_rqst_num=tckt.Oth_srv_rqst_num AND psngr.oth_srl_num=tckt.oth_srl_num
                            AND psngr.psngr_no=tckt.psngr_no AND psngr.fld_id='type') fld_txt
                            ,sale.Oth_srv_rqst_num,sale.oth_srl_num,sale.sale_Amount,sale.bkng_fee
                            ,tckt.tckt_base64
                            ,ISNULL(sale.Gst_fname,'') +' '+ISNULL(sale.Gst_lname,'') [gst_nam],
                            (SELECT CASE WHEN ISNULL(psngr.fld_val,'') <> '' THEN psngr.fld_val
                            ELSE '' END FROM rps_oth_srv_sales_db_psngr_dtls psngr WHERE psngr.Oth_srv_rqst_num=tckt.Oth_srv_rqst_num AND psngr.oth_srl_num=tckt.oth_srl_num
                            AND psngr.psngr_no=tckt.psngr_no AND psngr.fld_id='first_name') first_name,
                            (SELECT CASE WHEN ISNULL(psngr.fld_val,'') <> '' THEN psngr.fld_val
                            ELSE '' END FROM rps_oth_srv_sales_db_psngr_dtls psngr WHERE psngr.Oth_srv_rqst_num=tckt.Oth_srv_rqst_num AND psngr.oth_srl_num=tckt.oth_srl_num
                            AND psngr.psngr_no=tckt.psngr_no AND psngr.fld_id='last_name') last_name
                            ,'Valid for one journey during ticket validity period' [valid_period]
                            ,REPLACE(CONVERT(VARCHAR,CONVERT(DATETIME,sale.bkd_date),106),' ',' ') bkd_date
                            ,'Purchased from We Know Group Limited at' [purchase_frm],
                            (SELECT ftrs.ftrs_nam 
                            FROM rps_oth_srv_sales_db_ftrs ftrs WHERE ftrs.Oth_srv_rqst_num=sale.Oth_srv_rqst_num AND ftrs.oth_srl_num=sale.oth_srl_num AND ftrs.ftrs_cd='AMEN')
                            [trip_amend_amen]
                            ,(SELECT ftrs.ftrs_nam
                            FROM rps_oth_srv_sales_db_ftrs ftrs WHERE ftrs.Oth_srv_rqst_num=sale.Oth_srv_rqst_num AND ftrs.oth_srl_num=sale.oth_srl_num AND ftrs.ftrs_cd='NAME')
                            [trip_amend_name]
                            ,(SELECT ftrs1.ftrs_nam
                            FROM rps_oth_srv_sales_db_ftrs ftrs1 WHERE ftrs1.Oth_srv_rqst_num=sale.Oth_srv_rqst_num AND ftrs1.oth_srl_num=sale.oth_srl_num AND ftrs1.ftrs_cd='NREF')
                            [trip_refund_nref]
                            ,(SELECT ftrs1.ftrs_nam 
                            FROM rps_oth_srv_sales_db_ftrs ftrs1 WHERE ftrs1.Oth_srv_rqst_num=sale.Oth_srv_rqst_num AND ftrs1.oth_srl_num=sale.oth_srl_num AND ftrs1.ftrs_cd='REFU')
                            [trip_refund_refu]
                            ,(SELECT ftrs1.ftrs_nam
                            FROM rps_oth_srv_sales_db_ftrs ftrs1 WHERE ftrs1.Oth_srv_rqst_num=sale.Oth_srv_rqst_num AND ftrs1.oth_srl_num=sale.oth_srl_num AND ftrs1.ftrs_cd='PREF')
                            [trip_refund_pref]
                            FROM rps_oth_srv_sales_db_dtls db
                            INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND db.oth_srl_num=sale.oth_srl_num
                            INNER JOIN rps_oth_srv_sales_db_tckt_dtls tckt ON tckt.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND db.oth_srl_num=tckt.oth_srl_num
                            INNER JOIN rps_room_anc_lnk lnk ON lnk.ref_num=db.Oth_srv_rqst_num AND lnk.ref_typ='A'
                            INNER JOIN wkg_dstrbsn_carriage_dtls dtls ON dtls.crrg_id=db.crrg_id AND lang_cd='en-GB'
                            LEFT OUTER JOIN wkg_supp_img_dtls img ON img.prod_id=dtls.crrg_id AND img.supp_map_id='DB' AND img.act_inact_ind=1 AND img.img_aval=1
                            WHERE db.Oth_srv_rqst_num IN(SELECT ref_no FROM @tab)
                            ORDER BY sale.Oth_srv_rqst_num,sale.oth_srl_num;                               
                             
                             SELECT ref_num AS Oth_srv_rqst_num, '1' AS oth_srl_num,sale.sale_Amount,sale.bkng_fee FROM rps_room_anc_lnk lnk
                             INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num=lnk.ref_num AND sale.oth_srl_num=1
                             WHERE sale_ref = @sale_ref AND ref_typ = 'A';

                             SELECT COUNT(*) AS psngr_cnt FROM rps_oth_srv_sales_db_psngr_dtls psngr
                             INNER JOIN rps_room_anc_lnk anc ON anc.ref_num = psngr.Oth_srv_rqst_num AND anc.ref_typ = 'A' AND anc.sale_ref = @sale_ref
                             WHERE psngr.Oth_srv_rqst_num IN (anc.ref_num) AND psngr.fld_id = 'type';
                            
                             SELECT lnk.sale_ref,dtls.crrg_nam [crrg_nam]
                            ,CASE WHEN ISNULL(rtrn_dprt_dttm,'') =''  THEN 'Outbound' ELSE 'Return' END leg_typ,
                            (SELECT stn.stn_nam 
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.dprt_stn
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [dprt_stn_nam],
                            (SELECT stn.stn_addr+', '+ISNULL(stn_post,'')+', '+ISNULL(cty.en_GB,'')
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.dprt_stn
                            LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls cty ON cty.cty_cd=stn.cty_cd
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [dprt_stn_address],
                            (SELECT REPLACE(CONVERT(VARCHAR,CONVERT(DATETIME,dprt_dttm),106),' ',' ')
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [dprt_stn_dt],
                            (SELECT CASE WHEN ISNULL(ovrd.dstrbsn_srvc_untl,'') <> '' THEN ovrd.dstrbsn_srvc_untl ELSE
                            CONVERT(VARCHAR(5),CONVERT(DATETIME,dprt_dttm),108) END
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id=sgmnt.crrg_id AND ovrd.supp_map_id='DB'
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [dprt_stn_tm],
                            (SELECT CASE WHEN ISNULL(ovrd.dstrbsn_srvc_untl,'') <> '' THEN 'OVRDTM' ELSE
                            'GSTTM' END
                            FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_supp_prod_ovrd ovrd ON ovrd.prod_id=sgmnt.crrg_id AND ovrd.supp_map_id='DB'
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [dprt_stn_tm_typ],
                            (SELECT stn.stn_nam FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.arvl_stn
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [arvl_stn_nam],
                            (SELECT stn.stn_addr+', '+ISNULL(stn_post,'')+', '+ISNULL(cty.en_GB,'') FROM rps_oth_srv_sales_db_sgmnt_dtls sgmnt
                            LEFT OUTER JOIN wkg_dstrbsn_loc_stn_dtls stn ON stn.stn_cd=sgmnt.arvl_stn
                            LEFT OUTER JOIN wkg_dstrbsn_loc_cty_dtls cty ON cty.cty_cd=stn.cty_cd
                            WHERE sgmnt.Oth_srv_rqst_num=sgmnt1.Oth_srv_rqst_num AND sgmnt.oth_srl_num=sgmnt1.oth_srl_num AND sgmnt.sgmnt_srl=sgmnt1.sgmnt_srl
                            ) [arvl_stn_address],
                            CASE WHEN ISNULL(sgmnt1.wait_tm_hr,0) > 0 AND ISNULL(sgmnt1.wait_tm_min,0) > 0 THEN 
                            LTRIM(RTRIM(ISNULL(CONVERT(VARCHAR,sgmnt1.wait_tm_hr),'') +' hrs '+ISNULL(CONVERT(VARCHAR,sgmnt1.wait_tm_min),'')+' mins'))
                            WHEN ISNULL(sgmnt1.wait_tm_hr,0) > 0 AND ISNULL(sgmnt1.wait_tm_min,0) = 0 THEN 
                            LTRIM(RTRIM(ISNULL(CONVERT(VARCHAR,sgmnt1.wait_tm_hr),'') +' hrs'))
                            WHEN ISNULL(sgmnt1.wait_tm_hr,0) = 0 AND ISNULL(sgmnt1.wait_tm_min,0) > 0 THEN 
                            LTRIM(RTRIM(ISNULL(CONVERT(VARCHAR,sgmnt1.wait_tm_min),'')+' mins'))
                            ELSE ''
                            END AS [wait_hr_min],crrg_vchl_no
                            FROM rps_oth_srv_sales_db_dtls db
                            INNER JOIN rps_oth_srv_sales_dtls sale ON sale.Oth_srv_rqst_num=db.Oth_srv_rqst_num AND db.oth_srl_num=sale.oth_srl_num
                            INNER JOIN rps_oth_srv_sales_db_sgmnt_dtls sgmnt1 ON sgmnt1.Oth_srv_rqst_num=sale.Oth_srv_rqst_num AND sgmnt1.oth_srl_num=sale.oth_srl_num
                            INNER JOIN rps_room_anc_lnk lnk ON lnk.ref_num=db.Oth_srv_rqst_num AND lnk.ref_typ='A'
                            INNER JOIN wkg_dstrbsn_carriage_dtls dtls ON dtls.crrg_id=db.crrg_id AND lang_cd='en-GB'
                            WHERE db.Oth_srv_rqst_num IN(SELECT ref_no FROM @tab)
                            ORDER BY sale.Oth_srv_rqst_num,sale.oth_srl_num,sgmnt_srl;";

            var ds = await DBUtils(true).GetDataSetAsync(query, dbParamters);
            return ds;
        }

        private async Task<DbVoucherDetailsOutput> ProcessVoucherDetails( string saleRef, DbVoucherDetailsPassengerCount passengerCount,string SSMId)
        {
            var output = new DbVoucherDetailsOutput();
            var ds = await VoucherDetails(saleRef);

            output.AmtPaid = ds.Tables[0].Rows[0].Field<decimal>("Amount").ToString("F2");
            output.SaleRef = ds.Tables[0].Rows[0].Field<decimal>("sale_ref").ToString();
            output.Crncy = ds.Tables[0].Rows[0].Field<string>("crncy_cd");
            output.CntryCd = ds.Tables[0].Rows[0].Field<string>("cntry_cd");
            output.CmpnyNam = ds.Tables[0].Rows[0].Field<string>("cmpny_nam");
            output.CmpnyAddr1 = ds.Tables[0].Rows[0].Field<string>("cmpny_addr1");
            output.CmpnyAddr2 = ds.Tables[0].Rows[0].Field<string>("cmpny_addr2");
            output.CmpnyVatDtls = ds.Tables[0].Rows[0].Field<string>("cmpny_vat_dtls");
            output.CustSrvcEmail = ds.Tables[0].Rows[0].Field<string>("custsrvc_email");
            output.CustSrvcTel = ds.Tables[0].Rows[0].Field<string>("custsrvc_tel");
            output.CmpnyRcptNote = ds.Tables[0].Rows[0].Field<string>("cmpny_rcpt_note");
            output.CmpnyRcptInfo = ds.Tables[0].Rows[0].Field<string>("cmpny_rcpt_info");
            output.CmpnyRcptNam = ds.Tables[0].Rows[0].Field<string>("cmpny_rcpt_nam");
            output.CustSrvcDmn = ds.Tables[0].Rows[0].Field<string>("custsrvc_dmn");
            output.CustsrvcCntrlrTel= ds.Tables[0].Rows[0].Field<string>("custsrvc_cntrlr_tel");

            var supplierBookings = ds.Tables[1].AsEnumerable().GroupBy(r => r.Field<string>("Oth_srv_rqst_num")).Count();
            var bookings = ds.Tables[2].Rows.Count;
            var SaleTotal = ds.Tables[2].AsEnumerable().Sum(r => r.Field<decimal>("sale_Amount")).ToString("F2");
            var BkngFeeTotal = ds.Tables[2].AsEnumerable().Sum(r => r.Field<decimal>("bkng_fee")).ToString("F2");

            passengerCount.Count = ds.Tables[3].Rows[0].Field<int>("psngr_cnt");
            if(bookings == supplierBookings)
                output.Tickets = ParseTickets(ds.Tables[1], SaleTotal, BkngFeeTotal, SSMId);

            var TicketHeightCnt = ds.Tables[4].AsEnumerable()
            .GroupBy(r => r.Field<string>("leg_typ"))
            .Select(g => new { LegType = g.Key, Count = g.Count() })
            .ToList();

            if (TicketHeightCnt.First().Count == 1)
            {
                output.TicketHeight = "875";
            }
            else if (TicketHeightCnt.First().Count == 2)
            {
                output.TicketHeight = "1100";
            }
            else if (TicketHeightCnt.First().Count == 3)
            {
                output.TicketHeight = "1325";
            }
            else
            {
                output.TicketHeight = "1550";
            }

            output.Segment= ds.Tables[4].AsEnumerable().Select(row => new DbVoucherSegmentDetails
            {
                CarrierName = row.Field<string>("crrg_nam"),                
                LegTyp = row.Field<string>("leg_typ"),
                DprtStnNam = row.Field<string>("dprt_stn_nam"),
                DprtStnAddress = row.Field<string>("dprt_stn_address"),
                DprtStnDt = row.Field<string>("dprt_stn_dt"),
                DprtStnTm = row.Field<string>("dprt_stn_tm"),
                DprtStnTmTyp = row.Field<string>("dprt_stn_tm_typ"),
                ArvlStnNam = row.Field<string>("arvl_stn_nam"),
                ArvlStnAddress = row.Field<string>("arvl_stn_address"),
                WaitHrMin = row.Field<string>("wait_hr_min"),
                CrrgVchlNo= row.Field<string>("crrg_vchl_no")

            }).ToList();

            return output;
        }

        private async Task RetryBookingStatus( SessionInfo sessionInfo, DbVoucherDetailsInput input )
        {
            var ds = await VoucherDetails(input.SaleRef);
            var wkgRefs = ds.Tables[2].AsEnumerable()
                          .Select(r => (r.Field<string>("Oth_srv_rqst_num"), r.Field<string>("oth_srl_num")))
                          .ToList();

            var tasks = wkgRefs.Select(item => DbBookingStatusRefresh(sessionInfo, new DbBookingDetailsInp
            {
                Poscd = input.Poscd,
                SSMId = input.SSMId,
                OthSrvReqNo = item.Item1,
                OthSrvSrlNo = item.Item2
            })).ToList();

            await Task.WhenAll(tasks);
        }

        private List<DbVoucherDetailsOutputTickets> ParseTickets(DataTable ticketsTable, string SaleTotal, string BkngFeeTotal,string SSMId)
        {
            return ticketsTable.AsEnumerable().Select(row => new DbVoucherDetailsOutputTickets
            {
                CarrierName = row.Field<string>("crrg_nam"),
                ImgNam = row.Field<string>("img_nam"),
                QrCd = row.Field<string>("qr_cd"),
                CarrierBkngNum = row.Field<string>("crrg_bkng_no"),
                DstBkngNum = row.Field<string>("dstrbsn_bkng_no"),
                DprtStn = "",
                ArvlStn = "",
                OutletCd = row.Field<string>("Outlt_cd"),
                Dttm = row.Field<string>("dt"),
                Fare = row.Field<string>("fare_nam"),
                PsngrTyp = row.Field<string>("fld_txt"),
                OthSrvReqNo = row.Field<string>("Oth_srv_rqst_num"),
                OthSrlNo = row.Field<decimal>("oth_srl_num").ToString(),
                SaleAmt = SaleTotal,
                BkngFee = BkngFeeTotal,
                LegTyp = row.Field<string>("leg_typ"),
                DprtStnNam= row.Field<string>("dprt_stn_nam"),
                DprtStnAddress = row.Field<string>("dprt_stn_address"),
                DprtStnDt = row.Field<string>("dprt_stn_dt"),
                DprtStnTm = row.Field<string>("dprt_stn_tm"),
                DprtStnTmTyp= row.Field<string>("dprt_stn_tm_typ"),
                ArvlStnNam = row.Field<string>("arvl_stn_nam"),
                ArvlStnAddress = row.Field<string>("arvl_stn_address"),
                TcktBase64 = row.Field<string>("tckt_base64"),
                GstNam = row.Field<string>("first_name").Trim()+" "+ row.Field<string>("last_name").Trim(),
                ValidPeriod = row.Field<string>("valid_period"),
                BkdDate = row.Field<string>("bkd_date"),
                PurchaseFrm = row.Field<string>("purchase_frm")+" "+ SSMId,
                TripAmendAmen = row.Field<string>("trip_amend_amen"),
                TripAmendName = row.Field<string>("trip_amend_name"),
                TripRefundNref = row.Field<string>("trip_refund_nref"),
                TripRefundRefu = row.Field<string>("trip_refund_refu"),
                TripRefundPref = row.Field<string>("trip_refund_pref")

            }).ToList();

            //row.Field<decimal>("sale_Amount").ToString()
            //row.Field<decimal>("bkng_fee").ToString()
        }

        //private void DownloadPdfThread( SessionInfo sessionInfo, DonwloadTicketInput input)
        //{
        //    _ = Task.Run(async () =>
        //    {
        //        using var scope = CreateScope();
        //        ISSMCoachService service = scope.ServiceProvider.GetService(typeof(ISSMCoachService)) as ISSMCoachService;
        //        await service.DonwloadTicket(sessionInfo, input);
        //    });
        //}
        private async Task DownloadPdfThread(SessionInfo sessionInfo, DonwloadTicketInput input)
        {
            try
            {
                this.Logger.LogInformation("DownloadPdfThread Started");
                using var scope = CreateScope();
                ISSMCoachService service = scope.ServiceProvider.GetService(typeof(ISSMCoachService)) as ISSMCoachService;
                await service.DonwloadTicket(sessionInfo, input);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, $"{input.ToJsonText()}");
            }
        }
        private string FormatDate( string dateStr, out string date )
        {
            DateOnly dt = DateOnly.ParseExact(dateStr, "dd-MMM-yyyy", CultureInfo.InvariantCulture);
            date = dt.ToString("yyyy-MM-dd");
            return date;
        }

        //private void DownloadDbQRCodeThread(SessionInfo sessionInfo, DownloadQRCodeInput input)
        //{
        //    _ = Task.Run(async () =>
        //    {
        //        using var scope = CreateScope();
        //        ISSMCoachService service = scope.ServiceProvider.GetService(typeof(ISSMCoachService)) as ISSMCoachService;
        //        await service.DonwloadDbQRCode(sessionInfo, input);
        //    });
        //}
        private async Task DownloadDbQRCodeThread(SessionInfo sessionInfo, DownloadQRCodeInput input)
        {
            try
            {
                this.Logger.LogInformation("DownloadDbQRCodeThread Started");
                using var scope = CreateScope();
                ISSMCoachService service = scope.ServiceProvider.GetService(typeof(ISSMCoachService)) as ISSMCoachService;
                await service.DonwloadDbQRCode(sessionInfo, input);
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, $"{input.ToJsonText()}");
            }
        }


        #endregion

    }
}