using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Tadarokat.GetRequestCategoryList.Helpers
{
    public static class Validator
    {
        public static void MoveToPrevMediatorToGetValidToken(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Hrm.GetToken");
            dispatcherMessage.IsPreMediationStep = true;
        }

        public static void AddTokenToHeader(DispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
        }

    }
}
