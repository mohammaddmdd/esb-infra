using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Core.GetAccountInfoLight.Order.Models;
using Mediator.Ex.In.Core.GetAccountInfoLight.Order.Shared;
using Mediator.Ex.In.Core.GetAccountInfoLight.Order.Helpers;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Order;

public class Mediator : ISingleFlowMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
            dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.GetAccountInfoLightMedaiatorName}", OutputRequest.Create(inputRequest).ToSafeJson());
            dispatcherMessage.IsPreMediationStep = true;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)AhkamRscodeType.UnknownError);
        }
    }
}
