using Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;
using System;

namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Models
{
    public class InputRequest
    {
        /// <summary>
        ///تعداد کل رکوردهای موجود در هر بسته
        /// </summary>
        [JsonProperty("bs")]
        public long? Bs { get; set; }

        /// <summary>
        /// تاریخ شمسی ابلاغ درخواست استعلام اطلاعات
        /// </summary>
        [JsonProperty("nd")]
        public string Nd { get; set; }

        /// <summary>
        /// تاریخ شمسی حداکثر مهلت قانونی ارسال اطلاعات ریزتراکن شهای ابلاغ شده
        /// </summary>
        [JsonProperty("dd")]
        public string Dd { get; set; }

        /// <summary>
        /// لیست اقلام داده ها 
        /// </summary>
        [JsonProperty("data")]
        public List<DataInputRequest> Data { get; set; }
    }
}
