using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.SSO.SentCustomerVerificationOtp.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("userCode" , inputRequest.CustomerNumber ),
                        new KeyValuePair<string, string>("username" , inputRequest.UserName),
                        new KeyValuePair<string, string>("action", inputRequest.Action),
                        new KeyValuePair<string, string>("accountType" , inputRequest.AccountType),
                        new KeyValuePair<string, string>("loginMethodSubType" , inputRequest.LoginMethodSubType),
                        new KeyValuePair<string, string>("mobileNumber", inputRequest.MobileNumber)
                    };
        }
    }
}
