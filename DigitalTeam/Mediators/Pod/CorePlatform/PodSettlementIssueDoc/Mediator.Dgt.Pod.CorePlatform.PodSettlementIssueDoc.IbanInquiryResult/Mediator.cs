using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.IbanInquiryResult.Models;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.IbanInquiryResult.Models.InquiryPodAccountResponseModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.IbanInquiryResult.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.IbanInquiryResult
{
    /// <summary>
    /// 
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
                    throw new MediatorException("NecessaryParametersAreEmpty", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "UserId" } });

                else if (inquiryType == ConstVariables.InquiryTypeNoInquiry && string.IsNullOrEmpty(inputRequest.SourceIban))
                {
                    logger.LogInformation("PodSettlementIssueDoc.IbanInquiryResult => InquiryTypeNoInquiry is Not Valid Step here");
                    throw new MediatorException("UnvalidStep", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "SourceIban" } });
                }
                else if (inquiryType == ConstVariables.InquiryTypePodToken && string.IsNullOrEmpty(inputRequest.SourceIban))
                {
                    logger.LogInformation("PodSettlementIssueDoc.IbanInquiryResult => InquiryTypePodToken is Not Valid Step here");
                    throw new MediatorException("UnvalidStep", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "SourceIban" } });

                }
                else if (inquiryType == ConstVariables.InquiryTypePodAccount)
                {
                    logger.LogInformation("PodSettlementIssueDoc.IbanInquiryResult => InquiryTypePodAccount is Valid Step");
                    PodAccountSetting(dispatcherMessage, inputRequest);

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
        private void PodAccountSetting(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var extraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.InquiryPodAccountMediatorName.ToUpper()}")?.ToSafeString();

            var inquiryPodAccountResult = extraValue.JsonDeserialize<ResultPodAccountInquiry>();

            if (inquiryPodAccountResult.IsSuccess)
            {

                var userId = inquiryPodAccountResult?.ResultData?.PodAccount?.UserId;
                var outputRequest = OutputRequest.Create(inputRequest, userId);

                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.PodSettlementIssueDoc);
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.PodSettlementIssueDoc.ToUpper()}", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
            }
            else
            {

                var result = Result.Create(inquiryPodAccountResult);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();

            }
        }
        #endregion

    }
}
