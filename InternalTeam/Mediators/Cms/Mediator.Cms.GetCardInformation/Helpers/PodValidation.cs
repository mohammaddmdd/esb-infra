using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.GetCardInformation.Helpers
{
    public static class PodValidation
    {
        public static void CheckIsPodCard(string cardNumber, DispatcherMessage dispatcherMessage)
        {
            CardValidation(cardNumber);
            var podProductList = dispatcherMessage.ApiOptions["PodProductList"].Split(',').ToList();
            if (podProductList.Contains(cardNumber.Substring(6, 2)))
            {
                dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.ApiOptions["PodCmsUrl"];
            }
        }
        public static bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }
        public static void CardValidation(string cardNumber)
        {
            if (IsDigit(cardNumber))
            {
                if (cardNumber.Length != 16 && cardNumber.Length != 19)
                {
                    throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 4112, ParamName = "CardNumber" } });
                }
            }
            else
            {
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 4112, ParamName = "CardNumber" } });
            }
        }
    }
}
