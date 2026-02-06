using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.InputRequestModels
{
    internal class InputInvoiceRequest
    {
        public string TimeType { get; set; }

        /// <summary>
        /// تاریخ شروع بازه کارمزد
        /// </summary>
        public string FromDate { get; set; }

        /// <summary>
        /// تاریخ پایان بازه کارمزد
        /// </summary>
        public string ToDate { get; set; }

        /// <summary>
        /// نیاز به نمایش هزینه رویدادهای شامل تخفیف
        /// </summary>
        public InputOtherEvent OtherEvents { get; set; }

        /// <summary>
        /// متغیرهای صدور خودکار فاکتور که برای فراخوانی رویداد تنظیمات فاکتور استفاده می شوند.
        /// </summary>
        public Dictionary<string, string> Variables { get; set; }

        /// <summary>
        /// نیاز به ارسال پیامک اطلاع رسانی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Announcement { get; set; }

        /// <summary>
        /// آیا کاربر مالک کسب و کار است؟
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }
    }
}