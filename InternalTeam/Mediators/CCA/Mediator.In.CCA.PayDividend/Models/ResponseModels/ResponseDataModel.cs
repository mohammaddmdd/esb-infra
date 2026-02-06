using Newtonsoft.Json;

namespace Mediator.In.CCA.PayDividend.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("requestNumber")]
        public string RequestNumber { get; set; }
    }
}