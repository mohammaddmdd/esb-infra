using System;
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Wallet.TransferPrepare.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Wallet.TransferPrepare.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }

        /// <summary>
        /// شماره پیگیری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1114;")]
        public string RefNo { get; set; }

        internal void Validate(string walletHostKey)
        {
            var hostKey = walletHostKey.SplitString(",").ToList();
            if (!hostKey.Contains(HostKey))
            {
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = (int)RsCodeType.InvalidValue, ParamName = nameof(HostKey), ParamPath = nameof(HostKey), Values = new List<object> { HostKey } },
                });
            }
        }
    }
}