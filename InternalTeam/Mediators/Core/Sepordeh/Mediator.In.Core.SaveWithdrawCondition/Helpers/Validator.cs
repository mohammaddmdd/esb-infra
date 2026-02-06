using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SaveWithdrawCondition.Helpers
{
    internal class Validator
    {
        internal static void ValidateInputRequestHeader(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out string[] value))
            {
                throw new MediatorException("Invalid request header.", 1038, [new ErrorItem { Code = 3064, ParamName = "AccessToken", ParamPath = "Header" }]);
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = [value.FirstOrDefault().ToSafeString()];
            }
        }
    }
}
