using Newtonsoft.Json;
namespace Mediator.In.Cms.CreditTransactionRequestInfo.Models
{
    internal class OutputRequest
    {
        [JsonProperty("transactionRefNumber")]
        public string TransactionRefNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                TransactionRefNumber = inputRequest.TransactionRefNumber
            };
        }
    }
}
