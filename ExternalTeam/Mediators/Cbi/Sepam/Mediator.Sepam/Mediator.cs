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
using Mediator.Sepam.Shareds;
using Mediator.Sepam.Helpers;
using Mediator.Sepam.Models;
using Apache.NMS;

namespace Mediator.Sepam
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                #region RequestHeaders

                if (!dispatcherMessage.RequestHeaders.TryGetValue("SepamKind", out var sepamKindValue) || sepamKindValue is null)
                    throw new MediatorException("SepamKindInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(SepamKind), sepamKindValue.First(), out var sepamKind))
                    throw new MediatorException($"SepamKindNotValid {sepamKindValue.First()}", (int)RsCodeType.WrongInputParameters);

                if (!dispatcherMessage.RequestHeaders.TryGetValue("SepamGuaranteeService", out var sepamGuaranteeServiceValue) || sepamGuaranteeServiceValue is null)
                    throw new MediatorException("SepamServiceInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(SepamGuaranteeService), sepamGuaranteeServiceValue.First(), out var sepamGuaranteeService))
                    throw new MediatorException($"SepamServiceNotValid {sepamGuaranteeServiceValue.First()}", (int)RsCodeType.WrongInputParameters);

                if (!dispatcherMessage.RequestHeaders.TryGetValue("SepamAction", out var sepamActionValue) || sepamActionValue is null)
                    throw new MediatorException("SepamActionInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(SepamAction), sepamActionValue.First(), out var sepamAction))
                    throw new MediatorException($"SepamActionNotValid {sepamActionValue.First()}", (int)RsCodeType.WrongInputParameters);

                #endregion

                #region BaseConfig
                var queueConfig = SepamQueueConfig.Create(dispatcherMessage, sepamAction.ToString());
                var config = queueConfig.ToSafeJson().JsonDeserialize<SepamQueueConfig>();

                var readQueue = config.ReadQueue;
                var writeQueue = config.WriteQueue;
                var queueUsername = config.QueueUsername;
                var queuePassword = config.QueuePassword;
                var queueConnectionName = config.QueueConnectionName;
                #endregion

                switch (sepamKind.ToString())
                {
                    case nameof(SepamKind.Guarantee):
                        {
                            config = SepamQueueConfig.Create(dispatcherMessage, sepamAction.ToString(), sepamGuaranteeService.ToString());
                            queueConfig = config.ToSafeJson().JsonDeserialize<SepamQueueConfig>();

                            readQueue = queueConfig.ReadQueue ?? readQueue;
                            writeQueue = queueConfig.WriteQueue ?? writeQueue;
                            queueUsername = queueConfig.QueueUsername ?? queueUsername;
                            queuePassword = queueConfig.QueuePassword ?? queuePassword;
                            queueConnectionName = queueConfig.QueueConnectionName ?? queueConnectionName;

                            break;
                        }
                    case nameof(SepamKind.Credit):
                        {
                            config = SepamQueueConfig.Create(dispatcherMessage, sepamAction.ToString(), sepamGuaranteeService.ToString());
                            queueConfig = config.ToSafeJson().JsonDeserialize<SepamQueueConfig>();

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

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString();
                var outputRequest = OutputRequest.Create(inputRequest, sepamGuaranteeService.ToString());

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
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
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
