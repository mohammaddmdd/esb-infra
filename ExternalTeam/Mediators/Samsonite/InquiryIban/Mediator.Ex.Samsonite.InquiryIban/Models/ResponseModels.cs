using Mediator.Ex.Samsonite.InquiryIban.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Samsonite.InquiryIban.Models
{
    public class Response
    {
        public string Status { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }

        [JsonProperty("data")]
        public ResponseData Data { get; set; }
    }
}
