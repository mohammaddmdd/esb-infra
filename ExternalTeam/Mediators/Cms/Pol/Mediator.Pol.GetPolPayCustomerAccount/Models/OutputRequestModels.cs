using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pol.GetPolPayCustomerAccount.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var outputRequest = new Dictionary<string, string>()
            {
                { "serviceName", "getPolPayCustomerAccount"},
                { "userName", username },
                { "password", password },
                { "customerNumber", inputRequest.CustomerNumber},
                { "nationalCode", inputRequest.NationalCode},
                { "providerType", inputRequest.ProviderType.HasValue ? inputRequest.ProviderType.Value.ToSafeString() : string.Empty },
                { "ibanNumber", inputRequest.IbanNumber }
            };
            return outputRequest;
        }
    }
}

