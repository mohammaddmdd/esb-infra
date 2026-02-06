using Newtonsoft.Json;

namespace Mediator.In.Core.BlockAmountForBourse.Result.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        public string TransactionDate { get; set; }
    }
}
