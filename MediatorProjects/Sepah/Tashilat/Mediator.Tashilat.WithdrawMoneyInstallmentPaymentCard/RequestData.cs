using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard
{
    public class RequestData
    {
        [Description("کد شعبه")]
        [JsonProperty(PropertyName = "BranchCode")]
        public string BranchCode { get; set; }

        [Description("شماره قرارداد")]
        [JsonProperty(PropertyName = "ContractNumber")]
        public string ContractNumber { get; set; }

        [Description("مبلغ قسط")]
        [JsonProperty(PropertyName = "Amount")]
        public string Amount { get; set; }

        [Description("تعداد قسط")]
        [JsonProperty(PropertyName = "InstallmentCount")]
        public string InstallmentCount { get; set; }

        public string TransactionId { get; set; }

    }
}
