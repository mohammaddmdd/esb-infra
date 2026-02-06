
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.MilitaryAdvocacy.CreateAccount.Models.SubModels;

namespace Mediator.Ex.MilitaryAdvocacy.CreateAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مبلغ بلوکه شده
        /// </summary>
        public long? BlockedAmount { get; set; }

        /// <summary>
        /// تاریخ وکالتی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AdvocacyDate { get; set; }

        /// <summary>
        /// شماره حساب
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountNumber { get; set; }

        /// <summary>
        /// اطلاعات مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public PersonInputRequest Person { get; set; }
    }
}
