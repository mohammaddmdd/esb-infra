using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.SSO.BankSign.Helpers
{
    public class Validator
    {
        public static void GetAuthorization(DispatcherMessage dispatcherMessage)
        {
            var oauthTokenInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.OAUTH.GETTOKEN")?.JsonDeserialize<OAuthTokenInputRequest>();
            if (oauthTokenInputRequest?.ResultData == null || !oauthTokenInputRequest.IsSuccess || oauthTokenInputRequest.RsCode != 1)
                throw new MediatorException("OAuthGetTokenResultIsNotValid", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "OAuthGetTokenResultIsNotValid" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $@"Bearer " + oauthTokenInputRequest.ResultData.AccessToken };
        }
    }
    public class OAuthTokenInputRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public ResultDataOAuthToken ResultData { get; set; }
    }
    public class ResultDataOAuthToken
    {
        public string AccessToken { get; set; }
    }
}
