using WKG.Coach.Core.Domain;
using WKG.Distribusion.Interfaces;
using Microsoft.Extensions.Logging;
using WKG.General.Core.Domain;
using Microsoft.Extensions.Configuration;
using WKG.General;
using System.Globalization;
using System.Text;

namespace WKG.Distribusion
{
    public class DistribusionCoachService : IDistribusionCoachService
    {
        #region elements

        ILogger<DistribusionCoachService> _logger = null;
        Config _configInfo = null;
        IConfiguration _iconfig = null;

        #endregion

        #region Contructor

        public DistribusionCoachService(ILogger<DistribusionCoachService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion

        #region public Methods
        public async Task<CoachOutput<DbConnectedStnApi>> GetConnectedStationDtlsAsync(DbConnectedStationInput input)
        {
            var output = new CoachOutput<DbConnectedStnApi>();
            output.Log = new List<ApiLogItem>();
            try
            {
                output.Log.Add(new ApiLogItem()
                {
                    Request = new ApiRequest { RequestType = ApiRequestTypes.ApiRequest, RequestStr = "connected_stations", Logdt = DateTime.Now }
                });
                var temp = new DbConnectedStnApi();
                string error = await ConnectedStationRecursion("connected_stations",temp.Data);
                if (string.IsNullOrEmpty(error))
                {
                    output.Result = temp;
                }
                else
                {
                    output.Error = error;
                }
                output.Log.Add(new ApiLogItem()
                {
                    Response = new ApiResponse { ResponseType = ApiResponseTypes.ApiResponse, ResponseStr = temp.ToJsonText(), Logdt = DateTime.Now }
                });
            }
            catch(Exception ex)
            {
                output.Log.Add(new ApiLogItem()
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = ex.Message,
                        Logdt = DateTime.Now
                    }
                });
            }

            return output;
        }

        public async Task<CoachOutput<DbFindResponse>> FindTripsAsync( DbAvailablityInput input, string locale )
        {
            var output = new CoachOutput<DbFindResponse>();
            output.Log = new List<ApiLogItem>();
            // formating rps date format to distribusion date format
            FormatDateTime(input.DepDttm, out string depDt, out string depTm);

            var requestUri = new StringBuilder($"connections/find?currency={input.CrncyCd}&locale={locale}&departure_date={depDt}&departure_start_time={depTm}&pax={input.Pax}");

            // Parse Return Date & Time (if available)
            if (!string.IsNullOrEmpty(input.RtnDttm))
            {
                FormatDateTime(input.RtnDttm, out string rtnDt, out string rtnTm);
                requestUri.Append($"&return_date={rtnDt}&return_start_time={rtnTm}");
            }

            if (!string.IsNullOrEmpty(input.DepStnMultiCd) || !string.IsNullOrEmpty(input.ArrStnMultiCd))
                requestUri.Append($"&multiple_legs=true");

            if (!string.IsNullOrEmpty(input.DepStnMultiCd))
            {
                foreach (var i in input.DepStnMultiCd.Split(",",StringSplitOptions.RemoveEmptyEntries))
                {
                    requestUri.Append($"&departure_stations[]={i.Trim()}");
                }
            }
            else
            {
                // Departure Type Handling using pattern matching
                requestUri.Append(input.DepType.ToUpper() switch
                {
                    "CITY" => $"&departure_city={input.DepStncd}",
                    "AREA" => $"&departure_area={input.DepStncd}",
                    _ => $"&departure_stations[]={input.DepStncd}"
                });
            }

            if (!string.IsNullOrEmpty(input.ArrStnMultiCd))
            {
                foreach (var i in input.ArrStnMultiCd.Split(",", StringSplitOptions.RemoveEmptyEntries))
                {
                    requestUri.Append($"&arrival_stations[]={i.Trim()}");
                }
            }
            else
            {
                // Arrival Type Handling using pattern matching
                requestUri.Append(input.ArrType.ToUpper() switch
                {
                    "CITY" => $"&arrival_city={input.ArrStncd}",
                    "AREA" => $"&arrival_area={input.ArrStncd}",
                    _ => $"&arrival_stations[]={input.ArrStncd}"
                });
            }
            // Adding Api Request to log List
            output.Log.Add(new ApiLogItem 
            { 
                Request = new ApiRequest 
                { 
                    RequestType = ApiRequestTypes.ApiRequest, 
                    RequestStr = requestUri.ToString(), 
                    Logdt = DateTime.Now
                }
            });
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, requestUri.ToString());
                // Adding Api Response to log List
                output.Log.Add(new ApiLogItem 
                { 
                    Response = new ApiResponse 
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
                if (status)
                {
                    output.Result = response.ToJsonObject<DbFindResponse>();
                    output.Status = status;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;
                    // Adding Api Error to log List
                    output.Log.Add(new ApiLogItem 
                    {
                        Response = new ApiResponse
                        {
                            ResponseType = ApiResponseTypes.ApiResponse,
                            ResponseStr = response,
                            Logdt = DateTime.Now
                        },
                        Error = new ErrorLog
                        {
                            ErrorType = ErrorLogTypes.ApiError,
                            ErrorMessage = $"Distribusion Api Exception for Request: {requestUri.ToString()}",
                            ErrorDetail = response,
                            ErrorMethodName = nameof(FindTripsAsync),
                            Logdt = DateTime.Now
                        }
                    });
                }
            }
            catch(Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(FindTripsAsync)}, for Request: {requestUri.ToString()}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(FindTripsAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbVacancyApiOutput>> TripVacancyAsync( DbVacancyApiInput input )
        {
            var output = new CoachOutput<DbVacancyApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = string.Empty;
            string response = string.Empty;
            try
            {
                FormatDateTime(input.departure_time, out string DepDate, out string DepTime);
                FormatDateTime(input.arrival_time, out string ArrDate, out string ArrTime);
                request = $"connections/vacancy?marketing_carrier={input.marketing_carrier}&departure_station={input.departure_station}&arrival_station={input.arrival_station}&currency={input.currency}&passengers[][pax]={input.pax}&fare_class={input.fare_class}&passengers[][type]={input.pax_type}&include=ancillary_options&departure_time={$"{DepDate}T{DepTime}"}&arrival_time={$"{ArrDate}T{ArrTime}"}";
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
                if (status)
                {
                    output.Status = status;
                    output.Result = response.ToJsonObject<DbVacancyApiOutput>();
                }
                else
                {
                    output.Status = status;
                    output.Error = error;
                    // Adding Api Error to log List
                    output.Log.Add(new ApiLogItem
                    {
                        Response = new ApiResponse
                        {
                            ResponseType = ApiResponseTypes.ApiResponse,
                            ResponseStr = response,
                            Logdt = DateTime.Now
                        },
                        Error = new ErrorLog
                        {
                            ErrorType = ErrorLogTypes.ApiError,
                            ErrorMessage = $"Distribusion Api Exception for Request: {request}",
                            ErrorDetail = response,
                            ErrorMethodName = nameof(TripVacancyAsync),
                            Logdt = DateTime.Now
                        }
                    });
                }
            }
            catch(Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(TripVacancyAsync)}, for Request: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(TripVacancyAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = request,
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbBookingSchema>> BookingSchemaAsync( string carrierId )
        {
            var output = new CoachOutput<DbBookingSchema>();
            output.Log = new List<ApiLogItem>();
            string request = string.Empty;
            string response = string.Empty;
            try
            {
                request = $"marketing_carriers/{carrierId}/booking/schema";
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, request.ToString());
                if (status)
                {
                    output.Status = status;
                    output.Result = response.ToJsonObject<DbBookingSchema>();
                }
                else
                {
                    output.Status = status;
                    output.Error = error;
                    // Adding Api Error to log List
                    output.Log.Add(new ApiLogItem
                    {
                        Response = new ApiResponse
                        {
                            ResponseType = ApiResponseTypes.ApiResponse,
                            ResponseStr = response,
                            Logdt = DateTime.Now
                        },
                        Error = new ErrorLog
                        {
                            ErrorType = ErrorLogTypes.ApiError,
                            ErrorMessage = $"Distribusion Api Exception for Request: {request}",
                            ErrorDetail = response,
                            ErrorMethodName = nameof(BookingSchemaAsync),
                            Logdt = DateTime.Now
                        }
                    });
                }
            }
            catch( Exception ex )
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(BookingSchemaAsync)}, for Request: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(BookingSchemaAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = request,
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbReservationApiOutput>> TripReservationAsync( DbReservationApiInput input )
        {
            var output = new CoachOutput<DbReservationApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = "reservations/create";
            string response = string.Empty;
            try
            {
                FormatDateTime(input.departure_time, out string depDt, out string depTim);
                FormatDateTime(input.arrival_time, out string arrDt, out string arrTim);
                input.departure_time = $"{depDt}T{depTim}";
                input.arrival_time = $"{arrDt}T{arrTim}";
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, request, input.ToJsonText());
                if (status)
                {
                    output.Status = status;
                    output.Result = response.ToJsonObject<DbReservationApiOutput>();
                }
                else
                {
                    output.Status = status;
                    output.Error = error;
                    // Adding Api Error to log List
                    output.Log.Add(new ApiLogItem
                    {
                        Response = new ApiResponse
                        {
                            ResponseType = ApiResponseTypes.ApiResponse,
                            ResponseStr = response,
                            Logdt = DateTime.Now
                        },
                        Error = new ErrorLog
                        {
                            ErrorType = ErrorLogTypes.ApiError,
                            ErrorMessage = $"Distribusion Api Exception for Request Url: {request}, Request Body: {input.ToJsonText()}",
                            ErrorDetail = response,
                            ErrorMethodName = nameof(TripReservationAsync),
                            Logdt = DateTime.Now
                        }
                    });
                }
            }
            catch(Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(TripReservationAsync)}, for Request Url: {request}, Request Body: {input.ToJsonText()}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(TripReservationAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}, Request Body: {input.ToJsonText()}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbReservationApiOutput>> TripReservationCancelationAsync( string reservationId )
        {
            var output = new CoachOutput<DbReservationApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = "reservations/cancel";
            var requestBody = new { reservation_id = reservationId };
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Put, request, requestBody.ToJsonText());
                if (status)
                {
                    output.Status = status;
                    output.Result = response.ToJsonObject<DbReservationApiOutput>();
                }
                else
                {
                    output.Status = status;
                    output.Error = error;
                    // Adding Api Error to log List
                    output.Log.Add(new ApiLogItem
                    {
                        Response = new ApiResponse
                        {
                            ResponseType = ApiResponseTypes.ApiResponse,
                            ResponseStr = response,
                            Logdt = DateTime.Now
                        },
                        Error = new ErrorLog
                        {
                            ErrorType = ErrorLogTypes.ApiError,
                            ErrorMessage = $"Distribusion Api Exception for Request Url: {request}, Request Body: {requestBody.ToJsonText()}",
                            ErrorDetail = response,
                            ErrorMethodName = nameof(TripReservationCancelationAsync),
                            Logdt = DateTime.Now
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(TripReservationCancelationAsync)}, for Request Url: {request}, Request Body: {requestBody.ToJsonText()}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(TripReservationCancelationAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}, Request Body: {requestBody.ToJsonText()}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbReservationApiOutput>> TripReservationConfirmationAsync(Dictionary<string, object> input)
        {
            var output = new CoachOutput<DbReservationApiOutput>();
            output.Log = new List<ApiLogItem>();
            string response = string.Empty;
            string request = "reservations/confirm";
            string departureDttm = (string)input["departure_time"];
            string arrivalDttm = (string)input["arrival_time"];
            FormatDateTime(departureDttm, out string depDt, out string depTm);
            FormatDateTime(arrivalDttm, out string arvlDt, out string arvlTm);
            input["departure_time"] = $"{depDt}T{depTm}";
            input["arrival_time"] = $"{arvlDt}T{arvlTm}";
            var requestBody = input.ToJsonText();
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Put, request, requestBody);
                if (status)
                {
                    output.Status = status;
                    output.Result = response.ToJsonObject<DbReservationApiOutput>();
                    output.ApiResponse = response;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;
                    output.ApiResponse = response;
                    // Adding Api Error to log List
                    output.Log.Add(new ApiLogItem
                    {
                        Response = new ApiResponse
                        {
                            ResponseType = ApiResponseTypes.ApiResponse,
                            ResponseStr = response,
                            Logdt = DateTime.Now
                        },
                        Error = new ErrorLog
                        {
                            ErrorType = ErrorLogTypes.ApiError,
                            ErrorMessage = $"Distribusion Api Exception for Request Url: {request}, Request Body: {requestBody.ToJsonText()}",
                            ErrorDetail = response,
                            ErrorMethodName = nameof(TripReservationConfirmationAsync),
                            Logdt = DateTime.Now
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(TripReservationConfirmationAsync)}, for Request Url: {request}, Request Body: {requestBody.ToJsonText()}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(TripReservationConfirmationAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}, Request Body: {requestBody.ToJsonText()}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbReservationApiOutput>> TripReservationStatus( string reservationId )
        {
            var output = new CoachOutput<DbReservationApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = $"reservations/{reservationId}";
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
                output.Status = status;
                if (status)
                    output.Result = response.ToJsonObject<DbReservationApiOutput>();
                output.Error = error;
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(TripReservationStatus)}, for Request Url: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(TripReservationStatus),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.ApiResponse = response;
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbReservationApiOutput>> TripBookingStatus( string reservationId,bool isRecursion)
        {
            var output = new CoachOutput<DbReservationApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = $"reservations/{reservationId}";
            string response = string.Empty;
            try
            {
                await Task.Delay(2000);
                if (isRecursion)
                {
                    await BookingStatusRecursion(request, output, DateTime.Now); 
                }
                else { 
                    await BookingStatusRetry(request, output);
                }

                if(output.Status && output.Result.data.attributes.state.ToUpper() == "CONFIRMED")
                {
                    output.Status = true;
                    var dtls = await BookingDetails(output.Result.data.relationships.booking.data.id);
                    if (dtls.Status)
                    {
                        output.Result.data.attributes.marketing_carrier_booking_number = dtls.Result.data.attributes.marketing_carrier_booking_number;
                        output.Result.data.attributes.distribusion_booking_number = dtls.Result.data.attributes.distribusion_booking_number;
                        output.Result.data.attributes.bookingDtls = dtls.Result.ToJsonText();
                        int psngrSrl = 1;
                        foreach (var item in dtls.Result.included)
                        {
                            string type = item.type.ToString();
                            if(type == "passengers")
                            {
                                string qrCd = item.attributes.serial_code.ToString();
                                output.Result.data.attributes.passengers.Add($"{psngrSrl++}", qrCd);
                            }
                            if (type == "segments")
                            {
                                string segmentIndex = item.attributes.index.ToString();
                                string vehicleNumber = item.attributes.vehicle_number.ToString();
                                string line = (item.attributes?.line !="" ? item.attributes.line.ToString():"");
                                line = (line != "" ? line : vehicleNumber);
                                if (!string.IsNullOrEmpty(line))
                                    output.Result.data.attributes.segments.Add(segmentIndex, line);
                            }
                        }
                    }
                    else
                    {
                        output.Error = dtls.Error;
                    }
                }
                else
                {
                    output.Status = false;
                    output.Result.data.attributes.bookingDtls = output.Result.ToJsonText();
                    
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(TripReservationConfirmationAsync)}, for Request Url: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(TripReservationConfirmationAsync),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbBookingDetails>> BookingDetails(string bookingId)
        {
            var output = new CoachOutput<DbBookingDetails>();
            output.Log = new List<ApiLogItem>();
            string request = $"bookings/{bookingId}";
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
                output.Status = status;
                if (status)
                {
                    output.Result = response.ToJsonObject<DbBookingDetails>();
                }
                else
                {
                    output.Error = error;
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(BookingDetails)}, for Request Url: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(BookingDetails),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbCancellationConditionApiOutput>> BookingCancellationCondition( string bookingId )
        {
            var output = new CoachOutput<DbCancellationConditionApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = $"cancellations/conditions?booking={bookingId}";
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
                output.Status = status;
                if(status)
                    output.Result = response.ToJsonObject<DbCancellationConditionApiOutput>();
                output.Error = error;
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(BookingCancellationCondition)}, for Request Url: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(BookingCancellationCondition),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DbCancellationApiOutput>> BookingCancellation( string bookingId )
        {
            var output = new CoachOutput<DbCancellationApiOutput>();
            output.Log = new List<ApiLogItem>();
            string request = "cancellations/create";
            var requestBody = (new { booking = bookingId }).ToJsonText();
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, request, requestBody);
                output.Status = status;
                output.Result = response.ToJsonObject<DbCancellationApiOutput>();
                output.Error = error;
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(BookingCancellation)}, for Request Url: {request}, Request Body: {requestBody}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(BookingCancellation),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}, Request Body: {requestBody}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response,
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<byte[]>> PdfTicketDownload(string bookingId )
        {
            var output = new CoachOutput<byte[]>();
            output.Log = new List<ApiLogItem>();
            string request = $"bookings/{bookingId}/tickets?type=pdf";
            byte[] response = new byte[0];
            try
            {
                (bool status, response, string error) = await ExecuteApiPdfRequest(request);
                output.Status = status;
                output.Result = response;
                output.Error = error;
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response.ToJsonText(),
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(PdfTicketDownload)}, for Request Url: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(PdfTicketDownload),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response.ToJsonText(),
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        public async Task<CoachOutput<DownloadQRCodeOutput>> DBQRCodeDownload(string bookingId)
        {
            var output = new CoachOutput<DownloadQRCodeOutput>();
            output.Log = new List<ApiLogItem>();
            string request = $"bookings/{bookingId}/tickets?type=qr-code-png";
            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
                output.Status = status;
                if(status)
                    output.Result = response.ToJsonObject<DownloadQRCodeOutput>();
                output.Error = error;
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;
                // Adding Method Exception to log List
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response.ToJsonText(),
                        Logdt = DateTime.Now
                    },
                    Error = new ErrorLog
                    {
                        ErrorType = ErrorLogTypes.Exception,
                        ErrorMessage = $"Exception in Method:{nameof(DBQRCodeDownload)}, for Request Url: {request}",
                        ErrorDetail = ex.ToJsonText(),
                        ErrorMethodName = nameof(DBQRCodeDownload),
                        Logdt = DateTime.Now
                    }
                });
            }
            finally
            {
                output.Log.Add(new ApiLogItem
                {
                    Request = new ApiRequest
                    {
                        RequestType = ApiRequestTypes.ApiRequest,
                        RequestStr = $"Request Url: {request}",
                        Logdt = DateTime.Now
                    }
                });
                output.Log.Add(new ApiLogItem
                {
                    Response = new ApiResponse
                    {
                        ResponseType = ApiResponseTypes.ApiResponse,
                        ResponseStr = response.ToJsonText(),
                        Logdt = DateTime.Now
                    }
                });
            }
            return output;
        }

        #endregion

        #region Private Methods

        private async Task<(bool, string ,string)> ExecuteApiRequest( HttpMethod action, string url, string? body = null )
        {
            string error = string.Empty;
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("api-key", _configInfo.end_pnt_key1);

                Uri fullUri = new Uri(_configInfo.end_pnt_url + url);

                HttpRequestMessage request = new HttpRequestMessage();
                request.RequestUri = fullUri;
                request.Method = action;

                if (body != null && (action == HttpMethod.Post || action == HttpMethod.Put || action == HttpMethod.Patch))
                {
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                }

                using var response = await client.SendAsync(request);
                string output = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode) error = HandleError(output);
                return (response.IsSuccessStatusCode, output, error);
            }
            catch (Exception ex)
            {
                return (false, "", ex.Message);
            }
        }

        private async Task<(bool, byte[], string)> ExecuteApiPdfRequest(string url )
        {
            string error = string.Empty;
            byte[] output = new byte[0];
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("api-key", _configInfo.end_pnt_key1);

                Uri fullUri = new Uri(_configInfo.end_pnt_url + url);

                HttpRequestMessage request = new HttpRequestMessage();
                request.RequestUri = fullUri;
                request.Method = HttpMethod.Get;

                using var response = await client.SendAsync(request);
                
                if (!response.IsSuccessStatusCode)
                {
                    string errorResponse = await response.Content.ReadAsStringAsync();
                    error = HandleError(errorResponse);
                }
                else
                {
                    output = await response.Content.ReadAsByteArrayAsync();
                }
                return (response.IsSuccessStatusCode, output, error);
            }
            catch(Exception ex)
            {
                return (false, new byte [0], ex.Message);
            }
        }

        private string HandleError(string response )
        {
            try
            {
                var errorObj = response.ToJsonObject<DbError>();
                return errorObj.errors[0].title;
            }
            catch
            {
                return response;
            }
        }

        private string FormatDateTime( string dateTimeStr, out string date, out string time )
        {
            DateTime dt = DateTime.ParseExact(dateTimeStr, "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
            date = dt.ToString("yyyy-MM-dd");
            time = dt.ToString("HH:mm");
            return date;
        }

        private async Task<string> ConnectedStationRecursion(string url, List<ConnectedStationData> input)
        {
            string error = string.Empty;
            var (status, response, apiError) = await ExecuteApiRequest(HttpMethod.Get, url);
            if (!response.Contains('×'))
            {
                var temp = response.ToJsonObject<DbConnectedStnApi>();
                input.AddRange(temp.Data);
                if (temp.Links != null)
                {
                    await ConnectedStationRecursion(temp.Links.Next, input);
                }
            }
            else
            {
                error = apiError;
            }
            return error;
        }

        private async Task BookingStatusRecursion( string request, CoachOutput<DbReservationApiOutput> result, DateTime startTime )
        {
            (bool status, string response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
            if (status)
            {
                var temp = response.ToJsonObject<DbReservationApiOutput>();
                string state = temp.data.attributes.state.ToUpper();
                var currTime = DateTime.Now;
                if ((state != "CONFIRMED" && state != "FAILED" && state != "TIMES OUT") && (currTime - startTime).TotalMinutes < 10)
                {
                    await Task.Delay(10000);
                    await BookingStatusRecursion(request, result, startTime);
                }
                else
                {
                    result.Status = true;
                    result.Result = temp;
                    result.Error = error;
                }
            }
            else
            {
                result.Status = false;
                result.Error = error;
            }
            result.ApiRequest = request;
            result.ApiResponse = response;
        }

        private async Task BookingStatusRetry(string request, CoachOutput<DbReservationApiOutput> result, int attempt = 0)
        {
            (bool status, string response, string error) = await ExecuteApiRequest(HttpMethod.Get, request);
            if (status)
            {
                var temp = response.ToJsonObject<DbReservationApiOutput>();
                string state = temp.data.attributes.state.ToUpper();
                var currTime = DateTime.Now;
                if ((state != "CONFIRMED" && state != "FAILED" && state != "TIMES OUT") && attempt < 2)
                {  
                    await Task.Delay(10000);
                    await BookingStatusRetry(request, result, attempt + 1);
                }
                else
                {
                    result.Status = true;
                    result.Result = temp;
                    result.Error = error;
                }
            }
            else
            {
                result.Status = false;
                result.Error = error;
            }
            result.ApiRequest = request;
            result.ApiResponse = response;
        }

        #endregion

    }
}


