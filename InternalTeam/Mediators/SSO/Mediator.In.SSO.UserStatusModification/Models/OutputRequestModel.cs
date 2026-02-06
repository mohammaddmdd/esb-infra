using Mediator.In.SSO.UserStatusModification.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.SSO.UserStatusModification.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("username", inputRequest.UserName),
                        new KeyValuePair<string, string>("accountType", inputRequest.AccountType),
                        new KeyValuePair<string, string>("blockedUntilDate", !string.IsNullOrEmpty(inputRequest.BlockedUntilDate) ? inputRequest.BlockedUntilDate.ToUnixTimestamp().ToSafeString() : null ),
                        new KeyValuePair<string, string>("newStatus", inputRequest.NewStatus)
                    };
        }
    }
}


