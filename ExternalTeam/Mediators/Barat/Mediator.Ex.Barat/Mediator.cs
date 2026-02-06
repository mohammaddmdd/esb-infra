using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Barat.Models.SubModels;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Barat.Shareds;
using Mediator.Ex.Barat.Helpers;
using Mediator.Ex.Barat.Models;
using Apache.NMS;

namespace Mediator.Ex.Barat
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                #region RequestHeaders

                if (!dispatcherMessage.RequestHeaders.TryGetValue("BaratKind", out var baratKindValue) || baratKindValue is null)
                    throw new MediatorException("BaratKindInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(BaratKind), baratKindValue.First(), out var baratKind))
                    throw new MediatorException($"BaratKindNotValid {baratKindValue.First()}", (int)RsCodeType.WrongInputParameters);

                if (!dispatcherMessage.RequestHeaders.TryGetValue("BaratSepamService", out var baratSepamServiceValue) || baratSepamServiceValue is null)
                    throw new MediatorException("BaratServiceInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                var baratSepamService = baratSepamServiceValue.First();
                var baratSepamServices = CommonHelper.GetConfig(dispatcherMessage, "Barat-SepamServiceName")?.SplitString(",");
                if(!baratSepamServices.Any(s=>s.Equals(baratSepamService, StringComparison.OrdinalIgnoreCase)))
                    throw new MediatorException($"BaratServiceNotValid {baratSepamService}", (int)RsCodeType.WrongInputParameters);
               
                if (!dispatcherMessage.RequestHeaders.TryGetValue("BaratAction", out var baratActionValue) || baratActionValue is null)
                    throw new MediatorException("BaratActionInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(BaratAction), baratActionValue.First(), out var baratAction))
                    throw new MediatorException($"BaratActionNotValid {baratActionValue.First()}", (int)RsCodeType.WrongInputParameters);

                dispatcherMessage.RequestHeaders.TryGetValue("AccessToken", out var accessToken);

                #endregion

                #region BaseConfig

                var queueConfig = BaratQueueConfig.Create(dispatcherMessage, baratAction.ToString());
                var config = queueConfig.ToSafeJson().JsonDeserialize<BaratQueueConfig>();

                var readQueue = config.ReadQueue;
                var writeQueue = config.WriteQueue;
                var queueUsername = config.QueueUsername;
                var queuePassword = config.QueuePassword;
                var queueConnectionName = config.QueueConnectionName;

                #endregion

                switch (baratKind.ToString())
                {
                    case nameof(BaratKind.Sepam):
                        {
                            config = BaratQueueConfig.Create(dispatcherMessage, baratAction.ToString(), baratSepamService.ToString());
                            queueConfig = config.ToSafeJson().JsonDeserialize<BaratQueueConfig>();

                            readQueue = queueConfig.ReadQueue ?? readQueue;
                            writeQueue = queueConfig.WriteQueue ?? writeQueue;
                            queueUsername = queueConfig.QueueUsername ?? queueUsername;
                            queuePassword = queueConfig.QueuePassword ?? queuePassword;
                            queueConnectionName = queueConfig.QueueConnectionName ?? queueConnectionName;

                            break;
                        }
                    case nameof(BaratKind.Electronics):
                        {
                            config = BaratQueueConfig.Create(dispatcherMessage, baratAction.ToString(), baratSepamService.ToString());
                            queueConfig = config.ToSafeJson().JsonDeserialize<BaratQueueConfig>();

                            readQueue = queueConfig.ReadQueue ?? readQueue;
                            writeQueue = queueConfig.WriteQueue ?? writeQueue;
                            queueUsername = queueConfig.QueueUsername ?? queueUsername;
                            queuePassword = queueConfig.QueuePassword ?? queuePassword;
                            queueConnectionName = queueConfig.QueueConnectionName ?? queueConnectionName;

                            break;
                        }
                    default:
                        break;
                }

                var clientData = ClientData.Create(dispatcherMessage.ClientId, dispatcherMessage.RequestZone.QueueName);
                var ipAddress = dispatcherMessage.RequestResponse.RequestSenderIp;
                var strInputRequest = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                (bool isSuccess,int rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId,dispatcherMessage.Client);
                if(!isSuccess)                
                    throw new MediatorException("InvalideTransactionIdFormat", rsCode);                
                
                var outputRequest = OutputRequest.Create(strInputRequest, inputRequest, baratSepamService.ToString(), clientData, ipAddress, accessToken?.First());

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: queueConnectionName,
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest.ToSafeJson(),
                writeQueue: writeQueue,
                readQueue: readQueue,
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: queueUsername,
                password: queuePassword
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId),
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "ReplyQueueName", readQueue)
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
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RequestInProcess);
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
