using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Cbi.PodIbanInquiry.Order.Helpers
{
    public static class CommonHelper
    {
        public static bool IsPodIban(DispatcherMessage dispatcherMessage, string iban)
        {            
            return iban.Substring(4, 8) == dispatcherMessage.ApiOptions["PodIbanPattern"];
        }
    }
}
