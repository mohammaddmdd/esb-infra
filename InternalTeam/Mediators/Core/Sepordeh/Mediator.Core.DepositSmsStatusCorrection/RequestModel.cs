using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.DepositSmsStatusCorrection
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }
        public bool? SendSmsForCreditor { get; set; } 
        public bool? SendSmsForDebtor { get; set; } 
        public string SmsCreditorAmountFrom { get; set; }
        public string SmsCreditorAmountTo { get; set; }
        public string SmsDebtorAmountFrom { get; set; }
        public string SmsDebtorAmountTo { get; set; }
    }

}
