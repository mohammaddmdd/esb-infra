namespace Mediator.Pol.PolAuthorizeRequest.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var outputRequest = new Dictionary<string, string>()
            {
                { "serviceName", "authoriseRequest"},
                { "userName", username },
                { "password", password},
                { "messageId", inputRequest.GroupHeader?.MessageId },
                { "creationDateTime", inputRequest.GroupHeader?.CreationDateTime },
                { "issuerName", inputRequest.GroupHeader?.IssuerName },
                { "serviceType", inputRequest.GroupHeader?.ServiceType },
                { "method", inputRequest.GroupHeader?.Method },
                { "creditorIban", inputRequest.Payment?.CreditorIban },
                { "debtorIban", inputRequest.Payment?.DebtorIban },
                { "amount", inputRequest.Payment?.Amount?.Text },
                { "paymentType", inputRequest.Payment?.PaymentType },
                { "purposeCode", inputRequest.Payment?.PurposeCode},
                { "mandateReason", inputRequest.Payment?.MandateReason},
                { "trackId",inputRequest.Payment?.TrackId }
            };

            return outputRequest;
        }
    }
}
