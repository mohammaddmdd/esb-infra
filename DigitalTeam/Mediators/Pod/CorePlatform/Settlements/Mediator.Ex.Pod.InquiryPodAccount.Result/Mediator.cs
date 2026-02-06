using Mediator.Ex.Pod.InquiryPodAccount.Result.Models;
using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;
using Mediator.Ex.Pod.InquiryPodAccount.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using CompleteSettlementResult = Mediator.Ex.Pod.InquiryPodAccount.Result.Models.Result;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result
{
    /// <summary>
    /// ESBDGT-373, ESBDGT-424
    /// تسویه
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var extraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.InquiryPodAccountMediatorName.ToUpper()}")?.ToSafeString();
                var inquiryResult = extraValue.JsonDeserialize<ResultInquiry>();

                if (inquiryResult.IsSuccess)
                {
                    var userId = inquiryResult?.ResultData?.PodAccount?.UserId;
                    var outputRequest = OutputRequest.Create(inputRequest, userId);

                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.CompleteSettlementMediatorName.ToUpper()}", outputRequest.ToSafeJson());
                }
                else
                {
                    var result = CompleteSettlementResult.Create(inquiryResult);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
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