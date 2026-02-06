using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.OfflineTransferRegister.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CommitssionDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Destinations> Destinations { get; set; }

        public string DocumentTrackId { get; set; }

        public string NationalCode { get; set; }

        public string IpAddress { get; set; }
    }

    public class Destinations
    {
        public string Iban { get; set; }
        public string Amount { get; set; }
        public string PaymentId { get; set; }
        public string Comment { get; set; }
        public string DestinationFullName { get; set; }
        public int? TransferCauseType { get; set; }
    }
}
