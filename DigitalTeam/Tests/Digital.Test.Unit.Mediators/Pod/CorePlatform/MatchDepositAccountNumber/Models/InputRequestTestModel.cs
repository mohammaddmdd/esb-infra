using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    public class InputRequestTest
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
    }
}