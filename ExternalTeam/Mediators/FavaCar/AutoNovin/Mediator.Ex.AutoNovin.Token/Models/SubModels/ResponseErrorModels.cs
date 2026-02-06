using Newtonsoft.Json;

namespace Mediator.Ex.AutoNovin.Token.Models.SubModels
{
    public class ResponseError
    {
        [JsonProperty("code")]
        public int? Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("details")]
        public object Details { get; set; }

        [JsonProperty("validationErrors")]
        public object ValidationErrors { get; set; }
    }
}
