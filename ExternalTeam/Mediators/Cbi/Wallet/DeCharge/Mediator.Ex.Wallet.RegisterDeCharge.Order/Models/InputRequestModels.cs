using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:18)=>1114")]
        public string RequestNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:30)=>1114")]
        public string PersonalWalletAccountNo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string DepositeNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }

        internal void Validate(string walletHostKey)
        {
            var hostKey = walletHostKey.SplitString(",").ToList();
            if (hostKey == null || !hostKey.Any(x => x.Equals(HostKey, System.StringComparison.OrdinalIgnoreCase)))
            {
                throw new MediatorException("InvalidInput", 1038, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = 1194, ParamName = nameof(HostKey), ParamPath = nameof(HostKey), Values = new List<object> { HostKey } },
                });
            }
        }
    }
}
