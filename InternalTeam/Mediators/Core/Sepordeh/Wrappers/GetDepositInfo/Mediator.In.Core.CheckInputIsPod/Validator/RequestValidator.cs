using Mediator.In.Core.CheckInputIsPod.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Mediator.In.Core.CheckInputIsPod.Validator
{
    public class RequestValidator
    {
        internal static void CheckBankNameAndSendRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, RequestModel requestModel, ILogger logger)
        {
            dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

            if (string.IsNullOrEmpty(bankName))
                logger.LogWarning($"ApiOptions don't have key: BankName");

            if (bankName.ToLower() == "pasargad")
                CheckIsPod(dispatcherMessage, requestManager, requestModel, logger);
            else
                SendRequestForCore(dispatcherMessage, requestModel);
        }
        private static void CheckIsPod(DispatcherMessage dispatcherMessage, IRequestManager requestManager, RequestModel requestModel, ILogger logger)
        {
            PodValidation(requestModel);

            // if (requestManager.IsPod(dispatcherMessage.ApiOptions, requestModel.Iban, requestModel.DepositNumber, requestModel.CardNumber))
            if (CheckInputIsPod(dispatcherMessage, requestModel))
            {
                dispatcherMessage.SetExtraValue("Iban", requestModel.Iban);
                dispatcherMessage.SetExtraValue("DepositNumber", requestModel.DepositNumber);
                dispatcherMessage.SetExtraValue("Request-Mediator.Ex.Pod.InquiryPodAccount".ToUpper(), new PodRequestModel { DepositNumber = requestModel.DepositNumber, Sheba = requestModel.Iban?.ToUpper()?.Replace("IR", "") }.ToJson());
                dispatcherMessage.SetExtraValue("Request-Mediator.Dgt.PodDgt.GetShebaInfo".ToUpper(), new PodRequestModel { Sheba = requestModel.Iban }.ToJson());

                dispatcherMessage.SetExtraValue("IsPod", true);

                var mediatorNameSpaces = dispatcherMessage.ApiOptions["Esb-In-MediatorsUsingCheckIsPod"].Split(",");
                foreach (var mediatorNameSpace in mediatorNameSpaces)
                {
                    if (dispatcherMessage.MediatorNamespaces.Contains(mediatorNameSpace))
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(mediatorNameSpace);
                    }
                }

            }
            else
            {
                SendRequestForCore(dispatcherMessage, requestModel);
            }
        }

        private static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.DepositNumber))
            {
                var depositNumber = requestModel.DepositNumber.Split('.');
                return depositNumber?.Length == 2 || (depositNumber?.Length == 4 && depositNumber?.FirstOrDefault() == "777");
            }
            else if (!string.IsNullOrEmpty(requestModel.Iban))
                return requestModel.Iban.ToLower().Replace("ir", "").Substring(2, 8) == dispatcherMessage.ApiOptions["PodIbanPattern"];
            else
                return false;
        }

        private static void SendRequestForCore(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            dispatcherMessage.SetExtraValue("Iban", requestModel.Iban);
            dispatcherMessage.SetExtraValue("DepositNumber", requestModel.DepositNumber);
            dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", string.IsNullOrEmpty(requestModel.Iban) ? requestModel.DepositNumber : requestModel.Iban);

            var mediatorNameSpaces = dispatcherMessage.ApiOptions["Esb-In-MediatorsUsingCheckIsPod"].Split(",");
            foreach (var mediatorNameSpace in mediatorNameSpaces)
            {
                if (dispatcherMessage.MediatorNamespaces.Contains(mediatorNameSpace))
                {
                    var index = dispatcherMessage.MediatorNamespaces.IndexOf(mediatorNameSpace);
                    dispatcherMessage.MediatorNamespaces.RemoveAt(index);
                }
            }
        }
        private static void PodValidation(RequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.Iban) && requestModel.Iban.ToLower().Replace("ir", "").Length != 24)
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Iban" } });
        }
        public static async Task ValidateRequest(IRequestManager requestManager, RequestModel requestModel)
        {
            if (requestModel.HasOnlyOneValidProp())
            {
                var message = await requestManager.GetResultMessageByRsCode(3552);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }
        }
    }
}
