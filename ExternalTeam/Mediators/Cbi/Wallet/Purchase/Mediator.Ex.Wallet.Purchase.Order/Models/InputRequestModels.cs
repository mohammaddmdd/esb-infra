using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Wallet.Purchase.Order.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Wallet.Purchase.Order.Models
{
    public class InputRequest
    {        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1114;")]
        public string RefNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:30)=>1114")]
        public string PersonalWalletAccountNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:30)=>1114")]
        public string CommercialWalletAccountNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        public string Description { get; set; }

        public void Validate(string hostKey)
        {
            var errors = new List<ErrorItemWithValue>();
            if (!hostKey.SplitString(",").ToList().Contains(HostKey))
            {
                errors.Add(new ErrorItemWithValue()
                {
                    Code = (int)RsCodeType.InvalidValue,
                    ParamName = nameof(HostKey),
                    ParamPath = nameof(HostKey),
                    Values = new List<object> { HostKey }
                });
            }
                      
            if (errors.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
