using Newtonsoft.Json;

namespace Mediator.Ex.Topup.Ebtekar.Reserve.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شماره همراه مشتری
        /// </summary>
        [JsonProperty("phoneNumber")]        
        public string PhoneNumber { get; set; }

        /// <summary>
        /// مبلغ مورد نظر برای شارژ
        /// </summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }

        /// <summary>
        /// شماره خرید که برای رهگیری فرآیند شارژ مستقیم مورد استفاده قرار میگیرد
        /// </summary>
        [JsonProperty("extSaleID")]
        public string ExtSaleID { get; set; }

        /// <summary>
        /// شرح خرید که از سوی اپراتور
        /// </summary>        
        [JsonProperty("saleDescription")]
        public string SaleDescription { get; set; }

        /// <summary>
        /// اپراتور 
        /// </summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }

        /// <summary>
        /// نوع شارژ درخواستی
        /// </summary>
        [JsonProperty("chargeType")]
        public string ChargeType { get; set; }

        /// <summary>
        /// کد مدرک شناسایی
        /// </summary>        
        [JsonProperty("cardNo")]
        public string CardNo { get; set; }

        /// <summary>
        /// نوع مدرک شناسایی
        /// </summary>        
        [JsonProperty("cardType")]
        public string CardType { get; set; }

        /// <summary>
        /// نوع درگاه فروش
        /// </summary>                
        [JsonProperty(("channelID"),NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelID { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        { 
            if(inputRequest == null)
                return null;

            return new OutputRequest
            {
                PhoneNumber = inputRequest.PhoneNumber,
                Amount = inputRequest.Amount,
                ExtSaleID = inputRequest.ExtSaleID,
                SaleDescription = inputRequest.SaleDescription,
                Operator = inputRequest.Operator,
                ChargeType = inputRequest.ChargeType,
                CardNo = inputRequest.CardNo,
                CardType = inputRequest.CardType,
                ChannelID = string.IsNullOrEmpty(inputRequest.ChannelID) ? null : inputRequest.ChannelID,
            };
        }
    }
}
