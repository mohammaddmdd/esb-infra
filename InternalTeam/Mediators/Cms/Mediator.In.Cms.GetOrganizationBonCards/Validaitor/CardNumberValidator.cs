using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Cms.GetOrganizationBonCards.Validaitor
{
    public static class CardNumberValidator
    {
        public static void CheckBankNameAndSendRequest(DispatcherMessage dispatcherMessage, string cardNumber)
        {
            dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

            if (string.IsNullOrEmpty(bankName))
            {
                throw new MediatorException("ApiOptions don't have key: BankName", 0);
            }

            if (bankName.ToLower() == "pasargad")
            {
                CheckIsPod(dispatcherMessage, cardNumber);
            }
        }
        private static void CheckIsPod(DispatcherMessage dispatcherMessage, string cardNumber)
        {
            PodValidation(cardNumber);
            if (CheckInputIsPod(dispatcherMessage, cardNumber))
            {
                dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.ApiOptions["PodCmsUrl"];
            }
        }

        private static void PodValidation(string cardNumber)
        {
            if (!string.IsNullOrEmpty(cardNumber) && (cardNumber.Length != 16 && cardNumber.Length != 19))
            {
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CardNumber" } });
            }
        }

        private static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, string cardNumber)
        {
            return dispatcherMessage.ApiOptions["PodProductList"].Split(',').Any(item => item.Equals(cardNumber.Substring(6, 2)));
        }

    }
}
