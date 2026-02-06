using Apache.NMS;
using Mediator.Dgt.Esb.Ach.AddContractSettlement.Models;
using Mediator.Dgt.Esb.Ach.AddContractSettlement.Shared;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Dgt.Esb.Ach.AddContractSettlement
{
    /// <summary>
    /// ESB-4852
    /// سرویس جامع شباهای تسویه جز به جز
    /// </summary>
    /// 
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest, dispatcherMessage.RequestId, logger);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                  requestId: dispatcherMessage.RequestId,
                  connectionName: dispatcherMessage.ApiOptions[Settings.ConnectionName],
                  connectionUriString: dispatcherMessage.GetEndPoint(),
                  content: outputRequest.ToSafeJson(),
                  writeQueue: dispatcherMessage.ApiOptions[Settings.WriteQueue],
                  readQueue: dispatcherMessage.ApiOptions[Settings.ReadQueue],
                  isAsync: false,
                  requestTimeout: TimeSpan.FromSeconds(Convert.ToDouble(dispatcherMessage.ApiOptions[Settings.QueueTimeout])),
                  consumerListenerIsActive: true,
                  readWriteMode: QueueRequestReadWrite.TextMessage,
                  acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                  username: dispatcherMessage.ApiOptions[Settings.QueueUsername],
                  password: dispatcherMessage.ApiOptions[Settings.QueuePassword],
                  priority: MsgPriority.VeryHigh,
                  sendNmsReplyTo: true);

                dispatcherMessage.QueueRequest.properties = new()
                {
                    new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("AddContractSettlementResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message = null;
                if (dispatcherMessage.StatusCode != HttpStatusCode.OK)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)response.RsCode);
                    if (response.RsCode == ResponseRsCodes.EntityDuplicate)
                        message.FaMessage = response.FailureMessage;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, response.NewContractId).ToSafeJson();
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