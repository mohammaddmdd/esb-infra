using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CancelChequeTransaction.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ChequeType { get; set; }

        /// <summary>
        /// شماره چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ChequeNumber { get; set; }

        /// <summary>
        /// کد بانک صادرکننده چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerBankCode { get; set; }

        /// <summary>
        /// سپرده دریافت وجه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PayeeDepositNumber { get; set; }

        /// <summary>
        /// شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransferMoneyBillNumber { get; set; }

        /// <summary>
        /// کدتراکنش وصول چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionCode { get; set; }

    }
}