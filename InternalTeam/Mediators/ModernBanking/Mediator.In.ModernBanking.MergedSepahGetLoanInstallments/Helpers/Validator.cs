using Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Helpers
{
    public class Validator
    {
        public static void AccessTokenValidation(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue(Consts.InputTokenName, out var token))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = Consts.InputTokenName, ParamPath = "Header" } });
            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(Consts.OutputTokenName))
                {
                    dispatcherMessage.RequestHeaders.Remove(Consts.OutputTokenName);
                }
                dispatcherMessage.RequestHeaders.Add(Consts.OutputTokenName, token);
            }
        }
    }
}
