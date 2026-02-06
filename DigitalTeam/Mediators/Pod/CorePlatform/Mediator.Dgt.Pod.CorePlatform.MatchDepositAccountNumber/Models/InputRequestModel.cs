using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره حساب سپرده دیجیتال
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositAccountNumber { get; set; }

        /// <summary>
        /// کد ملی /شناسه ملی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<string> NationalCode { get; set; }

        public bool NationalCodeHasAnyItem()
        {
            return NationalCode.Any();
        }
    }
}