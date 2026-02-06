using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.AddOrUpdateSMSInfo.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        public bool? SendSmsForDebtor { get; set; }

        public bool? SendSmsForCreditor { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SmsCreditorAmountFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SmsCreditorAmountTo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SmsDebtorAmountFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SmsDebtorAmountTo { get; set; }

        public bool? SendSmsForDebtorChequeClearType { get; set; }
        
        public bool? SendSmsForCreditorChequeClearType { get; set; }
        
        public bool? SendSmsForCreditorInterestType { get; set; }
        
        public bool? SendSmsForDebtorTransferMoney { get; set; }
        
        public bool? SendSmsForCreditorTransferMoney { get; set; }
        
        public bool? ShowDepositAmount { get; set; }
        
        public bool? SendSmsForDebtorATMType { get; set; }
        
        public bool? SendSmsForDebtorChequeBranchType { get; set; }
        
        public bool? SendSmsForDebtorSupporterType { get; set; }
        
        public bool? NotGetCommission { get; set; }

        public List<string> CustomerNumber { get; set; }

        public List<string> CellphoneNumber { get; set; }
        
        public List<string> ExcludedCustomerNumber { get; set; }

        public string TransactionId { get; set; }
    }
}


