using Apache.NMS;
using Mediator.IPG.Shareds;
using Mediator.IPG.Models.Switch;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3926
namespace Mediator.IPG
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.RequestHeaders.TryGetValue("IpgAction", out var tranKind) && tranKind is null)
                    throw new MediatorException("IpgActionInHeaderNotFound", 1038);

                if (!Enum.TryParse(typeof(IpgAction), tranKind.First(), out var ipgAction))
                    throw new MediatorException($"IpgActionNotValid {tranKind.First()}", 1038);

                var action = new SwitchStrategyFactory(dispatcherMessage, logger, requestManager, cacheService).Create((IpgAction)ipgAction);
                dispatcherMessage.SetExtraValue("IpgAction", action);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString();
                var outputRequest = await action.CreateRequest(inputRequest);

                var writeQueue = dispatcherMessage.StaticValues.TryGetValue(SettingConst.IpgWriteQueue,out var  writeItem) ? writeItem : dispatcherMessage.ApiOptions[SettingConst.IpgWriteQueue];
                var readQueue = dispatcherMessage.StaticValues.TryGetValue(SettingConst.IpgReadQueue,out var read) ? read : dispatcherMessage.ApiOptions[SettingConst.IpgReadQueue];


                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions[SettingConst.IpgQueueConnectionName],
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest,
                writeQueue: writeQueue,
                readQueue: readQueue,
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions[SettingConst.IpgQueueUsername],
                password: dispatcherMessage.ApiOptions[SettingConst.IpgQueuePassword]
                );
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("error", 4129);

                var action = dispatcherMessage.GetExtraValue<ISwitchActionStrategy>("IpgAction");
                dispatcherMessage.EndPointResponse = await action.CreateResponse(dispatcherMessage.EndPointResponse);
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";                 
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.Unknown);
            }
        }
    }
}
