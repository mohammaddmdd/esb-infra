using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.RejectInquiryForDigitalCheque.Helpers
{
    internal class Validator
    {
        public static void RemoveExtraHeaders(DispatcherMessage dispatcherMessage)
        {
            var headers = dispatcherMessage.RequestHeaders;
            if (headers.ContainsKey("accessToken"))
            {
                headers.Remove("accessToken");
            }
            if (headers.ContainsKey("Authorization"))
            {
                headers.Remove("Authorization");
            }
        }
    }
}
