using System;
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Wallet.AccountBalance.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Wallet.AccountBalance.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره حساب
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;length(:30)=>1114")]
        public string AccountNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }

        public void Validate(List<string> hostKeys)
        {
            if (!hostKeys.Any(hk => hk.Equals(HostKey, StringComparison.OrdinalIgnoreCase)))
            {
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = (int)RsCodeType.InvalidValue, ParamName = nameof(HostKey), ParamPath = nameof(HostKey), Values = new List<object> { HostKey } },
                });
            }
        }
    }
}
