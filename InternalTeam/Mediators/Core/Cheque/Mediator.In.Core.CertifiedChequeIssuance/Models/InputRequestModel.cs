using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CertifiedChequeIssuance.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// شعبه درخواست دهنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string RequestedBranchCode { get; set; }

        /// <summary>
        /// سپرده دریافت وجه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PayeeDepositNumber { get; set; }

        /// <summary>
        /// شناسه قبض برداشت
        /// </summary>
        public string PayeeDepositBillNumber { get; set; }

        /// <summary>
        /// بابت - مطابق لیست مقادیر مجاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CauseTypeCode { get; set; }

        /// <summary>
        /// دروجه 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DarVajh { get; set; }

        /// <summary>
        /// سپرده ذینفع
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AcquireDepositNumber { get; set; }

        /// <summary>
        /// سپرده دریافت کارمزد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CommissionDepositNumber { get; set; }

        /// <summary>
        /// شناسه قبض برداشت جهت دریافت کارمزد
        /// </summary>
        public string CommissionDepositBillNumber { get; set; }

        /// <summary>
        /// کدبانک مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AcquireBankCode { get; set; }

        /// <summary>
        /// کد شعبه مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string AcquireBranchCode { get; set; }

        /// <summary>
        /// شناسه یکتا
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// شناسه قبض برگشت جهت لغو درخواست صدور
        /// </summary>
        public string ReturnPayeeDepositBillNumber { get; set; }

    }
}