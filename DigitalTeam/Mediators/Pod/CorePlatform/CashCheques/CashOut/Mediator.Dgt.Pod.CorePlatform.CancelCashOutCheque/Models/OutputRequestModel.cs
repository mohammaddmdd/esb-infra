namespace Mediator.Dgt.Pod.CorePlatform.CancelCashOutCheque.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(string requestTransactionId)
        {
            if (string.IsNullOrWhiteSpace(requestTransactionId))
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("billPaymentNumber", requestTransactionId)
            });

            return urlEncodedParams;
        }
    }
}