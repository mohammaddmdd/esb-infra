using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sinap.InwayGetList.Models;
using Mediator.Ex.Sinap.InwayGetList.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.Ex.Sinap.InwayGetList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                CalculateHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml;charset=UTF-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SinapResponseIsEmpty", 4129);

                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body;
                if (response is null)
                    throw new MediatorException("SinapResponseIsNull", 4129);

                Message message;
                Result result;
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var inwayGetListResult = response.InwayGetListResponse?.InwayGetListResult;
                    if (inwayGetListResult != null)
                    {
                        var rscode = inwayGetListResult.InwayInfo is null || !inwayGetListResult.InwayInfo.Any() ? 1122 : 1;
                        message = await requestManager.GetResultMessageByRsCode(rscode);
                        result = Result.Set(message, response.InwayGetListResponse.InwayGetListResult);
                    }
                    else if (response.Fault?.detail?.SinapException?.ErrorCode != null)
                    {
                        var errors = await GenerateErrorList(requestManager, response.Fault.detail.SinapException);
                        message = await requestManager.GetResultMessageByRsCode(4129);
                        result = Result.Set(message, errors: errors);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(4129);
                        result = Result.Set(message);
                    }
                }
                else
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;

                    if (response.Fault?.detail?.SinapException is null || response.Fault?.detail?.SinapException?.ErrorCode == null)
                        throw new MediatorException("FaultIsNull", 4129);

                    var errors = await GenerateErrorList(requestManager, response.Fault.detail.SinapException);
                    message = await requestManager.GetResultMessageByRsCode(4129);
                    result = Result.Set(message, response.InwayGetListResponse?.InwayGetListResult, errors);
                }

                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var headers = new Dictionary<string, string>
            {
                { "SOAPAction", "http://tempuri.org/ISinap/InwayGetList" }
            };

            var auth = $"{dispatcherMessage.ApiOptions["Ex-Sinap-UserName"]}:{dispatcherMessage.ApiOptions["Ex-Sinap-Password"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            headers.Add("Authorization", authBasic);
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
               $"{nameof(InputRequest.SendingStatus)}",
               $"{nameof(InputRequest.Branch)}",
               $"{nameof(InputRequest.InwayDate)}",
            };
        }

        private async Task<List<ErrorItemWithValue>> GenerateErrorList(IRequestManager requestManager, SinapException sinapException)
        {
            if (sinapException is null)
                return null;
            else
            {
                var errorResponseList = new List<ErrorItemWithValue>();
                var errorCode = sinapException.ErrorCode;
                var paramName = sinapException.ParamName;

                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("SinapRest", errorCode.ToString());

                if (!string.IsNullOrWhiteSpace(sinapException.ErrorMessage))
                    message.FaMessage = sinapException.ErrorMessage;

                if (!string.IsNullOrWhiteSpace(paramName))
                {
                    var paramNames = paramName.SplitString("-");
                    var paramValues = sinapException.ParamValue.SplitString("-");
                    var requestModelProperties = ExtractInputProperties();

                    for (int i = 0; i < paramNames.Length; i++)
                    {
                        var propPath = requestModelProperties.FirstOrDefault(f => paramNames[i].Contains(f, StringComparison.OrdinalIgnoreCase));
                        if (propPath != null)
                            errorResponseList.Add(new ErrorItemWithValue
                            {
                                ParamName = propPath.Trim(),
                                ParamPath = propPath.Trim(),
                                Desc = message.FaMessage,
                                Code = message.RsCode,
                                Values = new List<object> { i < paramValues.Length ? paramValues[i].Trim() : string.Empty }
                            });
                        else
                        {
                            if (!errorResponseList.Any())
                            {
                                errorResponseList.Add(new ErrorItemWithValue
                                {
                                    Desc = message.FaMessage,
                                    Code = message.RsCode,
                                });
                            }

                        }
                    }
                }
                else
                {
                    errorResponseList.Add(new ErrorItemWithValue
                    {
                        Desc = message.FaMessage,
                        Code = message.RsCode
                    });
                }
                var errors = new List<ErrorItemWithValue>();
                var errorWithParam = errorResponseList.Where(x => !string.IsNullOrWhiteSpace(x.ParamName)).ToList();
                if (errorWithParam.Any())
                {
                    errors.AddRange(errorWithParam);
                }
                else
                {
                    var errorItem = errorResponseList.FirstOrDefault(x => string.IsNullOrWhiteSpace(x.ParamName));
                    errors.Add(errorItem);
                }
                return errors;

            }
        }

        #endregion
    }
}
