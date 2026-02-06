using Mediator.Pichak.ChequeRefund.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.ChequeRefund.Models
{
    public class InputRequest
    {
        /// <summary>
        ///  مشخصات مشتری ذینفع چک )دارنده فعلی چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputHolder> Holders { get; set; }

        /// <summary>
        /// کد شعبه ای که از آن درخواست استعلام شده است	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputRefunder Refunder { get; set; }

        /// <summary>
        /// در صورتیکه مشتری عهده ، نماینده شخص حقوقی یا وکیل.	
        /// ابطال کننده چک باشد این داده اجباری خواهد بود.
        /// </summary>
        public InputRefunderAgent RefunderAgent { get; set; }

        /// <summary>
        /// شناسه صیاد چک مورد نظر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string SayadId { get; set; }

        /// <summary>
        /// شماره سریال چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:20)=>1114")]
        public string SerialNo { get; set; }

        /// <summary>
        /// شماره سری چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:10)=>1114")] 
        public string SeriesNo { get; set; }

        /// <summary>
        /// کد شبا حساب عهده،
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(26:26)=>1114")]
        public string FromIban { get; set; }

        /// <summary>
        /// مبلغ چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:16)=>1194;")]
        public long Amount { get; set; }

        /// <summary>
        /// تاریخ خورشیدی سررسید چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;NonEmptyString=>1313;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string DueDate { get; set; }

        ///// <summary>
        ///// شماره شبا حساب مقصد
        ///// </summary>
        //[JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        //public string ToIban { get; set; }

        /// <summary>
        /// کد بانک عهده چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        /// <summary>
        /// کد شعبه عهده چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(7:7)=>1114")]
        public string BranchCode { get; set; }

        /// <summary>
        /// نوع چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int ChequeType { get; set; }

        public void Validate()
        {
            if (!Holders.Any())
                throw new MediatorException("InvalidInput", 1038,
                    new List<ErrorItemWithValue>() { new ErrorItemWithValue { Code = 1313, ParamName = "Holders", ParamPath = "Holders", Values = null } });
        }
    }
}
