using Mediator.In.ModernBanking.PayInstallmentMergedSepah.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.PayInstallmentMergedSepah.Helper
{
    public class Validator
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue(Consts.AccessToken, out var token))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code =2941, Desc = "", ParamName = Consts.AccessToken, ParamPath = Consts.Header } });
            else
            {

                if (dispatcherMessage.RequestHeaders.ContainsKey(Consts.Token))
                {
                    dispatcherMessage.RequestHeaders.Remove(Consts.Token);
                }
                dispatcherMessage.RequestHeaders.Add(Consts.Token, token);
            }
        }
    }
}
