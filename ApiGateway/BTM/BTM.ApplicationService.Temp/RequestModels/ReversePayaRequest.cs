using Newtonsoft.Json;

namespace BTM.ApplicationService.Temp.RequestModels
{
    public class ReversePayaRequest
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("FORCE_REVERSE")]
        public bool? ForceReverse { get; set; }
        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        public static ReversePayaRequest Create(string trxId, bool? ForceReverse, string token)
        {
            return new ReversePayaRequest()
            {
                TransactionId = trxId,
                ForceReverse = ForceReverse,
                AccessToken = token
            };
        }
    }
}
