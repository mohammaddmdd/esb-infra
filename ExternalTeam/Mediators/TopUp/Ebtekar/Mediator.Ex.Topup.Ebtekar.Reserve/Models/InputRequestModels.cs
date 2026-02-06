using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Topup.Ebtekar.Reserve.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره همراه مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// مبلغ مورد نظر برای شارژ
        /// </summary>
        [JsonProperty(Required = Required.Always)]        
        public long Amount { get; set; }

        /// <summary>
        /// شماره خرید که برای رهگیری فرآیند شارژ مستقیم مورد استفاده قرار میگیرد
        /// </summary>        
        public string ExtSaleID { get; set; }

        /// <summary>
        /// شرح خرید که از سوی اپراتور
        /// </summary>        
        public string SaleDescription { get; set; }

        /// <summary>
        /// اپراتور 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Operator { get; set; }

        /// <summary>
        /// نوع شارژ درخواستی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ChargeType { get; set; }

        /// <summary>
        /// کد مدرک شناسایی
        /// </summary>        
        public string CardNo { get; set; }

        /// <summary>
        /// نوع مدرک شناسایی
        /// </summary>        
        public string CardType { get; set; }

        /// <summary>
        /// نوع درگاه فروش
        /// </summary>                     
        public string ChannelID { get; set; }
    }
}
