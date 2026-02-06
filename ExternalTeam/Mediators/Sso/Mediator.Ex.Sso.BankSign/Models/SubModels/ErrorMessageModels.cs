using Newtonsoft.Json;

namespace Mediator.Ex.Sso.BankSign.Models.SubModels
{
    public class ErrorMessage
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
