using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels
{
    public class EbtekarDataInput
    {
        /// <summary>
        /// شماره خرید که برای رهگیری فرآیند شارژ مستقیم مورد استفاده قرار میگیرد
        /// </summary>
        public string ExtSaleID { get; set; }

        /// <summary>
        /// شرح خرید که از سوی اپراتور ] در صورت پشتیبانی [ پس از عملیات شارژ برای مشتری از طریق پیام کوتاه ارسال میگردد.
        /// </summary>
        public string SaleDescription { get; set; }

        /// <summary>
        /// اپراتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string Operator { get; set; }

        /// <summary>
        /// کد مدرک شناسایی
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// نوع مدرک شناسایی مطابق با جدول انواع مدارک شناسایی
        /// </summary>
        public string CardType { get; set; }

        /// <summary>
        /// نوع درگاه فروش مطابق با جدول انواع درگاه فروش
        /// </summary>
        public string ChannelID { get; set; }
    }    
}
