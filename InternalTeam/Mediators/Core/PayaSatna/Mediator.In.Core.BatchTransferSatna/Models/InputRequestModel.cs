using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.BatchTransferSatna.Models
{
    public interface IRequestModel { }
    public class InputRequestModel : IRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileContent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileUniqueIdentifier { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DetailType { get; set; }

        public string CommissionDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SenderDepositNumber { get; set; }
        
        public string SenderCustomerNumber { get; set; }
        
        public string AsyncTrackerId { get; set; }

        public bool? IsRegisterDuplicateFileEnable { get; set; }
    }
}

