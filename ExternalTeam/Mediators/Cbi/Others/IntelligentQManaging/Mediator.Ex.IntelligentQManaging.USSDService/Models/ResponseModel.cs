using Newtonsoft.Json;

namespace Mediator.Ex.IntelligentQManaging.USSDService.Models
{
    public class Response
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("branch")]
        public string Branch { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("waitingTime")]
        public string WaitingTime { get; set; }

        [JsonProperty("peopleInLine")]
        public string PeopleInLine { get; set; }

        [JsonProperty("Error")]
        public string Error { get; set; }
    }
}
