using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Wallet.AccountStatement.Order.Shared;

namespace Mediator.Ex.Wallet.AccountStatement.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:30)=>1114;")]
        public string AccountNo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1194;")]
        public int? FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1194;")]
        public int? ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:4)=>1194;")]
        public int PageNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string HostKey { get; set; }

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
