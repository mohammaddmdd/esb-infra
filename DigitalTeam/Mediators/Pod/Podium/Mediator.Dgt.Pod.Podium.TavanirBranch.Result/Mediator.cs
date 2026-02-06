using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels;
using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using tavanirBranch = Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.Result;


namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result
{
    /// <summary>
    /// ESBDGT-797
    /// وب‌سرویس تجمیع 
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

              

                var extraValueDebt = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.TavanirBranchDebtMediatorName}")?.JsonDeserialize<ResultTavanirBranchDebt>();
                var extraValueInfo = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.TavanirBranchInfoMediatorName}")?.JsonDeserialize<ResultTavanirBranchInfo>();
                var extraValueBillImage = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.TavanirLastBillImageMediatorName}")?.JsonDeserialize<ResultTavanirLastBillImage>();

                Message message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);


                dispatcherMessage.EndPointResponse = tavanirBranch.Create(message, extraValueBillImage,extraValueInfo,extraValueDebt).ToSafeJson();

             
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
