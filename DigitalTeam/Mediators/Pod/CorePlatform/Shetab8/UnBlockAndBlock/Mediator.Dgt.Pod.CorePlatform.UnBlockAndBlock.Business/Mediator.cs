using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Business.Models;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Business.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Business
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
                var unBlockCredit = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.UnBlockMediator}");

                if (string.IsNullOrWhiteSpace(unBlockCredit))
                    throw new MediatorException(ConstVariables.MediatorExceptionMesssage, (int)RsCodeTypes.UnknownError);

                var unBlockCreditResponse = unBlockCredit?.JsonDeserialize<Response>();

                if (!unBlockCreditResponse.IsSuccess)
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.ResultMediatorName);
                }
                else
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    var outputRequestBlockRequest = OutputRequestBlockCredit.Create(inputRequest);
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.BlockMediator}".ToUpper(), outputRequestBlockRequest.ToSafeJson());
                    dispatcherMessage.SetExtraValue(ConstVariables.IsMultipleReverse.ToUpper(), true);
                }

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
