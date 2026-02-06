using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.InquiryTheTypeOfRecipient.Helpers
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
