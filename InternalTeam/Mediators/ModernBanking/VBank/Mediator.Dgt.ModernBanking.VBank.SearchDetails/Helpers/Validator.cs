using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Helpers
{
    public static class Validator
    {
        public static void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken") && !dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
            {
                throw new MediatorException("Invalid Token", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else if (dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.TryAdd("Authorization", dispatcherMessage.RequestHeaders["AccessToken"]);
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = [dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString()];
            }
        }
    }
}
