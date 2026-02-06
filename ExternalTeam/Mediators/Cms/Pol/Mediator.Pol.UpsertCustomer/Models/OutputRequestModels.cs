using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Mediator.Pol.UpsertCustomer.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var outputRequest = new Dictionary<string, string>()
            {
                { "serviceName", "upsertCustomer"},
                { "userName", username },
                { "password", password },
                { "customerNumber", inputRequest.CustomerNumber},
                { "ibanNumber", inputRequest.IbanNumber },
                { "providerType", inputRequest.ProviderType.ToSafeString() },
                { "terminalType", inputRequest.TerminalType.ToSafeString() },
                { "actionType", inputRequest.ActionType.ToSafeString() },
                { "ibanState",inputRequest.IbanState.HasValue ? inputRequest.IbanState.Value.ToString() : string.Empty},
            };
            return outputRequest;
        }
    }
}

