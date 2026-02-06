using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.SSO.SubmitDigitalSignature.Helpers
{
    public class Validator
    {
        public static void AccessTokenValidation(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault().ToString() };
        }
    }
}

