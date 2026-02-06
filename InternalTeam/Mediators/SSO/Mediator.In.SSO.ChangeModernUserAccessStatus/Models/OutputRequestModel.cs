using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.SSO.ChangeModernUserAccessStatus.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>( "username" , inputRequest.UserName),
                        new KeyValuePair<string, string>("accountType" , inputRequest.AccountType),
                        new KeyValuePair<string, string>("loginMethodSubType", inputRequest.LoginMethodSubType),
                        new KeyValuePair<string, string>("newStatus" , inputRequest.NewStatus),
                    };
        }
    }
}