using Newtonsoft.Json;
namespace Test.Unit.Mediators.Cms.CreditCard.CreditTransactionRequestInfo.Builders.RequestModelBuilder
{
    public class OutputRequest
    {
        [JsonProperty("transactionRefNumber")]
        public string TransactionRefNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                TransactionRefNumber = inputRequest.TransactionRefNumber,
            };
        }
    }
}
