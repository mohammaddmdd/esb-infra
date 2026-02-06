using Newtonsoft.Json;

namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResponseData
    {
        //[JsonProperty("result")]
        //public ResponseDataResult Result { get; set; }


        /// <summary>
        ///  نتیجه ی درخواست
        /// </summary>
        /// 
        [JsonProperty("result")]
        public string Result { get; set; }

        /// <summary>
        ///  شماره درخواست
        /// </summary>
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        /// <summary>
        /// کد پاسخ
        /// 200  برای حالتی که تطابق دارد
        /// 600 برای حالت عدم تطابق
        /// </summary>
        [JsonProperty("response")]
        public long Response { get; set; }

        /// <summary>
        /// تفسیر پاسخ شاهکار
        /// </summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }

        /// <summary>
        /// برای گزارش ها همیشه null
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
