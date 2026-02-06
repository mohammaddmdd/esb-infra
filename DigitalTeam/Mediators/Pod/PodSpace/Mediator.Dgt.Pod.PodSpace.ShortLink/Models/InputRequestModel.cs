using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Models
{
    public class InputRequest
    {
        /// <summary>
        /// لینک یا متنی که قرار است لینک کوتاه آن ایجاد گردد.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UrlOrContent { get; set; }

        /// <summary>
        /// یک کد یکتا که می تواند توسط خود فرد و یا سیستم اتخاذ گردد.
        /// </summary>
        public string Hash { get; set; }

        /// <summary>
        /// زمان انقضا
        /// </summary>
        public long? Expire { get; set; }

        /// <summary>
        /// نوع لینک کوتاه شده، file,link یا content
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShortenObjectKind { get; set; }

        /// <summary>
        /// تگ هایی که روی لینک کوتاه ثبت میکنید (با ، جدا شوند)
        /// </summary>
        public string Tags { get; set; }
    }
}
