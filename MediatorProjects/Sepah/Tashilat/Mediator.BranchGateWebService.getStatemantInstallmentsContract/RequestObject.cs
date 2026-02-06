using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.ComponentModel;

namespace Mediator.BranchGateWebService.GetStatemantInstallmentsContract
{
    public class RequestObject
    {
        [Description("کد شعبه")]
        [JsonProperty(Required = Required.Always, PropertyName = "BranchCode")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BranchCode { get; set; }
        [Description("شماره قرارداد")]
        [JsonProperty(Required = Required.Always, PropertyName = "ContractNum")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ContractNum { get; set; }
        [Description("شماره حساب به فرمت شبا")]
        [JsonProperty(Required = Required.AllowNull, PropertyName = "ShebaNumber")]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        public string ShebaNumber { get; set; }



        //public string gateIndex { get; set; }
        //public string gateType { get; set; }
        //public string sequence { get; set; }
        //public string userName { get; set; }
        //public string userPassword { get; set; }

        
        
        
        
        

    }
}
