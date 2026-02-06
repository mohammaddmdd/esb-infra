using Mediator.Ex.Chakad.ChallengeCode.Order.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChallengeCode.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string RequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CustomerNationalCode { get; set; }

        public string OrganizationNationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TokenType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int RequestType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int SignTokenType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int SigningStatus { get; set; }

        public string SimlessIdentifier { get; set; }        
    }
    public class SearchCustomerByNumberResultInputRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<SearchCustomerByNumberBodyResultData> ResultData { get; set; }
    }
}
