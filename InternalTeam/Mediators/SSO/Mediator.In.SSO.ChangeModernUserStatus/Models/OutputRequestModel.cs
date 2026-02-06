using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.SSO.ChangeModernUserStatus.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("username", inputRequest.UserName),
                        new KeyValuePair<string, string>("accountType", inputRequest.AccountType),
                        new KeyValuePair<string, string>("newStatus", inputRequest.NewStatus)
                    };
        }
    }
}
