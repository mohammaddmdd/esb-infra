using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.IranianRanking.RegisterStandardReport.Models.SubModels
{
    public class DataResponse
    {
        /// <summary>
        /// کد پیگیری و دریافت استعلام
        /// </summary>
        [JsonProperty("requestTrackingToken")]
        public string RequestTrackingToken { get; set; }
    }
}
