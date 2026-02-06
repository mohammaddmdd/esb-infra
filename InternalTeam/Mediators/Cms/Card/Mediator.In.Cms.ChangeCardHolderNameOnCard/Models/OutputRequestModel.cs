using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.Cms.ChangeCardHolderNameOnCard.Models
{
    public class OutputRequestModel
    {
        public static void GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
             {
                   { "serviceName", "changeCardHolderNameOnCard" },
                   { "userName", username },
                   { "password", password },
                   { "cardPAN", requestModel.CardNumber },
                   { "nameType", requestModel.NameType.ToString() },
                   { "cardHolderNameOnCard", requestModel.CardHolderNameOnCard }
             };
        }
    }
}
