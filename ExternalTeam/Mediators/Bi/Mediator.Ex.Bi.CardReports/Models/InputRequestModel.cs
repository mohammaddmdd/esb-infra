using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.Bi.CardReports.Shared;
using Mediator.Ex.Bi.CardReports.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Bi.CardReports.Models
{
    public class InputRequest
    {

        [Description("تاریخ از")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1984;")]
        public string DateFrom { get; set; }


        [Description("تاریخ تا")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1984;")]
        public string DateTo { get; set; }


        [Description("زمان از")]
        public string TimeFrom { get; set; }


        [Description("زمان تا")]
        public string TimeTo { get; set; }


        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string CardNumber { get; set; }


        [Description("شماره پیگیری")]
        public string SeqCounter { get; set; }


        [Description("شماره ارجاع")]
        public string ReferenceNumber { get; set; }


        [Description("نوع تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string Action { get; set; }


        [Description("مبدا نمایش خروجی")]
        public int? Offset { get; set; }


        [Description("تعداد رکوردها از مبدا")]
        public int? Fetch { get; set; }

        [Description("از مبلغ")]
        public long? FromAmount { get; set; }

        [Description("تا مبلغ")]
        public long? ToAmount { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (CardNumber.Length != 16 && CardNumber.Length != 19)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.InvalidCardLength, nameof(CardNumber), CardNumber));                     

            if (errorList.Any())            
                throw new MediatorException(
                     CardReportConsts.WrongInputParameters,
                     (int)RsCodeType.WrongInputParameters,
                     errorList
                     );            
        }
    }
}
