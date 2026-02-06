using Newtonsoft.Json;

namespace BTM.ApplicationService.Temp.RequestModels
{
    public class VerifyPayaRequest
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        public static VerifyPayaRequest Create(string trxId)
        {
            return new VerifyPayaRequest()
            {
                TransactionId = trxId
            };
        }
    }
}
