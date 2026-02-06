using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseAgent
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }


    }
}
