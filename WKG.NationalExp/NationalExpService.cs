using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WKG.Coach.Core.Domain;
using WKG.General;
using WKG.General.Core.Domain;
using WKG.NationalExp.Interfaces;
using static WKG.General.Common;

namespace WKG.NationalExp
{
    public class NationalExpService : INationalExpService
    {
        #region elements

        ILogger<NationalExpService> _logger = null;
        Config _configInfo = null;
        IConfiguration _iconfig = null;

        #endregion

        #region Constructor
        public NationalExpService(ILogger<NationalExpService> logger, Config configJson)
        {
            this._logger = logger;
            this._configInfo = configJson;
        }

        #endregion

        #region NX Availability 
        public async Task<CoachOutput<NXAvalApiResponse>> FindAvailabilityAsync(CoachAvalReq input, Dictionary<string, string> passList, string enableDbLog)
        {
            var output = new CoachOutput<NXAvalApiResponse>();
            output.Log = new List<ApiLogItem>();

            FormatDateTime(input.DprtDttm, out string depDt, out string depTm);

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "ThirdParty4API/pub_PartnerApi_Binder_FindJourneys" : "ThirdParty4API/pub_PartnerApi_Binder_FindJourneys";

            var requestJson = new
            {
                findJourneys = new
                {
                    partnerIdentifier = BuildPartnerIdntfr(),
                    journeyRequest = new
                    {
                        fromLocationCode = input.DprtLocCd,
                        toLocationCode = input.ArvlLocCd,
                        dateTime = $"{depDt}T{depTm}",
                        departArrivalIndicator = APIConfig.NXConfig.DprtArvlIndctr.ContainsKey(input.DprtArvlIndctrNX.ToUpper()) ? APIConfig.NXConfig.DprtArvlIndctr[input.DprtArvlIndctrNX.ToUpper()] : APIConfig.NXConfig.DprtArvlIndctr["D"],
                        direction = APIConfig.NXConfig.JrnyDirection.ContainsKey(input.DirectionNX.ToUpper()) ? APIConfig.NXConfig.JrnyDirection[input.DirectionNX.ToUpper()] : APIConfig.NXConfig.JrnyDirection["O"],
                        journeyType = APIConfig.NXConfig.JrnyTyp.ContainsKey(input.JrnyTypNX.ToUpper()) ? APIConfig.NXConfig.JrnyTyp[input.JrnyTypNX.ToUpper()] : APIConfig.NXConfig.JrnyTyp["S"],
                        passengerSummary = passList,
                        journeyListSize = APIConfig.NXConfig.AvalJrnyListSize,
                        journeyId = (input.JrnyTypNX?.ToString().ToUpper() == "R" && input.DirectionNX?.ToString().ToUpper() == "I") ? input.OutbndJrnyIdNX : null
                    }
                }
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "AVAL");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXAvalApiResponse>();
                    output.Status = status;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(FindAvailabilityAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(FindAvailabilityAsync)}", ex.Message, ex.ToJsonText(), nameof(FindAvailabilityAsync));

            }

            return output;
        }

        #endregion

        #region NX Get Fare 
        public async Task<CoachOutput<NXFareAPIResponse>> FindFareAsync(FareReq input, Dictionary<string, string> passList, string enableDbLog)
        {
            var output = new CoachOutput<NXFareAPIResponse>();
            output.Log = new List<ApiLogItem>();

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "/partner/get/fares" : "thirdparty4api/get/fares";

            var requestJson = new
            {
                PartnerIdentifier = BuildPartnerIdntfr(true),
                JourneyType = APIConfig.NXConfig.JrnyTyp.ContainsKey(input.JrnyTypNX.ToUpper()) ? APIConfig.NXConfig.JrnyTyp[input.JrnyTypNX.ToUpper()] : APIConfig.NXConfig.JrnyTyp["S"],
                OutboundJourneyId = input.OutbndJrnyIdNX,
                InboundJourneyId = (input.JrnyTypNX?.ToString().ToUpper() == "R") ? input.InboundJrnyIdNX : null,
                PassengerSummary = passList
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "FARE");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXFareAPIResponse>();
                    output.Status = status;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(FindFareAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(FindFareAsync)}", ex.Message, ex.ToJsonText(), nameof(FindFareAsync));
            }

            return output;
        }

        #endregion

        #region NX Booking
        public async Task<CoachOutput<NXAPIBookingResponse>> BookNXAsync(CoachBookingDtls input, Dictionary<string, object> apiInput, string enableDbLog)
        {
            var output = new CoachOutput<NXAPIBookingResponse>();
            output.Log = new List<ApiLogItem>();

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "/partner/purchase-travel" : "thirdparty4api/purchase-travel";
            var LeadPassenger = new
            {
                Name = new
                {
                    Title = "",
                    FirstName = apiInput["FirstName"]?.ToString(),
                    LastName = apiInput["LastName"]?.ToString(),
                },
                //Address = new
                //{
                //    Line1 = "",
                //    Line2 = "",
                //    Line3 = "",
                //    Town = "",
                //    Country = "",
                //    Postcode = "",
                //    MarketingAllowed = false,
                //},
                Email = new
                {
                    Email = apiInput["Email"]?.ToString(),
                    MarketingAllowed = false
                },
                Phone = apiInput["Phone"]?.ToString()
            };
            var requestJson = new
            {
                PartnerIdentifier = BuildPartnerIdntfr(true),
                FareOfferID = input.FareOfferID,
                FareCode = input.FareCode,
                LeadPassenger = LeadPassenger,
                AdditionalProduct = apiInput["AdditionalProduct"],
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "BOOK");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXAPIBookingResponse>();
                    output.ApiRequest = serializedRequest;
                    output.ApiResponse = response;
                    output.Status = status;
                }
                else
                {
                    output.ApiRequest = serializedRequest;
                    output.ApiResponse = response;
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(BookNXAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(BookNXAsync)}", ex.Message, ex.ToJsonText(), nameof(BookNXAsync));
            }

            return output;
        }

        #endregion

        #region NX Cancel Booking within 10 mintues
        public async Task<CoachOutput<NXCancelOutput>> CancelBookingNXAsync(CoachBookingDtls input, string ticketNumber)
        {
            var output = new CoachOutput<NXCancelOutput>();
            output.Log = new List<ApiLogItem>();

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "ThirdParty4API/pub_PartnerApi_Binder_CancelTravel" : "thirdpartyapi/pub_partnerapi_binder_canceltravel";
            var requestJson = new
            {
                cancelTravel = new
                {
                    partnerIdentifier = BuildPartnerIdntfr(false),
                    ticketNumber = ticketNumber
                }
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "BOOK");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXCancelOutput>();
                    output.ApiRequest = serializedRequest;
                    output.ApiResponse = response;
                    output.Status = status;
                }
                else
                {
                    output.ApiResponse = response;
                    output.ApiRequest = serializedRequest;
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(CancelBookingNXAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(CancelBookingNXAsync)}", ex.Message, ex.ToJsonText(), nameof(CancelBookingNXAsync));
            }

            return output;
        }

        #endregion

        #region NX Cancel And Refund
        public async Task<CoachOutput<NXCancelAndRefundOutput>> CancelAndRefundNXAsync(string ticketNumber, string refundAmtInPence, string ticketHash)
        {
            var output = new CoachOutput<NXCancelAndRefundOutput>();
            output.Log = new List<ApiLogItem>();

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "ThirdParty4API/pub_PartnerApi_Binder_CancelAndRefundTravel" : "thirdparty4api/cancel-and-refund";
            var requestJson = new
            {
                cancelAndRefundTravel = new
                {
                    partnerIdentifier = BuildPartnerIdntfr(false),
                    ticketNumber = ticketNumber,
                    refundedAmountInPence = refundAmtInPence,
                    ticketHash = ticketHash,
                }
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "CANCEL");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXCancelAndRefundOutput>();
                    output.ApiRequest = serializedRequest;
                    output.ApiResponse = response;
                    output.Status = status;
                }
                else
                {
                    output.ApiResponse = response;
                    output.ApiRequest = serializedRequest;
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(CancelAndRefundNXAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(CancelAndRefundNXAsync)}", ex.Message, ex.ToJsonText(), nameof(CancelAndRefundNXAsync));
            }

            return output;
        }

        #endregion

        #region NX Get Travel Ticket
        public async Task<CoachOutput<NXTicketResponse>> GetTravelTicketNXAsync(string ticketNumber)
        {
            var output = new CoachOutput<NXTicketResponse>();
            output.Log = new List<ApiLogItem>();

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "partner/get/travel-ticket" : "thirdparty4api/get/travel-ticket";
            var requestJson = new
            {
                PartnerIdentifier = BuildPartnerIdntfr(true),
                TicketNumber = ticketNumber,
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "BOOK");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXTicketResponse>();
                    output.ApiRequest = serializedRequest;
                    output.ApiResponse = response;
                    output.Status = status;
                }
                else
                {
                    output.ApiResponse = response;
                    output.ApiRequest = serializedRequest;
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(GetTravelTicketNXAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(GetTravelTicketNXAsync)}", ex.Message, ex.ToJsonText(), nameof(GetTravelTicketNXAsync));
            }

            return output;
        }

        #endregion

        #region NX Get Journey For Amendments
        public async Task<CoachOutput<NXAvalApiResponse>> FindAvailForAmendmentsAsync(CoachAvalReq input, Dictionary<string, string> passList, string enableDbLog)
        {
            var output = new CoachOutput<NXAvalApiResponse>();
            output.Log = new List<ApiLogItem>();

            FormatDateTime(input.DprtDttm, out string depDt, out string depTm);

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "ThirdParty4API/pub_PartnerApi_Binder_FindJourneysForAmendments" : "thirdpartyapi/pub_partnerapi_binder_findjourneysforamendments";

            var requestJson = new
            {
                findJourneysForAmendments = new
                {
                    partnerIdentifier = BuildPartnerIdntfr(false),
                    journeyRequest = new
                    {
                        fromLocationCode = input.DprtLocCd,
                        toLocationCode = input.ArvlLocCd,
                        dateTime = $"{depDt}T{depTm}",
                        departArrivalIndicator = APIConfig.NXConfig.DprtArvlIndctr.ContainsKey(input.DprtArvlIndctrNX.ToUpper()) ? APIConfig.NXConfig.DprtArvlIndctr[input.DprtArvlIndctrNX.ToUpper()] : APIConfig.NXConfig.DprtArvlIndctr["D"],
                        direction = APIConfig.NXConfig.JrnyDirection.ContainsKey(input.DirectionNX.ToUpper()) ? APIConfig.NXConfig.JrnyDirection[input.DirectionNX.ToUpper()] : APIConfig.NXConfig.JrnyDirection["O"],
                        journeyType = APIConfig.NXConfig.JrnyTyp.ContainsKey(input.JrnyTypNX.ToUpper()) ? APIConfig.NXConfig.JrnyTyp[input.JrnyTypNX.ToUpper()] : APIConfig.NXConfig.JrnyTyp["S"],
                        passengerSummary = passList,
                        journeyListSize = APIConfig.NXConfig.AvalJrnyListSize,
                        journeyId = (input.JrnyTypNX?.ToString().ToUpper() == "R" && input.DirectionNX?.ToString().ToUpper() == "I") ? input.OutbndJrnyIdNX : null
                    },
                    ticketHash = ""
                }
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "AVAL");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXAvalApiResponse>();
                    output.Status = status;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(FindAvailForAmendmentsAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(FindAvailForAmendmentsAsync)}", ex.Message, ex.ToJsonText(), nameof(FindAvailForAmendmentsAsync));

            }

            return output;
        }

        #endregion

        #region Get Excess amount for Amendments
        public async Task<CoachOutput<NXAvalApiResponse>> GetAmendmentExcessAsync(CoachAvalReq input, Dictionary<string, string> passList, string enableDbLog)
        {
            var output = new CoachOutput<NXAvalApiResponse>();
            output.Log = new List<ApiLogItem>();

            FormatDateTime(input.DprtDttm, out string depDt, out string depTm);

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "partner/get/amend-excess" : "thirdparty4api/get/amend-excess";

            var requestJson = new
            {
                PartnerIdentifier = BuildPartnerIdntfr(true),
                TicketNumber = "",
                TicketHash = "",
                OutboundJourneyId = "",
                InboundJourneyId = (input.JrnyTypNX?.ToString().ToUpper() == "R") ? "" : null,
                OutboundJourneyAmended = true,
                InboundJourneyAmended = (input.JrnyTypNX?.ToString().ToUpper() == "R") ? true : false
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "AVAL");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXAvalApiResponse>();
                    output.Status = status;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(GetAmendmentExcessAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(GetAmendmentExcessAsync)}", ex.Message, ex.ToJsonText(), nameof(GetAmendmentExcessAsync));

            }

            return output;
        }

        #endregion

        #region Amend Tavel
        public async Task<CoachOutput<NXAvalApiResponse>> AmendTravelAsync(CoachAvalReq input, Dictionary<string, string> passList, string enableDbLog)
        {
            var output = new CoachOutput<NXAvalApiResponse>();
            output.Log = new List<ApiLogItem>();

            FormatDateTime(input.DprtDttm, out string depDt, out string depTm);

            string url = _configInfo.pos_actv_end_pnt.ToString().ToUpper() == "S" ? "partner/get/amend-excess" : "thirdparty4api/get/amend-excess";

            var requestJson = new
            {
                PartnerIdentifier = BuildPartnerIdntfr(true),
                TicketNumber = "",
                TicketHash = "",
                FareRequestId = "",
                BookingFee = new { },
                ExcessChargedInPence = "0",
                LeadPassengerEmail = ""
            };
            string serializedRequest = requestJson.ToJsonText();

            AddApiRequestLog(output, url, serializedRequest);

            string response = string.Empty;
            try
            {
                (bool status, response, string error) = await ExecuteApiRequest(HttpMethod.Post, url, serializedRequest, "AVAL");

                AddApiResponseLog(output, response);

                if (status)
                {
                    output.Result = response.ToJsonObject<NXAvalApiResponse>();
                    output.Status = status;
                }
                else
                {
                    output.Status = status;
                    output.Error = error;

                    // Adding Api Error to log List
                    AddErrorLog(output, ErrorLogTypes.ApiError, $"National Express API Error in {nameof(AmendTravelAsync)}", error, response, url);
                }
            }
            catch (Exception ex)
            {
                output.Status = false;
                output.Error = ex.Message;

                // Adding Method Exception to log List
                AddErrorLog(output, ErrorLogTypes.Exception, $"Exception in {nameof(AmendTravelAsync)}", ex.Message, ex.ToJsonText(), nameof(AmendTravelAsync));

            }

            return output;
        }

        #endregion

        #region helper Methods to Add Log 

        private void AddApiRequestLog<T>(CoachOutput<T> output, string url, string requestBody)
        {
            output.Log.Add(new ApiLogItem
            {
                Request = new ApiRequest
                {
                    RequestType = ApiRequestTypes.ApiRequest,
                    RequestStr = $"Request Url: {url}, Request Body: {requestBody}",
                    Logdt = DateTime.Now
                }
            });
        }
        private void AddApiResponseLog<T>(CoachOutput<T> output, string response)
        {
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
        private void AddErrorLog<T>(CoachOutput<T> output, ErrorLogTypes type, string message, string errorMsg, string errorDetail, string methodInfo)
        {
            output.Log.Add(new ApiLogItem
            {
                Error = new ErrorLog
                {
                    ErrorType = type,
                    ErrorMessage = $"{errorMsg}",
                    ErrorDetail = string.IsNullOrEmpty(errorDetail) ? errorMsg : errorDetail,
                    ErrorMethodName = methodInfo,
                    Logdt = DateTime.Now
                }
            });
        }

        #endregion

        #region Common Methods

        private async Task<(bool, string, string)> ExecuteApiRequest(HttpMethod action, string url, string? body = null, string? type = null)
        {
            string error = string.Empty;
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _configInfo.end_pnt_key1);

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
                if (!response.IsSuccessStatusCode) error = HandleError(output, type);
                return (response.IsSuccessStatusCode, output, error);
            }
            catch (Exception ex)
            {
                return (false, "", ex.Message);
            }
        }
        private object BuildPartnerIdntfr(bool isCaps = false)
        {
            if (isCaps)
            {
                return new
                {
                    PartnerCode = _configInfo.end_pnt_key2,
                    CampaignCode = _configInfo.end_pnt_key3,
                    BranchCode = _configInfo.end_pnt_key4,
                    UserReference = string.Empty
                };
            }
            else
            {
                return new
                {
                    partnerCode = _configInfo.end_pnt_key2,
                    campaignCode = _configInfo.end_pnt_key3,
                    branchCode = _configInfo.end_pnt_key4,
                    userReference = string.Empty
                };
            }
        }
        private string HandleError(string response, string type)
        {
            try
            {
                if (type.ToString().ToUpper() == "AVAL")
                {
                    var errorObj = response.ToJsonObject<CoachError>();
                    return errorObj.error?.message ?? "Unknown error";
                }
                else if (type.ToString().ToUpper() == "FARE")
                {
                    var errorObj = response.ToJsonObject<FareErrorObj>();
                    return errorObj.Message ?? "Unknown error";
                }
                else if (type.ToString().ToUpper() == "BOOK")
                {
                    var errorObj = response.ToJsonObject<BookingErrorObj>();
                    return errorObj.Message ?? "Unknown error";
                }
                else if (type.ToString().ToUpper() == "CANCEL")
                {
                    var errorObj = response.ToJsonObject<NXCancelError>();
                    return errorObj.error.message ?? "Unknown error";
                }
                return response;

            }
            catch
            {
                return response;
            }
        }
        private string FormatDateTime(string dateTimeStr, out string date, out string time)
        {
            DateTime dt = DateTime.ParseExact(dateTimeStr, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            date = dt.ToString("yyyy-MM-dd");
            time = dt.ToString("HH:mm:ss");
            return date;
        }

        #endregion
    }


}

