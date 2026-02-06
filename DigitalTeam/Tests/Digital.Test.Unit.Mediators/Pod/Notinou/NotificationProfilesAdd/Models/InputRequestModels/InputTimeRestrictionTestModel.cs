using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputTimeRestrictionTest
    {
        /// <summary>
        /// زمانیکه نوتیف های دریافت شده در بازه زمانی محدود فرستاده شوند
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "datetime(HH:mm:ss)")]
        public string SendTime { get; set; }

        /// <summary>
        /// ابتدای بازه محدودیت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "datetime(HH:mm:ss)")]
        public string From { get; set; }

        /// <summary>
        ///انتهای بازه محدودیت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "datetime(HH:mm:ss)")]
        public string To { get; set; }
    }
}
