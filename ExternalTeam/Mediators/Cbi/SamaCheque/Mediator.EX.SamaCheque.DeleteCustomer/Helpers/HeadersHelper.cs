using Mediator.Ex.SamaCheque.DeleteCustomer.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.DeleteCustomer.Helpers
{
    public static class HeadersHelper
    {
        private const string SOAPActionURL = "http://tempuri.org/IChequeService/DeleteCustomer";
        public static void AddHeaders(DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions[SamaDeleteCustomerConst.Username];
            var password = dispatcherMessage.ApiOptions[SamaDeleteCustomerConst.Password];

            var auth = $"{username}:{password}";

            if (!dispatcherMessage.RequestHeaders.ContainsKey(SamaDeleteCustomerConst.Authorization))
                dispatcherMessage.RequestHeaders.Add(SamaDeleteCustomerConst.Authorization, new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders[SamaDeleteCustomerConst.Authorization] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };


            if (!dispatcherMessage.RequestHeaders.ContainsKey(SamaDeleteCustomerConst.SoapAction))
                dispatcherMessage.RequestHeaders.Add(SamaDeleteCustomerConst.SoapAction, new[] { SOAPActionURL });
            else
                dispatcherMessage.RequestHeaders[SamaDeleteCustomerConst.SoapAction] = new[] { SOAPActionURL };
        }
    }
}
