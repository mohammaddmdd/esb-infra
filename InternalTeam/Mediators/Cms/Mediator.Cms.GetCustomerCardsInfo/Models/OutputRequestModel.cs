using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.GetCustomerCardsInfo.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];

            var request = new Dictionary<string, string>()
                    {
                        {"serviceName","getCustomerCards"},
                        {"userName", username},
                        {"password",password},
                        {"customerNos",requestModel.CustomerNumber},
                        {"nationalIds",requestModel.NationalId},
                        {"searchByCardOwner",requestModel.SearchByCardOwner.ToString()},
                        {"providerType",requestModel.ProviderType},
                        {"cardType",requestModel.CardType},
                        {"userId", requestModel.UserId }
                    };
            if (requestModel.LoadCustomerDeposits != null)
                request.Add("loadCustomerDeposits", requestModel.LoadCustomerDeposits == true ? "true" : "false");


            return request;
        }
    }
}
