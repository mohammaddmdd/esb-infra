using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.SatnaTransferRequest.SelfCall.Models;
using Mediator.Shaparak.SatnaTransferRequest.SelfCall.Shared;
using Mediator.Shaparak.SatnaTransferRequest.SelfCall.Helpers;
using Mediator.Shaparak.SatnaTransferRequest.SelfCall.Models.SubModels;

namespace Mediator.Shaparak.SatnaTransferRequest.SelfCall
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string body = dispatcherMessage.BodyBytes.ConvertToString().Trim();

                if (Regex.IsMatch(body, ".*,\\s*}$") || Regex.IsMatch(body, ".*,\\s*]") || Regex.IsMatch(body, @"(.*,\s*}\s*]$)") ||
                    Regex.IsMatch(body, @"(.*,\s*}\s*,\s*{)") || Regex.IsMatch(body, @"(.*}\s*,\s*]$)") ||
                    Regex.IsMatch(body, @",\s*([^{\s])\s*""") || Regex.IsMatch(body, @",\s*(\S)\s*{") ||
                    Regex.IsMatch(body, "((?<![: ])\\*\"\")") || Regex.IsMatch(body, @"({\s*{|}\s*}|\[\s*\[|\]\s*\]|\[\s*\]|\{\s*\}|\[\s*\}|\{\s*\])") ||
                    Regex.IsMatch(body, @"(}\s*([^,]?){)"))
                    throw new MediatorException("Invalid Json", (int)RsCodeType.UnknownError);
                else
                {
                    List<InputRequest> inputRequestList;
                    try
                    {
                        inputRequestList = body.JsonDeserialize<List<InputRequest>>();
                    }
                    catch (MediatorException)
                    {
                        throw new MediatorException("Invalid Json", (int)RsCodeType.UnknownError);
                    }

                    var errorList = new List<Error>();

                    var badReqErrorList = new List<Error>();
                    var errorItems = new List<ErrorItemWithValue>();
                    var maximumPayaTransferAllowed = dispatcherMessage.ApiOptions[MediatorConst.MaximumPayaTransferAllowed];

                    ValidateRequest(body, errorItems, badReqErrorList, logger);

                    if (badReqErrorList != null && badReqErrorList.Any())
                        SetUnsuccessfulResult(dispatcherMessage, badReqErrorList, HttpStatusCode.BadRequest);
                    else
                    {
                        await IsBadRequest(requestManager, inputRequestList, maximumPayaTransferAllowed);
                        dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    }

                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue(MediatorConst.SatnaResult, dispatcherMessage.EndPointResponse);                                             
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }

        #region PRIVATE METHODS

        private static void SetUnsuccessfulResult(DispatcherMessage dispatcherMessage, List<Error> errorList, HttpStatusCode httpStatusCode = HttpStatusCode.OK)
        {
            var result = Result.Set(errorList);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
            dispatcherMessage.StatusCode = httpStatusCode;
        }

        private static void ValidateRequest(string body, List<ErrorItemWithValue> errorItems, List<Error> badReqErrorList, ILogger logger)
        {
            var expectedParameters = new Dictionary<string, string>
                    {
                        {"sourceIban", "String"},
                        {"transferType","Int64"},
                        {"transactionDate","Int64"},
                        {"referenceNumber","String"},
                        {"trackingNumber","String"},
                        {"amount","Int64"},
                        {"destinationIban","String"},
                        {"ownerName","String"},
                        {"ownerNationalId","String"},
                        {"description","String"}
                    };

            body.JsonDeserializeCheckDuplicate<Dictionary<string, object>>(errorItems, logger);

            if (errorItems != null && errorItems.Any())
                foreach (var item in errorItems)
                    badReqErrorList.Add(Error.Set(3, "The required parameter is duplicate", $"{item.ParamPath}:{(item.Values.First() ?? "null")}"));

            var inputRequestObject = body.JsonDeserialize<List<JObject>>();

            var inputRequests = body.JsonDeserialize<List<InputRequest>>();
            for (int i = 0; i < inputRequestObject.Count; i++)
            {
                var requestModelParameters = inputRequestObject[i].ToSafeString().JsonDeserialize<Dictionary<string, object>>();

                var unknownFileds = requestModelParameters.Keys.Except(expectedParameters.Keys).ToList();
                if (unknownFileds != null && unknownFileds.Count > 0)
                {
                    foreach (var item in unknownFileds)
                        badReqErrorList.Add(new Error
                        {
                            errorCode = 6,
                            errorDescription = "Unknown parameter",
                            extraData = $"[{i}].{item}"
                        });
                }
                else
                {
                    var dataTypeDiscrepancy = requestModelParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name).ToDictionary(x => x.Key, x => x.Value);

                    if (dataTypeDiscrepancy != null && dataTypeDiscrepancy.Any())
                    {
                        foreach (var item in dataTypeDiscrepancy)
                            badReqErrorList.Add(new Error
                            {
                                errorCode = 5,
                                errorDescription = "Invalid data type",
                                extraData = $"[{i}].{item.Key}"
                            });
                    }
                }
            }
        }

        private static async Task IsBadRequest(IRequestManager requestManager, List<InputRequest> inputRequestList, string maximumPayaTransferAllowed)
        {
            if (inputRequestList is null)
            {
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }

            if (inputRequestList.Count > maximumPayaTransferAllowed.ToSafeInt())
            {
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.DataOutsideAcceptableRange);
                throw new MediatorException(message.EnMessage, (int)RsCodeType.UnknownError);
            }

            if (inputRequestList.Any(x => !string.IsNullOrWhiteSpace(x.TransferType) && (!int.TryParse(x.TransferType, out int intTransferType) || !Enum.IsDefined(typeof(TransferType), intTransferType))))
                throw new MediatorException("Invalid TransferType", (int)RsCodeType.UnknownError, new object[] { "extraData", "TransferType" });
        }

        #endregion
    }
}