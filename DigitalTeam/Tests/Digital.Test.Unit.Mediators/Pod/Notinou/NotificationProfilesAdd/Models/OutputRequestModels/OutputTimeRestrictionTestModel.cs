using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputTimeRestrictionTest
    {
        /// <summary>
        /// زمانیکه نوتیف های دریافت شده در بازه زمانی محدود فرستاده شوند
        /// </summary>
        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        /// <summary>
        /// ابتدای بازه محدودیت
        /// </summary>
        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        /// <summary>
        ///انتهای بازه محدودیت
        /// </summary>
        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }
    }
}
