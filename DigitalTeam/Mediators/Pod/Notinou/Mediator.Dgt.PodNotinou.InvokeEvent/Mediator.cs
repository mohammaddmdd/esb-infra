using Apache.NMS;
using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using Mediator.Dgt.PodNotinou.InvokeEvent.Models;
using Mediator.Dgt.PodNotinou.InvokeEvent.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodNotinou.InvokeEvent
{
    /// <summary>
    /// ESBDGT-251, ESBDGT-410 ESBDGT-722 ESBDGT-754
    /// رخداد رویداد V2
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                //inputRequest.Validate();

                var requestHeaders = new Dictionary<string, string>();

                if (string.IsNullOrEmpty(inputRequest.Token))
                    inputRequest.Token = dispatcherMessage.ApiOptions[Settings.NotinouToken];

                requestHeaders.Add("apiToken", inputRequest.Token);

                CommonHelper.AddOnNotNullOrEmpty(requestHeaders, "username", inputRequest.Username);
                CommonHelper.AddOnNotNull(requestHeaders, "userId", inputRequest.UserId);


                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                //var fireId = dispatcherMessage.StaticValues.FirstOrDefault(a => a.Key.Equals(inputRequest.EventName, StringComparison.OrdinalIgnoreCase)).Value;
                //if (string.IsNullOrEmpty(fireId))
                //    throw new MediatorException("InvalidEventName", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItemWithValue() { Code = 3591, ParamName = "EventName", ParamPath = "EventName", Values = new List<object> { inputRequest.EventName } } });

                var outputRequest = OutputRequest.Create(inputRequest, dispatcherMessage.RequestId);

                if (dispatcherMessage.ApiOptions[Settings.UseQueueRequest].ToSafeBool())
                {
                    var content = OutputRequestQueue.Create(
                        dispatcherMessage.ApiOptions[Settings.NotinouToken],
                        dispatcherMessage.ApiOptions[Settings.PeerName],
                        dispatcherMessage.ApiOptions[Settings.QueueTTL].ToSafeInt(),
                        dispatcherMessage.ApiOptions[Settings.MethodUrl],
                        outputRequest, logger);

                    dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                        requestId: dispatcherMessage.RequestId,
                        connectionName: dispatcherMessage.ApiOptions[Settings.QueueName],
                        connectionUriString: dispatcherMessage.ApiOptions[Settings.QueueAddress],
                        content: content.ConvertToBytes(),
                        writeQueue: dispatcherMessage.ApiOptions[Settings.QueueNameIn],
                        readQueue: dispatcherMessage.ApiOptions[Settings.QueueNameOut],
                        isAsync: true,
                        requestTimeout: null,
                        consumerListenerIsActive: true,
                        readWriteMode: QueueRequestReadWrite.ByteMessage,
                        acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                        username: dispatcherMessage.ApiOptions[Settings.QueueUserName],
                        password: dispatcherMessage.ApiOptions[Settings.QueuePassword]);
                }
                else
                {
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToCustomJsonWithIgnoreNull(logger).ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (dispatcherMessage.IsSyncQueueRequest)
                {
                    var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("ResponseIsNull", (int)RsCodeType.OperationFailedProblem);

                    message = !response.HasError.GetValueOrDefault(true) ?
                                   await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) :
                                   await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode);

                    var diffMessageList = dispatcherMessage.StaticValues[Settings.DuplicateCodes].SplitString(",").ToList();

                    if (diffMessageList.Contains(response.ErrorCode, StringComparer.OrdinalIgnoreCase) || message.RsCode == PodNotinouErrorCode.Success && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                        message.FaMessage = response?.ErrorDescription;
                }
                else
                    message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError);

                dispatcherMessage.EndPointResponse = Result.Create(message).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}