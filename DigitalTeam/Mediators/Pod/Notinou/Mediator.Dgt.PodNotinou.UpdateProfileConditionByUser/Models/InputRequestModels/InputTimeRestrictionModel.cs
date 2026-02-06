using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models.InputRequestModels
{
    internal class InputTimeRestriction
    {
        /// <summary>
        /// ابتدای بازه محدودیت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string From { get; set; }

        /// <summary>
        /// انتهای بازه محدودیت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string To { get; set; }

        /// <summary>
        /// زمانی که اعلان های دریافت نشده در بازه زمانی محدود شده فرستاده شوند
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string SendTime { get; set; }
    }
}
