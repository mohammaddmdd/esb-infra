using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Mana.AllowedToEnrollCard.Models.SubModels;

namespace Mediator.Ex.Mana.AllowedToEnrollCard.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SuccessedResponse:Response
    {
        [JsonProperty("result")]
        public SuccessedResult SuccessResult { get; set; }
    }

    public class FailedResponse:Response
    {
        [JsonProperty("result")]
        public List<FailedResponseItem> FailedResult { get; set; }
    }

    public class SuccessedResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("allowedResult")]
        public int? AllowedResult { get; set; }

        [JsonProperty("cardInfo")]
        public List<CardInfoResponse> CardInfo { get; set; }
    }

    public class FailedResponseItem
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
