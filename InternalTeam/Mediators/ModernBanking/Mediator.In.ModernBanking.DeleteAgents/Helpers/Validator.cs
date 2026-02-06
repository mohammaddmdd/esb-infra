using Mediator.In.ModernBanking.DeleteAgents.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.DeleteAgents.Helpers
{
    internal class Validator
    {
        public static void AccessToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue(Consts.AccessToken, out var token))
            {
                throw new MediatorException("AccessToken Header not Set", 1038,
                    new List<ErrorItem> {
                            new ErrorItem {
                                Code = 2941, Desc = "", ParamName = Consts.AccessToken, ParamPath = "Header"
                            } });
            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(Consts.Authorization))
                    dispatcherMessage.RequestHeaders.Remove(Consts.Authorization);
                else
                    dispatcherMessage.RequestHeaders.Add(Consts.Authorization, token);
            }
        }
    }
}