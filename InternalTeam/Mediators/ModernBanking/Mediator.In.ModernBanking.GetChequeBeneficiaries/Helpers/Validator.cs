using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetChequeBeneficiaries.Helpers
{
    internal class Validator
    {
        public static void AccessToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("AccessToken", out var token))
            {
                throw new MediatorException("AccessToken Header not Set", 1038,
                    new List<ErrorItem> {
                            new ErrorItem {
                                Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header"
                            } });
            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                {
                    dispatcherMessage.RequestHeaders.Remove("Authorization");
                    dispatcherMessage.RequestHeaders.Add("Authorization ", token);
                }
                else
                {
                    dispatcherMessage.RequestHeaders.Add("Authorization ", token);
                }
                dispatcherMessage.RequestHeaders.Remove("AccessToken");
            }

        }

    }
}
