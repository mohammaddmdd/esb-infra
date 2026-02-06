using Mediator.Ex.Chakad.CustomerActivation.Order.Shares;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.CustomerActivation.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string RequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string CustomerNationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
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

        [JsonConverter(typeof(ESBJsonConverter), "Length(:256)=>1114")]
        public string SimlessIdentifier { get; set; }

        public string ClientId { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();
            if (!string.IsNullOrWhiteSpace(CustomerNationalCode) && !string.IsNullOrWhiteSpace(OrganizationNationalCode) && CustomerNationalCode == OrganizationNationalCode)
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.OneOfTheParametersIsDuplicate, ParamName = nameof(CustomerNationalCode), ParamPath = nameof(CustomerNationalCode), Values = new List<object> { CustomerNationalCode } });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.OneOfTheParametersIsDuplicate, ParamName = nameof(OrganizationNationalCode), ParamPath = nameof(OrganizationNationalCode), Values = new List<object> { OrganizationNationalCode } });
            }
            if (errorList.Any())
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
