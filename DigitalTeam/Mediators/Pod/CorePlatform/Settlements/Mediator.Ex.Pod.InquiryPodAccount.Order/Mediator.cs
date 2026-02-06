using Mediator.Ex.Pod.InquiryPodAccount.Order.Helpers;
using Mediator.Ex.Pod.InquiryPodAccount.Order.Models;
using Mediator.Ex.Pod.InquiryPodAccount.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Ex.Pod.InquiryPodAccount.Order
{
    /// <summary>
    /// ESBDGT-373, ESBDGT-424 ,ESBDGT-799 ,ESBDGT-879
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
                inputRequest.SourceIban = inputRequest.SourceIban.ReplaceRegex("[i-i r-r I-I R-R]", "", logger);

                if (string.IsNullOrWhiteSpace(inputRequest.UserId) &&
                    string.IsNullOrWhiteSpace(inputRequest.SourceIban) &&
                    string.IsNullOrWhiteSpace(inputRequest.SourceDepositNumber) &&
                    string.IsNullOrWhiteSpace(inputRequest.SourceCardNumber))
                {
                    var errorList = new List<ErrorItem>() {
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.UserId), ParamPath = nameof(inputRequest.UserId), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.SourceIban), ParamPath = nameof(inputRequest.SourceIban), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.SourceDepositNumber), ParamPath = nameof(inputRequest.SourceDepositNumber), Values = null },
                    new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.SourceCardNumber), ParamPath = nameof(inputRequest.SourceCardNumber), Values = null }};

                    throw new MediatorException("AllInputRequestPropertiesAreNullOrWhiteSpace", (int)RsCodeTypes.OnePrarameterIsMandatory, errorList);
                }
                else if (string.IsNullOrWhiteSpace(inputRequest.UserId))
                {
                    var outputRequest = OutputRequest.Create(inputRequest, logger);
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.InquiryPodAccountMediatorName.ToUpper()}", outputRequest.ToSafeJson());
                }
                else
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.CompleteSettlementMediatorName);

              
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