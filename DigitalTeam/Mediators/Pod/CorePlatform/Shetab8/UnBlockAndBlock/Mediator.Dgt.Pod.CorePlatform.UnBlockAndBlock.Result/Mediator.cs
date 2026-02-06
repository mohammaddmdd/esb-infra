using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.UnBlockCredit;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

using ResultModel = Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.Result;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result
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
                var unBlockCreditResponse = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.UnBlockMediator}".ToUpper());

                if (string.IsNullOrWhiteSpace(unBlockCreditResponse))
                    throw new MediatorException(ConstVariables.UnBlockCreditMedaitorException, (int)RsCodeTypes.UnknownError);

                var unBlockCredit = unBlockCreditResponse?.JsonDeserialize<ResponseUnBlockCredit>();

                ResultModel result;
                if (!unBlockCredit.IsSuccess)
                {
                    result = ResultModel.Create(unBlockCredit);
                }
                else
                {
                    var blockCreditResponse = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.BlockMediator}".ToUpper());

                    if (string.IsNullOrWhiteSpace(blockCreditResponse))
                        throw new MediatorException(ConstVariables.BlockCreditMedaitorException, (int)RsCodeTypes.UnknownError);

                    var blockCredit = blockCreditResponse?.JsonDeserialize<ResponseBlockCredit>();

                    result = ResultModel.Create(unBlockCredit, blockCredit);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
