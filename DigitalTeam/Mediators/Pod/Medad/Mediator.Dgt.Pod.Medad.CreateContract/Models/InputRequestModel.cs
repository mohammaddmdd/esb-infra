using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.CreateContract.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// پارامتر یکتا در زمان ارسال درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UniqueId { get; set; }

        /// <summary>
        /// شناسه نمونه سند
        /// </summary>
        public long? TemplateId { get; set; }

        /// <summary>
        /// نام نمونه سند
        /// </summary>
        public string TemplateName { get; set; }
        
        /// <summary>
        /// شناسه یکتا قرارداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomId { get; set; }

        /// <summary>
        /// نام سند
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Title { get; set; }

        /// <summary>
        /// توضیحات سند
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// فیلدهای قرارداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public object ContractFields { get; set; }

        /// <summary>
        /// نوع سند مورد نظر برای ساخت و دریافت سند
        /// </summary>
        public string CustomType { get; set; }

        /// <summary>
        /// تاریخ اعتبار قرارداد
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string ValidateTime { get; set; }
    }
}
