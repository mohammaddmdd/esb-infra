using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.SSO.StatusModificationCustomer.Helpers
{
    public class Validator
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.Where(requestHeader => requestHeader.Key.Contains("AccessToken", StringComparison.OrdinalIgnoreCase)).AnyNotNull())
            {
                throw new MediatorException("Invalid input header", 1038, new List<ErrorItem> { new() { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = [dispatcherMessage.RequestHeaders.FirstOrDefault(requestHeader => requestHeader.Key.Contains("AccessToken", StringComparison.OrdinalIgnoreCase)).Value.FirstOrDefault()];
            }
        }
    }
}
