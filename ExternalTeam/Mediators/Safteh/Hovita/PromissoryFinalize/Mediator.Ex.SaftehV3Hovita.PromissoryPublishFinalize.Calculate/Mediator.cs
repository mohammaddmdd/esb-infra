using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Shared;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Models;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transferSatnaResponseStr = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.TransferSatnaRequest}");

                if (string.IsNullOrWhiteSpace(transferSatnaResponseStr))
                    throw new MediatorException("TransferSatnaResponseIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = transferSatnaResponseStr.JsonDeserialize<InputRequest>() ?? throw new MediatorException("TransferSatnaResponseIsNull", (int)RsCodeType.UnknownError);

                if (!inputRequest.IsSuccess)
                {
                    var result = Result.Set(inputRequest);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.FlowState = false;
                }
                else
                    dispatcherMessage.IsPreMediationStep = true;

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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