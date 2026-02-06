using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Wallet.PurchaseComplete.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Wallet.PurchaseComplete.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:18)=>1114;")]
        public string RequestNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string HostKey { get; set; }

        public string NationalCode { get; set; }

        public string MobileNo { get; set; }

        public string TransactionId { get; set; }

        public string PersonalWalletAccountNo { get; set; }

        public string Amount { get; set; }

        public string Description { get; set; }        

        internal void Validate(string walletHostKey)
        {
            var hostKey = walletHostKey.SplitString(",").ToList();
            if (hostKey == null || !hostKey.Any(x => x.Equals(HostKey, System.StringComparison.OrdinalIgnoreCase)))
            {
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = (int)RsCodeType.InvalidValue, ParamName = nameof(HostKey), ParamPath = nameof(HostKey), Values = new List<object> { HostKey } },
                });
            }
        }
    }
}
