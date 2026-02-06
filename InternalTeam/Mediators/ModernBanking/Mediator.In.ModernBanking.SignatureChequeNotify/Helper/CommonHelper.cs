using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.SignatureChequeNotify.Helper
{
    public class CommonHelper
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).AnyNotNull())
            {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).FirstOrDefault().Value.FirstOrDefault() };
        }
    }
}