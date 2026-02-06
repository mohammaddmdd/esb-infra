using Apache.NMS;
using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models;
using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Shared;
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
using System.Threading.Tasks;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup
{
    /// <summary>
    /// ESBDGT-518
    /// استعلام گروه پرونده کارت اعتباری
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: dispatcherMessage.ApiOptions[Settings.ConnectionName],
                    connectionUriString: dispatcherMessage.GetEndPoint(),
                    content: outputRequest.ToSafeJson(),
                    writeQueue: ConstVariables.WriteQueue,
                    readQueue: ConstVariables.ReadQueue,
                    isAsync: false,
                    consumerListenerIsActive: true,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                    username: dispatcherMessage.ApiOptions[Settings.QueueUsername],
                    password: dispatcherMessage.ApiOptions[Settings.QueuePassword],
                    priority: MsgPriority.VeryHigh,
                    extraData: null,
                    sendNmsReplyTo: false);

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", ConstVariables.ServiceName)
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("InquiryCardAccountGroupResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = response.ServiceRsCode.ToSafeInt() == (int)RsCodeTypes.SuccessResult
                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                : await requestManager.GetThirdPartyResultMessages(ConstVariables.CmsSource, response.ServiceRsCode.ToSafeString());

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                {
                    message.FaMessage = string.IsNullOrEmpty(response?.Message) ? message.FaMessage : response.Message;
                    response = null;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
