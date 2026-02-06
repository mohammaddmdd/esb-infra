using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddOrUpdateSMSInfo.Models
{
    [XmlRoot(ElementName = "ignoredCustomersForSendingSms")]
    public class IgnoredCustomersForSendingSms
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.CustomerInfoForSendingSmsVO")]
    public class CustomerInfoForSendingSmsVO
    {
        [XmlElement(ElementName = "customerNumber")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "cellphoneNumber")]

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string CellphoneNumber { get; set; }
    }

    [XmlRoot(ElementName = "addedCustomersForSendingSms")]
    public class AddedCustomersForSendingSms
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.CustomerInfoForSendingSmsVO")]
        public List<CustomerInfoForSendingSmsVO> CustomerInfoForSendingSmsVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositSmsInfoReturnVO")]
    public class DepositSmsInfoReturnVO 
        : GeneralVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "smsDebtorAmountFrom")]
        public string SmsDebtorAmountFrom { get; set; }
        [XmlElement(ElementName = "smsDebtorAmountTo")]
        public string SmsDebtorAmountTo { get; set; }
        [XmlElement(ElementName = "sendSmsForCreditorChequeClearType")]
        public string SendSmsForCreditorChequeClearType { get; set; }
        [XmlElement(ElementName = "sendSmsForDebtorChequeClearType")]
        public string SendSmsForDebtorChequeClearType { get; set; }
        [XmlElement(ElementName = "sendSmsForDebtorInterestType")]
        public string SendSmsForDebtorInterestType { get; set; }
        [XmlElement(ElementName = "sendSmsForCreditorInterestType")]
        public string SendSmsForCreditorInterestType { get; set; }
        [XmlElement(ElementName = "sendSmsForCreditorTransferMoney")]
        public string SendSmsForCreditorTransferMoney { get; set; }
        [XmlElement(ElementName = "sendSmsForDebtorTransferMoney")]
        public string SendSmsForDebtorTransferMoney { get; set; }
        [XmlElement(ElementName = "showDepositAmount")]
        public string ShowDepositAmount { get; set; }
        [XmlElement(ElementName = "sendSmsForDebtorATMType")]
        public string SendSmsForDebtorATMType { get; set; }
        [XmlElement(ElementName = "sendSmsForDebtorSupporterType")]
        public string SendSmsForDebtorSupporterType { get; set; }
        [XmlElement(ElementName = "sendSmsForDebtorChequeBranchType")]
        public string SendSmsForDebtorChequeBranchType { get; set; }
        [XmlElement(ElementName = "ignoredCustomersForSendingSms")]
        public List<IgnoredCustomersForSendingSms> IgnoredCustomersForSendingSms { get; set; }
        [XmlElement(ElementName = "addedCustomersForSendingSms")]
        public AddedCustomersForSendingSms AddedCustomersForSendingSms { get; set; }
        [XmlElement(ElementName = "notGetCommission")]
        public string NotGetCommission { get; set; }
        [XmlElement(ElementName = "daysToEndYear")]
        public string DaysToEndYear { get; set; }
    }

}
