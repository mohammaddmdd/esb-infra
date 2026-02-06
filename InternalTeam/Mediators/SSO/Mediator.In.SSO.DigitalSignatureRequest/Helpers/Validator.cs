using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.In.SSO.DigitalSignatureRequest.Models;

namespace Mediator.In.SSO.DigitalSignatureRequest.Helpers
{
    public static class Validator
    {
        public static void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
                }
            }
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault().ToString() };
        }


    }
}
