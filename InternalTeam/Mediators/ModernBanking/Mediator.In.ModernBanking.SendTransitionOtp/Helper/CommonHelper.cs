using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.ModernBanking.SendTransitionOtp.Helper
{
    public class CommonHelper
    {
        public static void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };
        }
    }
}
