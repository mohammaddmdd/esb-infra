using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194;")]
        public int TokenType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;")]
        public string CustomerNationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;")]
        public string OrganizationNationalCode { get; set; }

        public void Validate()
        {
            if (!string.IsNullOrWhiteSpace(OrganizationNationalCode) && OrganizationNationalCode == CustomerNationalCode)
            {
                throw new MediatorException("InvalidInput", 1038, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = 3864, ParamName = nameof(OrganizationNationalCode), ParamPath = nameof(OrganizationNationalCode), Values = new List<object> { OrganizationNationalCode } },
                    new ErrorItemWithValue(){ Code = 3864, ParamName = nameof(CustomerNationalCode), ParamPath = nameof(CustomerNationalCode), Values = new List<object> { CustomerNationalCode } }
                });
            }
        }
    }
}
