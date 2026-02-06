using Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models;
using Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using EsbResult = Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models.Result;

namespace Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extraData = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.GuaranteeRequestMediatorName}");
                var guaranteeRequestInputRequest = extraData?.JsonDeserialize<GuaranteeRequestInputRequest>();

                if (guaranteeRequestInputRequest is null)
                    throw new MediatorException("GuaranteeRequestResultIsNull", (int)RsCodeType.UnknownError);

                if (guaranteeRequestInputRequest.ResultData is null)
                    dispatcherMessage.EndPointResponse = extraData;
                else
                {
                    var result = EsbResult.Create(guaranteeRequestInputRequest);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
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
