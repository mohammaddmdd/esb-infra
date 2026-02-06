using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Cms.CreditCard.ChangeCreditLimit.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileNumber { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        /// <summary>
        /// مبلغ سقف اعتبار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double NewCreditLimit { get; set; }

        /// <summary>
        /// نوع تغییر سقف اعتبار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int ChangeCreditLimitType { get; set; }

        /// <summary>
        /// نوع پرداخت کارمزد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int FeePayType { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }
}
