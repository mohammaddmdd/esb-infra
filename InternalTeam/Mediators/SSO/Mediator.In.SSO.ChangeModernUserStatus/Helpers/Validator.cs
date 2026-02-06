using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.SSO.ChangeModernUserStatus.Helpers
{
    public class Validator
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken") || string.IsNullOrEmpty(dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault().ToSafeString()))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault().ToString() };
                dispatcherMessage.RequestHeaders.Remove("accessToken");
            }
        }
    }
}