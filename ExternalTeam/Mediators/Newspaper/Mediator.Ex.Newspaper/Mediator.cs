using Apache.NMS;
using Mediator.Ex.Newspaper.Helpers;
using Mediator.Ex.Newspaper.Models;
using Mediator.Ex.Newspaper.Models.SubModels;
using Mediator.Ex.Newspaper.Shareds;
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

namespace Mediator.Ex.Newspaper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                #region RequestHeaders

                //if (!dispatcherMessage.RequestHeaders.TryGetValue("NewspaperServiceName", out var newspaperServiceValue) || newspaperServiceValue is null)
                //    throw new MediatorException("NewspaperServiceInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                //if (!Enum.TryParse(typeof(NewspaperService), newspaperServiceValue.First(), out var newspaperService))
                //    throw new MediatorException($"NewspaperServiceNotValid {newspaperServiceValue.First()}", (int)RsCodeType.WrongInputParameters);

                if (!dispatcherMessage.RequestHeaders.TryGetValue("NewspaperAction", out var newspaperActionValue) || newspaperActionValue is null)
                    throw new MediatorException("NewspaperActionInHeaderNotFound", (int)RsCodeType.WrongInputParameters);

                if (!Enum.TryParse(typeof(NewspaperAction), newspaperActionValue.First(), out var newspaperAction))
                    throw new MediatorException($"NewspaperActionNotValid {newspaperActionValue.First()}", (int)RsCodeType.WrongInputParameters);


                #endregion

                var outputRequest = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.NEWSPAPER"); 

                var queueConfig = NewspaperOption.Create(dispatcherMessage, newspaperAction.ToString());
                var config = queueConfig.ToSafeJson().JsonDeserialize<NewspaperOption>();
;

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: config.QueueConnectionName,
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest,
                writeQueue: config.WriteQueue,
                readQueue: config.ReadQueue,
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: config.QueueUsername,
                password: config.QueuePassword
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId),
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "ReplyQueueName",  config.ReadQueue)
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
                else
                {
                     var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if(response.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = ResultWithData.Create(response).ToSafeJson();
                    }
                }

                dispatcherMessage.ContentType = "application/json";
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
