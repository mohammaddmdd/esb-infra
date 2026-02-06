using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddOrUpdateSMSInfo.Models
{
    public class ResultDataModel
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SmsDebtorAmountFrom { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SmsDebtorAmountTo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForCreditorChequeClearType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForDebtorChequeClearType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForDebtorInterestType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForCreditorInterestType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForCreditorTransferMoney { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForDebtorTransferMoney { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? ShowDepositAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForDebtorATMType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForDebtorSupporterType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? SendSmsForDebtorChequeBranchType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> IgnoredCustomersForSendingSms { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CustomerInfoForSendingSmsVO> AddedCustomersForSendingSms { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? NotGetCommission { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DaysToEndYear { get; set; }

        public static ResultDataModel Create(DepositSmsInfoReturnVO response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DepositNumber = response.DepositNumber,
                SmsDebtorAmountFrom = response.SmsDebtorAmountFrom,
                SmsDebtorAmountTo = response.SmsDebtorAmountTo,
                SendSmsForCreditorChequeClearType = !string.IsNullOrEmpty(response.SendSmsForCreditorChequeClearType) ? response.SendSmsForCreditorChequeClearType.ToSafeBool() : null,
                SendSmsForDebtorChequeClearType = !string.IsNullOrEmpty(response.SendSmsForDebtorChequeClearType) ? response.SendSmsForDebtorChequeClearType.ToSafeBool() : null,
                SendSmsForDebtorInterestType = !string.IsNullOrEmpty(response.SendSmsForDebtorInterestType) ? response.SendSmsForDebtorInterestType.ToSafeBool() : null,
                SendSmsForCreditorInterestType = !string.IsNullOrEmpty(response.SendSmsForCreditorInterestType) ? response.SendSmsForCreditorInterestType.ToSafeBool() : null,
                SendSmsForCreditorTransferMoney = !string.IsNullOrEmpty(response.SendSmsForCreditorTransferMoney) ? response.SendSmsForCreditorTransferMoney.ToSafeBool() : null,
                SendSmsForDebtorTransferMoney = !string.IsNullOrEmpty(response.SendSmsForDebtorTransferMoney) ? response.SendSmsForDebtorTransferMoney.ToSafeBool() : null,
                ShowDepositAmount = !string.IsNullOrEmpty(response.ShowDepositAmount) ? response.ShowDepositAmount.ToSafeBool() : null,
                SendSmsForDebtorATMType = !string.IsNullOrEmpty(response.SendSmsForDebtorATMType) ? response.SendSmsForDebtorATMType.ToSafeBool() : null,
                SendSmsForDebtorSupporterType = !string.IsNullOrEmpty(response.SendSmsForDebtorSupporterType) ? response.SendSmsForDebtorSupporterType.ToSafeBool() : null,
                SendSmsForDebtorChequeBranchType = !string.IsNullOrEmpty(response.SendSmsForDebtorChequeBranchType) ? response.SendSmsForDebtorChequeBranchType.ToSafeBool() : null,
                IgnoredCustomersForSendingSms = response.IgnoredCustomersForSendingSms != null ? response.IgnoredCustomersForSendingSms.SelectMany(x => new List<string> { x.String }).ToList() : null,
                AddedCustomersForSendingSms = response.AddedCustomersForSendingSms != null && response.AddedCustomersForSendingSms?.CustomerInfoForSendingSmsVO != null && response.AddedCustomersForSendingSms?.CustomerInfoForSendingSmsVO.Count > 0
                    ? response.AddedCustomersForSendingSms?.CustomerInfoForSendingSmsVO?.Select(x => new CustomerInfoForSendingSmsVO
                    {
                        CustomerNumber = x.CustomerNumber,
                        CellphoneNumber = x.CellphoneNumber,
                    }).ToList() : null,
                NotGetCommission = !string.IsNullOrEmpty(response.NotGetCommission) ? response.NotGetCommission.ToSafeBool() : null,
                DaysToEndYear = response.DaysToEndYear
            };
        }
    }
}



