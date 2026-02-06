using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Sita.SearchLoanIB1
{
    public class SearchLoanIB1Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("شماره مشتری")]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("شماره قرارداد/ شماره تسهیلات")]
        public string FileNumber { get; set; }
        //[Description("وضهیت تسهیلات")] //اگر خالی باشه همه رو برمیگردونه
        //public string StatusId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("از شماره")]
        public string FirstIndex { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("حداکثر تعداد")]
        public string MaxCount { get; set; }
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        //[Description("نوع وام")]
        //public string LoanTypeCode { get; set; }
    }

}
