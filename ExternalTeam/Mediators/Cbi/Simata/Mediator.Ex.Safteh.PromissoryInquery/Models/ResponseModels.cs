using Mediator.Ex.Safteh.PromissoryInquery.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.PromissoryInquery.Models
{
    public class Response
    {
        /// <summary>
        /// نتیجه موفق یا ناموفق
        /// </summary>
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        /// <summary>
        /// کد وضعیت عملیات
        /// </summary>
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        /// <summary>
        /// پیغام
        /// </summary>
        [JsonProperty("info")]
        public InfoResponse Info { get; set; }
    }
}
