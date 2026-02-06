using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodChat.SendMessage.Models;
using Mediator.Ex.PodChat.SendMessage.Shared;
using Mediator.Ex.PodChat.SendMessage.Helpers;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using Apache.NMS;

namespace Mediator.Ex.PodChat.SendMessage
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                dispatcherMessage.IsSyncQueueRequest = dispatcherMessage.ApiOptions["Ex-PodChatSendMessage-IsSync"].ToSafeBool();
                var isEncMessage = !string.IsNullOrEmpty(inputRequest.PublicKey) && dispatcherMessage.ApiOptions["Ex-PodChatSendMessage-IsEnc"].ToSafeBool();
                dispatcherMessage.RequestMode = ProxyReqKind.QueueRequest;

                if (!string.IsNullOrEmpty(inputRequest.SmsBody))
                {
                    var smsBody = inputRequest.SmsBody.JsonDeserialize<SendSmsByChatFirstWrapper>();
                    smsBody.SmsRequest.Tracker = dispatcherMessage.RequestId;
                    inputRequest.SmsBody = smsBody.ToSafeJson();
                }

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
                    isEncMessage ? dispatcherMessage.StaticValues["ThirdWrapperMessageTypeEnc"].ToSafeInt() : dispatcherMessage.StaticValues["ThirdWrapperMessageType"].ToSafeInt());


                var qNameIn = dispatcherMessage.ApiOptions["QueueNameIn"];
                var qNameOut = dispatcherMessage.ApiOptions["QueueNameOut"];
                var mqUser = dispatcherMessage.ApiOptions["PodChatActiveMqUserName"];
                var mqPass = dispatcherMessage.ApiOptions["PodChatActiveMqPassword"];

                if (dispatcherMessage.StaticValues.TryGetValue("QueueNameIn", out var qNameInStatic) && !string.IsNullOrEmpty(qNameInStatic))
                    qNameIn = qNameInStatic;

                if (dispatcherMessage.StaticValues.TryGetValue("QueueNameOut", out var qNameOutStatic) && !string.IsNullOrEmpty(qNameOutStatic))
                    qNameOut = qNameOutStatic;

                if (dispatcherMessage.StaticValues.TryGetValue("PodChatActiveMqUserName", out var mqUserStatic) && !string.IsNullOrEmpty(mqUserStatic))
                    mqUser = mqUserStatic;

                if (dispatcherMessage.StaticValues.TryGetValue("PodChatActiveMqPassword", out var mqPassStatic) && !string.IsNullOrEmpty(mqPassStatic))
                    mqPass = mqPassStatic;

                var deliveryMode = (dispatcherMessage.ApiOptions.TryGetValue("PodActiveMqDeliveryMode", out var exDeliveryMode) && !string.IsNullOrWhiteSpace(exDeliveryMode))
                   ? exDeliveryMode == "Persistent" ? MsgDeliveryMode.Persistent : MsgDeliveryMode.NonPersistent : MsgDeliveryMode.NonPersistent;

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: dispatcherMessage.StaticValues["ConnectionName"],
                 connectionUriString: dispatcherMessage.GetEndPoint(),
                 content: outputRequest.ToJson().ConvertToBytes(),
                 writeQueue: qNameIn,
                 readQueue: qNameOut,
                 isAsync: !dispatcherMessage.IsSyncQueueRequest,
                 requestTimeout: dispatcherMessage.GetRequestTimeout(),
                 consumerListenerIsActive: true,
                 readWriteMode: QueueRequestReadWrite.ByteMessage,
                 acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                 username: mqUser,
                 password: mqPass,
                 deliveryMode: deliveryMode);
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
                var isSuccess = dispatcherMessage.StatusCode == HttpStatusCode.OK ? 1 : 0;
                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(isSuccess)).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                logger.MediatorOutFlowData($@"PodChatSendMessageResponse:{isSuccess}");
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}