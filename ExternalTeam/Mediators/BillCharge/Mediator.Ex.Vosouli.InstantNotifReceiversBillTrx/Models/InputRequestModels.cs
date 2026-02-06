
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Shares;

namespace Mediator.Ex.Vosouli.InstantNotifReceiversBillTrx.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BillId { get; set; }

        /// <summary>
        /// شناسه پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentId { get; set; }

        /// <summary>
        /// باقیمانده مبلغ
        /// </summary>
        public long? Rial { get; set; }

        /// <summary>
        /// شماره حساب/شماره کارت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Pan { get; set; }

        /// <summary>
        /// شماره پیگیری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long TraceNo { get; set; }

        /// <summary>
        ///  شماره مرجع
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ReferenceNo { get; set; }

        /// <summary>
        /// شعبه
        /// </summary>
        public long? BranchIndex { get; set; }

        /// <summary>
        /// منطقه
        /// </summary>
        public long? RegionIndex { get; set; }

        /// <summary>
        /// تاریخ فراخوانی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1984;")]
        public string CallDate { get; set; }

        /// <summary>
        /// تاریخ تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1984;")]
        public string TransactionDate { get; set; }

        /// <summary>
        /// زمان فراخوانی 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CallTime { get; set; }

        /// <summary>
        /// زمان تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionTime { get; set; }

        /// <summary>
        /// کد محصول
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ProductId { get; set; }

        /// <summary>
        /// نوع پایانه فروش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long TerminalType { get; set; }

        /// <summary>
        /// کد پایانه فروش
        /// </summary>
        public string TerminalCode { get; set; }

        public void Validate()
        {
            var errors = new List<ErrorItem>();
            if (TransactionId.SplitString("-").Length != 4)
                errors.Add(new ErrorItem() { Code = (int)RsCodeType.TransactionIdIsNotCorrect, ParamName = nameof(TransactionId), ParamPath = nameof(TransactionId)});

            if (!IsValidTimeFormat(CallTime))
                errors.Add(new ErrorItem() { Code = (int)RsCodeType.IncorrectTimeFormat, ParamName = nameof(CallTime), ParamPath = nameof(CallTime)});

            if (!IsValidTimeFormat(TransactionTime))
                errors.Add(new ErrorItem() { Code = (int)RsCodeType.IncorrectTimeFormat, ParamName = nameof(TransactionTime), ParamPath = nameof(TransactionTime)});
           
            if (errors.Any())
                throw new MediatorException("InvalidRequest", (int)RsCodeType.WrongInputParameters, errors);
        }
        private static bool IsValidTimeFormat(string input)
        {
            var isMatch = Regex.IsMatch(input, "^(?:[01]\\d|2[0-3])[0-5]\\d[0-5]\\d$");
            return isMatch;
        }
    }
}
