using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.OfflineTransferBatchOfflineTransferTransactionDetail.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PageNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PageSize { get; set; }
    }
}