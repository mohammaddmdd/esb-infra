using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputTimeRestriction
    {
        /// <summary>
        /// زمانیکه نوتیف های دریافت شده در بازه زمانی محدود فرستاده شوند
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string SendTime { get; set; }

        /// <summary>
        /// ابتدای بازه محدودیت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string From { get; set; }

        /// <summary>
        ///انتهای بازه محدودیت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string To { get; set; }
    }
}
