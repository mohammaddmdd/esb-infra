using System;
using System.Net;
using Apache.NMS;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.PodChat.SendMessage.Mock.Models;
using Mediator.Ex.PodChat.SendMessage.Mock.Shared;
using Mediator.Ex.PodChat.SendMessage.Mock.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.PodChat.SendMessage.Mock
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.EX.PODCHAT.SENDMESSAGE");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();       

                dispatcherMessage.IsSyncQueueRequest = dispatcherMessage.ApiOptions["Ex-PodChatSendMessage-IsSync"].ToSafeBool();
                var isEncMessage = !string.IsNullOrEmpty(inputRequest.PublicKey) && dispatcherMessage.ApiOptions["Ex-PodChatSendMessage-IsEnc"].ToSafeBool();
                dispatcherMessage.RequestMode = ProxyReqKind.QueueRequest;

                var outputRequest = OutputRequrst.Create(
                    isEncMessage,
                    dispatcherMessage.RequestId,
                    inputRequest,
                    isEncMessage ? CommonHelper.RsaEncrypt(inputRequest.MessageBody, inputRequest.PublicKey, logger) : inputRequest.MessageBody,
                    dispatcherMessage.StaticValues["FirstWrapperType"].ToSafeInt(),
                    dispatcherMessage.ApiOptions["PodNotifChatPeerName"],
                    dispatcherMessage.ApiOptions["PodNotifChatQueueTTL"].ToSafeLong(),                    
                    dispatcherMessage.StaticValues["ThirdWrapperTokenIssuer"].ToSafeInt(),
                    dispatcherMessage.StaticValues["ThirdWrapperTypeSendMessage"].ToSafeInt(),
                    isEncMessage ? dispatcherMessage.StaticValues["ThirdWrapperMessageTypeEnc"].ToSafeInt() :dispatcherMessage.StaticValues["ThirdWrapperMessageType"].ToSafeInt());

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: dispatcherMessage.StaticValues["ConnectionName"],
                 connectionUriString: dispatcherMessage.GetEndPoint(),
                 content: outputRequest.ToJson().ConvertToBytes(),
                 writeQueue: dispatcherMessage.ApiOptions["QueueNameIn"],
                 readQueue: dispatcherMessage.ApiOptions["QueueNameOut"],
                 isAsync: !dispatcherMessage.IsSyncQueueRequest,
                 requestTimeout: dispatcherMessage.GetRequestTimeout(),
                 consumerListenerIsActive: true,
                 readWriteMode: QueueRequestReadWrite.ByteMessage,
                 acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                 username: dispatcherMessage.ApiOptions["PodChatActiveMqUserName"],
                 password: dispatcherMessage.ApiOptions["PodChatActiveMqPassword"]
                 );
                var endPointResponse = dispatcherMessage.StaticValues["Ex-SendMessageMockResponse-EndpointResponse"];
                dispatcherMessage.EndPointResponse = endPointResponse;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.EX.PODCHAT.SENDMESSAGE", dispatcherMessage.EndPointResponse);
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
                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(dispatcherMessage.StatusCode == HttpStatusCode.OK ? 1 : 0)).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
