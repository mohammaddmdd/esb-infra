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
using Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Models;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using Apache.NMS;
using System.Linq;
using Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Helpers;

namespace Mediator.Ex.PodChat.CreateThreadSendMessageEnc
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

                var botMappings = dispatcherMessage.ApiOptions["PodChatBotTypeMap"].SplitString(",")
                  .Select(map => map.SplitString(":"))
                  .ToDictionary(key => key[0].ToLower(), value => value[1]);

                var checkBotType = dispatcherMessage.StaticValues["CheckBotType"].ToSafeBool();

                inputRequest.Validate(botMappings, checkBotType);

                dispatcherMessage.IsSyncQueueRequest = Convert.ToBoolean(dispatcherMessage.ApiOptions["PodNotifChatRequestIsSync"]);
                dispatcherMessage.RequestMode = ProxyReqKind.QueueRequest;

                var outputRequest = OutputRequrst.Create(
                    dispatcherMessage.RequestId,
                    inputRequest,
                    CommonHelper.RsaEncrypt(inputRequest.MessageBody, inputRequest.PublicKey, logger),
                    dispatcherMessage.StaticValues["FirstWrapperType"].ToSafeInt(),
                    dispatcherMessage.ApiOptions["PodNotifChatPeerName"],
                    dispatcherMessage.ApiOptions["PodNotifChatQueueTTL"].ToSafeLong(),
                    checkBotType ? botMappings.GetValue(inputRequest.PodChatBotType.ToLower()) : botMappings.GetValue("default"),
                    dispatcherMessage.StaticValues["ThirdWrapperTokenIssuer"].ToSafeInt(),
                    dispatcherMessage.StaticValues["ThirdWrapperType"].ToSafeInt(),
                    dispatcherMessage.StaticValues["ThirdWrapperTypeCode"],
                    dispatcherMessage.StaticValues["FourtWrapperType"].ToSafeInt(),
                    dispatcherMessage.StaticValues["FourtWrapperMessageType"].ToSafeInt());

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: dispatcherMessage.StaticValues["ConnectionName"],
                 connectionUriString: dispatcherMessage.GetEndPoint(),
                 content: outputRequest.ToJson().ConvertToBytes(),
                 writeQueue: dispatcherMessage.ApiOptions["QueueNameIn"],
                 readQueue: dispatcherMessage.ApiOptions["QueueNameOut"],
                 isAsync: true,
                 requestTimeout: null,
                 consumerListenerIsActive: true,
                 readWriteMode: QueueRequestReadWrite.ByteMessage,
                 acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                 username: dispatcherMessage.ApiOptions["PodChatActiveMqUserName"],
                 password: dispatcherMessage.ApiOptions["PodChatActiveMqPassword"]
                 );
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
                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(dispatcherMessage.StatusCode == HttpStatusCode.OK ? 1 : 0)).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
