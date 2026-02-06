using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels
{
    public class ResponseOwnersInfo
    {
        [Description("مجموع مبالغ چک های برگشت خورده مشتری")]
        [JsonProperty("bounced")]
        public long? Bounced { get; set; }

        [Description("مجموع مبالغ چک های رفع سوء اثر شده مشتری")]
        [JsonProperty("cleared")]
        public long? Cleared { get; set; }

        [Description("کد شناسایی دارنده چک")]
        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty("idType")]
        public int? IdType { get; set; }
    }
}
