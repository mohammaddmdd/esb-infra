using Mediator.Ex.Wallet.WalletAuthenticateTrust.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Wallet.WalletAuthenticateTrust.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:20)=>1114")]
        public string MobileNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalCode { get; set; }

        public void Validate(List<string> validHostKeys)
        {
            var errorList = new List<ErrorItemWithValue>();

            if (validHostKeys != null && !validHostKeys.Any(hk => hk.Equals(HostKey, System.StringComparison.OrdinalIgnoreCase)))
                errorList.Add(new ErrorItemWithValue { Code = 1194, ParamName = "HostKey", ParamPath = "HostKey", Values = new List<object> { HostKey } });

            if (errorList.Any())
                throw new MediatorException("InValidHostKey", (int)WalletATRsCodeType.WrongInputParameters,errorList);

        }
    }
}
