using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using Apache.NMS;
using Mediator.Ex.IranianRanking.Gate.Models;
using Mediator.Ex.IranianRanking.Gate.Helpers;

//ESBEX-4122
namespace Mediator.Ex.IranianRanking.Gate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var gateService = dispatcherMessage.GetConfig("Ex-IranianRanking-GateServiceName");
                if (gateService is null)
                    throw new MediatorException("GateServiceNotFound", (int)RsCodeType.WrongInputParameters);

                var gateServices = dispatcherMessage.GetConfig("Ex-IranianRanking-GateServiceNames")?.SplitString(",");
                if (gateServices?.Any(s => s.Equals(gateService, StringComparison.OrdinalIgnoreCase)) != true)
                    throw new MediatorException($"GateServiceNotValid {gateService}", (int)RsCodeType.WrongInputParameters);

                var cacheConfig = CacheConfiguration.Create(dispatcherMessage);
                var queueConfig = GateQueueConfig.Create(dispatcherMessage);
                var clientData = ClientData.Create(dispatcherMessage.ClientId, dispatcherMessage.RequestZone.QueueName);
                var ipAddress = dispatcherMessage.RequestResponse.RequestSenderIp;
                var strInputRequest = dispatcherMessage.BodyBytes.ConvertToString();
                var outputRequest = OutputRequest.Create(strInputRequest, gateService, ipAddress, cacheConfig, clientData);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: queueConfig.QueueConnectionName,
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest.ToSafeJson(),
                writeQueue: queueConfig.WriteQueue,
                readQueue: queueConfig.ReadQueue,
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: queueConfig.QueueUsername,
                password: queueConfig.QueuePassword
                );

                var integrationData = new IntegrationInfoDto<CreditGateIntegrationInfoDto>
                {
                    RequestId = dispatcherMessage.RequestId,
                    CorrelationId = dispatcherMessage.QueueRequest.CorrelationId,
                    ReplyQueueName = queueConfig.ReadQueue,
                    Data = new CreditGateIntegrationInfoDto()
                };

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "IntegrationInfo", integrationData.ToSafeJson())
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                if (!dispatcherMessage.IsSyncQueueRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var result = Result.Create(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
    }
}
