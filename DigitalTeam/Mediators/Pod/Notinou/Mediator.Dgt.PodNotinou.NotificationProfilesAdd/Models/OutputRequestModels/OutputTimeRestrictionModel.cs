using Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputTimeRestriction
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

        public static OutputTimeRestriction Create(InputTimeRestriction data)
        {
            if (data == null)
                return null;

            return new OutputTimeRestriction
            {
                SendTime = data.SendTime,
                From = data.From,   
                To = data.To
            };
        }
    }
}
