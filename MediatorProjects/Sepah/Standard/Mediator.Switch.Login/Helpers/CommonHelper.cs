using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Mediator.Switch.Login.Helpers
{
    public class CommonHelper
    {
        public static string GetValueFromCookiesByName(DispatcherMessage dispatcherMessage,string name)
        {
            if (dispatcherMessage.ResponseCookies.Any(a => a.Name == name))
            {
                var cookieValue = dispatcherMessage.ResponseCookies.First(x => x.Name == name).Value;
                if (!string.IsNullOrEmpty(cookieValue))
                    return cookieValue;
                else
                    throw new MediatorException($"Cookie {name} NullOrEmpty", 0);
            }
            else
                throw new MediatorException($"Cookie {name} NotFound", 0);
        }
    }
}
