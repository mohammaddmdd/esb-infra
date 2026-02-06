using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
