using Mediator.In.BCP.InquiryTypeList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.InquiryTypeList.Helpers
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

        internal static void ValidateInputIbanList(InputRequestModel input)
        {
            if (!input.Iban.Any())
            {
                throw new MediatorException("Iban list is empty.", 1038, [new ErrorItem { Code = 3064, ParamName = "Iban", ParamPath = "body" }]);
            }
        }
    }
}
