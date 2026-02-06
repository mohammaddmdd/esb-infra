using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.InputRequestModels
{
    public class InputConditionTest
    {
        /// <summary>
        /// شناسه شرط
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ConditionId { get; set; }

        /// <summary>
        /// عبارت مشخص کننده اکشن های اعمال شده ذر صورت برقراری شرط در زمان رخ دادن رویداد
        /// </summary>
        public List<object> ActionStatement { get; set; }

        /// <summary>
        /// فعال یا غیر فعال بودن شرط
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// عبارت شرطی
        /// </summary>
        public List<object> ConditionStatement { get; set; }

        /// <summary>
        /// محدودیت زمانی
        /// </summary>
        public InputTimeRestrictionTest TimeRestriction { get; set; }
    }
}