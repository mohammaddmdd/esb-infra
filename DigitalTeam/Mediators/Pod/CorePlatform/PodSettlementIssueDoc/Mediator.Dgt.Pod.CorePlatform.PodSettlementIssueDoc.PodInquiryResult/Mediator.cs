using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.InquiryPodBusinessInfoResultModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ResultPodSettlementIssueDoc = Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.Result;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult
{
    /// <summary>
    /// پایا مبدا پادی
    /// ESBDGT-859
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var inquiryType = dispatcherMessage.GetExtraValue<string>(ConstVariables.InquiryType)?.ToSafeString();


                if (string.IsNullOrWhiteSpace(inquiryType)) 
                    throw new MediatorException("NecessaryParametersAreEmpty", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "PodToken" } });

                else if (inquiryType == ConstVariables.InquiryTypeNoInquiry && string.IsNullOrEmpty(inputRequest.PodToken))
                {
                    logger.LogInformation("PodSettlementIssueDoc.PodInquiryResult => InquiryTypeNoInquiry is Not Valid Step here");
                    throw new MediatorException("UnvalidStep", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "PodToken" } });
                }
                else if (inquiryType == ConstVariables.InquiryTypePodAccount && string.IsNullOrEmpty(inputRequest.PodToken))
                {
                    logger.LogInformation("PodSettlementIssueDoc.PodInquiryResult => InquiryTypePodAccount is Not Valid Step here");
                    throw new MediatorException("UnvalidStep", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "PodToken" } });

                }
                else if (inquiryType == ConstVariables.InquiryTypePodToken)
                {
                    logger.LogInformation("PodSettlementIssueDoc.PodInquiryResult => InquiryTypePodToken is Valid Step here");
                    PodBusinessInfoSetting(dispatcherMessage, inputRequest);

                }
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


        #region Private Method


        private void PodBusinessInfoSetting(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var extraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.InquiryBusinessInfoMediatorName.ToUpper()}")?.ToSafeString();

            var inquiryPodTokenResult = extraValue.JsonDeserialize<ResultBusinessInfo>();
            if (inquiryPodTokenResult.IsSuccess)
            {
                var userId = inquiryPodTokenResult?.ResultData?.Result?.UserId;
                var outputRequest = OutputRequest.Create(inputRequest, userId);
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.PodSettlementIssueDoc);
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.PodSettlementIssueDoc.ToUpper()}", outputRequest.ToSafeJson());

            }
            else
            {
                var result = ResultPodSettlementIssueDoc.Create(inquiryPodTokenResult);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
        }


        #endregion


    }
}
