using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.ComponentModel;

namespace Mediator.ClientInfo.InstallmentContract
{
    public class RequestObject
    {
        [Description("کد شعبه")]
        [JsonProperty(Required = Required.Always, PropertyName = "branchCode")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BranchCode { get; set; }
        [Description("شماره قرارداد")]
        [JsonProperty(Required = Required.Always, PropertyName = "contractNum")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ContractNumber { get; set; }
        [Description("شماره حساب به فرمت شبا")]
        [JsonProperty(Required = Required.Always, PropertyName = "accountNumber")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string AccountNumber { get; set; }

    }
}
