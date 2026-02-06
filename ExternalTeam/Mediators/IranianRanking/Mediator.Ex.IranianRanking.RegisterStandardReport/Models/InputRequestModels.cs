using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.IranianRanking.RegisterStandardReport.Models
{
    public class InputRequest
    {
        /// <summary>
        ///  شماره یا شناسه ملی	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalCode { get; set; }
        /// <summary>
        /// کد شعبه ای که از آن درخواست استعلام شده است	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }
        /// <summary>
        /// نام کاربری شخصی که درخواست استعلام کرده است (در صورتی‌ که در سیستم شما تعریف شده است).	
        /// </summary>
        public string UserName { get; set; }

    }
}
