using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.Result
{
    /// <summary>
    /// ESBDGT-805
    ///  سرویس جنرال بابت صدور سند وصول چک
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
               
                var response = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.MediatorName}".ToLower());
               
                if (string.IsNullOrWhiteSpace(response))
                    throw new MediatorException("GeneralChequeRecipt.ResultResponseIsNull", (int)RsCodeTypes.UnknownError);

                
                dispatcherMessage.EndPointResponse = response;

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
    }
}
