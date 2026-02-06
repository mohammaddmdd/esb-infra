using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS97.Models.SubModels
{
    public class InnerData
    {
        /// <summary>
        /// پاسخ استعلام
        /// </summary>
        [JsonProperty("inquiryResponse")]
        public bool? InquiryResponse { get; set; }

        /// <summary>
        /// پاسخ استعلام
        /// </summary>
        [JsonProperty("result")]
        public bool? Result { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        ///  شماره ضمانتنامه
        /// </summary>
        [JsonProperty("financialCode")]
        public string FinancialCode { get; set; }

        /// <summary>
        ///  شماره ضمانتنامه گمرک
        /// </summary>
        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }
    }
}
