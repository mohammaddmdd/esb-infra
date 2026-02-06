using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:18)=>1114")]
        public string RequestNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }
        
        public string NationalCode { get; set; }

        public string MobileNo { get; set; }
        

        public string PersonalWalletAccountNo { get; set; }

        public string Amount { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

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
