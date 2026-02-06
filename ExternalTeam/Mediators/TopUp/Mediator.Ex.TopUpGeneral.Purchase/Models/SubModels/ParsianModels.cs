using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.TopUpGeneral.Purchase.Shares;
using Newtonsoft.Json;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels
{
    public class ParsianDataInput
    {
        /// <summary>
        /// شماره موبایل درخواست کننده.به صورت کامل(093512345667) ارسال میگردد.
        /// </summary>
        public string MobileNoSender { get; set; }

        /// <summary>
        ///  شناسه ای غیر از ReferenceId است که برای رفع مغایرت استفاده میگردد ،string با طول 20 کاراکتر.
        /// </summary>
        public string OptionalMerchantData { get; set; }

        /// <summary>
        /// شماره کارت درخواست دهنده که از سوییچ ارسال میگردد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string CardNumber { get; set; }

        /// <summary>
        /// نوع درگاه پرداخت. برای تراکنش اینترنتی ،59 جهت تراکنش pos 14 و برای تراکنشهای موبایلی 5 ارسال گردد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string TerminalType { get; set; }

        /// <summary>
        /// شماره اپراتور . 1 برای همراه اول، 2 برای ایرانسل و 3 برای رایتل ارسال گردد.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string OperatorName { get; set; }
    }
}
