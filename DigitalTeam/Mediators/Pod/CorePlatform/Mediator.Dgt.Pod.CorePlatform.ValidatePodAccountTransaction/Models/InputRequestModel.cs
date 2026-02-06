using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.InputModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models
{
    public class InputRequest
    {

        /// <summary>
        /// شماره سپرده پادی / شبای پادی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositOrIban { get; set; }

        /// <summary>
        /// استعلام واریز / برداشت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountUsageType { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// تاریخ
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1882;")]
        public string? Date { get; set; }

        /// <summary>
        /// متادیتا
        /// </summary>

        public InputRequestMetaData MetaData { get; set; }

    }
}