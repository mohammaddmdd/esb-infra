using Mediator.Ex.Chakad.ReActivation.Order.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ReActivation.Order.Models
{
    public class InputRequest
    {
        [JsonProperty("RequestType", Required = Required.Always)]
        public int RequestType { get; set; }

        [JsonProperty("MobileNumber", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(:14)=>1114")]
        public string MobileNumber { get; set; }

        [JsonProperty("SimlessIdentifier")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:256)=>1114")]
        public string SimlessIdentifier { get; set; }

        [JsonProperty("Customer", Required = Required.Always)]
        public CustomerActivationInputRequest Customer { get; set; }

        [JsonProperty("Organization")]
        public OrganizationActivationInputRequest Organization { get; set; }

        [JsonProperty("LegalStamp", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int LegalStamp { get; set; }

        [JsonProperty("TokenType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TokenType { get; set; }

        [JsonProperty("BankCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty("RequestDateTime", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(14:14)=>1114;NonEmptyString=>1313;NumericString=>1194;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string RequestDateTime { get; set; }

        [JsonProperty("ChallengeCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(6:6)=>1114")]
        public string ChallengeCode { get; set; }

        [JsonProperty("ActivationTicketId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(16:16)=>1114")]
        public string ActivationTicketId { get; set; }

        [JsonProperty("Sign", Required = Required.Always)]
        public SignActivationInputRequest Sign { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<string, string> RequestHeaders { get; set; }
    }
}
