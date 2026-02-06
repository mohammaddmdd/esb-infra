using Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order.Models;
using Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order.Models.InquiryPodAccountModels;
using Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order.Models.InquiryPodTokenModels;
using Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order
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


                if (string.IsNullOrWhiteSpace(inputRequest.PodToken) && string.IsNullOrWhiteSpace(inputRequest.SourceIban) && string.IsNullOrWhiteSpace(inputRequest.UserId))
                {
                    var errorList = new List<ErrorItem>() {
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.OnePrarameterIsMandatory, ParamName = nameof(inputRequest.UserId), ParamPath = nameof(inputRequest.UserId), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.OnePrarameterIsMandatory, ParamName = nameof(inputRequest.SourceIban), ParamPath = nameof(inputRequest.SourceIban), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.OnePrarameterIsMandatory, ParamName = nameof(inputRequest.PodToken), ParamPath = nameof(inputRequest.PodToken), Values = null }};

                    throw new MediatorException("AllInputRequestPropertiesAreNullOrWhiteSpace", (int)RsCodeTypes.OnePrarameterIsMandatory, errorList);

                }

                if (!string.IsNullOrWhiteSpace( inputRequest.DestinationToolId)&& !inputRequest.DestinationToolId.ToUpper().StartsWith("IR"))
                {
                    var errorList = new List<ErrorItem>() {
                                new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.DestinationToolId), ParamPath = nameof(inputRequest.DestinationToolId), Values = null }
                            };
                    throw new MediatorException("DestinationToolId Is Not Valid", (int)RsCodeTypes.WrongInputParameters, errorList);
                }


                if (!string.IsNullOrWhiteSpace(inputRequest.PodToken))
                    dispatcherMessage.SetExtraValue(ConstVariables.BusinessPodToken, inputRequest.PodToken);

                if (!string.IsNullOrWhiteSpace(inputRequest.UserId))
                {
                    logger.LogInformation($"PodSettlementIssueDoc_Order will go to Meditor:{ConstVariables.PodSettlementIssueDoc} to start");
                    dispatcherMessage.SetExtraValue(ConstVariables.InquiryType, ConstVariables.InquiryTypeNoInquiry);//NoInquiry
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.PodSettlementIssueDoc);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(inputRequest.PodToken))
                    {

                        if (string.IsNullOrWhiteSpace(inputRequest.Wallet) && string.IsNullOrWhiteSpace(inputRequest.GuildCode))
                        {
                            var errorList = new List<ErrorItem>() {
                                new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.GuildCode), ParamPath = nameof(inputRequest.GuildCode), Values = null },
                                new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.Wallet), ParamPath = nameof(inputRequest.Wallet), Values = null }
                            };
                            throw new MediatorException("GuildCodeAndWalletIsNull", (int)RsCodeTypes.WrongInputParameters, errorList);
                        }
                        var outputRequest = InquiryPodTokenOutPut.Create(inputRequest);
                        dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.InquiryBusinessInfoStep.ToUpper()}", outputRequest.ToSafeJson());
                        dispatcherMessage.SetExtraValue(ConstVariables.InquiryType, ConstVariables.InquiryTypePodToken);//InquiryByPodToken

                        logger.LogInformation($"PodSettlementIssueDoc_Order will go to Meditor:{ConstVariables.InquiryBusinessInfoStep.ToUpper()} to start");
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.InquiryBusinessInfoStep);
                    }
                    else if (!string.IsNullOrWhiteSpace(inputRequest.SourceIban))
                    {

                        if(!inputRequest.SourceIban.ToUpper().StartsWith("IR"))
                        {
                            var errorList = new List<ErrorItem>() {
                                new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.SourceIban), ParamPath = nameof(inputRequest.SourceIban), Values = null }
                            };
                            throw new MediatorException("SourceIban Is Not Valid", (int)RsCodeTypes.WrongInputParameters, errorList);
                        }


                        var outputRequest = InquiryPodAccountOutPut.Create(inputRequest);
                        dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.InquiryPodAccountStep.ToUpper()}", outputRequest.ToSafeJson());
                        dispatcherMessage.SetExtraValue(ConstVariables.InquiryType, ConstVariables.InquiryTypePodAccount);//InquiryByIabn

                        logger.LogInformation($"PodSettlementIssueDoc_Order will go to Meditor:{ConstVariables.InquiryPodAccountStep.ToUpper()} to start");
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.InquiryPodAccountStep);
                    }

                }
                dispatcherMessage.IsPreMediationStep = true;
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
