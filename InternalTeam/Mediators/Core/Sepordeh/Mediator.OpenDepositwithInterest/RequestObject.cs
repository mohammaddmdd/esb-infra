using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediaor.OpenDepositwithInterest
{
    public class RequestObject
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }
        public string SignValidationStartDate { get; set; }
        public string RelationValidationStartDate { get; set; }
        public string SignValidationEndDate { get; set; }
        public string RelationValidationEndDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DeposType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }
        public string SourceDeposit { get; set; }
        public string DestDeposit { get; set; }
        public string DestinationEntity { get; set; }//
        public string DestinationTitle { get; set; }//
        public string DestinationTypeCode { get; set; }//
        public string Amount { get; set; }
        public string TransactionId { get; set; }
        public string CurrentBranchCode { get; set; }
        public string CauseTypeCode { get; set; }
        public string OpenerBranch { get; set; }
    }
}