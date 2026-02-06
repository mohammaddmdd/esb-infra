using Apache.NMS;
using Mediator.In.Ach.TransferPayaFromBranch.Helpers;
using Mediator.In.Ach.TransferPayaFromBranch.Models;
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

namespace Mediator.In.Ach.TransferPayaFromBranch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string asyncTrackerId = string.Empty, accessToken = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                {
                    asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].FirstOrDefault();
                    dispatcherMessage.Irreversible = true;
                }

                if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                {
                    accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                    logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                }

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (!dispatcherMessage.Irreversible)
                {
                    dispatcherMessage.Irreversible = !inputRequestModel.Reversible;
                }

                var outputRequestModel = OutputRequestModel.Create(dispatcherMessage, inputRequestModel, asyncTrackerId, accessToken);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: dispatcherMessage.ApiOptions["ESB-ACH-QueueConnectionName"],
                    connectionUriString: dispatcherMessage.GetEndPoint(),
                    content: outputRequestModel,
                    writeQueue: "UiSendToDcRegisterReq",
                    readQueue: "UiSendToEsbRegisterRes",
                    isAsync: false,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    consumerListenerIsActive: true,
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                    username: dispatcherMessage.ApiOptions["ESB-ACH-QueueUsername"],
                    password: dispatcherMessage.ApiOptions["ESB-ACH-QueuePassword"],
                    extraData: null,
                    sendNmsReplyTo: true,
                    priority: MsgPriority.VeryHigh);

                dispatcherMessage.QueueRequest.properties = new()
                {
                    new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                };

                CommonHelper.AddTranaction(dispatcherMessage, inputRequestModel);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("ACH", responseModel.RsCode.ToString());
                CommonHelper.UpdateTransaction(dispatcherMessage, message, responseModel);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
