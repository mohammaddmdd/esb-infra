using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Cms.InquiryMaknaCustomer.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];

            return new Dictionary<string, string>
                {
                    {"serviceName", "macnaEstelamCustomerInfo"},
                    {"userName", username},
                    {"password", password},
                    {"customerNumber", inputRequestModel.CustomerNumber },
                    {"nationalId", inputRequestModel.NationalId },
                    {"viewDetailType", inputRequestModel.ViewDetailType.ToString()}
                };

        }
    }
}
