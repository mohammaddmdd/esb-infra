using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.GetCustomerCardsList.Models
{
    internal class OutputRequestModel
    {
        public static void GenerateCMSRequest(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "serviceName", "getCustomerCardsList" },
                { "userName", username },
                { "password", password },
                { "providerType", inputRequestModel.ProviderType },
                { "userId", inputRequestModel.UserId}
            };

            if (!string.IsNullOrEmpty(inputRequestModel.CustomerNumber))
            {
                dispatcherMessage.EndPointModel.QueryStrings.Add("customerNumbers", inputRequestModel.CustomerNumber);
            }
            else
            {
                dispatcherMessage.EndPointModel.QueryStrings.Add("nationalIds", inputRequestModel.NationalCode);
            }

            if (inputRequestModel.SearchByCardOwner.HasValue)
            {
                dispatcherMessage.EndPointModel.QueryStrings.Add("searchByCardOwner", inputRequestModel.SearchByCardOwner.ToSafeString());
            }
            if (inputRequestModel.CardTypes is not null && inputRequestModel.CardTypes.Any())
            {
                dispatcherMessage.EndPointModel.QueryStrings.Add("cardTypes", string.Join("&cardTypes=", inputRequestModel.CardTypes).ToSafeString());
            }
        }
    }
}