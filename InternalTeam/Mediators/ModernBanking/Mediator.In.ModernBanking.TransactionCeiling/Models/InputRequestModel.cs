using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.TransactionCeiling.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int UserAccessId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransactionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TransferType { get; set; }
    }
}