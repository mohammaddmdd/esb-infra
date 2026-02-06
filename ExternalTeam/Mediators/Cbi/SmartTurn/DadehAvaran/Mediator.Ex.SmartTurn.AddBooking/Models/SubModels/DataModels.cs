using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.AddBooking.Models.SubModels
{
    public class Data
    {
        [JsonProperty("DateId")]
        public long? DateId { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("qCode")]
        public string QCode { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("Commingtime")]
        public string Commingtime { get; set; }

        [JsonProperty("centerId")]
        public string CenterId { get; set; }
    }
}
