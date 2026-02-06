using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels
{
    public class InputConditions
    {
        /// <summary>
        /// عبارت مشخص کننده اکشن های اعمال شده ذر صورت برقراری شرط در زمان رخ دادن رویداد
        /// </summary>
        public List<object> ActionStatement { get; set; }

        /// <summary>
        /// فعال یا غیر فعال بودن شرط برای پروفایل بعد از ایجاد پروفایل
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// شناسه شرط 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ConditionId { get; set; }

        /// <summary>
        /// عبارت شرطی
        /// </summary>
        public List<object> ConditionStatement { get; set; }

        /// <summary>
        /// محدودیت زمانی
        /// </summary>
        public InputTimeRestriction TimeRestriction { get; set; }
    }
}
