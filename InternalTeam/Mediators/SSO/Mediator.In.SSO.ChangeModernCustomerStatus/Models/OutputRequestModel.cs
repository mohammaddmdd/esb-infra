using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.SSO.ChangeModernCustomerStatus.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {

            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("userCode" , inputRequest.CustomerNumber),
                        new KeyValuePair<string, string>( "newStatus" , inputRequest.NewStatus)
                    };
        }
    }
}