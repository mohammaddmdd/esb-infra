using Newtonsoft.Json;

namespace BTM.ApplicationService.Temp.RequestModels
{
    public class SatnaReverseRequest
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("FORCE_REVERSE")]
        public bool? ForceReverse { get; set; }
        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        [JsonProperty("TYPE")]
        public string Type { get; set; }

        public static SatnaReverseRequest Create(string trxId, bool? ForceReverse, string token , string type)
        {
            return new SatnaReverseRequest()
            {
                TransactionId = trxId,
                ForceReverse = ForceReverse,
                AccessToken = token, 
                Type = type
            };
        }
    }
}
