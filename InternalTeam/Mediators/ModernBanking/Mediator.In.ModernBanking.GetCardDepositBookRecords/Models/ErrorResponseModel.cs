using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetCardDepositBookRecords.Models
{
    public class ErrorResponseModel
    {
        [JsonProperty("validations")]
        public Validations Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

    }
    public partial class Validations
    {
        [JsonProperty("subsystem")]
        public object[] Subsystem { get; set; }

        [JsonProperty("subsystem.Int32")]
        public string[] SubsystemInt32 { get; set; }
    }
}
