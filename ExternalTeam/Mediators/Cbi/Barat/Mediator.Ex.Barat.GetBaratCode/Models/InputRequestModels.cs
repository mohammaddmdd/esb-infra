using Mediator.Ex.Barat.GetBaratCode.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;


namespace Mediator.Ex.Barat.GetBaratCode.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SenderBranchSwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CallReferenceId { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BaratDueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public IssuerInput Issuer { get; set; }

        [JsonProperty(Required = Required.Always)]
        public BeneficiaryInput Beneficiary { get; set; }
    }
}
