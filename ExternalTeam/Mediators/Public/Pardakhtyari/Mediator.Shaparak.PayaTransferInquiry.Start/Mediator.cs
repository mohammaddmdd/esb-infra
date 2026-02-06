using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.PayaTransferInquiry.Start.Models;
using Mediator.Shaparak.PayaTransferInquiry.Start.Shared;
using Mediator.Shaparak.PayaTransferInquiry.Start.Helpers;
using Mediator.Shaparak.PayaTransferInquiry.Start.Extensions;
using Mediator.Shaparak.PayaTransferInquiry.Start.Shared.Enums;
using Mediator.Shaparak.PayaTransferInquiry.Start.Models.SubModels;

namespace Mediator.Shaparak.PayaTransferInquiry.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString().Trim();

                if (Regex.IsMatch(body, ".*,\\s*}$") || Regex.IsMatch(body, ".*,\\s*]") ||
                    Regex.IsMatch(body, @",\s*(\S)\s*""") || Regex.IsMatch(body, @"({\s*{|}\s*}|\[\s*\[|\]\s*\]|\[\s*\}|\{\s*\])") ||
                    Regex.IsMatch(body, @"(}\s*([^,]?){)"))
                    throw new MediatorException("Invalid Json", (int)ShaparakErrorCode.PublicError);
                else
                {
                    InputRequest inputRequest;
                    try
                    {
                        inputRequest = body.JsonDeserialize<InputRequest>();
                    }
                    catch (MediatorException)
                    {
                        throw new MediatorException("Invalid Json", 0);
                    }

                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    mediatorOptions.TryGetValue(ConfigConst.PardakhtyariIbans, out var ibans);
                    var pardakhtYariIbans = ibans?.SplitString(",").ToList();

                    inputRequest = GetInputModel(dispatcherMessage, logger, body, mediatorOptions, inputRequest);

                    if (inputRequest != null)
                    {
                        var maxResult = mediatorOptions[ConfigConst.InquiryMaxResult];
                        var outputRequest = OutputRequest.Create(inputRequest, maxResult);
                        dispatcherMessage.SetExtraValue(MediatorConst.IsShaparakRequest, true);
                        dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BtmPayaMediatorName}", outputRequest.ToSafeJson());

                        if (pardakhtYariIbans != null && pardakhtYariIbans.Any() && inputRequest.SourceIbans.All(item => pardakhtYariIbans.Contains(item)))
                           dispatcherMessage.MediatorIndex = 2;
                        else
                        {
                            var getAccountInfos = new List<GetAccountInfoLight>();
                            var getAccountInfoLightModel = new GetAccountInfoLight();
                            foreach (var iban in inputRequest.SourceIbans)
                            {
                                getAccountInfoLightModel = GetAccountInfoLight.Create(iban);
                                getAccountInfos.Add(getAccountInfoLightModel);
                            }
                            dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.TransferInquiry}", getAccountInfos.ToSafeJson());
                        }
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowData(ex.Message);
                throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);
            }
        }

        #region validation

        private InputRequest GetInputModel(DispatcherMessage dispatcherMessage, ILogger logger, string requestContents, Dictionary<string, string> mediatorOptions, InputRequest inputRequest)
        {
            var errors = new List<ErrorResult>();
            var errorItems = new List<ErrorItemWithValue>();

            var inputRequestParameters = requestContents.JsonDeserializeCheckDuplicate<Dictionary<string, object>>(errorItems, logger);

            if (errorItems != null && errorItems.Any())
            {
                foreach (var item in errorItems)
                {
                    var error = ErrorResult.Create((int)ShaparakErrorCode.DuplicateParameter, "The required parameter is duplicate", $"{item.ParamName}:{item.Values.FirstOrDefault() ?? "null"}");
                    errors.Add(error);
                }
                SetEndpointError(dispatcherMessage, errors, HttpStatusCode.BadRequest);
                return null;
            }
            else
            {
                var expectedParameters = GetExpectedParameters();

                var unknownFileds = inputRequestParameters.Keys.Except(expectedParameters.Keys).ToList();
                if (unknownFileds != null && unknownFileds.Any())
                {
                    foreach (var unknownFiled in unknownFileds)
                    {
                        var error = ErrorResult.Create((int)ShaparakErrorCode.UnknownParameter, "Unknown parameter", unknownFiled);
                        errors.Add(error);
                    }
                    SetEndpointError(dispatcherMessage, errors, HttpStatusCode.BadRequest);
                    return null;
                }


                var dataTypeDifference = inputRequestParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name).ToDictionary(x => x.Key, x => x.Value);

                if (dataTypeDifference != null && dataTypeDifference.Any())
                {
                    foreach (var data in dataTypeDifference)
                    {
                        var error = ErrorResult.Create((int)ShaparakErrorCode.DataMismatch, "Invalid data type", data.Key);
                        errors.Add(error);
                    }
                    SetEndpointError(dispatcherMessage, errors, HttpStatusCode.BadRequest);
                    return null;
                }

                if (inputRequest is null)
                    throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);

                var maxCount = mediatorOptions[ConfigConst.MaxTransferInquiryAllowed].ToSafeInt();
                var errorResults = inputRequest.Validate(maxCount);
                if (errorResults != null && errorResults.Any())
                {
                    SetEndpointError(dispatcherMessage, errorResults, HttpStatusCode.BadRequest);
                    return null;
                }

                var (arrayObjectsFilled, useBTM) = inputRequest.CheckArrayObjectsFilled();

                dispatcherMessage.SetExtraValue(MediatorConst.UseBTM, useBTM);
                if (!arrayObjectsFilled)
                {
                    dispatcherMessage.EndPointResponse = ((Array[])null).ToSafeJson();
                    dispatcherMessage.FlowState = false;
                    return null;
                }
                else
                {
                    DateTime? fromTransactionDate = null;
                    DateTime? toTransactionDate = null;
                    DateTime? fromRegistrationDate = null;
                    DateTime? toRegistrationDate = null;


                    #region Date Filter

                    bool transferDateIsNull = false;
                    if (
                        string.IsNullOrWhiteSpace(inputRequest.FromTransferDate) &&
                        string.IsNullOrWhiteSpace(inputRequest.ToTransferDate)
                       )
                        transferDateIsNull = true;


                    DateTime? fromDate = null, toDate = null;
                    if (!string.IsNullOrWhiteSpace(inputRequest.FromTransferDate) && string.IsNullOrWhiteSpace(inputRequest.ToTransferDate))
                    {
                        fromDate = inputRequest.FromTransferDate.TimeStampToLocalTime();
                        var newdate = fromDate?.AddDays(dispatcherMessage.ApiOptions["Ex-PardakhtYari-DateFilter"].ToSafeInt());
                        inputRequest.ToTransferDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(newdate).ToUniversalTime()).ToSafeString();
                    }
                    else if (string.IsNullOrWhiteSpace(inputRequest.FromTransferDate) && !string.IsNullOrWhiteSpace(inputRequest.ToTransferDate))
                    {
                        toDate = inputRequest.ToTransferDate.TimeStampToLocalTime();
                        var newdate = toDate?.AddDays(-dispatcherMessage.ApiOptions["Ex-PardakhtYari-DateFilter"].ToSafeInt());
                        inputRequest.FromTransferDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(newdate).ToUniversalTime()).ToSafeString();
                    }
                    else if (string.IsNullOrWhiteSpace(inputRequest.FromTransferDate) && string.IsNullOrWhiteSpace(inputRequest.ToTransferDate))
                    {
                        if (string.IsNullOrWhiteSpace(inputRequest.FromRegistrationDate) && string.IsNullOrWhiteSpace(inputRequest.ToRegistrationDate))
                        {
                            inputRequest.ToTransferDate = CommonHelper.GetTotalMillisecondTransactionDate(DateTime.Now.ToUniversalTime()).ToSafeString();

                            toDate = inputRequest.ToTransferDate.TimeStampToLocalTime();
                            var newdate = toDate?.AddDays(-dispatcherMessage.ApiOptions["Ex-PardakhtYari-DateFilter"].ToSafeInt());
                            inputRequest.FromTransferDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(newdate).ToUniversalTime()).ToSafeString();
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(inputRequest.FromRegistrationDate) && string.IsNullOrWhiteSpace(inputRequest.ToRegistrationDate))
                    {
                        fromDate = inputRequest.FromRegistrationDate.TimeStampToLocalTime();
                        var newdate = fromDate?.AddDays(dispatcherMessage.ApiOptions["Ex-PardakhtYari-DateFilter"].ToSafeInt());
                        inputRequest.ToRegistrationDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(newdate).ToUniversalTime()).ToSafeString();
                    }
                    else if (string.IsNullOrWhiteSpace(inputRequest.FromRegistrationDate) && !string.IsNullOrWhiteSpace(inputRequest.ToRegistrationDate))
                    {
                        toDate = inputRequest.ToRegistrationDate.TimeStampToLocalTime();
                        var newdate = toDate?.AddDays(-dispatcherMessage.ApiOptions["Ex-PardakhtYari-DateFilter"].ToSafeInt());
                        inputRequest.FromRegistrationDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(newdate).ToUniversalTime()).ToSafeString();
                    }
                    else if (string.IsNullOrWhiteSpace(inputRequest.FromRegistrationDate) && string.IsNullOrWhiteSpace(inputRequest.ToRegistrationDate))
                    {
                        if (transferDateIsNull)
                        {
                            inputRequest.ToRegistrationDate = CommonHelper.GetTotalMillisecondTransactionDate(DateTime.Now.ToUniversalTime()).ToSafeString();

                            toDate = inputRequest.ToRegistrationDate.TimeStampToLocalTime();
                            var newdate = toDate?.AddDays(-dispatcherMessage.ApiOptions["Ex-PardakhtYari-DateFilter"].ToSafeInt());
                            inputRequest.FromRegistrationDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(newdate).ToUniversalTime()).ToSafeString();
                        }
                    }

                    #endregion

                    inputRequest.ValidateInputParamesRange(errors);

                    if (errors != null && errors.Any())
                    {
                        SetEndpointError(dispatcherMessage, errors, HttpStatusCode.OK);
                        return null;
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(inputRequest.FromTransferDate))
                            fromTransactionDate = inputRequest.FromTransferDate.ToMiliSecond();
                        if (!string.IsNullOrWhiteSpace(inputRequest.ToTransferDate))
                            toTransactionDate = inputRequest.ToTransferDate.ToMiliSecond();
                        if (!string.IsNullOrWhiteSpace(inputRequest.FromRegistrationDate))
                            fromRegistrationDate = inputRequest.FromRegistrationDate.ToMiliSecond();
                        if (!string.IsNullOrWhiteSpace(inputRequest.ToRegistrationDate))
                            toRegistrationDate = inputRequest.ToRegistrationDate.ToMiliSecond();

                        if (fromTransactionDate != null && toTransactionDate != null && fromTransactionDate <= toTransactionDate)
                        {
                            dispatcherMessage.SetExtraValue(MediatorConst.FromTransferDate, fromTransactionDate);
                            dispatcherMessage.SetExtraValue(MediatorConst.ToTransferDate, toTransactionDate);
                        }
                        else if (fromRegistrationDate != null && toRegistrationDate != null && fromRegistrationDate <= toRegistrationDate)
                        {
                            dispatcherMessage.SetExtraValue(MediatorConst.FromRegistrationDate, fromRegistrationDate);
                            dispatcherMessage.SetExtraValue(MediatorConst.ToRegistrationDate, toRegistrationDate);
                        }
                    }
                }

                if (inputRequest.TransferType == ((int)TransferType.ACH).ToString())
                    inputRequest.TransferType = ((int)TransactionKind.Paya).ToString();
                if (inputRequest.TransferType == ((int)TransferType.RTGS).ToString())
                    inputRequest.TransferType = ((int)TransactionKind.Satna).ToString();

                return inputRequest;
            }
        }

        private Dictionary<string, string> GetExpectedParameters()
        {
            var expectedParameters = new Dictionary<string, string>
                    {
                        {MediatorConst.SourceIbans, MediatorConst.JArray},
                        {MediatorConst.TrackingNumbers, MediatorConst.JArray},
                        {MediatorConst.ReferenceNumbers, MediatorConst.JArray},
                        {MediatorConst.TransactionIds, MediatorConst.JArray},
                        {MediatorConst.DestinationIbans, MediatorConst.JArray},
                        {MediatorConst.TransferType,MediatorConst.Int64},
                        {MediatorConst.Status,MediatorConst.Int64},
                        {MediatorConst.FromAmount,MediatorConst.Int64},
                        {MediatorConst.ToAmount,MediatorConst.Int64},
                        {MediatorConst.FromTransferDateInput,MediatorConst.Int64},
                        {MediatorConst.ToTransferDateInput,MediatorConst.Int64},
                        {MediatorConst.ToRegistrationDateInput,MediatorConst.Int64},
                        {MediatorConst.FromRegistrationDateInput,MediatorConst.Int64}
                    };
            return expectedParameters;
        }

        private static void SetEndpointError(DispatcherMessage dispatcherMessage, List<ErrorResult> errorList, HttpStatusCode httpStatusCode)
        {
            var result = UnsuccessResult.Create(errorList);
            SetUnsuccessEndpoint(dispatcherMessage, result.ToSafeJson(), httpStatusCode);
        }

        private static void SetUnsuccessEndpoint(DispatcherMessage dispatcherMessage, string result, HttpStatusCode httpStatusCode)
        {
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
            dispatcherMessage.StatusCode = httpStatusCode;
        }

        #endregion
    }
}