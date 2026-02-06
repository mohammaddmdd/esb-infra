using Mediator.In.Core.IssueDocForPasargadToPod.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Helper
{
    internal static class CommonHelper
    {
        internal static string GetConfig(this DispatcherMessage dispatcherMessage, string configKey)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configKey, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configKey];

        }

        internal static TransferTypeMapping GetTransferType(DispatcherMessage dispatcherMessage, string type)
        {
            var AccountConfigMapping = dispatcherMessage.ApiOptions["ESB-Dgt-PasargadPodAccountMapping"];
            var mapType = !string.IsNullOrEmpty(AccountConfigMapping) ? AccountConfigMapping.JsonDeserialize<List<TransferTypeMapping>>() : null;
            if (mapType == null)
                throw new MediatorException("CheckPodAccountMapping", 0);

            var accountType = mapType.Where(m => m.TransferType.ToUpper() == type.ToUpper()).FirstOrDefault();
            if (string.IsNullOrEmpty(accountType.CoreAccountNumber) || string.IsNullOrEmpty(accountType.CoreAccountType))
                throw new MediatorException("OneOfAccountNumbersInConfigIsEmpty", 0);

            return accountType;
        }
    }
}
