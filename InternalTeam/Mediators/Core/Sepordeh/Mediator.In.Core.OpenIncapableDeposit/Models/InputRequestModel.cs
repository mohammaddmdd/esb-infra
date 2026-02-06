using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.OpenIncapableDeposit.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<CustomerInfo> CustomerInfo { get; set; }
        
        public List<SignDestInfo> SignInfo { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")] 
        public string DepositType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CurrencyIsoCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string WithdrawTool { get; set; }
       
        public string SourceDeposit { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Amount { get; set; }
        
        public string OpenerBranch { get; set; }

        public List<DesDepositInfo> DesDepositInfo { get; set; }

        public int? InterestDepositDay { get; set; }

        public string CauseTypeCode { get; set; }
    }
    public class CustomerInfo
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")] 
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Portion { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RelationType { get; set; }
    }

    public class SignDestInfo
    {
        public string NewSignatures { get; set; }
        public string SignType { get; set; }
        public string RelationType { get; set; }
    }

    public class DesDepositInfo
    {
        public string InterestDestDepositNumber { get; set; }
        public string DestinationTypeCode { get; set; }
        public string DestinationEntity { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string InterestDepositPercent { get; set; }
        public string CloseDestDepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CloseDepositPercent { get; set; }
    }
}

