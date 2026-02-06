using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.TransactionInquirySyncAcquirer.Models;
using Mediator.Shaparak.TransactionInquirySyncAcquirer.Helpers;

namespace Mediator.Shaparak.TransactionInquirySyncAcquirer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var checkExists = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (!checkExists.IsSuccess || !checkExists.IsExists)
                    throw new MediatorException("CheckInputTransactionId", checkExists.RsCode);
               
                if (!dispatcherMessage.StaticValues.TryGetValue(dispatcherMessage.ClientId.ToSafeString(), out var authorization) || string.IsNullOrWhiteSpace(authorization))
                {
                     var shaparakUsername = dispatcherMessage.ApiOptions["Ex-HubShaparak-Username"];
                     var shaparakPassword = dispatcherMessage.ApiOptions["Ex-HubShaparak-Password"];
                     authorization = $"{shaparakUsername}:{shaparakPassword}";
                }

                GenerateHeader(dispatcherMessage, authorization);

                var outputRequest = OutputRequest.Set(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("HubShaparakResponseIsNull", 4129);

                Message message = null;
                List<ErrorItemWithValue> errors = null;
                var isSuccess = true;

                if (response.Status == "1")
                    message = await requestManager.GetResultMessageByRsCode(1);
                else
                {
                    isSuccess = false;

                    if (response.Status == "0")
                        message = await requestManager.GetResultMessageByRsCode(2593);

                    else if (response.Status == "3")
                        message = await requestManager.GetResultMessageByRsCode(1108);

                    else
                        (message, errors) = await GenerateErrorList(requestManager, response);
                }

                var result = Result.Set(message, isSuccess ? response : null, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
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

        private void GenerateHeader(DispatcherMessage dispatcherMessage, string authorization)
        {            
            HeadersHelper.AddHeaders(dispatcherMessage, new Dictionary<string, string>()
                {
                    { "Authorization", $"Basic {Convert.ToBase64String(authorization.ConvertToBytes())}" }
                }
            );
        }
        private async Task<(Message rootMessage, List<ErrorItemWithValue> errors)> GenerateErrorList(IRequestManager requestManager, Response response)
        {
            var rootMessage = await requestManager.GetResultMessageByRsCode(4258);
            if (response.Errors == null || !response.Errors.Any())
            {
                return (rootMessage, null);
            }

            Message message;
            var errorResponseList = new List<ErrorItemWithValue>();
            var propertiesMapping = ExtractInputProperties();

            foreach (var error in response.Errors)
            {
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("HubShaparak", error.ErrorCode);

                if (message.RsCode == 4129 && !string.IsNullOrWhiteSpace(error.ErrorDescription))
                    message.FaMessage = error.ErrorDescription;

                if (!string.IsNullOrWhiteSpace(error.ReferenceName))
                {
                    var referenceNames = error.ReferenceName.SplitString(":");
                    foreach (var referenceName in referenceNames)
                    {
                        var propPath = propertiesMapping.FirstOrDefault(p => p.Key.IndexOf(referenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? referenceName;

                        var errorItem = new ErrorItemWithValue
                        {
                            Desc = message.FaMessage,
                            Code = message.RsCode,
                            ParamName = propPath,
                            ParamPath = propPath,
                            Values = new List<object> { error.OriginalValue }
                        };
                        errorResponseList.Add(errorItem);
                    }
                }
                else if (response.Errors.Count == 1)
                    return (message, null);
                else
                {
                    errorResponseList.Add(new ErrorItemWithValue
                    {
                        Code = message.RsCode,
                        Desc = message.FaMessage,
                        Values = new List<object> { error.OriginalValue }
                    });
                }
            }
            return (rootMessage, errorResponseList);
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trackingNumber" , nameof(InputRequest.TransactionId) },
                        { "transactionId" , nameof(InputRequest.ShaparakTID) },
                        { "registrationDate" , nameof(InputRequest.RegistrationDate) }
                     };
        }

        #endregion
    }
}
