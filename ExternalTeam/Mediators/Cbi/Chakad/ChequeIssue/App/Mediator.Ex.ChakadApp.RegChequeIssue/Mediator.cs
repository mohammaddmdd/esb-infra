using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.ChakadApp.RegChequeIssue.Models;
using Mediator.Ex.ChakadApp.RegChequeIssue.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels;

namespace Mediator.Ex.ChakadApp.RegChequeIssue
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>("ChequeIssueInputRequest")?.JsonDeserialize<InputRequest>();
                var body = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModern>();
                var signersListJson = dispatcherMessage.GetExtraValue<string>("SignersNationalCodelist");
                var signersList = signersListJson?.JsonDeserialize<List<SignersNationalCodelist>>();

                body.Signers ??= Signers.Set(dispatcherMessage, inputRequest.Cheque, signersList);

                var headers = dispatcherMessage.RequestHeaders.ToList().ToSafeJson();

                var requestId = dispatcherMessage.GetExtraValue<string>("ModernRequestId");

                var clientData = ClientData.Create(dispatcherMessage.ClientId, dispatcherMessage.RequestZone.QueueName);
                var ipAddress = dispatcherMessage.RequestResponse.RequestSenderIp;

                var outputRequest = OutputRequest.Create(inputRequest, body, headers, requestId);
                dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out var accessToken);

                var chakadOutputRequest = ChakadOutputRequest.Create(outputRequest.ToJson(), "sayadcheque", clientData, ipAddress, accessToken?.First());

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: "ChakadActiveMq",
                    connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                    content: chakadOutputRequest.ToSafeJson(),
                    writeQueue: dispatcherMessage.ApiOptions[MediatorConst.EsbReqRegToChakad],
                    readQueue: dispatcherMessage.ApiOptions[MediatorConst.EsbResRegFromChakad],
                    isAsync: false,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    consumerListenerIsActive: false,
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                    username: dispatcherMessage.ApiOptions[MediatorConst.QueueUsername],
                    password: dispatcherMessage.ApiOptions[MediatorConst.QueuePassword]
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId),
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "ReplyQueueName", dispatcherMessage.ApiOptions[MediatorConst.EsbResRegFromChakad])
                };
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    throw new MediatorException("EndPointResponse is null", (int)RsCodeType.UnknownError);
                }
                var endpoint = dispatcherMessage.EndPointResponse.ToSafeString();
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