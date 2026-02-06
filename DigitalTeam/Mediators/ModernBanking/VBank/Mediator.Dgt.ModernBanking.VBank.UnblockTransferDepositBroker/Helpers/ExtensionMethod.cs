using Mediator.Dgt.ModernBanking.VBank.UnblockTransferDepositBroker.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.UnblockTransferDepositBroker.Helpers
{
    public static class ExtensionMethod
    {
        public static List<ErrorItem> GenerateErrorListItem(this Dictionary<string, List<string>> errors, ILogger logger)
        {
            List<ErrorItem> errorItems = null;
            try
            {
                if ((errors?.Any()).GetValueOrDefault(false))
                    errorItems = errors?.SelectMany(error => error.Value?.Select(x => new ErrorItem()
                    {
                        Desc = x,
                        Code = (int)RsCodeTypes.WrongInputParameters,
                        ParamName = error.Key,
                        ParamPath = error.Key
                    })).ToList();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_GenerateErrorListItem", ex);
                errorItems = null;
            }
            return errorItems;
        }
    }
}