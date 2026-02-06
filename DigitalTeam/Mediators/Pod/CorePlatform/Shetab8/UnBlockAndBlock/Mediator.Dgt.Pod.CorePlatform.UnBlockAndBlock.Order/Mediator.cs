using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Order.Models;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Order
{
    /// <summary>
    /// ESBDGT-970
    /// سرویس رفع مسدودی و مسدودی موجودی
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequestUnBlockCredit = OutputRequestUnBlockCredit.Create(inputRequest);

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.UnBlockMediator}".ToUpper(), outputRequestUnBlockCredit.ToSafeJson());

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
