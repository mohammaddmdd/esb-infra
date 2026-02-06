
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountBalance.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("errorDesc")]
        public string ErrorDesc { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        //[JsonProperty("reason")]
        //public string Reason { get; set; }

        //[JsonProperty("fullErrorDesc")]
        //public string FullErrorDesc { get; set; }

        //[JsonProperty("type")]
        //public int? Type { get; set; }

        //[JsonProperty("layer")]
        //public int? Layer { get; set; }

        //[JsonProperty("errorParams")]
        //public List<string> ErrorParams { get; set; }
    }
}
