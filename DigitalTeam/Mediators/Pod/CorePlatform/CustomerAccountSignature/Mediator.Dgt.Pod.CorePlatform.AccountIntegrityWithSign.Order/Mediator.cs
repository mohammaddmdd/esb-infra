using Mediator.Dgt.Pod.CorePlatform.AccountIntegrityWithSign.Order.Models;
using Mediator.Dgt.Pod.CorePlatform.AccountIntegrityWithSign.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.AccountIntegrityWithSign.Order
{
    /// <summary>
    /// ESBDGT-937
    ///یکپارچکی کورسنتی و دیجیتال به همراه نمایش امضا 
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();


                var validateErrors = ValidateRequest(requestManager, inputRequest);
                if ((validateErrors?.Any()).GetValueOrDefault(false))
                    throw new MediatorException("InputProperties Are Not Ok!", (int)RsCodeTypes.OnePrarameterIsMandatory, validateErrors);

                var isPod = CheckInputIsPod(dispatcherMessage, inputRequest);
                if (isPod)
                {
                    if (!HasAmount(inputRequest))
                    {
                        var errorList = new List<ErrorItem>() { new ErrorItemWithValue { Code = (int)RsCodeTypes.AmountIsNotValid, ParamName = nameof(inputRequest.Amount), ParamPath = nameof(inputRequest.Amount), Values = null } };

                        throw new MediatorException("MandatoryInputRequestPropertiesAreNullOrWhiteSpace", (int)RsCodeTypes.AmountIsNotValid, errorList);
                    }

                    if (string.IsNullOrEmpty(inputRequest.DepositNumber))
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.InquiryPodAccountBusiness);
                    else
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.PodService);

                }
                else
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.TraditionalService);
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


        private static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var isPod = false;

            var deposit2Part = Convert.ToInt32(dispatcherMessage.ApiOptions[Settings.DepositCountPart2]);
            var deposit4Part = Convert.ToInt32(dispatcherMessage.ApiOptions[Settings.DepositCountPart4]);
            var podDepositPattern = dispatcherMessage.ApiOptions[Settings.PodDepositPattern].ToSafeString();
            var ibanStartIndex = Convert.ToInt32(dispatcherMessage.ApiOptions[Settings.PodIbanPartStartIndex]);
            var ibanLength = Convert.ToInt32(dispatcherMessage.ApiOptions[Settings.PodIbanPartLength]);
            var podIbanPart = dispatcherMessage.ApiOptions[Settings.PodIbanPattern].ToSafeString();
            if (!string.IsNullOrEmpty(inputRequest.Iban))

                isPod = inputRequest.Iban.ToUpper().Replace("IR", "").Substring(ibanStartIndex, ibanLength) == podIbanPart;

            else if (!string.IsNullOrEmpty(inputRequest.DepositNumber))
            {
                var depositNumber = inputRequest.DepositNumber.Split('.');

                isPod = depositNumber?.Length == deposit2Part || (depositNumber?.Length == deposit4Part && depositNumber?.FirstOrDefault() == podDepositPattern);
            }


            return isPod;
        }

        private static List<ErrorItem> ValidateRequest(IRequestManager requestManager, InputRequest inputRequest)
        {

            var errorList = new List<ErrorItem>();
            //Check if All Input is Null?
            if (inputRequest == null || (string.IsNullOrWhiteSpace(inputRequest.Iban) && string.IsNullOrWhiteSpace(inputRequest.DepositNumber)))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.OnePrarameterIsMandatory, ParamName = nameof(inputRequest.DepositNumber), ParamPath = nameof(inputRequest.DepositNumber), Values = null });

                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.OnePrarameterIsMandatory, ParamName = nameof(inputRequest.Iban), ParamPath = nameof(inputRequest.Iban), Values = null });

            }
            //Check id Both input has Value
            if (!string.IsNullOrWhiteSpace(inputRequest.DepositNumber) && !string.IsNullOrWhiteSpace(inputRequest.Iban))
            {

                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.NumberOfParametersIsTooMuch, ParamName = nameof(inputRequest.DepositNumber), ParamPath = nameof(inputRequest.DepositNumber), Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.NumberOfParametersIsTooMuch, ParamName = nameof(inputRequest.Iban), ParamPath = nameof(inputRequest.Iban), Values = null });

            }
            return errorList;
        }

        private static bool HasAmount(InputRequest inputRequest)
        {
            bool hasAmount = false;
            if (inputRequest.Amount.HasValue)
                hasAmount = true;

            return hasAmount;

        }
    }
}
