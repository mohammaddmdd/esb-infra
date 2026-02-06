using Mediator.In.Bi.GetLastLogins.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.Bi.GetLastLogins.Models
{
    public class OutputRequest
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            CommonHelper.ValidateRequestModel(inputRequest);

            dispatcherMessage.EndPointModel.QueryStrings.Add("p_customer", inputRequest.CustomerNumber);
            dispatcherMessage.EndPointModel.QueryStrings.Add("p_user", inputRequest.UserName);
        }

    }
}
