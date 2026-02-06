using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره شبای پادی
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        ///  شماره حساب دیجیتال پادی دو بخشی
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره حساب سپرده دیجیتال پادی چهار بخشی        
        /// </summary>
        public string DepositAccountNumber { get; set; }

        /// <summary>
        /// مشخص کننده موجودیت
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// نوع چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Type { get; set; }
        
    }
}
