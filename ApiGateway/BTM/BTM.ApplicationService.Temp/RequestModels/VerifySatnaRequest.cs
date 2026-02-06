using Newtonsoft.Json;

namespace BTM.ApplicationService.Temp.RequestModels
{
    public class VerifySatnaRequest
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("TYPE")]
        public string Type { get; set; }

        public static VerifySatnaRequest Create(string trxId, string type)
        {
            return new VerifySatnaRequest()
            {
                TransactionId = trxId, 
                Type = type 
            };
        }
    }
}
