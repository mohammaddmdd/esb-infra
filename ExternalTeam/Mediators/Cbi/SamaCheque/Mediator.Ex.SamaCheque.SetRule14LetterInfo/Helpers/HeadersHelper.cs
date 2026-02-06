using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Shared;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Helpers
{
    public class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage,string auth , string SoapActionUrl)
        {
            
            if (!dispatcherMessage.RequestHeaders.ContainsKey(SetRuleConst.Authorization))
                dispatcherMessage.RequestHeaders.Add(SetRuleConst.Authorization, new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders[SetRuleConst.Authorization] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };


            if (!dispatcherMessage.RequestHeaders.ContainsKey(SetRuleConst.SoapAction))
                dispatcherMessage.RequestHeaders.Add(SetRuleConst.SoapAction, new[] { SoapActionUrl });
            else
                dispatcherMessage.RequestHeaders[SetRuleConst.SoapAction] = new[] { SoapActionUrl };
        }
    }
}
